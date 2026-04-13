using NTUU.KPI.Chat.Contracts.Models.Entities;

namespace NTUU.KPI.Chat.Contracts.Grains.User;

/// <summary>
/// Grain responsible for managing offline message storage and delivery.
/// Stores messages for users who are not currently connected.
/// Key: <see cref="UserId.Value"/>
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.IUserInboxGrain")]
public interface IUserInboxGrain : IGrainWithStringKey
{
    /// <summary>
    /// Stores a message for later delivery when the user comes online.
    /// Called when the recipient has no active connections.
    /// </summary>
    /// <param name="message">The message to store.</param>
    [Alias("ReceiveMessageAsync")]
    Task ReceiveMessageAsync(ChatMessage message);

    /// <summary>
    /// Gets all messages that were received while the user was offline.
    /// </summary>
    /// <returns>List of pending messages in chronological order.</returns>
    [Alias("GetPendingMessagesAsync")]
    Task<IReadOnlyList<ChatMessage>> GetPendingMessagesAsync();

    /// <summary>
    /// Clears all pending messages after successful delivery to the client.
    /// Should be called after the user has received and acknowledged the messages.
    /// </summary>
    [Alias("ClearPendingMessagesAsync")]
    Task ClearPendingMessagesAsync();
}
