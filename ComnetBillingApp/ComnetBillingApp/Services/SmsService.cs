using Twilio.Types;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace ComnetBillingApp.Services
{
    public class SmsService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _fromPhone;

        public SmsService(string accountSid, string authToken, string fromPhone)
        {
            _accountSid = accountSid;
            _authToken = authToken;
            _fromPhone = fromPhone;

            TwilioClient.Init(_accountSid, _authToken);
        }

        public void SendSms(string to, string message)
        {
            var msg = MessageResource.Create(new CreateMessageOptions(new PhoneNumber(to))
            {
                From = new PhoneNumber(_fromPhone),
                Body = message
            });
        }
    }
}
