using ComnetBillingApp.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace ComnetBillingApp.Services.Hubs
{
    public class SurveyHub : Hub
    {
        public async Task NotifySurveySubmitted(int siteId)
        {
            await Clients.Group("ChiefEngineers")
                .SendAsync("SurveySubmitted", siteId);
        }

        public async Task NotifySurveyReviewed(int siteId, SurveyStatus status)
        {
            await Clients.Group("Technicians")
                .SendAsync("SurveyReviewed", siteId, status);
        }

        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            if (user.IsInRole("ChiefEngineer"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "ChiefEngineers");
            }
            else if (user.IsInRole("Technician"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Technicians");
            }

            await base.OnConnectedAsync();
        }
    }

}
