using System;
using System.Web;
using System.Web.Http;

namespace SignalRProject
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Configure Web API
            GlobalConfiguration.Configure(httpConfig => 
            {
                httpConfig.MapHttpAttributeRoutes();
                httpConfig.Routes.MapHttpRoute(
                    name: "DefaultApi",
                    routeTemplate: "api/{controller}/{id}",
                    defaults: new { id = RouteParameter.Optional }
                );
            });
            
            // OWIN Startup will be called automatically
        }
    }
}

