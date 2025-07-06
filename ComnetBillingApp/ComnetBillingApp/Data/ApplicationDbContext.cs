using ComnetBillingApp.Services.Com;
using ComnetBillingApp.Shared.Models;
using ComnetBillingApp.Shared.Models.Complaints;
using ComnetBillingApp.Shared.Models.Installation;
using ComnetBillingApp.Shared.Models.Logs;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ComnetBillingApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        #region [DbSets]
        //Folder : Customers
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerType> CustomerTypes { get; set; }
        public DbSet<CustomerSite> CustomersSiteS { get; set; }

        //Folder :: Logs
        public DbSet<LogType> AppLogTypes { get; set; }
        public DbSet<SignInLog> SignInLogs { get; set; }
        public DbSet<Log> AppLogs { get; set; }
        public DbSet<AppLog> Logs { get; set; }
        public DbSet<AppLogType> LogTypes { get; set; }

        //Folder : Complaints
        public DbSet<ComplaintStatus> ComplaintStatuses { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        //Folder ::Installation
        // public DbSet<Assignmentschedule> Assignmentschedules { get; set; }
        // public DbSet<InstallationEquipment> InstallationEquipments { get; set; }
        // public DbSet<InstallationTeam> InstallationTeams { get; set; }
        // public DbSet<InstallationRole> InstallationRoles { get; set; }
        public DbSet<InstallationStatus> InstallationStatuses { get; set; }
        public DbSet<InvoicingSystemMode> InvoicingSystemModes { get; set; }
        public DbSet<Location> Locations { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        //   public DbSet<ScheduleTeam> ScheduleTeams { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<StaffTitle> StaffTitles { get; set; }
        //Folder : Sites
        public DbSet<Site> Sites { get; set; }
        public DbSet<SiteStatus> SiteStatuses { get; set; }
        public DbSet<SurveyStatus> SurveyStatuses { get; set; }

        //Folder : Staffs
        public DbSet<TechnicianStatus> TechnicianStatuses { get; set; }
        public DbSet<TechnicianTitle> TechnicianTitles { get; set; }
        public DbSet<LoginStatus> LoginStatuses { get; set; }
        public DbSet<TechnicalDetail> TechnicalDetails { get; set; }

        //Folder : User
        public DbSet<UserStatus> UserStatuses { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<AccessLevel> AccessLevels { get; set; }
        public DbSet<AccountingDetail> AccountingDetails { get; set; }
        public DbSet<ApplicationAction> ApplicationActions { get; set; }
        public DbSet<ApplicationPermission> ApplicationPermissions { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        //Folder : Invoices
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<PaymentStatus> PaymentStatuses { get; set; }
        public DbSet<PaymentMode> PaymentModes { get; set; }
        public DbSet<PaymentTerm> PaymentTerms { get; set; }

        //Folder : Devices
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceType> DeviceTypes { get; set; }
        #endregion



        protected override void OnModelCreating(ModelBuilder builder)
        {
            foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }
            base.OnModelCreating(builder);
           
            builder.Entity<ApplicationAction>().HasIndex(e => e.Name).IsUnique(true);
            builder.Entity<AccessLevel>().Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Entity<AccessLevel>().HasIndex(x => x.Name).IsUnique();
            builder.Entity<AccessLevel>().Property(x => x.Description).HasMaxLength(1024);
            builder.Entity<AccessLevel>().HasData(
                new { Id = 1, Name = "Generic" },
                new { Id = 2, Name = "Office" },
                new { Id = 3, Name = "Desk" },
                new { Id = 4, Name = "Site" }
                );

            builder.Entity<ApplicationAction>().Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Entity<ApplicationAction>().HasIndex(x => x.Name).IsUnique();
            builder.Entity<AccessLevel>().Property(x => x.Description).HasMaxLength(1024);
            builder.Entity<ApplicationAction>().HasData(
                new { Id = 1, Name = "Can Create Staff" },
                new { Id = 2, Name = "Can View Staff" },
                new { Id = 3, Name = "Can Manage Staff" },
                new { Id = 4, Name = "Can Create  Site" },
                new { Id = 5, Name = "Can Manage Site" },
                new { Id = 6, Name = "Can View Site" },
                new { Id = 7, Name = "Can Create Customer" },
                new { Id = 8, Name = "Can View Customer" },
                new { Id = 9, Name = "Can Manage Customer" },
                new { Id = 10, Name = "Can Create Schedule" },
                new { Id = 11, Name = "Can View Schedule" },
                new { Id = 12, Name = "Can Manage Schedule" },
                new { Id = 13, Name = "Can Create Bill" },
                new { Id = 14, Name = "Can Create Technical Detail" },
                new { Id = 15, Name = "Can View Report" },
                new { Id = 16, Name = "Can Administer System" }
                );

         
            builder.Entity<CustomerType>().HasData(
             new { Id = 1, Name = "Corporate" },
             new { Id = 2, Name = "HomeUser" },
             new { Id = 3, Name = "Office" },
             new { Id = 4, Name = "Government" }
             );
            

         builder.Entity<DeviceType>().HasData(
          new { Id = 1, Name = "Fiber" },
          new { Id = 2, Name = "Satelite Dish" },
          new { Id = 3, Name = "Router" },
          new { Id = 4, Name = "Switch" },
          new { Id = 5, Name = "Access Point" },
          new { Id = 6, Name = "Hub" },
         new { Id = 7, Name = "Firewall" },
         new { Id = 8, Name = "VPN Gateway" },
         new { Id = 9, Name = "Security Appliances" },
         new { Id = 10, Name = "Network Interface Card" },
         new { Id = 11, Name = "PoE Devices" },
         new { Id = 12, Name = "Load Balance" }
          );



            builder.Entity<PaymentMode>().HasData(
            new { Id = 1, Name = "Cash" },
            new { Id = 2, Name = "Cheque" },
            new { Id = 3, Name = "TTY" },
            new { Id = 4, Name = "CreditCard" },
            new { Id = 5, Name ="Mobile"},
            new { Id = 6, Name ="Bank Transfer"},
            new { Id = 7, Name ="Bank Deposit"}
            );

            builder.Entity<StaffTitle>().HasData(
           new { Id = 1, Name = "Technician" },
           new { Id = 2, Name = "Financial Controller" },
           new { Id = 3, Name = "Manager" },
           new { Id = 4,  Name = "Chief Engineer"}
           );

            builder.Entity<SurveyStatus>().HasData(
              new { Id = 1, Name = "New" },
              new { Id = 2, Name = "Pending" },
              new { Id = 3, Name = "In Progress" },
              new { Id = 4, Name = "Completed" },
              new { Id = 5, Name = "Overdued" },
              new { Id = 6,Name ="Cancelled"}
              );

            builder.Entity<PaymentTerm>().HasData(
           new { Id = 1, Name = "1 month" },
           new { Id = 2, Name = "2 months" },
           new { Id = 3, Name = "3 months" },
           new { Id = 4, Name = "4 months" },
           new { Id = 5, Name = "5 months" },
           new { Id = 6, Name = "6 months" },
           new { Id = 7, Name = "7 months" },
           new { Id = 8, Name = "8 months" },
           new { Id = 9, Name = "9 months" },
           new { Id = 10, Name = "10 months" },
           new { Id = 11, Name = "11 months" },
           new { Id = 12, Name = "12 months" }
           );

            builder.Entity<InvoicingSystemMode>().HasData(
           new { Id = 1, Name = "Prepaid" },
           new { Id = 2, Name = "PostPaid" }
           );

            builder.Entity<SiteStatus>().HasData(
                new {Id = 1, Name ="Pending"},
                new {Id = 2, Name ="Approved"},
                new {Id = 3, Name ="Rejected"},
                new {Id = 4, Name ="RequiredRevision"}
                );
            builder.Entity<TechnicianStatus>().HasData(
                new {Id = 1, Name ="Assigned"},
                new {Id = 2, Name = "Not Assigned"},
                new {Id = 3, Name ="Overdue"},
                new {Id = 4,Name ="In Progress"},
                new {Id = 5, Name ="Cancelled"}
                );
            builder.Entity<TechnicianTitle>().HasData(
           new { Id = 1, Name = "Transmission Engineer" },
           new { Id = 2, Name = "Transmission Technician" },
           new { Id = 3, Name = "Access Network Engineer" },
           new { Id = 4, Name = "Access Network Technician" }
           );

            builder.Entity<Zone>().HasData(
             new { Id = 1, Name = "Zanzibar" },
             new { Id = 2, Name = "Mainland" },
             new { Id = 3, Name = "Pemba" }

             );
         
            builder.Entity<Location>().HasData(
             new { Id = 1, Name = "Unguja", ZoneId = 1 },
               new { Id = 2, Name = "Pemba", ZoneId = 1 },
               new { Id = 3, Name = "Dar-es-salaam", ZoneId = 2 },
               new { Id = 4, Name = "Dodoma", ZoneId = 2 },
               new { Id = 5, Name = "Tanga", ZoneId = 2 },
               new { Id = 6, Name = "Mwanza", ZoneId = 2 },
               new { Id = 7, Name = "Arusha", ZoneId = 2 },
               new { Id = 8, Name = "Pwani", ZoneId = 2 },
               new { Id = 9, Name = "Geita", ZoneId = 2 },
               new { Id = 10, Name = "Iringa", ZoneId = 2 },
               new { Id = 11, Name = "Kagera", ZoneId = 2 },
               new { Id = 12, Name = "Katavi", ZoneId = 2 },
               new { Id = 13, Name = "Kigoma", ZoneId = 2 },
               new { Id = 14, Name = "Kilimanjaro", ZoneId = 2 },
               new { Id = 15, Name = "Lindi", ZoneId = 2 },
               new { Id = 16, Name = "Manyara", ZoneId = 2 },
               new { Id = 17, Name = "Mara", ZoneId = 2 },
               new { Id = 18, Name = "Mbeya", ZoneId = 2 },
               new { Id = 19, Name = "Morogoro", ZoneId = 2 },
               new { Id = 20, Name = "Mtwara", ZoneId = 2 },
               new { Id = 21, Name = "Njombe", ZoneId = 2 },
               new { Id = 22, Name = "Rukwa", ZoneId = 2 },
               new { Id = 23, Name = "Ruvuma", ZoneId = 2 },
               new { Id = 24, Name = "Shinyanga", ZoneId = 2 },
               new { Id = 25, Name = "Simiyu", ZoneId = 2 },
               new { Id = 26, Name = "Singida", ZoneId = 2 },
               new { Id = 27, Name = "Songwe", ZoneId = 2 },
               new { Id = 28, Name = "Tabora", ZoneId = 2 }
               );

            builder.Entity<UserStatus>().HasData(
                new { Id = 1, Name = "Pending" },
                new { Id = 2, Name = "Active" },
                new { Id = 3, Name = "Suspended" },
                new { Id = 4, Name = "Locked" },
                new { Id = 5, Name = "Inactive" }
            );
            builder.Entity<InstallationRole>().HasData(
                new { Id = 1, Name = "Team Leader" },
                new { Id = 2, Name = "Equipemnt Operator" },
                new { Id = 3, Name = "Safety Officer" },
                new { Id = 4, Name = "Trainee" },
                new { Id = 5, Name = "Fiber Specialist" },
                new { Id = 6,Name="Assistant"}

                );

            builder.Entity<InstallationStatus>().HasData(
            new { Id = 1, Name = "Pending" },
            new { Id = 2, Name = "In Progress" },
            new { Id = 3, Name = "Completed" },
            new { Id = 4, Name = "Failed" },
            new {Id =5,Name="Scheduled"},
            new { Id = 6, Name = "RequireFollowUp" }

            );

            builder.Entity<ComplaintStatus>().HasData(
            new { Id = 1, Name = "Pending" },
            new { Id = 2, Name = "In Progress" },
            new { Id = 3, Name = "Escalated" },
            new { Id = 4, Name = "Resolved" },
            new { Id = 5, Name = "Closed" }

            );



           
            builder.Entity<Service>().HasData(
           new { Id = 1, Name = "Landline Service", Price = 200000m },
           new { Id = 2, Name = "Fiber Internet Service", Price = 500000m },
           new { Id = 3, Name = "Broadband Service", Price = 30000m },
           new { Id = 4, Name = "IP Phone Service", Price = 300000m }
             );
            builder.Entity<AppLogType>().Property(x => x.Name).IsRequired();
            builder.Entity<AppLogType>().HasData(
                new { Id = 1, Name = "appuser" },
                new { Id = 2, Name = "authentication" },
                new { Id = 3, Name = "others" },
                new { Id = 4, Name = "Management" }
            );

            builder.Entity<LoginStatus>().HasData(
              new { Id = 1, Name = "Inactive" },
              new { Id = 2, Name = "Active" },
              new { Id = 3, Name = "Idle" }
          );

            builder.Entity<LogType>().HasData(
               new { Id = 1, Name = "LoginSessions", Description = "system logs to log all the loggin sessions of a user" },
               new { Id = 2, Name = "UserActionLogs", Description = "system logs to log all sensitive actions in the system" },
               new { Id = 3, Name = "SecurityActionLogs", Description = "system logs to log all security based logs of the system" },
               new { Id = 4, Name = "OtherLogs", Description = "Asgnment of staff to activity" }
           );
        }

    }
}