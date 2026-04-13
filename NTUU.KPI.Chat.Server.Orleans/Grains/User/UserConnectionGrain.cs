using Ardalis.GuardClauses;
using Microsoft.Extensions.Logging;
using NTUU.KPI.Chat.Contracts.Grains.User;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Observers;
using Orleans.Utilities;
using System;

namespace NTUU.KPI.Chat.Server.Orleans.Grains.User;

/// <summary>
/// Grain implementation for managing user connections and real-time notifications.
/// Handles multiple simultaneous connections per user, observer subscriptions,
/// and heartbeat monitoring for detecting network disconnections.
/// </summary>
internal sealed class UserConnectionGrain(
    ILogger<UserConnectionGrain> logger) : Grain, IUserConnectionGrain
{
    private static readonly TimeSpan ObserverExpiration = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan HeartbeatTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan HeartbeatCheckInterval = TimeSpan.FromSeconds(10);

    private readonly Dictionary<string, (UserConnection Connection, IChatObserver Observer)> _connections = [];
    private readonly ILogger<UserConnectionGrain> _logger = Guard.Against.Null(logger);

    private ObserverManager<IChatObserver> _observers = null!;
    private IGrainTimer? _heartbeatTimer;

    /// <inheritdoc />
    public override Task OnActivateAsync(CancellationToken cancellationToken)
    {
        _observers = new ObserverManager<IChatObserver>(ObserverExpiration, logger);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnDeactivateAsync(DeactivationReason reason, CancellationToken cancellationToken)
    {
        _heartbeatTimer?.Dispose();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task ConnectAsync(IChatObserver observer, string connectionId)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        _observers.Subscribe(observer, observer);

        var connection = new UserConnection(
            new UserId(this.GetPrimaryKeyString()),
            connectionId,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow);

        _connections[connectionId] = (connection, observer);

        if (_connections.Count == 1)
            StartHeartbeatTimer();

        _logger.LogDebug("User {UserId} connected with {ConnectionId}",
            this.GetPrimaryKeyString(), connectionId);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task DisconnectAsync(string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        if (_connections.TryGetValue(connectionId, out var entry))
        {
            // FIX: explicitly unsubscribe the observer for this connection
            _observers.Unsubscribe(entry.Observer);
            _connections.Remove(connectionId);

            _logger.LogDebug("User {UserId} disconnected from {ConnectionId}",
                this.GetPrimaryKeyString(), connectionId);

            if (_connections.Count == 0)
            {
                StopHeartbeatTimer();
                var profileGrain = GrainFactory.GetGrain<IUserProfileGrain>(this.GetPrimaryKeyString());
                await profileGrain.SetStatusAsync(UserStatus.Offline);
            }
        }
    }

    /// <inheritdoc />
    public Task HeartbeatAsync(string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        if (_connections.TryGetValue(connectionId, out var entry))
        {
            _connections[connectionId] = (
                entry.Connection with { LastHeartbeat = DateTimeOffset.UtcNow },
                entry.Observer);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<bool> IsOnlineAsync() =>
        Task.FromResult(_connections.Count > 0);

    /// <inheritdoc />
    public Task NotifyAsync(ChatMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _observers.Notify(observer => observer.OnMessageReceived(message));
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task NotifyTypingAsync(ChatId chatId, UserId senderId)
    {
        _observers.Notify(observer => observer.OnUserTyping(chatId, senderId));
        return Task.CompletedTask;
    }

    private void StartHeartbeatTimer()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = this.RegisterGrainTimer(
            callback: CheckHeartbeatsAsync,
            state: new object(),
            options: new GrainTimerCreationOptions
            {
                DueTime = HeartbeatCheckInterval,
                Period = HeartbeatCheckInterval
            });

        _logger.LogDebug("Heartbeat timer started for user {UserId}", this.GetPrimaryKeyString());
    }

    private void StopHeartbeatTimer()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = null;
        _logger.LogDebug("Heartbeat timer stopped for user {UserId}", this.GetPrimaryKeyString());
    }

    private async Task CheckHeartbeatsAsync(object state, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        var timedOut = _connections
            .Where(kvp => now - kvp.Value.Connection.LastHeartbeat > HeartbeatTimeout)
            .ToList();

        foreach (var (connectionId, entry) in timedOut)
        {
            if (cancellationToken.IsCancellationRequested) break;

            // unsubscribe on timeout too
            _observers.Unsubscribe(entry.Observer);
            _connections.Remove(connectionId);

            _logger.LogWarning("Connection timed out for user {UserId}, connection {ConnectionId}",
                this.GetPrimaryKeyString(), connectionId);
        }

        if (_connections.Count == 0 && timedOut.Count > 0)
        {
            StopHeartbeatTimer();
            var profileGrain = GrainFactory.GetGrain<IUserProfileGrain>(this.GetPrimaryKeyString());
            await profileGrain.SetStatusAsync(UserStatus.Disconnected);
        }
    }
}
