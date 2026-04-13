namespace NTUU.KPI.Chat.Contracts.Models.Enums;

/// <summary>
/// Defines the type of chat room.
/// </summary>
[GenerateSerializer]
public enum ChatType : byte
{
    /// <summary>
    /// Direct one-to-one conversation.
    /// </summary>
    Direct,

    /// <summary>
    /// Group conversation with multiple participants.
    /// </summary>
    Group,

    /// <summary>
    /// Broadcast channel (one-to-many, only admins can post).
    /// </summary>
    Broadcast
}
