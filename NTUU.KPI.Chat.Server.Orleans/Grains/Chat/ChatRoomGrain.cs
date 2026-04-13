using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.Chat;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Server.Orleans.State.Chat;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.Chat;

/// <summary>
/// Grain implementation for managing chat room metadata and settings.
/// Handles room creation, configuration, and basic information.
/// </summary>
/// <param name="state">The persistent state for storing chat room metadata.</param>
internal sealed class ChatRoomGrain(
    [PersistentState("chatroom", "chatStorage")] IPersistentState<ChatRoomState> state)
    : Grain, IChatRoomGrain
{
    private readonly IPersistentState<ChatRoomState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public async Task CreateAsync(string name, ChatType type, UserId ownerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (_state.State.IsInitialized)
        {
            throw new InvalidOperationException("Chat room already exists.");
        }

        _state.State.Id = new ChatId(Guid.Parse(this.GetPrimaryKeyString()));
        _state.State.Name = name;
        _state.State.Type = type;
        _state.State.OwnerId = ownerId;
        _state.State.CreatedAt = DateTimeOffset.UtcNow;
        _state.State.IsInitialized = true;

        await _state.WriteStateAsync();

        var membersGrain = GrainFactory.GetGrain<IChatRoomMembersGrain>(this.GetPrimaryKeyString());
        await membersGrain.SetRoomTypeAsync(type);

        // Add the owner as the first participant
        await membersGrain.AddMemberAsync(ownerId);
    }

    /// <inheritdoc />
    public async Task<ChatRoom> GetInfoAsync()
    {
        EnsureInitialized();

        var membersGrain = GrainFactory.GetGrain<IChatRoomMembersGrain>(this.GetPrimaryKeyString());
        var members = await membersGrain.GetMembersAsync();

        var chatRoom = new ChatRoom(
            _state.State.Id,
            _state.State.Name,
            _state.State.Type,
            _state.State.OwnerId,
            members,
            _state.State.CreatedAt);

        return chatRoom;
    }

    /// <inheritdoc />
    public async Task SetNameAsync(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        EnsureInitialized();

        _state.State.Name = name;
        await _state.WriteStateAsync();
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync()
    {
        return Task.FromResult(_state.State.IsInitialized);
    }

    private void EnsureInitialized()
    {
        if (!_state.State.IsInitialized)
        {
            throw new InvalidOperationException("Chat room has not been created.");
        }
    }
}
