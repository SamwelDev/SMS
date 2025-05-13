namespace ComnetBillingApp.Services.Com
{
	public interface IEmailConfiguration
	{
		string SmtpServer { get; }
		int SmtpPort { get; }
		string SmtpUsername { get; set; }
		string SmtpPassword { get; set; }

		string PopServer { get; }
		int PopPort { get; }
		string PopUsername { get; }
		string PopPassword { get; }

		string SenderName { get; }
		string SenderAddress { get; }
	}

	public class EmailConfiguration : IEmailConfiguration
	{
		public string SmtpServer { get; set; } = string.Empty;
		public int SmtpPort { get; set; }
		public string SmtpUsername { get; set; } = string.Empty;
		public string SmtpPassword { get; set; } = string.Empty;

		public string PopServer { get; set; } = string.Empty;
		public int PopPort { get; set; }
		public string PopUsername { get; set; } = string.Empty;
		public string PopPassword { get; set; } = string.Empty;

		public string SenderName { get; set; } = string.Empty;
		public string SenderAddress { get; set; } = string.Empty;
	}
}
