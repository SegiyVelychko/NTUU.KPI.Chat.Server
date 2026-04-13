using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Grains.Chat;

namespace NTUU.KPI.Chat.Contracts.Grains.User;

/// <summary>
/// Grain responsible for managing user's chat room memberships.
/// Tracks which chat rooms the user has joined.
/// Key: <see cref="UserId.Value"/>
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.User.IUserChatListGrain")]
public interface IUserChatListGrain : IGrainWithStringKey
{
    /// <summary>
    /// Gets the list of chat rooms the user is a member of.
    /// </summary>
    /// <returns>List of chat room identifiers.</returns>
    [Alias("GetChatRoomsAsync")]
    Task<IReadOnlyList<ChatId>> GetChatRoomsAsync();

    /// <summary>
    /// Adds a chat room to the user's membership list.
    /// Called by <see cref="IChatRoomGrain"/> when the user joins a room.
    /// </summary>
    /// <param name="chatId">The chat room identifier to add.</param>
    [Alias("AddChatRoomAsync")]
    Task AddChatRoomAsync(ChatId chatId);

    /// <summary>
    /// Removes a chat room from the user's membership list.
    /// Called by <see cref="IChatRoomGrain"/> when the user leaves a room.
    /// </summary>
    /// <param name="chatId">The chat room identifier to remove.</param>
    [Alias("RemoveChatRoomAsync")]
    Task RemoveChatRoomAsync(ChatId chatId);
}
