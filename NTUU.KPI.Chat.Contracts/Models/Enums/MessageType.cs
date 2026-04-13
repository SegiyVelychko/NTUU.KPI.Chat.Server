namespace NTUU.KPI.Chat.Contracts.Models.Enums;

/// <summary>
/// Defines the primary type of a message transmitted in the messaging system.
/// </summary>
/// <remarks>
/// The message type represents the dominant content of the message.
/// A message may still include additional data such as a text caption,
/// attachments, or links depending on its structure.
/// </remarks>
[GenerateSerializer]
public enum MessageType : byte
{
    /// <summary>
    /// A plain text message without any media attachments.
    /// </summary>
    Text = 0,

    /// <summary>
    /// A message containing an image, optionally accompanied by a text caption.
    /// </summary>
    Image,

    /// <summary>
    /// A message containing an audio file or voice message,
    /// optionally accompanied by a text caption.
    /// </summary>
    Audio,

    /// <summary>
    /// A message containing a video file,
    /// optionally accompanied by a text caption.
    /// </summary>
    Video,

    /// <summary>
    /// A message containing a generic file attachment,
    /// optionally accompanied by a text description.
    /// </summary>
    File,

    /// <summary>
    /// A message containing a web link,
    /// optionally accompanied by a text preview or description.
    /// </summary>
    Link
}
