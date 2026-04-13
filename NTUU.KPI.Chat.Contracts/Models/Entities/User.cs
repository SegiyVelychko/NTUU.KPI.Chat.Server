using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Models.Entities;

/// <summary>
/// Represents an immutable chat user entity used across the distributed system.
/// </summary>
/// <param name="Id">
/// The unique identifier of the user.
/// </param>
/// <param name="Name">
/// The display name of the user.
/// </param>
/// <param name="Status">
/// The current status of the user (e.g., online, offline, away).
/// </param>
/// <param name="LastSeen">
/// The timestamp of the user's last known activity in the system.
/// Null if the information is unavailable or the user has never been active.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Entities.User")]
public sealed record User(UserId Id, string Name, UserStatus Status, DateTimeOffset? LastSeen);
