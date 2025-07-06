using Microsoft.AspNetCore.SignalR;

namespace ComnetBillingApp.Services.Hubs
{
    public class StaffHub : Hub
    {
        #region[Administration]
        public async Task NotifyLoginAsync(List<string> info)
        {
            await Clients.All.SendAsync("GetUserLoginNotification", info);
        }
        #endregion
        #region[OFFICE]
        public async Task NotifyStaffActivityAssign(int StaffId, string Message)
        {
            await Clients.All.SendAsync("NotifyStaffActivityAssign", StaffId, Message);
        }

        public async Task UpdateServiceCounter(bool value)
        {
            await Clients.All.SendAsync("GetServiceCountUpdates", value);
        }
        #endregion

    }
}
