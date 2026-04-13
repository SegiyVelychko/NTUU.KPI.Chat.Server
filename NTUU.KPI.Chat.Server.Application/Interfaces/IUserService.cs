using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Observers;

namespace NTUU.KPI.Chat.Server.Application.Interfaces;

/// <summary>
/// Service for managing user operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Gets user profile by identifier.
    /// </summary>
    Task<User> GetProfileAsync(UserId userId);

    /// <summary>
    /// Updates user display name.
    /// </summary>
    Task SetNameAsync(UserId userId, string name);

    /// <summary>
    /// Updates user presence status.
    /// </summary>
    Task SetStatusAsync(UserId userId, UserStatus status);

    /// <summary>
    /// Connects user and subscribes to notifications.
    /// </summary>
    Task ConnectAsync(UserId userId, IChatObserver observer, string connectionId);

    /// <summary>
    /// Disconnects user from the system.
    /// </summary>
    Task DisconnectAsync(UserId userId, string connectionId);

    /// <summary>
    /// Records heartbeat for connection health tracking.
    /// </summary>
    Task HeartbeatAsync(UserId userId, string connectionId);

    /// <summary>
    /// Gets pending messages for offline user.
    /// </summary>
    Task<IReadOnlyList<ChatMessage>> GetPendingMessagesAsync(UserId userId);

    /// <summary>
    /// Clears pending messages after delivery.
    /// </summary>
    Task ClearPendingMessagesAsync(UserId userId);

    /// <summary>
    /// Gets list of chat rooms user is a member of.
    /// </summary>
    Task<IReadOnlyList<ChatId>> GetUserChatRoomsAsync(UserId userId);
}
