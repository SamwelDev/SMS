using Microsoft.AspNetCore.SignalR;

namespace ComnetBillingApp.Services.Notifications
{
    public class NotificationHub :Hub
    {
       public async Task sendStaffNotification(string userId,string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification",message);
        }
        public async Task JoinGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }
    }
}
