using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Observers;

/// <summary>
/// Observer interface for receiving real-time chat notifications.
/// Implemented by the client (e.g., SignalR hub) to receive push updates from grains.
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Observers.IChatObserver")]
public interface IChatObserver : IGrainObserver
{
    /// <summary>
    /// Called when a new message is received in any chat room the user is a member of.
    /// </summary>
    /// <param name="message">The received message.</param>
    [Alias("OnMessageReceived")]
    void OnMessageReceived(ChatMessage message);

    /// <summary>
    /// Called when another user's presence status changes.
    /// </summary>
    /// <param name="userId">The user whose status changed.</param>
    /// <param name="status">The new presence status.</param>
    [Alias("OnUserStatusChanged")]
    void OnUserStatusChanged(UserId userId, UserStatus status);

    /// <summary>
    /// Called when a chat room the user is a member of is updated.
    /// Triggers include: name change, member added/removed.
    /// </summary>
    /// <param name="chatId">The updated chat room identifier.</param>
    [Alias("OnChatRoomUpdated")]
    void OnChatRoomUpdated(ChatId chatId);

    /// <summary>
    /// Called when the user is added to a new chat room.
    /// </summary>
    /// <param name="chatRoom">The chat room the user joined.</param>
    [Alias("OnJoinedChatRoom")]
    void OnJoinedChatRoom(ChatRoom chatRoom);

    /// <summary>
    /// Called when the user is removed from a chat room.
    /// </summary>
    /// <param name="chatId">The chat room identifier the user left.</param>
    [Alias("OnLeftChatRoom")]
    void OnLeftChatRoom(ChatId chatId);

    /// <summary>
    /// Called when a user starts typing in a chat room.
    /// </summary>
    /// <param name="chatId">The chat room identifier.</param>
    /// <param name="userId">The user who is typing.</param>
    [Alias("OnUserTyping")]
    void OnUserTyping(ChatId chatId, UserId userId);

    /// <summary>
    /// Called when a message is deleted from a chat room.
    /// </summary>
    /// <param name="chatId">The chat room identifier.</param>
    /// <param name="messageId">The deleted message identifier.</param>
    [Alias("OnMessageDeleted")]
    void OnMessageDeleted(ChatId chatId, MessageId messageId);
}
