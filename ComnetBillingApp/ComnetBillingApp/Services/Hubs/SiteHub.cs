using ComnetBillingApp.Data;
using ComnetBillingApp.Services.Notifications;
using ComnetBillingApp.Shared.ViewModels.SiteUpdate;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ComnetBillingApp.Services.Hubs
{


    public class SiteHub : Hub
    {
        private readonly ApplicationDbContext _db;
        private readonly NotificationService _notificationService;
        private readonly ILogger<SiteHub> _logger;

        public SiteHub(ApplicationDbContext db, NotificationService notificationService, ILogger<SiteHub> logger)
        {
            _db = db;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task SurveyAccepted(int surveyId, string technicianId)
        {
            try
            {
                var survey = await _db.Schedules
                    .Include(s => s.Customer)
                    .Include(s => s.TeamLeader)
                    .Include(s => s.Site)
                    .FirstOrDefaultAsync(s => s.Id == surveyId);

                if (survey == null) return;

                var notification = new Notification
                {
                    Type = "Assignment",
                    Title = "Survey Accepted",
                    Message = $"{survey.TeamLeader?.Name} accepted survey #{surveyId:D4} for " +
                             $"{survey.Customer?.Name} at {survey.Site?.PlotNumber}",
                    Timestamp = DateTime.Now
                };

                _notificationService.AddNotification(notification);

                // Broadcast to all connected clients
                await Clients.All.SendAsync("ReceiveNotification", notification);
                await UpdateAllClients();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SurveyAccepted");
            }
        }

        public async Task SurveyCompleted(int surveyId)
        {
            try
            {
                var survey = await _db.Schedules
                    .Include(s => s.Customer)
                    .Include(s => s.Site)
                    .Include(s => s.TeamLeader)
                    .FirstOrDefaultAsync(s => s.Id == surveyId);

                if (survey == null) return;

                var notification = new Notification
                {
                    Type = "Completion",
                    Title = "Survey Completed",
                    Message = $"{survey.TeamLeader?.Name} completed survey for " +
                             $"{survey.Customer?.Name} at {survey.Site?.PlotNumber}",
                    Timestamp = DateTime.Now
                };

                _notificationService.AddNotification(notification);

                // Broadcast to all connected clients
                await Clients.All.SendAsync("ReceiveNotification", notification);
                await UpdateAllClients();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SurveyCompleted");
            }
        }

        private async Task UpdateAllClients()
        {
            await Clients.All.SendAsync("UpdateUnreadCount", _notificationService.UnreadCount);
        }
    }
}
