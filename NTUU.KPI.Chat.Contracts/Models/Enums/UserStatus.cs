namespace NTUU.KPI.Chat.Contracts.Models.Enums;

/// <summary>
/// Represents the current presence status of a user in the messaging system.
/// </summary>
[GenerateSerializer]
public enum UserStatus : byte
{
    /// <summary>
    /// Indicates that the user is currently connected to the system
    /// and actively available for real-time message delivery.
    /// </summary>
    Online,

    /// <summary>
    /// Indicates that the user is not currently connected to the system.
    /// Messages addressed to the user are stored for later delivery.
    /// </summary>
    Offline,

    /// <summary>
    /// Indicates that the user is connected to the system but is temporarily inactive.
    /// The user can still receive messages, but may not respond immediately.
    /// </summary>
    Away,

    /// <summary>
    /// Indicates that the user has unexpectedly lost connection due to network issues.
    /// Unlike <see cref="Offline"/>, this status is set automatically by the system
    /// when heartbeat signals are no longer received.
    /// </summary>
    Disconnected
}
