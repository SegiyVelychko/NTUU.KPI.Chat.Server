using NTUU.KPI.Chat.Contracts.Models.Enums;
using UserDetails = NTUU.KPI.Chat.Contracts.Models.Entities.User;

namespace NTUU.KPI.Chat.Contracts.Grains.User;

/// <summary>
/// Grain responsible for managing user profile information.
/// Key: <see cref="UserId.Value"/>
/// </summary>
[Alias("NTUU.KPI.Chat.Contracts.Grains.IUserProfileGrain")]
public interface IUserProfileGrain : IGrainWithStringKey
{
    /// <summary>
    /// Gets the user's profile information.
    /// </summary>
    /// <returns>The user profile.</returns>
    [Alias("GetProfileAsync")]
    Task<UserDetails> GetProfileAsync();

    /// <summary>
    /// Updates the user's display name.
    /// </summary>
    /// <param name="name">The new display name.</param>
    [Alias("SetNameAsync")]
    Task SetNameAsync(string name);

    /// <summary>
    /// Updates the user's presence status.
    /// </summary>
    /// <param name="status">The new presence status.</param>
    [Alias("SetStatusAsync")]
    Task SetStatusAsync(UserStatus status);

    /// <summary>
    /// Updates the user's last seen timestamp to the current UTC time.
    /// Should be called when the user disconnects or goes offline.
    /// </summary>
    [Alias("UpdateLastSeenAsync")]
    Task UpdateLastSeenAsync();
}