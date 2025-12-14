using System;
using System.Web.UI;

namespace SignalRProject
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("Client/index.html");
        }
    }
}

