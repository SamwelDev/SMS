using ComnetBillingApp.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ComnetBillingApp.Services.Hubs
{

    public class LoginHub : Hub
    {
        private readonly ApplicationDbContext _dbContext;

        public LoginHub(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task NotifyLogin(string username)
        {
            var latestLogin = await _dbContext.SignInLogs
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.LogTime)
                .FirstOrDefaultAsync();

            if (latestLogin != null)
            {
                var browserInfo = GetAgentShortName(latestLogin.UserAgent);
                await Clients.All.SendAsync("ReceiveLoginNotification",
                    new List<string> { username, browserInfo[0], browserInfo[1] });
            }
        }

        private List<string> GetAgentShortName(string userAgent)
        {
            string browserName = "Unknown Browser";
            string os = "Unknown OS";

            if (userAgent.Contains("Edg"))
            {
                browserName = "Edge";
                os = userAgent.Contains("Windows") ? "Windows" : os;
            }
            else if (userAgent.Contains("Chrome"))
            {
                browserName = "Chrome";
                os = userAgent.Contains("Windows") ? "Windows" :
                     userAgent.Contains("Mac") ? "Mac" :
                     userAgent.Contains("Linux") ? "Linux" : os;
            }
            else if (userAgent.Contains("Firefox"))
            {
                browserName = "Firefox";
            }
            else if (userAgent.Contains("Safari") && !userAgent.Contains("Chrome"))
            {
                browserName = "Safari";
                os = "Mac/iOS";
            }

            return new List<string> { browserName, os };
        }
    }

}
