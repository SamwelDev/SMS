using ComnetBillingApp.Data;
using ComnetBillingApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ComnetBillingApp.Data
{
    public class UserPermissionStore
    {
        private readonly IConfiguration _configuration;
        public Dictionary<string, List<string>> PermittedActions { get; set; } = new();

        public UserPermissionStore(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void SetUserPermissions(string userName)
        {
            try
            {
                var contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_configuration.GetConnectionString("DefaultConnection")).Options;

                using var context = new ApplicationDbContext(contextOptions);
                var user = context.Users.FirstOrDefault(x => x.UserName == userName);
                if (user == null)
                {
                    return;
                }
                var role = context.UserRoles.FirstOrDefault(x => x.UserId == user.Id);
                if (role == null)
                {
                    return;
                }

                if (PermittedActions.Any())
                {
                    if (PermittedActions.Keys.Contains(user.Id))
                    {
                        PermittedActions.Remove(user.Id);
                    }
                }
                PermittedActions.Add(user.Id, context.RolePermissions!.Include(x => x.ApplicationAction).Where(x => x.ApplicationRoleId == role.RoleId).Select(x => x.ApplicationAction.Name ?? "").ToList());

            }
            catch (Exception)
            {
                //throw;
            }

        }

        private bool CheckActionAvailability(string action)
        {
            try
            {
                var contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_configuration.GetConnectionString("DefaultConnection")).Options;

                using var context = new ApplicationDbContext(contextOptions);
                return context.ApplicationActions.Any(x => x.Name == action);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CheckUserPermission(string userId, string actionName)
        {
            if (!CheckActionAvailability(actionName))
            {
                return false;
            }
            var value = PermittedActions.FirstOrDefault(x => x.Key == userId).Value;
            if (value == null)
            {
                return false;
            }
            return value.Contains(actionName);
        }

        public bool CheckUserPermission(string userId, List<string> actionName)
        {
            var value = PermittedActions.FirstOrDefault(x => x.Key == userId).Value;
            if (value == null)
            {
                return false;
            }
            bool has_permission = false;
            foreach (var action in actionName)
            {
                has_permission = value.Contains(action);
                if (has_permission)
                {
                    break;
                }
            }
            return has_permission;
        }

        public string? GetFirstPermission(string userName)
        {
            var contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_configuration.GetConnectionString("DefaultConnection")).Options;
            using var context = new ApplicationDbContext(contextOptions);
            var user = context.Users.FirstOrDefault(x => x.UserName == userName);
            if (user != null)
            {
                return PermittedActions.FirstOrDefault(x => x.Key == user.Id).Value.FirstOrDefault();
            }
            return null;
        }

        
        public bool IsUserAllowedToAccessRequestPage(string userId, string pageLink)
        {
            var access_level = GetUserAccessLevel(userId);
            if (access_level == null) { return false; }
            return pageLink switch
            {

            };
        }

        private AccessLevel GetUserAccessLevel(string userId)
        {
            try
            {
                var contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_configuration.GetConnectionString("DefaultConnection")).Options;
                using var context = new ApplicationDbContext(contextOptions);
                return context.ApplicationUsers!.Include(x => x.AccessLevel).FirstOrDefault(x => x.Id == userId)?.AccessLevel ?? new();
            }
            catch (Exception)
            {
                return new();
            }
        }

    }
}
