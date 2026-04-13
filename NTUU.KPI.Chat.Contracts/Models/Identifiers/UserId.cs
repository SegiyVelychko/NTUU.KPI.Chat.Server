namespace NTUU.KPI.Chat.Contracts.Models.Identifiers;

/// <summary>
/// Represents a strongly typed identifier of a user.
/// </summary>
/// <param name="Value">
/// The underlying string value that uniquely identifies the user.
/// </param>
[GenerateSerializer]
[Immutable]
[Alias("NTUU.KPI.Chat.Contracts.Models.Identifiers.UserId")]
public readonly record struct UserId(string Value)
{
    /// <summary>
    /// Gets an empty user identifier.
    /// </summary>
    public static UserId Empty => new(string.Empty);

    /// <summary>
    /// Returns the string representation of the user identifier.
    /// </summary>
    /// <returns>The underlying string value.</returns>
    public override string ToString() => Value;
}
