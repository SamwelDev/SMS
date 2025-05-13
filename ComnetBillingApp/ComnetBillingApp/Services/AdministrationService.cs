using ComnetBillingApp.Data;
using ComnetBillingApp.Shared.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ComnetBillingApp.Services
{
    public class AdministrationService
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuthenticationStateProvider _authProvider;

        public AdministrationService(ApplicationDbContext context, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, AuthenticationStateProvider authProvider)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _authProvider = authProvider;
        }

        public async Task<Tuple<int, string>> SaveApplicationUserNewRole(ApplicationUser inputModel, string role)
        {
            try
            {
                var app_role = _context.Roles.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Equals(role.ToLower()));
                if (app_role == null)
                {
                    return new Tuple<int, string>(2, "Error processing data");
                }
                var is_in_role = await _userManager.IsInRoleAsync(inputModel, role);
                if (!is_in_role)
                {
                    var roles = _context.UserRoles.Where(x => x.UserId == inputModel.Id).ToList();
                    if (roles.Any())
                    {
                        _context.UserRoles.RemoveRange(roles);
                        //var rr_result = await _userManager.RemoveFromRolesAsync(user, roles);

                    }
                    _context.UserRoles.Add(new() { RoleId = app_role.Id, UserId = inputModel.Id });
                    _context.SaveChanges();
                }
                return new Tuple<int, string>(0, "Operation performed successfully");
            }
            catch (Exception)
            {
                //await ProcessErrorLogAsync(ex);
                return new Tuple<int, string>(2, "Error processing data");
            }
        }


    }
}
