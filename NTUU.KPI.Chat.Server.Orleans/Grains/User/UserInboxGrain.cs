using Ardalis.GuardClauses;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Server.Orleans.State.User;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.User;

/// <summary>
/// Grain implementation for managing offline message storage and delivery.
/// Stores messages for users who are not currently connected.
/// </summary>
/// <param name="state">The persistent state for storing pending messages.</param>
internal sealed class UserInboxGrain(
    [PersistentState("inbox", "chatStorage")] IPersistentState<UserInboxState> state)
    : Grain, IUserInboxGrain
{
    private readonly IPersistentState<UserInboxState> _state = Guard.Against.Null(state);

    /// <inheritdoc />
    public async Task ClearPendingMessagesAsync()
    {
        _state.State.PendingMessages.Clear();
        await _state.WriteStateAsync();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ChatMessage>> GetPendingMessagesAsync()
    {
        return Task.FromResult<IReadOnlyList<ChatMessage>>(
            _state.State.PendingMessages.AsReadOnly());
    }

    /// <inheritdoc />
    public async Task ReceiveMessageAsync(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        _state.State.PendingMessages.Add(message);
        await _state.WriteStateAsync();
    }
}
