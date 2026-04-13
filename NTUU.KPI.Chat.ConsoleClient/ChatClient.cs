using Microsoft.AspNetCore.SignalR.Client;
using NTUU.KPI.Chat.Contracts.Models.Entities;
using NTUU.KPI.Chat.Contracts.Models.Enums;
using NTUU.KPI.Chat.Contracts.Models.Identifiers;
using NTUU.KPI.Chat.Contracts.Models.ValueTypes;

namespace NTUU.KPI.Chat.ConsoleClient;

/// <summary>
/// Console-based chat client using SignalR for communication.
/// </summary>
public sealed class ChatClient
{
    private HubConnection? _connection;
    private string _username = string.Empty;
    private ChatRoom? _currentRoom;
    private ChatMessage[] _lastHistory = [];
    private Timer? _heartbeatTimer;

    private const long MaxFileSize = 5 * 1024 * 1024;

    public async Task RunAsync(string serverUrl)
    {
        Console.WriteLine("=== NTUU.KPI.Chat Client (SignalR) ===");
        Console.WriteLine();

        await LoginAndConnectAsync(serverUrl);
        await MainLoopAsync();
        await DisconnectAsync();
    }

    private async Task LoginAndConnectAsync(string serverUrl)
    {
        Console.Write("Enter your username: ");
        _username = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(_username))
        {
            _username = $"user_{Guid.NewGuid().ToString()[..8]}";
        }

        Console.WriteLine($"Connecting to {serverUrl}...");

        _connection = new HubConnectionBuilder()
            .WithUrl($"{serverUrl}/chat?userId={Uri.EscapeDataString(_username)}")
            .WithAutomaticReconnect([TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)])
            .Build();

        RegisterEventHandlers();

        try
        {
            await _connection.StartAsync();
            Console.WriteLine($"Connected as: {_username}");
            Console.WriteLine();
            StartHeartbeat();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to connect: {ex.Message}");
            Environment.Exit(1);
        }
    }

    private void RegisterEventHandlers()
    {
        if (_connection is null) return;

        _connection.On<ChatMessage>("MessageReceived", message =>
        {
            if (message.SenderId.Value == _username) return;

            Console.WriteLine();
            PrintMessage(message);
            Console.Write("> ");
        });

        _connection.On<UserId, UserStatus>("UserStatusChanged", (userId, status) =>
        {
            Console.WriteLine();
            Console.WriteLine($"* {userId.Value} is now {status}");
            Console.Write("> ");
        });

        _connection.On<ChatId>("ChatRoomUpdated", chatId =>
        {
            Console.WriteLine();
            Console.WriteLine($"* Room {chatId.Value} was updated");
            Console.Write("> ");
        });

        _connection.On<ChatRoom>("JoinedChatRoom", chatRoom =>
        {
            Console.WriteLine();
            Console.WriteLine($"* You joined room: {chatRoom.Name}");
            Console.Write("> ");
        });

        _connection.On<ChatId>("LeftChatRoom", chatId =>
        {
            Console.WriteLine();
            Console.WriteLine($"* You left room: {chatId.Value}");
            Console.Write("> ");
        });

        _connection.On<ChatId, UserId>("UserTyping", (chatId, userId) =>
        {
            Console.WriteLine();
            Console.WriteLine($"* {userId.Value} is typing...");
            Console.Write("> ");
        });

        _connection.On<ChatId, MessageId>("MessageDeleted", (chatId, messageId) =>
        {
            Console.WriteLine();
            Console.WriteLine($"* Message was deleted");
            Console.Write("> ");
        });

        _connection.Reconnecting += error =>
        {
            Console.WriteLine();
            Console.WriteLine("* Connection lost. Reconnecting...");
            Console.Write("> ");
            return Task.CompletedTask;
        };

        _connection.Reconnected += connectionId =>
        {
            Console.WriteLine();
            Console.WriteLine("* Reconnected!");
            Console.Write("> ");
            return Task.CompletedTask;
        };

        _connection.Closed += error =>
        {
            Console.WriteLine();
            Console.WriteLine($"* Connection closed: {error?.Message}");
            return Task.CompletedTask;
        };
    }

    private void StartHeartbeat()
    {
        _heartbeatTimer = new Timer(async _ =>
        {
            if (_connection?.State == HubConnectionState.Connected)
            {
                try
                {
                    await _connection.InvokeAsync("Heartbeat");
                }
                catch
                {
                    // Ignore
                }
            }
        }, null, TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(15));
    }

    private async Task MainLoopAsync()
    {
        PrintHelp();

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
                continue;

            var parts = input.Split(' ', 2);
            var command = parts[0].ToLower();
            var argument = parts.Length > 1 ? parts[1] : string.Empty;

            try
            {
                switch (command)
                {
                    case "/help":
                        PrintHelp();
                        break;

                    case "/create":
                        await CreateRoomAsync(argument);
                        break;

                    case "/creategroup":
                        await CreateRoomWithTypeAsync(argument, ChatType.Group);
                        break;

                    case "/createdirect":
                        await CreateDirectChatAsync(argument);
                        break;

                    case "/createchannel":
                        await CreateRoomWithTypeAsync(argument, ChatType.Broadcast);
                        break;

                    case "/join":
                        await JoinRoomAsync(argument);
                        break;

                    case "/leave":
                        await LeaveRoomAsync();
                        break;

                    case "/info":
                        ShowRoomInfo();
                        break;

                    case "/members":
                        await ShowMembersAsync();
                        break;

                    case "/history":
                        await ShowHistoryAsync();
                        break;

                    case "/file":
                        await SendFileAsync(argument);
                        break;

                    case "/link":
                        await SendLinkAsync(argument);
                        break;

                    case "/download":
                        await DownloadFileAsync(argument);
                        break;

                    case "/files":
                        ListFilesInHistory();
                        break;

                    case "/status":
                        ShowConnectionStatus();
                        break;

                    case "/pending":
                        await ShowPendingMessagesAsync();
                        break;

                    case "/quit":
                        return;

                    default:
                        if (command.StartsWith("/"))
                        {
                            Console.WriteLine("Unknown command. Type /help for available commands.");
                        }
                        else
                        {
                            await SendMessageAsync(input);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private async Task CreateRoomAsync(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Usage: /create <room_name>");
            Console.WriteLine("  Or use: /creategroup, /createdirect, /createchannel");
            return;
        }

        await CreateRoomWithTypeAsync(name, ChatType.Group);
    }

    private async Task CreateRoomWithTypeAsync(string name, ChatType type)
    {
        if (_connection is null) return;

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine($"Usage: /create{type.ToString().ToLower()} <name>");
            return;
        }

        var room = await _connection.InvokeAsync<ChatRoom>("CreateRoom", name, type);
        _currentRoom = room;
        _lastHistory = [];

        var typeLabel = type switch
        {
            ChatType.Direct => "direct chat",
            ChatType.Group => "group",
            ChatType.Broadcast => "channel"
        };

        Console.WriteLine($"Created {typeLabel}: {room.Name}");
        Console.WriteLine($"Room ID: {room.Id.Value}");
        Console.WriteLine("Share this ID with others so they can join!");
    }

    private async Task CreateDirectChatAsync(string targetUsername)
    {
        if (_connection is null) return;

        if (string.IsNullOrEmpty(targetUsername))
        {
            Console.WriteLine("Usage: /createdirect <username>");
            return;
        }

        var roomName = $"{_username} & {targetUsername}";
        var room = await _connection.InvokeAsync<ChatRoom>("CreateRoom", roomName, ChatType.Direct);
        _currentRoom = room;
        _lastHistory = [];

        Console.WriteLine($"Created direct chat with: {targetUsername}");
        Console.WriteLine($"Room ID: {room.Id.Value}");
        Console.WriteLine($"Send this ID to {targetUsername} so they can join!");
    }

    private async Task JoinRoomAsync(string chatIdString)
    {
        if (_connection is null) return;

        if (string.IsNullOrEmpty(chatIdString))
        {
            Console.WriteLine("Usage: /join <chat_id>");
            return;
        }

        if (!Guid.TryParse(chatIdString, out _))
        {
            Console.WriteLine("Invalid chat ID format. Expected GUID.");
            return;
        }

        await _connection.InvokeAsync("JoinRoom", chatIdString);

        // Отримуємо інформацію про кімнату
        var room = await _connection.InvokeAsync<ChatRoom>("GetRoomInfo", chatIdString);
        _currentRoom = room;

        var typeLabel = room.Type switch
        {
            ChatType.Direct => "direct chat",
            ChatType.Group => "group",
            ChatType.Broadcast => "channel"
        };

        Console.WriteLine($"Joined {typeLabel}: {room.Name}");
        await ShowHistoryAsync();
    }

    private async Task LeaveRoomAsync()
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room.");
            return;
        }

        await _connection.InvokeAsync("LeaveRoom", _currentRoom.Id.Value.ToString());
        Console.WriteLine($"Left {_currentRoom.Name}.");
        _currentRoom = null;
        _lastHistory = [];
    }

    private void ShowRoomInfo()
    {
        if (_currentRoom is null)
        {
            Console.WriteLine("You are not in any room.");
            return;
        }

        var typeLabel = _currentRoom.Type switch
        {
            ChatType.Direct => "Direct Chat",
            ChatType.Group => "Group",
            ChatType.Broadcast => "Channel (Broadcast)"
        };

        Console.WriteLine($"--- Room Info ---");
        Console.WriteLine($"Name: {_currentRoom.Name}");
        Console.WriteLine($"Type: {typeLabel}");
        Console.WriteLine($"ID: {_currentRoom.Id.Value}");
        Console.WriteLine($"Owner: {_currentRoom.OwnerId.Value}");
        Console.WriteLine($"Members: {_currentRoom.MemberIds.Count}");
        Console.WriteLine($"Created: {_currentRoom.CreatedAt:g}");

        if (_currentRoom.Type == ChatType.Broadcast)
        {
            var canPost = _currentRoom.OwnerId.Value == _username;
            Console.WriteLine($"Can post: {(canPost ? "Yes (you are owner)" : "No (only owner can post)")}");
        }

        Console.WriteLine($"--- End ---");
    }

    private async Task ShowMembersAsync()
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room.");
            return;
        }

        var members = await _connection.InvokeAsync<UserId[]>("GetMembers", _currentRoom.Id.Value.ToString());
        var onlineMembers = await _connection.InvokeAsync<UserId[]>("GetOnlineMembers", _currentRoom.Id.Value.ToString());

        Console.WriteLine($"--- Members ({members.Length}) ---");
        foreach (var member in members)
        {
            var isOnline = onlineMembers.Any(m => m.Value == member.Value);
            var isOwner = member.Value == _currentRoom.OwnerId.Value;
            var isYou = member.Value == _username;

            var status = isOnline ? "online" : "offline";
            var badges = new List<string>();
            if (isOwner) badges.Add("owner");
            if (isYou) badges.Add("you");

            var badgeStr = badges.Count > 0 ? $" [{string.Join(", ", badges)}]" : "";

            Console.WriteLine($"  {member.Value} ({status}){badgeStr}");
        }
        Console.WriteLine($"--- End ---");
    }

    private async Task ShowHistoryAsync()
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room.");
            return;
        }

        _lastHistory = await _connection.InvokeAsync<ChatMessage[]>("GetHistory", _currentRoom.Id.Value.ToString(), 30);

        if (_lastHistory.Length == 0)
        {
            Console.WriteLine("No messages yet.");
            return;
        }

        Console.WriteLine("--- History ---");
        for (var i = 0; i < _lastHistory.Length; i++)
        {
            var message = _lastHistory[i];
            Console.Write($"[{i + 1}] ");
            PrintMessage(message);
        }
        Console.WriteLine("--- End ---");
    }

    private async Task SendFileAsync(string filePath)
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room. Use /join or /create first.");
            return;
        }

        if (_currentRoom.Type == ChatType.Broadcast && _currentRoom.OwnerId.Value != _username)
        {
            Console.WriteLine("Only the channel owner can post in broadcast channels.");
            return;
        }

        if (string.IsNullOrEmpty(filePath))
        {
            Console.WriteLine("Usage: /file <path_to_file>");
            return;
        }

        filePath = filePath.Trim('"', '\'');

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return;
        }

        var fileInfo = new FileInfo(filePath);

        if (fileInfo.Length > MaxFileSize)
        {
            Console.WriteLine($"File too large. Maximum size is {FormatFileSize(MaxFileSize)}.");
            return;
        }

        Console.WriteLine($"Uploading {fileInfo.Name} ({FormatFileSize(fileInfo.Length)})...");

        var fileData = await File.ReadAllBytesAsync(filePath);
        var contentType = GetContentType(fileInfo.Extension);

        var attachment = new FileAttachment(
            fileInfo.Name,
            contentType,
            fileInfo.Length,
            fileData);

        await _connection.InvokeAsync("SendFile", _currentRoom.Id.Value.ToString(), attachment);

        Console.WriteLine($"[{DateTime.Now:HH:mm}] You sent file: {fileInfo.Name}");
    }

    private async Task SendLinkAsync(string url)
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room. Use /join or /create first.");
            return;
        }

        if (_currentRoom.Type == ChatType.Broadcast && _currentRoom.OwnerId.Value != _username)
        {
            Console.WriteLine("Only the channel owner can post in broadcast channels.");
            return;
        }

        if (string.IsNullOrEmpty(url))
        {
            Console.WriteLine("Usage: /link <url>");
            return;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            Console.WriteLine("Invalid URL format.");
            return;
        }

        var linkInfo = new LinkInfo(uri);

        await _connection.InvokeAsync("SendLink", _currentRoom.Id.Value.ToString(), linkInfo);

        Console.WriteLine($"[{DateTime.Now:HH:mm}] You shared link: {url}");
    }

    private void ListFilesInHistory()
    {
        if (_lastHistory.Length == 0)
        {
            Console.WriteLine("No history loaded. Use /history first.");
            return;
        }

        var filesWithIndex = _lastHistory
            .Select((msg, index) => new { Index = index + 1, Message = msg })
            .Where(x => x.Message.Attachment is not null)
            .ToList();

        if (filesWithIndex.Count == 0)
        {
            Console.WriteLine("No files in history.");
            return;
        }

        Console.WriteLine("--- Files in History ---");
        foreach (var item in filesWithIndex)
        {
            var msg = item.Message;
            var sender = msg.SenderId.Value == _username ? "You" : msg.SenderId.Value;
            Console.WriteLine($"  [{item.Index}] {msg.Attachment!.Name} ({FormatFileSize(msg.Attachment.Size)}) - from {sender}");
        }
        Console.WriteLine("Use: /download <number> to download a file");
        Console.WriteLine("--- End ---");
    }

    private async Task DownloadFileAsync(string indexString)
    {
        if (_lastHistory.Length == 0)
        {
            Console.WriteLine("No history loaded. Use /history first.");
            return;
        }

        if (string.IsNullOrEmpty(indexString))
        {
            Console.WriteLine("Usage: /download <number>");
            Console.WriteLine("Use /files to see available files with their numbers.");
            return;
        }

        if (!int.TryParse(indexString, out var index) || index < 1 || index > _lastHistory.Length)
        {
            Console.WriteLine($"Invalid number. Must be between 1 and {_lastHistory.Length}.");
            return;
        }

        var message = _lastHistory[index - 1];

        if (message.Attachment is null)
        {
            Console.WriteLine("This message does not contain a file.");
            Console.WriteLine("Use /files to see messages with files.");
            return;
        }

        var downloadsFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads");

        if (!Directory.Exists(downloadsFolder))
        {
            Directory.CreateDirectory(downloadsFolder);
        }

        var downloadPath = Path.Combine(downloadsFolder, message.Attachment.Name);

        // Handle duplicates
        var counter = 1;
        var originalPath = downloadPath;
        while (File.Exists(downloadPath))
        {
            var extension = Path.GetExtension(originalPath);
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalPath);
            var directory = Path.GetDirectoryName(originalPath)!;
            downloadPath = Path.Combine(directory, $"{nameWithoutExt} ({counter}){extension}");
            counter++;
        }

        await File.WriteAllBytesAsync(downloadPath, message.Attachment.Data);

        Console.WriteLine($"File downloaded to: {downloadPath}");
    }

    private async Task SendMessageAsync(string content)
    {
        if (_connection is null || _currentRoom is null)
        {
            Console.WriteLine("You are not in any room. Use /join or /create first.");
            return;
        }

        // Client-side check for better UX
        if (_currentRoom.Type == ChatType.Broadcast && _currentRoom.OwnerId.Value != _username)
        {
            Console.WriteLine("Only the channel owner can post in broadcast channels.");
            return;
        }

        await _connection.InvokeAsync("SendMessage", _currentRoom.Id.Value.ToString(), content);
        Console.WriteLine($"[{DateTime.Now:HH:mm}] You: {content}");
    }

    private void ShowConnectionStatus()
    {
        var state = _connection?.State.ToString() ?? "Not initialized";
        Console.WriteLine($"Connection: {state}");
        Console.WriteLine($"Username: {_username}");

        if (_currentRoom is not null)
        {
            var typeLabel = _currentRoom.Type switch
            {
                ChatType.Direct => "Direct",
                ChatType.Group => "Group",
                ChatType.Broadcast => "Channel"
            };
            Console.WriteLine($"Current room: {_currentRoom.Name} ({typeLabel})");
            Console.WriteLine($"Room ID: {_currentRoom.Id.Value}");
        }
        else
        {
            Console.WriteLine("Current room: None");
        }
    }

    private void PrintMessage(ChatMessage message)
    {
        var sender = message.SenderId.Value == _username ? "You" : message.SenderId.Value;

        if (message.Attachment is not null)
        {
            var typeIcon = message.Type switch
            {
                MessageType.Image => "🖼️",
                MessageType.Audio => "🎵",
                MessageType.Video => "🎬",
                _ => "📎"
            };
            Console.WriteLine($"[{message.SentAt:HH:mm}] {sender} sent {typeIcon} {message.Attachment.Name} ({FormatFileSize(message.Attachment.Size)})");
        }
        else if (message.Link is not null)
        {
            Console.WriteLine($"[{message.SentAt:HH:mm}] {sender} shared 🔗 {message.Link.Url}");
            if (!string.IsNullOrEmpty(message.Link.Title))
            {
                Console.WriteLine($"         Title: {message.Link.Title}");
            }
        }
        else
        {
            Console.WriteLine($"[{message.SentAt:HH:mm}] {sender}: {message.Content}");
        }
    }

    private async Task ShowPendingMessagesAsync()
    {
        if (_connection is null)
        {
            Console.WriteLine("Not connected.");
            return;
        }

        // Pending messages are delivered automatically on connect.
        // This command is a manual reminder — they arrive via MessageReceived event.
        Console.WriteLine("Pending offline messages are delivered automatically on reconnect.");
        Console.WriteLine("Check your message history with /history if you missed something.");
    }

    private async Task DisconnectAsync()
    {
        _heartbeatTimer?.Dispose();

        if (_connection is not null)
        {
            await _connection.StopAsync();
            await _connection.DisposeAsync();
        }

        Console.WriteLine("Goodbye!");
    }

    private static void PrintHelp()
    {
        Console.WriteLine("=== Commands ===");
        Console.WriteLine();
        Console.WriteLine("Room Management:");
        Console.WriteLine("  /create <name>       - Create a group chat");
        Console.WriteLine("  /creategroup <name>  - Create a group chat");
        Console.WriteLine("  /createdirect <user> - Create a direct chat");
        Console.WriteLine("  /createchannel <name>- Create a broadcast channel");
        Console.WriteLine("  /join <id>           - Join a room by ID");
        Console.WriteLine("  /leave               - Leave current room");
        Console.WriteLine("  /info                - Show current room info");
        Console.WriteLine("  /members             - Show room members");
        Console.WriteLine();
        Console.WriteLine("Messages:");
        Console.WriteLine("  <text>               - Send a text message");
        Console.WriteLine("  /history             - Show message history");
        Console.WriteLine("  /file <path>         - Send a file");
        Console.WriteLine("  /link <url>          - Share a link");
        Console.WriteLine();
        Console.WriteLine("Files:");
        Console.WriteLine("  /files               - List files in history");
        Console.WriteLine("  /download <number>   - Download file by number");
        Console.WriteLine();
        Console.WriteLine("Other:");
        Console.WriteLine("  /status              - Show connection status");
        Console.WriteLine("  /help                - Show this help");
        Console.WriteLine("  /quit                - Exit");
        Console.WriteLine();
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".zip" => "application/zip",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };
    }

    private static string FormatFileSize(long bytes)
    {
        string[] suffixes = ["B", "KB", "MB", "GB"];
        var counter = 0;
        var size = (decimal)bytes;

        while (size >= 1024 && counter < suffixes.Length - 1)
        {
            size /= 1024;
            counter++;
        }

        return $"{size:N1} {suffixes[counter]}";
    }
}