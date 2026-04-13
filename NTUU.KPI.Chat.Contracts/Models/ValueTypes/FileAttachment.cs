namespace NTUU.KPI.Chat.Contracts.Models.ValueTypes;

/// <summary>
/// Represents a file attachment associated with a chat message.
/// </summary>
/// <param name="Name">
/// The original file name, including its extension.
/// </param>
/// <param name="ContentType">
/// The MIME type of the file (e.g., "image/png", "application/pdf").
/// </param>
/// <param name="Size">
/// The size of the file in bytes.
/// </param>
/// <param name="Data">
/// The raw binary content of the file.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.ValueTypes.FileAttachment")]
public sealed record FileAttachment(
    string Name,
    string ContentType,
    long Size,
    byte[] Data);
