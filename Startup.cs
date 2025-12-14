using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Owin;
using System.Web.Http;

[assembly: OwinStartup(typeof(SignalRProject.Startup))]

namespace SignalRProject
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Configure OAuth Bearer Authentication for SignalR
            // The CustomOAuthBearerAuthenticationProvider will extract JWT from cache using OTP
            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions
            {
                Provider = new CustomOAuthBearerAuthenticationProvider()
            });

            // Configure SignalR with HubConfiguration
            var hubConfiguration = new HubConfiguration
            {
                EnableJavaScriptProxies = true,
                EnableDetailedErrors = true
            };
            app.MapSignalR("/signalr", hubConfiguration);
        }
    }
}

