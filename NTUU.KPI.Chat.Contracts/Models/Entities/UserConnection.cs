using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Models.Entities;

/// <summary>
/// Represents an active user connection to the messaging system.
/// Used for tracking online presence and detecting disconnections.
/// </summary>
/// <param name="UserId">
/// The identifier of the connected user.
/// </param>
/// <param name="ConnectionId">
/// The unique identifier of this specific connection (e.g., SignalR connection ID).
/// </param>
/// <param name="ConnectedAt">
/// The UTC timestamp when the user connected.
/// </param>
/// <param name="LastHeartbeat">
/// The UTC timestamp of the last received heartbeat signal.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Entities.UserConnection")]
public sealed record UserConnection(
    UserId UserId,
    string ConnectionId,
    DateTimeOffset ConnectedAt,
    DateTimeOffset LastHeartbeat);
