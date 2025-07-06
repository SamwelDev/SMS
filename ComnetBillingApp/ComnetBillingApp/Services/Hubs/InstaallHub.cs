using Microsoft.AspNetCore.SignalR;

namespace ComnetBillingApp.Services.Hubs
{
    public class InstaallHub : Hub
    {
        public async Task NotifyInstallationStarted(int serviceId, string technicianName)
        {
            // notification i.e dashaboard
            await Clients.Group("chiefengineer")
                .SendAsync("InstallationStarted", serviceId, technicianName);

            // i.e notification to team members
            await Clients.Group($"OrderTeam-{serviceId}")
                .SendAsync("TeamNotification",
                    $"Installation #{serviceId} has been started by {technicianName}");
        }

        public async Task NotifyInstallationCompleted(int serviceId, string technicianName)
        {
            await Clients.Group("chiefengineer")
                .SendAsync("InstallationCompleted", serviceId, technicianName);
        }

        // kwaajiri ya issue-report
        public async Task ReportInstallationIssue(int serviceId, string technicianName, string issue)
        {
            await Clients.Group("chiefengineer")
                .SendAsync("InstallationIssue", serviceId, technicianName, issue);
        }

        
        public async Task JoinManagerGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "chiefengineer");
        }

        // Technician joins order-specific group
        public async Task JoinOrderTeamGroup(int serviceId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"OrderTeam-{serviceId}");
        }
    }
}
