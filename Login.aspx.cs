using System;
using System.Configuration;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT StudentID, FullName
                                 FROM Students
                                 WHERE Email = @Email
                                 AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Email",
                        txtEmail.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        txtPassword.Text);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["StudentID"] =
                                reader["StudentID"].ToString();

                            Session["StudentName"] =
                                reader["FullName"].ToString();

                            Response.Redirect("Courses.aspx");
                        }
                        else
                        {
                            lblMessage.Text =
                                "Invalid email or password.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Red;
                        }
                    }
                }
            }
        }
    }
}