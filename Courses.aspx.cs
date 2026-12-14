using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace OnlineCourseRegistration
{
    public partial class Courses : System.Web.UI.Page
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

                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            LoadCourses(
                txtSearchCourse.Text.Trim(),
                txtSearchInstructor.Text.Trim());
        }

        private void LoadCourses(
            string courseSearch,
            string instructorSearch)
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
                        CourseID,
                        CourseName,
                        Description,
                        Duration,
                        Instructor,
                        AvailableSeats
                    FROM Courses
                    WHERE AvailableSeats > 0
                    AND
                    (
                        @CourseSearch = ''
                        OR CourseName LIKE '%' + @CourseSearch + '%'
                    )
                    AND
                    (
                        @InstructorSearch = ''
                        OR Instructor LIKE '%' + @InstructorSearch + '%'
                    )
                    ORDER BY CourseID";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@CourseSearch",
                        courseSearch);

                    cmd.Parameters.AddWithValue(
                        "@InstructorSearch",
                        instructorSearch);

                    using (SqlDataAdapter da =
                           new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        gvCourses.DataSource = dt;
                        gvCourses.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text =
                                "No courses found matching your search.";

                            lblMessage.ForeColor =
                                System.Drawing.Color.Blue;
                        }
                        else
                        {
                            lblMessage.Text =
                                "Courses found: " +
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
            string courseSearch =
                txtSearchCourse.Text.Trim();

            string instructorSearch =
                txtSearchInstructor.Text.Trim();

            LoadCourses(
                courseSearch,
                instructorSearch);
        }

        protected void btnClearSearch_Click(
            object sender,
            EventArgs e)
        {
            txtSearchCourse.Text = "";
            txtSearchInstructor.Text = "";

            LoadCourses("", "");
        }

        protected void btnRegisterCourse_Command(
            object sender,
            CommandEventArgs e)
        {
            if (Session["StudentID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int studentID;
            int courseID;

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
                out courseID))
            {
                lblMessage.Text =
                    "Invalid course.";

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

                string duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM Registrations
                    WHERE StudentID = @StudentID
                    AND CourseID = @CourseID";

                using (SqlCommand duplicateCmd =
                       new SqlCommand(
                           duplicateQuery,
                           con))
                {
                    duplicateCmd.Parameters.AddWithValue(
                        "@StudentID",
                        studentID);

                    duplicateCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    int alreadyRegistered =
                        Convert.ToInt32(
                            duplicateCmd.ExecuteScalar());

                    if (alreadyRegistered > 0)
                    {
                        lblMessage.Text =
                            "You are already registered for this course.";

                        lblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        return;
                    }
                }

                string seatQuery = @"
                    SELECT AvailableSeats
                    FROM Courses
                    WHERE CourseID = @CourseID";

                int availableSeats;

                using (SqlCommand seatCmd =
                       new SqlCommand(
                           seatQuery,
                           con))
                {
                    seatCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    object result =
                        seatCmd.ExecuteScalar();

                    if (result == null)
                    {
                        lblMessage.Text =
                            "Course not found.";

                        lblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        return;
                    }

                    availableSeats =
                        Convert.ToInt32(result);
                }

                if (availableSeats <= 0)
                {
                    lblMessage.Text =
                        "Sorry, no seats are available for this course.";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;

                    LoadCourses();
                    return;
                }

                string registrationQuery = @"
                    INSERT INTO Registrations
                    (
                        StudentID,
                        CourseID
                    )
                    VALUES
                    (
                        @StudentID,
                        @CourseID
                    )";

                using (SqlCommand registrationCmd =
                       new SqlCommand(
                           registrationQuery,
                           con))
                {
                    registrationCmd.Parameters.AddWithValue(
                        "@StudentID",
                        studentID);

                    registrationCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    registrationCmd.ExecuteNonQuery();
                }

                string updateSeatsQuery = @"
                    UPDATE Courses
                    SET AvailableSeats =
                        AvailableSeats - 1
                    WHERE CourseID = @CourseID
                    AND AvailableSeats > 0";

                using (SqlCommand updateCmd =
                       new SqlCommand(
                           updateSeatsQuery,
                           con))
                {
                    updateCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    updateCmd.ExecuteNonQuery();
                }

                LoadCourses();

                lblMessage.Text =
                    "Course registered successfully!";

                lblMessage.ForeColor =
                    System.Drawing.Color.Green;
            }
        }
    }
}