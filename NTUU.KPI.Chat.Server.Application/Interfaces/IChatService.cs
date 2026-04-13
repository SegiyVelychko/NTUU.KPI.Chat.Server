using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Models.ValueTypes;

namespace NTUU.KPI.Chat.Server.Application.Interfaces;

/// <summary>
/// Service for managing chat room operations.
/// </summary>
public interface IChatService
{
    /// <summary>
    /// Creates a new chat room.
    /// </summary>
    Task<ChatRoom> CreateRoomAsync(string name, ChatType type, UserId ownerId);

    /// <summary>
    /// Gets chat room information.
    /// </summary>
    Task<ChatRoom> GetRoomAsync(ChatId chatId);

    /// <summary>
    /// Updates chat room name.
    /// </summary>
    Task SetRoomNameAsync(ChatId chatId, string name);

    /// <summary>
    /// Checks if chat room exists.
    /// </summary>
    Task<bool> RoomExistsAsync(ChatId chatId);

    /// <summary>
    /// Adds a member to chat room.
    /// </summary>
    Task AddMemberAsync(ChatId chatId, UserId userId);

    /// <summary>
    /// Removes a member from chat room.
    /// </summary>
    Task RemoveMemberAsync(ChatId chatId, UserId userId);

    /// <summary>
    /// Gets chat room members.
    /// </summary>
    Task<UserId[]> GetMembersAsync(ChatId chatId);

    /// <summary>
    /// Gets online members of chat room.
    /// </summary>
    Task<UserId[]> GetOnlineMembersAsync(ChatId chatId);

    /// <summary>
    /// Sends a text message to chat room.
    /// </summary>
    Task SendTextMessageAsync(ChatId chatId, UserId senderId, string content, TextFormatting? formatting = null);

    /// <summary>
    /// Sends a file message to chat room.
    /// </summary>
    Task SendFileMessageAsync(ChatId chatId, UserId senderId, FileAttachment attachment);

    /// <summary>
    /// Sends a link message to chat room.
    /// </summary>
    Task SendLinkMessageAsync(ChatId chatId, UserId senderId, LinkInfo link);

    /// <summary>
    /// Gets chat room message history.
    /// </summary>
    Task<ChatMessage[]> GetHistoryAsync(ChatId chatId, int count = 50, MessageId? beforeMessageId = null);

    /// <summary>
    /// Deletes a message from chat room.
    /// </summary>
    Task<bool> DeleteMessageAsync(ChatId chatId, MessageId messageId, UserId requesterId);
}
