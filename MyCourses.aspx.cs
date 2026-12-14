using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace OnlineCourseRegistration
{
    public partial class MyCourses : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["StudentID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblStudentName.Text =
                    Session["StudentName"].ToString();

                LoadMyCourses();
            }
        }

        private void LoadMyCourses()
        {
            int studentID;

            if (!int.TryParse(
                Session["StudentID"].ToString(),
                out studentID))
            {
                lblMessage.Text =
                    "Invalid student session.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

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
                    SELECT
                        r.RegistrationID,
                        c.CourseName,
                        c.Description,
                        c.Duration,
                        c.Instructor,
                        r.RegistrationDate
                    FROM Registrations r
                    INNER JOIN Courses c
                        ON r.CourseID = c.CourseID
                    WHERE r.StudentID = @StudentID
                    ORDER BY r.RegistrationDate DESC";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@StudentID",
                        studentID);

                    using (SqlDataAdapter da =
                           new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            gvMyCourses.DataSource = null;
                            gvMyCourses.DataBind();

                            lblMessage.Text =
                                "You have not registered for any courses yet.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Blue;

                            return;
                        }

                        lblMessage.Text = "";

                        gvMyCourses.DataSource = dt;
                        gvMyCourses.DataBind();
                    }
                }
            }
        }

        protected void gvMyCourses_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelCourse")
            {
                return;
            }

            if (Session["StudentID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int studentID;
            int registrationID;

            if (!int.TryParse(
                Session["StudentID"].ToString(),
                out studentID))
            {
                lblMessage.Text =
                    "Invalid student session.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (!int.TryParse(
                e.CommandArgument.ToString(),
                out registrationID))
            {
                lblMessage.Text =
                    "Invalid registration.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                SqlTransaction transaction =
                    con.BeginTransaction();

                try
                {
                    // Get the course belonging to this student's registration
                    string getCourseQuery = @"
                        SELECT CourseID
                        FROM Registrations
                        WHERE RegistrationID = @RegistrationID
                        AND StudentID = @StudentID";

                    int courseID;

                    using (SqlCommand getCourseCmd =
                           new SqlCommand(
                               getCourseQuery,
                               con,
                               transaction))
                    {
                        getCourseCmd.Parameters.AddWithValue(
                            "@RegistrationID",
                            registrationID);

                        getCourseCmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        object result =
                            getCourseCmd.ExecuteScalar();

                        if (result == null)
                        {
                            transaction.Rollback();

                            lblMessage.Text =
                                "Registration not found or you are not authorized to cancel it.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Red;

                            return;
                        }

                        courseID =
                            Convert.ToInt32(result);
                    }

                    // Delete the student's registration
                    string deleteQuery = @"
                        DELETE FROM Registrations
                        WHERE RegistrationID = @RegistrationID
                        AND StudentID = @StudentID";

                    using (SqlCommand deleteCmd =
                           new SqlCommand(
                               deleteQuery,
                               con,
                               transaction))
                    {
                        deleteCmd.Parameters.AddWithValue(
                            "@RegistrationID",
                            registrationID);

                        deleteCmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        int rowsDeleted =
                            deleteCmd.ExecuteNonQuery();

                        if (rowsDeleted != 1)
                        {
                            transaction.Rollback();

                            lblMessage.Text =
                                "Course cancellation failed.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Red;

                            return;
                        }
                    }

                    // Restore one available seat
                    string updateSeatsQuery = @"
                        UPDATE Courses
                        SET AvailableSeats = AvailableSeats + 1
                        WHERE CourseID = @CourseID";

                    using (SqlCommand updateSeatsCmd =
                           new SqlCommand(
                               updateSeatsQuery,
                               con,
                               transaction))
                    {
                        updateSeatsCmd.Parameters.AddWithValue(
                            "@CourseID",
                            courseID);

                        int rowsUpdated =
                            updateSeatsCmd.ExecuteNonQuery();

                        if (rowsUpdated != 1)
                        {
                            transaction.Rollback();

                            lblMessage.Text =
                                "Course cancellation failed while restoring the seat.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Red;

                            return;
                        }
                    }

                    transaction.Commit();

                    lblMessage.Text =
                        "Course registration cancelled successfully.";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LoadMyCourses();
                }
                catch
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }

                    lblMessage.Text =
                        "An error occurred while cancelling the course.";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;
                }
            }
        }
    }
}