using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Observers;
using NTUU.KPI.Chat.Server.Application.Interfaces;

namespace NTUU.KPI.Chat.Server.Application.Services;

/// <summary>
/// Service implementation for managing user operations.
/// </summary>
/// <param name="clusterClient">The Orleans cluster client.</param>
public sealed class UserService(IClusterClient clusterClient) : IUserService
{
    /// <inheritdoc />
    public async Task<User> GetProfileAsync(UserId userId)
    {
        var grain = clusterClient.GetGrain<IUserProfileGrain>(userId.Value);
        return await grain.GetProfileAsync();
    }

    /// <inheritdoc />
    public async Task SetNameAsync(UserId userId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var grain = clusterClient.GetGrain<IUserProfileGrain>(userId.Value);
        await grain.SetNameAsync(name);
    }

    /// <inheritdoc />
    public async Task SetStatusAsync(UserId userId, UserStatus status)
    {
        var grain = clusterClient.GetGrain<IUserProfileGrain>(userId.Value);
        await grain.SetStatusAsync(status);
    }

    /// <inheritdoc />
    public async Task ConnectAsync(UserId userId, IChatObserver observer, string connectionId)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        var connectionGrain = clusterClient.GetGrain<IUserConnectionGrain>(userId.Value);
        await connectionGrain.ConnectAsync(observer, connectionId);

        var profileGrain = clusterClient.GetGrain<IUserProfileGrain>(userId.Value);
        await profileGrain.SetStatusAsync(UserStatus.Online);
    }

    /// <inheritdoc />
    public async Task DisconnectAsync(UserId userId, string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        var grain = clusterClient.GetGrain<IUserConnectionGrain>(userId.Value);
        await grain.DisconnectAsync(connectionId);
    }

    /// <inheritdoc />
    public async Task HeartbeatAsync(UserId userId, string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        var grain = clusterClient.GetGrain<IUserConnectionGrain>(userId.Value);
        await grain.HeartbeatAsync(connectionId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ChatMessage>> GetPendingMessagesAsync(UserId userId)
    {
        var grain = clusterClient.GetGrain<IUserInboxGrain>(userId.Value);
        return await grain.GetPendingMessagesAsync();
    }

    /// <inheritdoc />
    public async Task ClearPendingMessagesAsync(UserId userId)
    {
        var grain = clusterClient.GetGrain<IUserInboxGrain>(userId.Value);
        await grain.ClearPendingMessagesAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ChatId>> GetUserChatRoomsAsync(UserId userId)
    {
        var grain = clusterClient.GetGrain<IUserChatListGrain>(userId.Value);
        return await grain.GetChatRoomsAsync();
    }
}
