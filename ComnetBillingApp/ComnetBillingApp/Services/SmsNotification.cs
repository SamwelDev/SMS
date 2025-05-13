namespace ComnetBillingApp.Services
{
    public class SmsNotification
    {
        private readonly HttpClient _httpClient;
        private readonly string _serverKey;
        private readonly string _senderId;

        public SmsNotification(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _serverKey = configuration["FCM:ServerKey"];
            _senderId = configuration["FCM:SenderId"];

            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={_serverKey}");
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Sender", $"id={_senderId}");
        }

        public async Task<string> SendNotification(object message)
        {
            var response = await _httpClient.PostAsJsonAsync("https://fcm.googleapis.com/fcm/send", message);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
