using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Server.Orleans.State.User;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.User;

/// <summary>
/// Grain implementation for managing user's chat room memberships.
/// Tracks which chat rooms the user has joined.
/// </summary>
/// <param name="state">The persistent state for storing chat room memberships.</param>
internal sealed class UserChatListGrain(
    [PersistentState("chatlist", "chatStorage")] IPersistentState<UserChatListState> state)
    : Grain, IUserChatListGrain
{
    private readonly IPersistentState<UserChatListState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public Task<IReadOnlyList<ChatId>> GetChatRoomsAsync()
    {
        return Task.FromResult<IReadOnlyList<ChatId>>(
            [.. _state.State.ChatRooms]);
    }

    /// <inheritdoc />
    public async Task AddChatRoomAsync(ChatId chatId)
    {
        if (_state.State.ChatRooms.Add(chatId))
        {
            await _state.WriteStateAsync();
        }
    }

    /// <inheritdoc />
    public async Task RemoveChatRoomAsync(ChatId chatId)
    {
        if (_state.State.ChatRooms.Remove(chatId))
        {
            await _state.WriteStateAsync();
        }
    }
}
