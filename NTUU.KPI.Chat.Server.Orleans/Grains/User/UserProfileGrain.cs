using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Server.Orleans.State.User;
using UserDetails = NTUU.KPI.Chat.Contracts.Models.Entities.User;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.User;

/// <summary>
/// Grain implementation for managing user profile information.
/// Handles user identity, display name, presence status, and activity tracking.
/// </summary>
/// <param name="state">The persistent state for storing user profile data.</param>
internal sealed class UserProfileGrain([
    PersistentState("profile", "chatStorage")] IPersistentState<UserProfileState> state) : Grain, IUserProfileGrain
{
    private readonly IPersistentState<UserProfileState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        if (!_state.State.IsInitialized)
        {
            _state.State.Id = new UserId(this.GetPrimaryKeyString());
            _state.State.Name = this.GetPrimaryKeyString();
            _state.State.Status = UserStatus.Offline;
            _state.State.IsInitialized = true;
            await _state.WriteStateAsync();
        }
    }

    /// <inheritdoc />
    public override async Task OnDeactivateAsync(DeactivationReason reason, CancellationToken cancellationToken)
    {
        if (_state.State.Status != UserStatus.Offline)
        {
            _state.State.Status = UserStatus.Offline;
            _state.State.LastSeen = DateTimeOffset.UtcNow;
            await _state.WriteStateAsync();
        }
    }

    /// <inheritdoc />
    public Task<UserDetails> GetProfileAsync()
    {
        var user = new UserDetails(
            _state.State.Id,
            _state.State.Name,
            _state.State.Status,
            _state.State.LastSeen);

        return Task.FromResult(user);
    }

    /// <inheritdoc />
    public async Task SetNameAsync(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        _state.State.Name = name;
        await _state.WriteStateAsync();
    }

    /// <inheritdoc />
    public async Task SetStatusAsync(UserStatus status)
    {
        _state.State.Status = status;

        if (status == UserStatus.Offline)
        {
            _state.State.LastSeen = DateTimeOffset.UtcNow;
        }

        await _state.WriteStateAsync();
    }

    /// <inheritdoc />
    public async Task UpdateLastSeenAsync()
    {
        _state.State.LastSeen = DateTimeOffset.UtcNow;
        await _state.WriteStateAsync();
    }
}
