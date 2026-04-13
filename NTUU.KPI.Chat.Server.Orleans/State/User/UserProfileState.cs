using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Server.Orleans.State.User;

/// <summary>
/// Persistent state for user profile grain.
/// Stores user identity, display name, presence status, and activity tracking.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.UserProfileState")]
public sealed class UserProfileState
{
    /// <summary>
    /// The unique identifier of the user.
    /// </summary>
    [Id(0)]
    public UserId Id { get; set; }

    /// <summary>
    /// The display name of the user visible to other participants.
    /// </summary>
    [Id(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The current presence status of the user.
    /// </summary>
    [Id(2)]
    public UserStatus Status { get; set; } = UserStatus.Offline;

    /// <summary>
    /// The UTC timestamp of when the user was last active.
    /// Null if the user has never been online.
    /// </summary>
    [Id(3)]
    public DateTimeOffset? LastSeen { get; set; }

    /// <summary>
    /// Indicates whether the user profile has been initialized.
    /// </summary>
    [Id(4)]
    public bool IsInitialized { get; set; }
}
