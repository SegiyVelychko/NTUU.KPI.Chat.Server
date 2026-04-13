using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.Chat;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Server.Orleans.State.Chat;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.Chat;

/// <summary>
/// Grain implementation for managing chat room messages and history.
/// Handles message sending, storage, and retrieval.
/// </summary>
internal sealed class ChatRoomMessagesGrain(
    [PersistentState("chatroom-messages", "chatStorage")] IPersistentState<ChatRoomMessagesState> state)
    : Grain, IChatRoomMessagesGrain
{
    private const int MaxMessagesInMemory = 1000;

    private readonly IPersistentState<ChatRoomMessagesState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public async Task SendMessageAsync(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        var roomGrain = GrainFactory.GetGrain<IChatRoomGrain>(this.GetPrimaryKeyString());
        var roomInfo = await roomGrain.GetInfoAsync();

        if (roomInfo.Type == ChatType.Broadcast && roomInfo.OwnerId != message.SenderId)
            throw new InvalidOperationException("Only the channel owner can post in broadcast channels.");

        var membersGrain = GrainFactory.GetGrain<IChatRoomMembersGrain>(this.GetPrimaryKeyString());
        if (!await membersGrain.IsMemberAsync(message.SenderId))
            throw new InvalidOperationException("You are not a member of this chat room.");

        // Store with cap to prevent unbounded state growth
        _state.State.Messages.Add(message);
        if (_state.State.Messages.Count > MaxMessagesInMemory)
            _state.State.Messages.RemoveAt(0);

        await _state.WriteStateAsync();

        var members = await membersGrain.GetMembersAsync();

        var deliveryTasks = members
            .Where(memberId => memberId != message.SenderId)
            .Select(memberId => DeliverToMemberAsync(memberId, message));

        await Task.WhenAll(deliveryTasks);
    }

    private async Task DeliverToMemberAsync(UserId memberId, ChatMessage message)
    {
        var connectionGrain = GrainFactory.GetGrain<IUserConnectionGrain>(memberId.Value);

        if (await connectionGrain.IsOnlineAsync())
            await connectionGrain.NotifyAsync(message);
        else
        {
            var inboxGrain = GrainFactory.GetGrain<IUserInboxGrain>(memberId.Value);
            await inboxGrain.ReceiveMessageAsync(message);
        }
    }

    /// <inheritdoc />
    public Task<ChatMessage[]> GetHistoryAsync(int count = 50, MessageId? beforeMessageId = null)
    {
        var messages = _state.State.Messages.AsEnumerable();

        if (beforeMessageId.HasValue)
        {
            var index = _state.State.Messages.FindIndex(m => m.Id == beforeMessageId.Value);
            if (index > 0)
                messages = _state.State.Messages.Take(index);
        }

        var result = messages
            .OrderByDescending(m => m.SentAt)
            .Take(count)
            .Reverse()
            .ToArray();

        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<int> GetMessageCountAsync() =>
        Task.FromResult(_state.State.Messages.Count);

    /// <inheritdoc />
    public async Task<bool> DeleteMessageAsync(MessageId messageId, UserId requesterId)
    {
        var message = _state.State.Messages.FirstOrDefault(m => m.Id == messageId);
        if (message is null) return false;

        if (message.SenderId != requesterId)
        {
            var roomGrain = GrainFactory.GetGrain<IChatRoomGrain>(this.GetPrimaryKeyString());
            var roomInfo = await roomGrain.GetInfoAsync();
            if (roomInfo.OwnerId != requesterId) return false;
        }

        _state.State.Messages.Remove(message);
        await state.WriteStateAsync();
        return true;
    }
}
