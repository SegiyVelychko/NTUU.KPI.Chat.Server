using NTUU.KPI.Chat.Contracts.Grains.Chat;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Models.ValueTypes;
using NTUU.KPI.Chat.Server.Application.Interfaces;

namespace NTUU.KPI.Chat.Server.Application.Services;

/// <summary>
/// Service implementation for managing chat room operations.
/// </summary>
/// <param name="clusterClient">The Orleans cluster client.</param>
public sealed class ChatService(IClusterClient clusterClient) : IChatService
{
    /// <inheritdoc />
    public async Task<ChatRoom> CreateRoomAsync(string name, ChatType type, UserId ownerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var chatId = ChatId.New();
        var grain = clusterClient.GetGrain<IChatRoomGrain>(chatId.Value.ToString());

        await grain.CreateAsync(name, type, ownerId);

        return await grain.GetInfoAsync();
    }

    /// <inheritdoc />
    public async Task<ChatRoom> GetRoomAsync(ChatId chatId)
    {
        var grain = clusterClient.GetGrain<IChatRoomGrain>(chatId.Value.ToString());
        return await grain.GetInfoAsync();
    }

    /// <inheritdoc />
    public async Task SetRoomNameAsync(ChatId chatId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var grain = clusterClient.GetGrain<IChatRoomGrain>(chatId.Value.ToString());
        await grain.SetNameAsync(name);
    }

    /// <inheritdoc />
    public async Task<bool> RoomExistsAsync(ChatId chatId)
    {
        var grain = clusterClient.GetGrain<IChatRoomGrain>(chatId.Value.ToString());
        return await grain.ExistsAsync();
    }

    /// <inheritdoc />
    public async Task AddMemberAsync(ChatId chatId, UserId userId)
    {
        var grain = clusterClient.GetGrain<IChatRoomMembersGrain>(chatId.Value.ToString());
        await grain.AddMemberAsync(userId);
    }

    /// <inheritdoc />
    public async Task RemoveMemberAsync(ChatId chatId, UserId userId)
    {
        var grain = clusterClient.GetGrain<IChatRoomMembersGrain>(chatId.Value.ToString());
        await grain.RemoveMemberAsync(userId);
    }

    /// <inheritdoc />
    public async Task<UserId[]> GetMembersAsync(ChatId chatId)
    {
        var grain = clusterClient.GetGrain<IChatRoomMembersGrain>(chatId.Value.ToString());
        return await grain.GetMembersAsync();
    }

    /// <inheritdoc />
    public async Task<UserId[]> GetOnlineMembersAsync(ChatId chatId)
    {
        var grain = clusterClient.GetGrain<IChatRoomMembersGrain>(chatId.Value.ToString());
        return await grain.GetOnlineMembersAsync();
    }

    /// <inheritdoc />
    public async Task SendTextMessageAsync(ChatId chatId, UserId senderId, string content, TextFormatting? formatting = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var message = new ChatMessage(
            MessageId.New(),
            chatId,
            senderId,
            content,
            MessageType.Text,
            DateTimeOffset.UtcNow,
            Attachment: null,
            Link: null,
            Formatting: formatting);

        var grain = clusterClient.GetGrain<IChatRoomMessagesGrain>(chatId.Value.ToString());
        await grain.SendMessageAsync(message);
    }

    /// <inheritdoc />
    public async Task SendFileMessageAsync(ChatId chatId, UserId senderId, FileAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        var messageType = GetMessageTypeFromContentType(attachment.ContentType);

        var message = new ChatMessage(
            MessageId.New(),
            chatId,
            senderId,
            attachment.Name,
            messageType,
            DateTimeOffset.UtcNow,
            Attachment: attachment,
            Link: null,
            Formatting: null);

        var grain = clusterClient.GetGrain<IChatRoomMessagesGrain>(chatId.Value.ToString());
        await grain.SendMessageAsync(message);
    }

    /// <inheritdoc />
    public async Task SendLinkMessageAsync(ChatId chatId, UserId senderId, LinkInfo link)
    {
        ArgumentNullException.ThrowIfNull(link);

        var message = new ChatMessage(
            MessageId.New(),
            chatId,
            senderId,
            link.Url.ToString(),
            MessageType.Link,
            DateTimeOffset.UtcNow,
            Attachment: null,
            Link: link,
            Formatting: null);

        var grain = clusterClient.GetGrain<IChatRoomMessagesGrain>(chatId.Value.ToString());
        await grain.SendMessageAsync(message);
    }

    /// <inheritdoc />
    public async Task<ChatMessage[]> GetHistoryAsync(ChatId chatId, int count = 50, MessageId? beforeMessageId = null)
    {
        var grain = clusterClient.GetGrain<IChatRoomMessagesGrain>(chatId.Value.ToString());
        return await grain.GetHistoryAsync(count, beforeMessageId);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteMessageAsync(ChatId chatId, MessageId messageId, UserId requesterId)
    {
        var grain = clusterClient.GetGrain<IChatRoomMessagesGrain>(chatId.Value.ToString());
        return await grain.DeleteMessageAsync(messageId, requesterId);
    }

    private static MessageType GetMessageTypeFromContentType(string contentType)
    {
        return contentType.ToLowerInvariant() switch
        {
            var ct when ct.StartsWith("image/") => MessageType.Image,
            var ct when ct.StartsWith("audio/") => MessageType.Audio,
            var ct when ct.StartsWith("video/") => MessageType.Video,
            _ => MessageType.File
        };
    }
}
