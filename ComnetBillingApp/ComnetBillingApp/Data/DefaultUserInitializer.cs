using Microsoft.AspNetCore.Identity;

namespace ComnetBillingApp.Data
{
    public class DefaultUserInitializer
	{
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DefaultUserInitializer(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task CreateDefaultUserAsync()
        {
            if (_userManager == null)
            {
                throw new InvalidOperationException("UserManager is not initialized.");
            }
            if (_userManager.Users.Any()) { return; }

            string superRole = "Super Admin";
            string adminRole = "Administrator";
            string mngrRole = "Manager";
            string accountRole = "Financial Controller";
            string technicalRole = "Technician";
            string customerRole = "Customer Care";
            string engineerRole = "Chief Engineer";

            var roleExists = await _roleManager.RoleExistsAsync(superRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = superRole });
            }

            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = adminRole });
            }

            roleExists = await _roleManager.RoleExistsAsync(mngrRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = mngrRole });
            }

            roleExists = await _roleManager.RoleExistsAsync(accountRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = accountRole });
            }

            roleExists = await _roleManager.RoleExistsAsync(technicalRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = technicalRole });
            }

            roleExists = await _roleManager.RoleExistsAsync(customerRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = customerRole });
            }
            roleExists = await _roleManager.RoleExistsAsync(engineerRole);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = engineerRole });
            }

            await SaveUser("sadmin@engo.co.tz", "255777000001", "Super", "S", "Admin", "User@1234", "person.png", superRole, 1, 4);
            await SaveUser("admin@engo.co.tz", "2557775558000", "System", "A", "Admin", "User@1234", "person.png", adminRole, 1, 2);
            await SaveUser("manager@engo.co.tz", "255777000003", "System", "M", "Manager", "User@1234", "person.png", mngrRole, 2, 2);
            await SaveUser("financialc@engo.co.tz", "255777000004", "Account", "A", "Person", "User@1234", "person.png", accountRole, 2, 1);
            await SaveUser("technician@engo.co.tz", "255777000005", "Technical", "T", "Technical", "User@1234", "person.png", technicalRole, 4, 1);
            await SaveUser("chief@engo.co.tz", "255777000005", "Engineer", "E", "Engineer", "User@1234", "person.png", engineerRole, 2, 2);
            await SaveUser("customercare@engo.co.tz", "255777000005", "Customer", "C", "Customer", "User@1234", "person.png", customerRole, 3, 2);


        }

        private async Task SaveUser(string email, string phone, string fname, string? mname, string lname, string password, string picture, string role, int accessLevelId, int zoneId)
        {
            var theuser = await _userManager.FindByEmailAsync(email);
            if (theuser == null)
            {
                string path = Environment.CurrentDirectory + @"\wwwroot\Assets\" + picture;
                var imageBytes = await File.ReadAllBytesAsync(path);
                ApplicationUser user = new()
                {
                    UserName = email,
                    Email = email,
                    PhoneNumber = phone,
                    FirstName = fname,
                    MiddleName = mname,
                    LastName = lname,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    Photo = imageBytes,
                    AccessLevelId = accessLevelId,
                    ZoneId = zoneId
                };

                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    // Add user to role
                    await _userManager.AddToRoleAsync(user, role);
                }
            }

        }
}    }
