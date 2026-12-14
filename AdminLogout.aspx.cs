using System;

namespace OnlineCourseRegistration
{
    public partial class AdminLogout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Remove("AdminID");
            Session.Remove("AdminUsername");

            Response.Redirect("AdminLogin.aspx");
        }
    }
}