namespace NTUU.KPI.Chat.Contracts.Models.ValueTypes;

/// <summary>
/// Represents metadata for a web link shared in a message.
/// </summary>
/// <param name="Url">
/// The URL of the link.
/// </param>
/// <param name="Title">
/// Optional title extracted from the page (og:title).
/// </param>
/// <param name="Description">
/// Optional description extracted from the page (og:description).
/// </param>
/// <param name="ImageUrl">
/// Optional preview image URL (og:image).
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Entities.LinkInfo")]
public sealed record LinkInfo(
    Uri Url,
    string? Title = null,
    string? Description = null,
    Uri? ImageUrl = null);
