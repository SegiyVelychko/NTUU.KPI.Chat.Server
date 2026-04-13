namespace NTUU.KPI.Chat.Contracts.Models.ValueTypes;

/// <summary>
/// Defines text formatting options applied to a message or its fragment.
/// </summary>
/// <param name="Bold">
/// Indicates whether the text should be rendered in bold style.
/// </param>
/// <param name="Italic">
/// Indicates whether the text should be rendered in italic style.
/// </param>
/// <param name="Underline">
/// Indicates whether the text should be rendered with an underline.
/// </param>
/// <param name="Color">
/// An optional text color value (e.g., HEX, RGB, or named color), if supported by the client.
/// </param>
[GenerateSerializer, Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.ValueTypes.TextFormatting")]
public sealed record TextFormatting(
    bool Bold = false,
    bool Italic = false,
    bool Underline = false,
    string? Color = null);
