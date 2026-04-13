using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Grains.User;

namespace NTUU.KPI.Chat.Contracts.Grains.Chat;

/// <summary>
/// Grain responsible for managing chat room messages and history.
/// Key: <see cref="ChatId.Value"/> as string (Guid.ToString())
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.Chat.IChatRoomMessagesGrain")]
public interface IChatRoomMessagesGrain : IGrainWithStringKey
{
    /// <summary>
    /// Sends a message to all members of the chat room.
    /// Online members receive it immediately via <see cref="IUserConnectionGrain"/>.
    /// Offline members receive it via <see cref="IUserInboxGrain"/>.
    /// </summary>
    /// <param name="message">The message to send.</param>
    [Alias("SendMessageAsync")]
    Task SendMessageAsync(ChatMessage message);

    /// <summary>
    /// Gets the message history for this chat room.
    /// </summary>
    /// <param name="count">Maximum number of messages to return.</param>
    /// <param name="beforeMessageId">Optional: get messages before this ID for pagination.</param>
    /// <returns>List of messages in reverse chronological order.</returns>
    [Alias("GetHistoryAsync")]
    Task<ChatMessage[]> GetHistoryAsync(int count = 50, MessageId? beforeMessageId = null);

    /// <summary>
    /// Gets the total number of messages in the chat room.
    /// </summary>
    /// <returns>The message count.</returns>
    [Alias("GetMessageCountAsync")]
    Task<int> GetMessageCountAsync();

    /// <summary>
    /// Deletes a message from the chat room history.
    /// Only the message sender or room owner can delete messages.
    /// </summary>
    /// <param name="messageId">The message identifier to delete.</param>
    /// <param name="requesterId">The user requesting deletion.</param>
    /// <returns><c>true</c> if the message was deleted; otherwise, <c>false</c>.</returns>
    [Alias("DeleteMessageAsync")]
    Task<bool> DeleteMessageAsync(MessageId messageId, UserId requesterId);
}
