namespace ComnetBillingApp.Services
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _HttpContext;

        public SessionService(IHttpContextAccessor httpContext)
        {
            _HttpContext = httpContext;
        }

        public List<string>? GetInfo()
        {
            var uAgent = _HttpContext?.HttpContext?.Request.Headers["User-Agent"];
            var uName = _HttpContext?.HttpContext?.User?.Identity?.Name;
            var uAdress = _HttpContext?.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            List<string>? result = new List<string> { uName, uAgent, uAdress };

            return result;
        }


        public List<string>? GetAgentShorName(string bAgent)
        {
            string browserName = "Unknown Browser";
            string os = "Unknown OS";
            string version = "Unknown Version";

            // Check for Microsoft Edge
            if (bAgent.Contains("Edg"))
            {
                browserName = "Microsoft Edge (Chromium-based)";
                version = bAgent.Substring(bAgent.IndexOf("Edg/") + 4).Split(' ')[0];
            }
            // Check for Google Chrome
            else if (bAgent.Contains("Chrome"))
            {
                browserName = "Google Chrome";
                version = bAgent.Substring(bAgent.IndexOf("Chrome/") + 7).Split(' ')[0];
            }
            // Check for Mozilla Firefox
            else if (bAgent.Contains("Firefox"))
            {
                browserName = "Mozilla Firefox";
                version = bAgent.Substring(bAgent.IndexOf("Firefox/") + 8).Split(' ')[0];
            }
            // Check for Apple Safari
            else if (bAgent.Contains("Safari") && !bAgent.Contains("Chrome"))
            {
                browserName = "Apple Safari";
                version = bAgent.Substring(bAgent.IndexOf("Version/") + 8).Split(' ')[0];
            }

            // Determine OS
            if (bAgent.Contains("Windows NT 10.0"))
            {
                os = "Windows 10";
            }
            else if (bAgent.Contains("Windows NT 11.0"))
            {
                os = "Windows 11";
            }
            else if (bAgent.Contains("Macintosh"))
            {
                os = "macOS";
            }
            else if (bAgent.Contains("Linux"))
            {
                os = "Linux";
            }
            else if (bAgent.Contains("Android"))
            {
                os = "Android";
            }
            else if (bAgent.Contains("iPhone") || bAgent.Contains("iPad"))
            {
                os = "iOS";
            }

            List<string>? result = new List<string> { browserName, os };

            return result;
            //  return $"Browser Name: {browserName}\nOperating System: {os}\nVersion: {version}";
        }


    }
}
