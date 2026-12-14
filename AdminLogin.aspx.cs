using System;
using System.Configuration;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class AdminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAdminLogin_Click(
            object sender,
            EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AdminID, Username
                    FROM Admins
                    WHERE Username = @Username
                    AND Password = @Password";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Username",
                        txtUsername.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        txtPassword.Text);

                    con.Open();

                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["AdminID"] =
                                reader["AdminID"].ToString();

                            Session["AdminUsername"] =
                                reader["Username"].ToString();

                            Response.Redirect(
                                "AdminDashboard.aspx");
                        }
                        else
                        {
                            lblMessage.Text =
                                "Invalid admin username or password.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Red;
                        }
                    }
                }
            }
        }
    }
}