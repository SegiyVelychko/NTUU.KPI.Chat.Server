using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Grains.Chat;

/// <summary>
/// Grain responsible for managing chat room membership.
/// Key: <see cref="ChatId.Value"/> as string (Guid.ToString())
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.Chat.IChatRoomMembersGrain")]
public interface IChatRoomMembersGrain : IGrainWithStringKey
{
    /// <summary>
    /// Gets all members of the chat room.
    /// </summary>
    /// <returns>List of member user identifiers.</returns>
    [Alias("GetMembersAsync")]
    Task<UserId[]> GetMembersAsync();

    /// <summary>
    /// Gets members who are currently online.
    /// </summary>
    /// <returns>List of online member user identifiers.</returns>
    [Alias("GetOnlineMembersAsync")]
    Task<UserId[]> GetOnlineMembersAsync();

    /// <summary>
    /// Adds a user to the chat room.
    /// Also updates the user's chat list via <see cref="IUserChatListGrain"/>.
    /// </summary>
    /// <param name="userId">The user to add.</param>
    [Alias("AddMemberAsync")]
    Task AddMemberAsync(UserId userId);

    /// <summary>
    /// Removes a user from the chat room.
    /// Also updates the user's chat list via <see cref="IUserChatListGrain"/>.
    /// </summary>
    /// <param name="userId">The user to remove.</param>
    [Alias("RemoveMemberAsync")]
    Task RemoveMemberAsync(UserId userId);

    /// <summary>
    /// Checks if a user is a member of the chat room.
    /// </summary>
    /// <param name="userId">The user to check.</param>
    /// <returns><c>true</c> if the user is a member; otherwise, <c>false</c>.</returns>
    [Alias("IsMemberAsync")]
    Task<bool> IsMemberAsync(UserId userId);

    /// <summary>
    /// Gets the total number of members in the chat room.
    /// </summary>
    /// <returns>The member count.</returns>
    [Alias("GetMemberCountAsync")]
    Task<int> GetMemberCountAsync();

    /// <summary>
    /// Sets the room type for validation purposes.
    /// </summary>
    /// <param name="type">The chat room type.</param>
    [Alias("SetRoomTypeAsync")]
    Task SetRoomTypeAsync(ChatType type);
}
