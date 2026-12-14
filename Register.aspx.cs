using System;
using System.Configuration;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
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
                string query = @"INSERT INTO Students
                                (FullName, Email, Password, Phone)
                                VALUES
                                (@FullName, @Email, @Password, @Phone)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FullName",
                        txtFullName.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        txtEmail.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        txtPassword.Text);

                    cmd.Parameters.AddWithValue(
                        "@Phone",
                        txtPhone.Text.Trim());

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();

                        lblMessage.Text =
                            "Registration successful!";

                        lblMessage.ForeColor =
                            System.Drawing.Color.Green;

                        txtFullName.Text = "";
                        txtEmail.Text = "";
                        txtPassword.Text = "";
                        txtPhone.Text = "";
                    }
                    catch (SqlException)
                    {
                        lblMessage.Text =
                            "Registration failed. Email may already be registered.";

                        lblMessage.ForeColor =
                            System.Drawing.Color.Red;
                    }
                }
            }
        }
    }
}