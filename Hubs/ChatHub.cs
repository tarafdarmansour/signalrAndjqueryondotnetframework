using Microsoft.AspNet.SignalR;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SignalRProject.Hubs
{
    public class ChatHub : Hub
    {
        public override Task OnConnected()
        {
            ClaimsIdentity identity = null;
            if (Context.User != null)
            {
                identity = Context.User.Identity as ClaimsIdentity;
            }
            
            var username = "Unknown";
            if (identity != null)
            {
                var claim = identity.FindFirst("username");
                if (claim != null)
                {
                    username = claim.Value;
                }
            }
            
            Clients.All.userConnected(username);
            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            ClaimsIdentity identity = null;
            if (Context.User != null)
            {
                identity = Context.User.Identity as ClaimsIdentity;
            }
            
            var username = "Unknown";
            if (identity != null)
            {
                var claim = identity.FindFirst("username");
                if (claim != null)
                {
                    username = claim.Value;
                }
            }
            
            Clients.All.userDisconnected(username);
            return base.OnDisconnected(stopCalled);
        }

        public void SendMessage(string message)
        {
            ClaimsIdentity identity = null;
            if (Context.User != null)
            {
                identity = Context.User.Identity as ClaimsIdentity;
            }
            
            var username = "Unknown";
            if (identity != null)
            {
                var claim = identity.FindFirst("username");
                if (claim != null)
                {
                    username = claim.Value;
                }
            }
            
            Clients.All.broadcastMessage(username, message);
        }
    }
}

