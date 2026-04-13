using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Models.ValueTypes;

namespace NTUU.KPI.Chat.Contracts.Models.Entities;

/// <summary>
/// Represents an immutable chat message exchanged between users.
/// </summary>
/// <param name="Id">
/// The unique identifier of the message.
/// </param>
/// <param name="ChatId">
/// The identifier of the chat (direct or group) where the message was sent.
/// </param>
/// <param name="SenderId">
/// The identifier of the user who sent the message.
/// </param>
/// <param name="Content">
/// The textual content of the message.
/// </param>
/// <param name="Type">
/// The type of the message (e.g., text, image, file, link).
/// </param>
/// <param name="SentAt">
/// The UTC timestamp when the message was sent.
/// </param>
/// <param name="Attachment">
/// An optional file attachment associated with the message.
/// </param>
/// <param name="Link">
/// An optional link metadata when message type is Link.
/// </param>
/// <param name="Formatting">
/// Optional text formatting applied to the message content.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Entities.ChatMessage")]
public sealed record ChatMessage(
    MessageId Id,
    ChatId ChatId,
    UserId SenderId,
    string Content,
    MessageType Type,
    DateTimeOffset SentAt,
    FileAttachment? Attachment = null,
    LinkInfo? Link = null,
    TextFormatting? Formatting = null);
