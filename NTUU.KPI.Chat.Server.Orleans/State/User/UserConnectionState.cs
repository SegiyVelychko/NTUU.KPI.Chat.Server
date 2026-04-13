using NTUU.KPI.Chat.Contracts.Models.Entities;

namespace NTUU.KPI.Chat.Server.Orleans.State.User;

/// <summary>
/// In-memory state for user connection grain.
/// Tracks active connections and observers for real-time notifications.
/// Not persisted - connections are transient by nature.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.UserConnectionState")]
public sealed class UserConnectionState
{
    /// <summary>
    /// Active connections mapped by connection identifier.
    /// Key: connection ID (e.g., SignalR connection ID).
    /// Value: connection metadata.
    /// </summary>
    [Id(0)]
    public Dictionary<string, UserConnection> Connections { get; set; } = [];
}
