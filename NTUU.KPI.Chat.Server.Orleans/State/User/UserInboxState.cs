using NTUU.KPI.Chat.Contracts.Models.Entities;

namespace NTUU.KPI.Chat.Server.Orleans.State.User;

/// <summary>
/// Persistent state for user inbox grain.
/// Stores messages received while the user was offline for later delivery.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.UserInboxState")]
public sealed class UserInboxState
{
    /// <summary>
    /// Messages waiting to be delivered when the user comes online.
    /// Stored in chronological order.
    /// </summary>
    [Id(0)]
    public List<ChatMessage> PendingMessages { get; set; } = [];
}
