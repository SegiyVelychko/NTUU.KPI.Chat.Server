namespace NTUU.KPI.Chat.Contracts.Models.Identifiers;

/// <summary>
/// Represents a strongly typed identifier of a chat room.
/// </summary>
/// <param name="Value">
/// The underlying GUID value that uniquely identifies the chat.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Identifiers.ChatId")]
public readonly record struct ChatId(Guid Value)
{
    /// <summary>
    /// Creates a new unique chat identifier.
    /// </summary>
    /// <returns>A new <see cref="ChatId"/> with a randomly generated GUID.</returns>
    public static ChatId New() => new(Guid.NewGuid());

    /// <summary>
    /// Gets an empty chat identifier.
    /// </summary>
    public static ChatId Empty => new(Guid.Empty);

    /// <summary>
    /// Returns the string representation of the chat identifier.
    /// </summary>
    /// <returns>The GUID value as a string.</returns>
    public override string ToString() => Value.ToString();
}
