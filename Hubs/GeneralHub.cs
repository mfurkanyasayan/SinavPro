using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SinavPro.Models;

namespace SinavPro.Hubs
{
    /// <summary>
    /// Canlı bildirimler için hub (/general-hub).
    /// Olaylar IHubContext&lt;GeneralHub&gt; ile yalnızca "Admins" grubuna gönderilir.
    /// </summary>
    [Authorize]
    public class GeneralHub : Hub
    {
        public const string AdminGroup = "Admins";

        // İstemci tarafında dinlenen olay adları
        public const string ExamCompletedEvent = "ExamCompleted";
        public const string UserRegisteredEvent = "UserRegistered";
        public const string DashboardChangedEvent = "DashboardChanged";
        public const string OnlineCountEvent = "OnlineCountChanged";

        private sealed record ConnInfo(string UserId, bool IsAdmin);

        // Bağlantı kimliği -> kullanıcı bilgisi
        private static readonly ConcurrentDictionary<string, ConnInfo> Connections = new();

        public static int OnlineUserCount =>
            Connections.Values.Where(c => !c.IsAdmin).Select(c => c.UserId).Distinct().Count();

        public static int OnlineAdminCount =>
            Connections.Values.Where(c => c.IsAdmin).Select(c => c.UserId).Distinct().Count();

        public override async Task OnConnectedAsync()
        {
            var isAdmin = Context.User?.IsInRole(RoleNames.Admin) == true;
            Connections[Context.ConnectionId] = new ConnInfo(Context.UserIdentifier ?? Context.ConnectionId, isAdmin);

            if (isAdmin)
                await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);

            await BroadcastOnlineAsync();
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Connections.TryRemove(Context.ConnectionId, out _);
            await BroadcastOnlineAsync();
            await base.OnDisconnectedAsync(exception);
        }

        private Task BroadcastOnlineAsync() =>
            Clients.Group(AdminGroup).SendAsync(OnlineCountEvent, new { users = OnlineUserCount, admins = OnlineAdminCount });
    }
}
