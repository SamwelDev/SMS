
using ComnetBillingApp.Data;
using ComnetBillingApp.Services.Com;
using ComnetBillingApp.Shared.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Text.Encodings.Web;
using System.Text;
using System.Text.RegularExpressions;

namespace ComnetBillingApp.Services
{
	public class HelperService
	{
		private readonly ApplicationDbContext _context;
		private readonly IConfiguration _configuration;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly AuthenticationStateProvider _authProvider;
		private readonly EmailSender _emailSender;

		public HelperService(ApplicationDbContext context, IConfiguration configuration, UserManager<ApplicationUser> userManager, AuthenticationStateProvider authProvider, EmailSender emailSender)
		{
			_context = context;
			_configuration = configuration;
			_userManager = userManager;
			_authProvider = authProvider;
			_emailSender = emailSender;
		}

		public string? GetUserRole(string userId)
		{
			try
			{
				var role = _context.UserRoles!.FirstOrDefault(x => x.UserId == userId);
				if (role == null)
				{
					return "string.Empty";
				}
				return _context.Roles.FirstOrDefault(x => x.Id == role.RoleId)?.Name;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public string? GetUserUsername(string userId)
		{
			try
			{
				var username = _context.ApplicationUsers!.FirstOrDefault(x => x.Id == userId);
				if (username == null)
				{
					return "string.Empty";
				}
				return _context.ApplicationUsers.FirstOrDefault(x => x.Id == username.Id)?.UserName;
			}
			catch (Exception)
			{
				throw;
			}
		}


		public AccessLevel GetUserAccessLevel(string userId)
		{
			try
			{
				return _context.ApplicationUsers!.Include(x => x.AccessLevel).FirstOrDefault(x => x.Id == userId)?.AccessLevel ?? new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		public List<AccessLevel> GetAccessLevels()
		{
			return _context.AccessLevels!.ToList();
		}

		public bool IsValidMobileNumber(string number)
		{
			try
			{
				List<string> valid_prefix = new() { "6", "7" };
				List<int> valid_length = new() { 9, 10, 12, 13 };

				if (!valid_length.Contains(number.Length)
					|| (number.Length == 9 && !valid_prefix.Contains(number.Substring(0, 1)))
					|| (number.Length == 10 && (!number.StartsWith("0") || !valid_prefix.Contains(number.Substring(1, 1))))
					|| (number.Length == 12 && (!number.StartsWith("255") || !valid_prefix.Contains(number.Substring(3, 1))))
					|| (number.Length == 13 && (!number.StartsWith("+255") || !valid_prefix.Contains(number.Substring(4, 1)))))
				{
					return false;
				}

				return true;
			}
			catch (Exception)
			{
				//Task.Run(() => _errorLog.SaveErrorLog(1, 1, ex.Message, ex.InnerException.Message, DateTime.Now, null));
				return false;
			}
		}

		public bool IsValidEmailAddress(string emailaddress)
		{
			try
			{
				MailAddress m = new MailAddress(emailaddress);

				return true;
			}
			catch (FormatException)
			{
				return false;
			}
		}

		private async Task ProcessErrorLogAsync(Exception ex, int? userId = null)
		{
			if (userId == null)
			{
				var result = await _authProvider.GetAuthenticationStateAsync();
				var user = result.User;
				int.TryParse(user.Claims.FirstOrDefault(x => x.Type == "EmployeeId")?.Value, out int employeeId);
				//ErrorLog errorLog = new() { ApplicationUserId = employeeId, Message = ex.Message, Description = $"{ex.InnerException} [{ex.StackTrace}]", ErrorDateTime = DateTime.Now, ErrorSourceId = 1, ErrorTypeId = 1 };
				//_logContext.ErrorLogs.Add(errorLog);
			}
			else
			{

			}
		}

		public async Task<Tuple<int, string>> ChangeUserPassword(ApplicationUser user, string oldPassword, string newPassword)
		{
			try
			{
				var theUser = await _userManager.FindByIdAsync(user.Id);
				if (theUser != null)
				{
					var changePasswordResult = await _userManager.ChangePasswordAsync(theUser, oldPassword, newPassword);
					if (!changePasswordResult.Succeeded)
					{
						return new Tuple<int, string>(1, "Could not process the operation");
					}
					return new Tuple<int, string>(0, "Operation performed successfully");
				}
				return new Tuple<int, string>(1, "Could not process the operation");
			}
			catch (Exception ex)
			{
				await ProcessErrorLogAsync(ex);
				return new Tuple<int, string>(2, "Error processing data" + ex.Message);
			}
		}

		public async Task<Tuple<int, string>> ResetUserPassword(ApplicationUser inputModel, string link)
		{
			try
			{
				var code = Task.Run(() => _userManager.GeneratePasswordResetTokenAsync(inputModel)).Result;
				code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
				var callbackUrl = link + "/Identity/Account/ResetPassword?code=" + code;
				if (!string.IsNullOrEmpty(inputModel.Email))
				{
					List<EmailAddress> emails = new()
					{
						new() { Address = inputModel.Email, Name = inputModel.FirstName + " " + inputModel.LastName ?? "User" }
					};
					var emailresult = _emailSender.SendPasswordResetEmail(emails, $"Dear {inputModel.FirstName + " " + inputModel.LastName}, click <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>here</a> to reset your password");
					if (emailresult == 0)
					{
						return new Tuple<int, string>(0, "Operation performed successfully");
					}
					return new Tuple<int, string>(emailresult, "Something went wrong reseting password");
				}
				return new Tuple<int, string>(1, "Something went wrong reseting password");
			}
			catch (Exception ex)
			{
				await ProcessErrorLogAsync(ex);
				return new Tuple<int, string>(2, "Error processing data");
			}
		}

		public string GetRandomPassword(int length = 8)
		{
			Random random = new Random();
			string pattern = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_-=+";
			string password = "";
			for (int i = 0; i < length; i++)
			{
				int x = random.Next(pattern.Length);
				password += pattern[x];
				Console.Write(password);
			}

			if (IsValidPassword(password))
			{
				return password;
			}
			else
			{
				return GetRandomPassword(length);
			}
		}

		private bool IsValidPassword(string password)
		{
			var hasNumber = new Regex(@"[0-9]+");
			var hasUpperChar = new Regex(@"[A-Z]+");
			var hasLowerChar = new Regex(@"[a-z]+");
			var hasMinimum8Chars = new Regex(@".{8,}");
			var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

			var isValidated = hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasLowerChar.IsMatch(password) && hasMinimum8Chars.IsMatch(password) && hasSymbols.IsMatch(password);
			return isValidated;
		}

		public string GetRgbaColorFromName(string name, decimal alpha) => name switch
		{
			"silver" => $"rgba(192,192,192,{alpha})",
			"gray" => $"rgba(128,128,128,{alpha})",
			"black" => $"rgba(0,0,0,{alpha})",
			"red" => $"rgba(255,0,0,{alpha})",
			"marron" => $"rgba(128,0,0,{alpha})",
			"yellow" => $"rgba(255,255,0,{alpha})",
			"olive" => $"rgba(128,128,0,{alpha})",
			"lime" => $"rgba(0,255,0,{alpha})",
			"green" => $"rgba(0,128,0,{alpha})",
			"aqua" => $"rgba(0,255,255,{alpha})",
			"teal" => $"rgba(0,128,128,{alpha})",
			"blue" => $"rgba(0,0,255,{alpha})",
			"navy" => $"rgba(0,0,128,{alpha})",
			"fuchsia" => $"rgba(255,0,255,{alpha})",
			"purple" => $"rgba(128,0,128,{alpha})",
			_ => $"rgba(ff,ff,ff,{alpha})"
		};
	}
}
