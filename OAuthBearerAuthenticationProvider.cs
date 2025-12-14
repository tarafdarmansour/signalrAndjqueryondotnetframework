using Microsoft.Owin.Security.OAuth;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.IdentityModel.Tokens;

namespace SignalRProject
{
    public class CustomOAuthBearerAuthenticationProvider : OAuthBearerAuthenticationProvider
    {
        public override Task RequestToken(OAuthRequestTokenContext context)
        {
            var request = context.Request;
            var queryString = request.Query;

            // Extract OTP from query string
            var otpValues = queryString.GetValues("otp");
            var otp = otpValues != null && otpValues.Count > 0 ? otpValues[0] : null;
            
            if (string.IsNullOrEmpty(otp))
            {
                return Task.FromResult<object>(null);
            }

            // Get request information (same as in GetOtpController)
            var userAgentValues = request.Headers.GetValues("User-Agent");
            var userAgent = userAgentValues != null && userAgentValues.Count > 0 ? userAgentValues[0] : string.Empty;
            
            var acceptLanguageValues = request.Headers.GetValues("Accept-Language");
            var acceptLanguage = acceptLanguageValues != null && acceptLanguageValues.Count > 0 ? acceptLanguageValues[0] : string.Empty;
            
            var acceptEncodingValues = request.Headers.GetValues("Accept-Encoding");
            var acceptEncoding = acceptEncodingValues != null && acceptEncodingValues.Count > 0 ? acceptEncodingValues[0] : string.Empty;
            
            // Get remote IP address from OWIN environment
            var remoteIpAddress = string.Empty;
            var owinContext = request.Environment;
            if (owinContext != null)
            {
                if (owinContext.ContainsKey("server.RemoteIpAddress"))
                {
                    var ipValue = owinContext["server.RemoteIpAddress"];
                    remoteIpAddress = ipValue != null ? ipValue.ToString() : string.Empty;
                }
                else if (owinContext.ContainsKey("owin.RequestScheme"))
                {
                    // Fallback: try to get from HttpContext if available
                    var httpContext = HttpContext.Current;
                    if (httpContext != null && httpContext.Request != null)
                    {
                        remoteIpAddress = httpContext.Request.UserHostAddress ?? string.Empty;
                    }
                }
            }
            
            if (string.IsNullOrEmpty(remoteIpAddress) && HttpContext.Current != null)
            {
                remoteIpAddress = HttpContext.Current.Request.UserHostAddress ?? string.Empty;
            }

            // Create hash using same method as GetOtpController
            var hashInput = string.Format("{0}|{1}|{2}|{3}|{4}", otp, userAgent, acceptLanguage, acceptEncoding, remoteIpAddress);
            var hash = ComputeHash(hashInput);

            // Try to get JWT from cache using hash as key
            var cache = HttpRuntime.Cache;
            var jwt = cache.Get(hash) as string;

            if (!string.IsNullOrEmpty(jwt))
            {
                // Validate JWT token and extract claims
                ClaimsIdentity identity = null;
                if (ValidateJwtToken(jwt, out identity))
                {
                    // Set the token in context
                    context.Token = jwt;
                    
                    // Set the identity in context for SignalR
                    if (identity != null)
                    {
                        context.OwinContext.Authentication.User = new ClaimsPrincipal(identity);
                    }

                    // Remove from cache after extraction
                    cache.Remove(hash);
                }
            }

            return Task.FromResult<object>(null);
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

        private bool ValidateJwtToken(string token, out ClaimsIdentity identity)
        {
            identity = null;
            try
            {
                var secret = ConfigurationManager.AppSettings["JwtSecret"];
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "SignalRProject",
                    ValidateAudience = true,
                    ValidAudience = "SignalRProject",
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
                identity = principal.Identity as ClaimsIdentity;
                return identity != null;
            }
            catch
            {
                return false;
            }
        }
    }
}

