using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.Chat;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Server.Orleans.State.Chat;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.Chat;

/// <summary>
/// Grain implementation for managing chat room membership.
/// Handles adding, removing, and querying room members.
/// </summary>
/// <param name="state">The persistent state for storing member list.</param>
internal sealed class ChatRoomMembersGrain(
    [PersistentState("chatroom-members", "chatStorage")] IPersistentState<ChatRoomMembersState> state)
    : Grain, IChatRoomMembersGrain
{
    private const int DirectChatMaxMembers = 2;

    private readonly IPersistentState<ChatRoomMembersState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public Task<UserId[]> GetMembersAsync()
    {
        return Task.FromResult<UserId[]>([.. _state.State.Members]);
    }

    /// <inheritdoc />
    public async Task<UserId[]> GetOnlineMembersAsync()
    {
        var checks = _state.State.Members
            .Select(memberId =>
            {
                var grain = GrainFactory.GetGrain<IUserConnectionGrain>(memberId.Value);
                return (MemberId: memberId, Task: grain.IsOnlineAsync());
            })
            .ToArray();

        await Task.WhenAll(checks.Select(x => x.Task));

        var onlineMembers = checks
            .Where(x => x.Task.Result)
            .Select(x => x.MemberId);
        
        return [.. onlineMembers];
    }

    /// <inheritdoc />
    public async Task AddMemberAsync(UserId userId)
    {
        if (state.State.RoomType is null)
        {
            var roomGrain = GrainFactory.GetGrain<IChatRoomGrain>(this.GetPrimaryKeyString());
            if (await roomGrain.ExistsAsync())
            {
                var info = await roomGrain.GetInfoAsync();
                state.State.RoomType = info.Type;
            }
        }

        if (state.State.RoomType == ChatType.Direct && state.State.Members.Count >= DirectChatMaxMembers)
        {
            throw new InvalidOperationException("Direct chat can only have 2 members.");
        }

        if (_state.State.Members.Add(userId))
        {
            await _state.WriteStateAsync();

            // Оновлюємо список чатів користувача
            var chatId = new ChatId(Guid.Parse(this.GetPrimaryKeyString()));
            var userChatListGrain = GrainFactory.GetGrain<IUserChatListGrain>(userId.Value);
            await userChatListGrain.AddChatRoomAsync(chatId);
        }
    }

    /// <inheritdoc />
    public async Task RemoveMemberAsync(UserId userId)
    {
        if (_state.State.Members.Remove(userId))
        {
            await _state.WriteStateAsync();

            // Оновлюємо список чатів користувача
            var chatId = new ChatId(Guid.Parse(this.GetPrimaryKeyString()));
            var userChatListGrain = GrainFactory.GetGrain<IUserChatListGrain>(userId.Value);
            await userChatListGrain.RemoveChatRoomAsync(chatId);
        }
    }

    /// <inheritdoc />
    public Task<bool> IsMemberAsync(UserId userId)
    {
        return Task.FromResult(_state.State.Members.Contains(userId));
    }

    /// <inheritdoc />
    public Task<int> GetMemberCountAsync()
    {
        return Task.FromResult(_state.State.Members.Count);
    }

    /// <inheritdoc />
    public async Task SetRoomTypeAsync(ChatType type)
    {
        _state.State.RoomType = type;
        await state.WriteStateAsync();
    }
}
