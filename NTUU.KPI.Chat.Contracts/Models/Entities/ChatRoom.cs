using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Contracts.Models.Entities;

/// <summary>
/// Represents a chat room with its metadata and participants.
/// </summary>
/// <param name="Id">
/// The unique identifier of the chat room.
/// </param>
/// <param name="Name">
/// The display name of the chat room (e.g., "General", "Developers").
/// </param>
/// <param name="Type">
/// The type of chat (direct, group, or broadcast).
/// </param>
/// <param name="OwnerId">
/// The identifier of the user who created and owns the chat room.
/// </param>
/// <param name="MemberIds">
/// The list of user identifiers who are members of this chat room.
/// </param>
/// <param name="CreatedAt">
/// The UTC timestamp when the chat room was created.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Entities.ChatRoom")]
public sealed record ChatRoom(
    ChatId Id,
    string Name,
    ChatType Type,
    UserId OwnerId,
    IReadOnlyList<UserId> MemberIds,
    DateTimeOffset CreatedAt);
