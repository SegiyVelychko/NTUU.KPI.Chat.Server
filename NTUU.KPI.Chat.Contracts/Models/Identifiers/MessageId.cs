namespace NTUU.KPI.Chat.Contracts.Models.Identifiers;

/// <summary>
/// Represents a strongly typed identifier of a message.
/// </summary>
/// <param name="Value">
/// The underlying GUID value that uniquely identifies the message.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Identifiers.MessageId")]
public readonly record struct MessageId(Guid Value)
{
    /// <summary>
    /// Creates a new unique message identifier.
    /// </summary>
    /// <returns>A new <see cref="MessageId"/> with a randomly generated GUID.</returns>
    public static MessageId New() => new(Guid.NewGuid());

    /// <summary>
    /// Gets an empty message identifier.
    /// </summary>
    public static MessageId Empty => new(Guid.Empty);

    /// <summary>
    /// Returns the string representation of the message identifier.
    /// </summary>
    /// <returns>The GUID value as a string.</returns>
    public override string ToString() => Value.ToString();
}
