using Microsoft.AspNetCore.SignalR;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Models.ValueTypes;
using NTUU.KPI.Chat.Contracts.Observers;
using NTUU.KPI.Chat.Server.Application.Interfaces;

namespace NTUU.KPI.Chat.Server.Host.Hubs;

/// <summary>
/// SignalR hub for real-time chat communication.
/// Acts as a bridge between web clients and Orleans grains.
/// </summary>
public sealed class ChatHub(
    IUserService userService,
    IChatService chatService,
    IGrainFactory grainFactory) : Hub
{
    /// <summary>
    /// Called when a client connects to the hub.
    /// Registers the observer and delivers any pending offline messages.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        if (userId is null)
        {
            Context.Abort();
            return;
        }

        var observer = new SignalRChatObserver(Clients.Caller);
        var observerRef = grainFactory.CreateObjectReference<IChatObserver>(observer);

        await userService.ConnectAsync(userId.Value, observerRef, Context.ConnectionId);

        var pending = await userService.GetPendingMessagesAsync(userId.Value);

        if (pending.Count > 0)
        {
            foreach (var msg in pending)
                await Clients.Caller.SendAsync("MessageReceived", msg);

            await userService.ClearPendingMessagesAsync(userId.Value);
        }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects from the hub.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        if (userId is not null)
            await userService.DisconnectAsync(userId.Value, Context.ConnectionId);

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Sends a text message to a chat room.
    /// </summary>
    public async Task SendMessage(string chatId, string content)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        await chatService.SendTextMessageAsync(chatIdParsed, userId.Value, content);
    }

    /// <summary>
    /// Sends a typing indicator to a chat room.
    /// </summary>
    public async Task SendTyping(string chatId)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        var members = await chatService.GetMembersAsync(chatIdParsed);

        // Notify all online members except sender
        var notifyTasks = members
            .Where(m => m != userId.Value)
            .Select(async memberId =>
            {
                var connGrain = grainFactory.GetGrain<IUserConnectionGrain>(memberId.Value);
                if (await connGrain.IsOnlineAsync())
                {
                    await connGrain.NotifyTypingAsync(chatIdParsed, userId.Value);
                }
            });

        await Task.WhenAll(notifyTasks);
    }

    /// <summary>
    /// Creates a new chat room.
    /// </summary>
    public async Task<ChatRoom> CreateRoom(string name, ChatType type)
    {
        var userId = GetUserId();
        if (userId is null) throw new HubException("User not authenticated");

        return await chatService.CreateRoomAsync(name, type, userId.Value);
    }

    /// <summary>
    /// Joins a chat room.
    /// </summary>
    public async Task JoinRoom(string chatId)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        await chatService.AddMemberAsync(chatIdParsed, userId.Value);
    }

    /// <summary>
    /// Leaves a chat room.
    /// </summary>
    public async Task LeaveRoom(string chatId)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        await chatService.RemoveMemberAsync(chatIdParsed, userId.Value);
    }

    /// <summary>
    /// Gets chat room message history.
    /// </summary>
    public async Task<IReadOnlyList<ChatMessage>> GetHistory(string chatId, int count = 50)
    {
        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        return await chatService.GetHistoryAsync(chatIdParsed, count);
    }

    /// <summary>
    /// Records heartbeat for connection health.
    /// </summary>
    public async Task Heartbeat()
    {
        var userId = GetUserId();
        if (userId is null) return;

        await userService.HeartbeatAsync(userId.Value, Context.ConnectionId);
    }

    /// <summary>
    /// Sends a file to a chat room.
    /// </summary>
    public async Task SendFile(string chatId, FileAttachment attachment)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        await chatService.SendFileMessageAsync(chatIdParsed, userId.Value, attachment);
    }

    /// <summary>
    /// Sends a link to a chat room.
    /// </summary>
    public async Task SendLink(string chatId, LinkInfo link)
    {
        var userId = GetUserId();
        if (userId is null) return;

        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        await chatService.SendLinkMessageAsync(chatIdParsed, userId.Value, link);
    }

    /// <summary>
    /// Gets chat room information.
    /// </summary>
    public async Task<ChatRoom> GetRoomInfo(string chatId)
    {
        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        return await chatService.GetRoomAsync(chatIdParsed);
    }

    /// <summary>
    /// Gets all chat room members.
    /// </summary>
    public async Task<UserId[]> GetMembers(string chatId)
    {
        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        return await chatService.GetMembersAsync(chatIdParsed);
    }

    /// <summary>
    /// Gets online chat room members.
    /// </summary>
    public async Task<UserId[]> GetOnlineMembers(string chatId)
    {
        var chatIdParsed = new ChatId(Guid.Parse(chatId));
        return await chatService.GetOnlineMembersAsync(chatIdParsed);
    }

    private UserId? GetUserId()
    {
        var userIdString = Context.GetHttpContext()?.Request.Query["userId"].ToString();
        return string.IsNullOrWhiteSpace(userIdString) ? null : new UserId(userIdString);
    }
}
