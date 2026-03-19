// Services/Notif/NotifService.cs
using ITPRFBACKEND.Models;
using ITPRFBACKEND.Services.Notification;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace ITPRFBACKEND.Services.Notif
{
    public class NotifService : INotifService
    {
        // Store connected clients: userId -> WebSocket
        private readonly ConcurrentDictionary<int, WebSocket> _clients = new();

        public Task AddClientAsync(int userId, WebSocket socket)
        {
            _clients[userId] = socket;
            return Task.CompletedTask;
        }

        public Task RemoveClientAsync(int userId)
        {
            _clients.TryRemove(userId, out _);
            return Task.CompletedTask;
        }

        public async Task SendNotifAsync(int userId, string title, string projectType,string systemName, string message, string type = "info")
        {
            if (!_clients.TryGetValue(userId, out var socket)) return;
            await SendToSocketAsync(socket, title, projectType, systemName,message, type);
        }

        public async Task SendNotifToAllAsync(string title, string projectType, string systemName, string message, string type = "info")
        {
            foreach (var (_, socket) in _clients)
                await SendToSocketAsync(socket, title, projectType, systemName, message, type);
        }

        private async Task SendToSocketAsync(WebSocket socket, string title, string projectType, string systemName, string message, string type)
        {
            if (socket.State != WebSocketState.Open) return;

            var payload = JsonSerializer.Serialize(new NotifMessage
            {
                Title = title,
                ProjectType = projectType,
                SystemName = systemName,
                Message = message,
                Type = type,
                SentAt = DateTime.UtcNow
            });

            var bytes = Encoding.UTF8.GetBytes(payload);
            await socket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken: CancellationToken.None
            );
        }
    }
}