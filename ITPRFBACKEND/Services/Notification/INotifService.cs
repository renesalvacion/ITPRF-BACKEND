using System.Net.WebSockets;

namespace ITPRFBACKEND.Services.Notification
{
    public interface INotifService
    {
        Task SendNotifAsync(int userId, string title, string projectType, string systemName, string message, string type = "info");
        Task SendNotifToAllAsync(string titl, string projectType, string systemName, string message, string type = "info");
        Task AddClientAsync(int userId, WebSocket socket);
        Task RemoveClientAsync(int userId);
    }
}
