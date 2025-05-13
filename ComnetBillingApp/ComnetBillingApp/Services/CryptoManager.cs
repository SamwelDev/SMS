using Microsoft.AspNetCore.DataProtection;

namespace ComnetBillingApp.Services
{
    public class CryptoManager
    {
        private readonly IDataProtector _protector;

        public CryptoManager(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector(GetType().FullName ?? "");
        }

        public string Encrypt(string input)
        {
            return _protector.Protect(input);
        }

        public string Decrypt(string input)
        {
            return _protector.Unprotect(input);
        }
    }
}

