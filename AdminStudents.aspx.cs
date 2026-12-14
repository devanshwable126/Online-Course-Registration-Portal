using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class AdminStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("AdminLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStudents();
            }
        }

        private void LoadStudents()
        {
            LoadStudents(
                txtSearchName.Text.Trim(),
                txtSearchEmail.Text.Trim());
        }

        private void LoadStudents(
            string nameSearch,
            string emailSearch)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        StudentID,
                        FullName,
                        Email,
                        Phone,
                        RegistrationDate
                    FROM Students
                    WHERE
                    (
                        @NameSearch = ''
                        OR FullName LIKE '%' + @NameSearch + '%'
                    )
                    AND
                    (
                        @EmailSearch = ''
                        OR Email LIKE '%' + @EmailSearch + '%'
                    )
                    ORDER BY StudentID";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@NameSearch",
                        nameSearch);

                    cmd.Parameters.AddWithValue(
                        "@EmailSearch",
                        emailSearch);

                    using (SqlDataAdapter da =
                           new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        gvStudents.DataSource = dt;
                        gvStudents.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text =
                                "No students found matching your search.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Blue;
                        }
                        else
                        {
                            lblMessage.Text =
                                "Students found: " +
                                dt.Rows.Count.ToString();

                            lblMessage.ForeColor =
                                System.Drawing.Color.Green;
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            LoadStudents(
                txtSearchName.Text.Trim(),
                txtSearchEmail.Text.Trim());
        }

        protected void btnClearSearch_Click(
            object sender,
            EventArgs e)
        {
            txtSearchName.Text = "";
            txtSearchEmail.Text = "";

            LoadStudents("", "");
        }
    }
}