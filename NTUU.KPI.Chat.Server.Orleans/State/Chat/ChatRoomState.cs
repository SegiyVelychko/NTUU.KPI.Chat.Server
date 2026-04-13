using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;

namespace NTUU.KPI.Chat.Server.Orleans.State.Chat;

/// <summary>
/// Persistent state for chat room grain.
/// Stores chat room metadata and configuration.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.Chat.ChatRoomState")]
public sealed class ChatRoomState
{
    /// <summary>
    /// The unique identifier of the chat room.
    /// </summary>
    [Id(0)]
    public ChatId Id { get; set; }

    /// <summary>
    /// The display name of the chat room.
    /// </summary>
    [Id(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The type of chat room (direct, group, or broadcast).
    /// </summary>
    [Id(2)]
    public ChatType Type { get; set; }

    /// <summary>
    /// The identifier of the user who created the chat room.
    /// </summary>
    [Id(3)]
    public UserId OwnerId { get; set; }

    /// <summary>
    /// The UTC timestamp when the chat room was created.
    /// </summary>
    [Id(4)]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Indicates whether the chat room has been initialized.
    /// </summary>
    [Id(5)]
    public bool IsInitialized { get; set; }
}
