using Microsoft.AspNetCore.SignalR;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Observers;

namespace NTUU.KPI.Chat.Server.Host.Hubs;

/// <summary>
/// SignalR-based implementation of chat observer.
/// Forwards Orleans grain notifications to SignalR clients.
/// Note: IGrainObserver requires synchronous void methods.
/// SendAsync calls are fire-and-forget; errors are swallowed intentionally
/// because a disconnected client should not crash the grain.
/// </summary>
public sealed class SignalRChatObserver(IClientProxy client) : IChatObserver
{
    /// <inheritdoc/>
    public void OnMessageReceived(ChatMessage message)
    {
        _ = client.SendAsync("MessageReceived", message).ContinueWith(
            t => { /* swallow — client may have disconnected */ },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnUserStatusChanged(UserId userId, UserStatus status)
    {
        _ = client.SendAsync("UserStatusChanged", userId, status).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnChatRoomUpdated(ChatId chatId)
    {
        _ = client.SendAsync("ChatRoomUpdated", chatId).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnJoinedChatRoom(ChatRoom chatRoom)
    {
        _ = client.SendAsync("JoinedChatRoom", chatRoom).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnLeftChatRoom(ChatId chatId)
    {
        _ = client.SendAsync("LeftChatRoom", chatId).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnUserTyping(ChatId chatId, UserId userId)
    {
        _ = client.SendAsync("UserTyping", chatId, userId).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <inheritdoc/>
    public void OnMessageDeleted(ChatId chatId, MessageId messageId)
    {
        _ = client.SendAsync("MessageDeleted", chatId, messageId).ContinueWith(
            t => { },
            TaskContinuationOptions.OnlyOnFaulted);
    }
}
