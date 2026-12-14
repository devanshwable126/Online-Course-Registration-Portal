using System;
using System.Configuration;
using System.Data.SqlClient;

namespace OnlineCourseRegistration
{
    public partial class AdminDashboard : System.Web.UI.Page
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
                lblAdminUsername.Text =
                    Session["AdminUsername"].ToString();

                LoadStatistics();
            }
        }

        private void LoadStatistics()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                // Total Students
                string studentQuery =
                    "SELECT COUNT(*) FROM Students";

                using (SqlCommand cmd =
                       new SqlCommand(studentQuery, con))
                {
                    lblTotalStudents.Text =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        ).ToString();
                }

                // Total Courses
                string courseQuery =
                    "SELECT COUNT(*) FROM Courses";

                using (SqlCommand cmd =
                       new SqlCommand(courseQuery, con))
                {
                    lblTotalCourses.Text =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        ).ToString();
                }

                // Total Registrations
                string registrationQuery =
                    "SELECT COUNT(*) FROM Registrations";

                using (SqlCommand cmd =
                       new SqlCommand(
                           registrationQuery,
                           con))
                {
                    lblTotalRegistrations.Text =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        ).ToString();
                }

                // Available Seats
                string seatsQuery =
                    "SELECT ISNULL(SUM(AvailableSeats), 0) FROM Courses";

                using (SqlCommand cmd =
                       new SqlCommand(seatsQuery, con))
                {
                    lblAvailableSeats.Text =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        ).ToString();
                }
            }
        }
    }
}