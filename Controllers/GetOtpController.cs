using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.Http;

namespace SignalRProject.Controllers
{
    [RoutePrefix("api/getotp")]
    public class GetOtpController : ApiController
    {
        [HttpPost]
        [Route("")]
        public IHttpActionResult GetOtp([FromBody] OtpRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Token))
            {
                return BadRequest("Token is required");
            }

            // Generate GUID (OTP)
            var otp = Guid.NewGuid().ToString();

            // Get request information
            var httpRequest = HttpContext.Current.Request;
            var userAgent = httpRequest.UserAgent ?? string.Empty;
            var acceptLanguage = httpRequest.Headers["Accept-Language"] ?? string.Empty;
            var acceptEncoding = httpRequest.Headers["Accept-Encoding"] ?? string.Empty;
            var remoteIpAddress = httpRequest.UserHostAddress ?? string.Empty;

            // Create hash using OTP and request information
            var hashInput = string.Format("{0}|{1}|{2}|{3}|{4}", otp, userAgent, acceptLanguage, acceptEncoding, remoteIpAddress);
            var hash = ComputeHash(hashInput);

            // Store JWT in cache with hash as key (10 seconds expiration)
            var cache = HttpRuntime.Cache;
            cache.Insert(
                hash,
                request.Token,
                null,
                DateTime.Now.AddSeconds(10),
                Cache.NoSlidingExpiration
            );

            return Ok(new { otp = otp });
        }

        private string ComputeHash(string input)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }

    public class OtpRequest
    {
        public string Token { get; set; }
    }
}

