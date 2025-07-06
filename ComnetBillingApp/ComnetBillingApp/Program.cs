using ComnetBillingApp.Client.Pages;
using ComnetBillingApp.Components;
using ComnetBillingApp.Components.Account;
using ComnetBillingApp.Data;
using ComnetBillingApp.Services;
using ComnetBillingApp.Services.Com;
using ComnetBillingApp.Services.Hubs;
using ComnetBillingApp.Services.Notifications;
using ComnetBillingApp.Shared.Models;
using DinkToPdf.Contracts;
using DinkToPdf;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;

namespace ComnetBillingApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .AddInteractiveWebAssemblyComponents();

            builder.Services.AddSignalR();

            builder.Services.AddResponseCompression(opts =>
            {
                opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                    ["application/octet-stream"]);
            });

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<IdentityUserAccessor>();
            builder.Services.AddScoped<IdentityRedirectManager>();
            builder.Services.AddScoped<AuthenticationStateProvider, PersistingRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
                .AddIdentityCookies();
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString), ServiceLifetime.Transient);

            builder.Services.AddQuickGridEntityFrameworkAdapter();
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
            builder.Services.AddScoped<DefaultUserInitializer>();
            builder.Services.AddTransient<HelperService>();
            builder.Services.AddTransient<ServiceHelper>();
            builder.Services.AddScoped<UserPermissionStore>();
            builder.Services.AddTransient<CryptoManager>();
            builder.Services.AddScoped<SmsNotification>();
            builder.Services.AddSingleton<PdfService>();
            builder.Services.AddScoped<NotificationService>();
            //builder.Services.AddTransient<IEmailService, EmailService>();

            // builder.Services.AddTransient<EmailSender>();
            builder.Services.AddTransient<EmailSender>();
            builder.Services.AddTransient<AdministrationService>();
            builder.Services.AddScoped<SessionService>();
            builder.Services.AddSingleton<IConverter, SynchronizedConverter>(sp =>
                           new SynchronizedConverter(new PdfTools()));
            //notify by sms
            builder.Services.AddSingleton<SmsService>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var sid = config["Twilio:AccountSid"];
                var token = config["Twilio:AuthToken"];
                var from = config["Twilio:FromPhoneNumber"];

                return new SmsService(sid, token, from);
            });
            //builder.Services.AddSingleton<StaffSms>(sp =>
            //{
            //    var config = sp.GetRequiredService<IConfiguration>();
            //    var sid = config["Twilio:AccountSid"];
            //    var token = config["Twilio:AuthToken"];
            //    var from = config["Twilio:FromPhoneNumber"];

            //    return new StaffSms(sid, token, from);
            //});

            //Hub :: Hub
            builder.Services.AddSignalR();


            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();
            var app = builder.Build();

          

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error", createScopeForErrors: true);
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
                app.UseMigrationsEndPoint();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();


            //app.MapRazorHub
            app.MapHub<NotificationHub>("/notificationHub");
            app.MapHub<SurveyHub>("/surveyHub");
            app.MapHub<StaffHub>("/staffHub");
            app.MapHub<InstaallHub>("/instaallHub");
            app.MapHub<LoginHub>("/loginHub");
            app.MapHub<SiteHub>("/siteHub");
            //app.MapHub<SiteHub>("/siteHub");
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(typeof(ComnetBillingApp.Client._Imports).Assembly);

            // Add additional endpoints required by the Identity /Account Razor components.
            app.MapAdditionalIdentityEndpoints();

            app.Run();
        }
    }
}

