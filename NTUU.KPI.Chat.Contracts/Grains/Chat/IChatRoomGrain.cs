using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Grains.Chat;

/// <summary>
/// Grain responsible for managing chat room metadata and settings.
/// Key: <see cref="ChatId.Value"/> as string (Guid.ToString())
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.Chat.IChatRoomGrain")]
public interface IChatRoomGrain : IGrainWithStringKey
{
    /// <summary>
    /// Creates and initializes the chat room.
    /// </summary>
    /// <param name="name">The display name of the chat room.</param>
    /// <param name="type">The type of chat room (direct, group, or broadcast).</param>
    /// <param name="ownerId">The user who creates the room.</param>
    [Alias("CreateAsync")]
    Task CreateAsync(string name, ChatType type, UserId ownerId);

    /// <summary>
    /// Gets the chat room metadata.
    /// </summary>
    /// <returns>The chat room information.</returns>
    [Alias("GetInfoAsync")]
    Task<ChatRoom> GetInfoAsync();

    /// <summary>
    /// Updates the chat room display name.
    /// </summary>
    /// <param name="name">The new name.</param>
    [Alias("SetNameAsync")]
    Task SetNameAsync(string name);

    /// <summary>
    /// Checks if the chat room has been created and initialized.
    /// </summary>
    /// <returns><c>true</c> if the room exists; otherwise, <c>false</c>.</returns>
    [Alias("ExistsAsync")]
    Task<bool> ExistsAsync();
}
