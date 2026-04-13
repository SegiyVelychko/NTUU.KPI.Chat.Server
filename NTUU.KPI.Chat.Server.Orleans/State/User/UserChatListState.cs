using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Server.Orleans.State.User;

/// <summary>
/// Persistent state for user chat list grain.
/// Tracks which chat rooms the user is a member of.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.UserChatListState")]
public sealed class UserChatListState
{
    /// <summary>
    /// Set of chat room identifiers the user has joined.
    /// </summary>
    [Id(0)]
    public HashSet<ChatId> ChatRooms { get; set; } = [];
}
