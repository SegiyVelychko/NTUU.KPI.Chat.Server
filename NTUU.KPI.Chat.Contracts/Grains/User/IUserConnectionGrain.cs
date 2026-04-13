using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Observers;

namespace NTUU.KPI.Chat.Contracts.Grains.User;

/// <summary>
/// Grain responsible for managing user connections and real-time subscriptions.
/// Handles multiple simultaneous connections per user (e.g., web, mobile).
/// Key: <see cref="UserId.Value"/>
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.IUserConnectionGrain")]
public interface IUserConnectionGrain : IGrainWithStringKey
{
    /// <summary>
    /// Registers a new connection and subscribes to real-time updates.
    /// </summary>
    /// <param name="observer">The observer to receive notifications.</param>
    /// <param name="connectionId">The unique connection identifier (e.g., SignalR connection ID).</param>
    [Alias("ConnectAsync")]
    Task ConnectAsync(IChatObserver observer, string connectionId);

    /// <summary>
    /// Removes a connection and unsubscribes from updates.
    /// If this was the last connection, the user goes offline.
    /// </summary>
    /// <param name="connectionId">The connection identifier to remove.</param>
    [Alias("DisconnectAsync")]
    Task DisconnectAsync(string connectionId);

    /// <summary>
    /// Records a heartbeat signal to indicate the connection is still alive.
    /// </summary>
    /// <param name="connectionId">The connection identifier.</param>
    [Alias("HeartbeatAsync")]
    Task HeartbeatAsync(string connectionId);

    /// <summary>
    /// Checks if the user has at least one active connection.
    /// </summary>
    /// <returns><c>true</c> if the user is online; otherwise, <c>false</c>.</returns>
    [Alias("IsOnlineAsync")]
    Task<bool> IsOnlineAsync();

    /// <summary>
    /// Sends a message to all active connections of the user.
    /// </summary>
    /// <param name="message">The message to deliver.</param>
    [Alias("NotifyAsync")]
    Task NotifyAsync(ChatMessage message);

    /// <summary>
    /// Sends a typing notification to the specified chat on behalf of the given user.
    /// </summary>
    /// <param name="chatId">The identifier of the chat where the typing notification will be sent.</param>
    /// <param name="senderId">The identifier of the user who is sending the typing notification.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Alias("NotifyTypingAsync")]
    Task NotifyTypingAsync(ChatId chatId, UserId senderId);
}
