using NTUU.KPI.Chat.Contracts.Models.Entities;

namespace NTUU.KPI.Chat.Server.Orleans.State.Chat;

/// <summary>
/// Persistent state for chat room messages grain.
/// Stores the message history of a chat room.
/// </summary>
[GenerateSerializer]
[Alias("NTUU.KPI.Chat.Server.Orleans.State.Chat.ChatRoomMessagesState")]
public sealed class ChatRoomMessagesState
{
    /// <summary>
    /// List of messages in the chat room in chronological order.
    /// </summary>
    [Id(0)]
    public List<ChatMessage> Messages { get; set; } = [];
}
