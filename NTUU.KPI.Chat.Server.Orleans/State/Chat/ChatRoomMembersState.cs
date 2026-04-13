using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Server.Orleans.State.Chat;

/// <summary>
/// Persistent state for chat room members grain.
/// Tracks the membership list of a chat room.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.Chat.ChatRoomMembersState")]
public sealed class ChatRoomMembersState
{
    /// <summary>
    /// Set of user identifiers who are members of this chat room.
    /// </summary>
    [Id(0)]
    public HashSet<UserId> Members { get; set; } = [];

    /// <summary>
    /// The type of chat room (for validation).
    /// </summary>
    [Id(1)]
    public ChatType? RoomType { get; set; }
}
