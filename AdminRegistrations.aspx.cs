using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class AdminRegistrations : System.Web.UI.Page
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
                LoadRegistrations();
            }
        }

        private void LoadRegistrations()
        {
            LoadRegistrations(
                txtSearchStudent.Text.Trim(),
                txtSearchCourse.Text.Trim(),
                txtSearchEmail.Text.Trim());
        }

        private void LoadRegistrations(
            string studentSearch,
            string courseSearch,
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
                        r.RegistrationID,
                        s.FullName AS StudentName,
                        s.Email,
                        c.CourseName,
                        c.Instructor,
                        r.RegistrationDate
                    FROM Registrations r

                    INNER JOIN Students s
                        ON r.StudentID = s.StudentID

                    INNER JOIN Courses c
                        ON r.CourseID = c.CourseID

                    WHERE
                    (
                        @StudentSearch = ''
                        OR s.FullName LIKE '%' + @StudentSearch + '%'
                    )
                    AND
                    (
                        @CourseSearch = ''
                        OR c.CourseName LIKE '%' + @CourseSearch + '%'
                    )
                    AND
                    (
                        @EmailSearch = ''
                        OR s.Email LIKE '%' + @EmailSearch + '%'
                    )

                    ORDER BY
                        r.RegistrationDate DESC";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@StudentSearch",
                        studentSearch);

                    cmd.Parameters.AddWithValue(
                        "@CourseSearch",
                        courseSearch);

                    cmd.Parameters.AddWithValue(
                        "@EmailSearch",
                        emailSearch);

                    using (SqlDataAdapter da =
                           new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        gvRegistrations.DataSource = dt;
                        gvRegistrations.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text =
                                "No registrations found matching your search.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Blue;
                        }
                        else
                        {
                            lblMessage.Text =
                                "Registrations found: " +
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
            LoadRegistrations(
                txtSearchStudent.Text.Trim(),
                txtSearchCourse.Text.Trim(),
                txtSearchEmail.Text.Trim());
        }

        protected void btnClearSearch_Click(
            object sender,
            EventArgs e)
        {
            txtSearchStudent.Text = "";
            txtSearchCourse.Text = "";
            txtSearchEmail.Text = "";

            LoadRegistrations("", "", "");
        }
    }
}