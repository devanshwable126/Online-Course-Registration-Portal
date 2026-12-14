using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace OnlineCourseRegistration
{
    public partial class AdminCourses : System.Web.UI.Page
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
                LoadCourses();
            }
        }

        // ==========================================
        // LOAD COURSES
        // ==========================================
        private void LoadCourses()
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
                    ORDER BY CourseID";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvCourses.DataSource = dt;
                    gvCourses.DataBind();
                }
            }
        }

        // ==========================================
        // ADD COURSE
        // ==========================================
        protected void btnAddCourse_Click(
            object sender,
            EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string courseName =
                txtCourseName.Text.Trim();

            string description =
                txtDescription.Text.Trim();

            string duration =
                txtDuration.Text.Trim();

            string instructor =
                txtInstructor.Text.Trim();

            int availableSeats;

            if (string.IsNullOrWhiteSpace(courseName) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(duration) ||
                string.IsNullOrWhiteSpace(instructor))
            {
                lblMessage.Text =
                    "All course fields are required.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (!int.TryParse(
                txtAvailableSeats.Text.Trim(),
                out availableSeats) ||
                availableSeats <= 0)
            {
                lblMessage.Text =
                    "Available seats must be greater than 0.";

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
                    INSERT INTO Courses
                    (
                        CourseName,
                        Description,
                        Duration,
                        Instructor,
                        AvailableSeats
                    )
                    VALUES
                    (
                        @CourseName,
                        @Description,
                        @Duration,
                        @Instructor,
                        @AvailableSeats
                    )";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@CourseName",
                        courseName);

                    cmd.Parameters.AddWithValue(
                        "@Description",
                        description);

                    cmd.Parameters.AddWithValue(
                        "@Duration",
                        duration);

                    cmd.Parameters.AddWithValue(
                        "@Instructor",
                        instructor);

                    cmd.Parameters.AddWithValue(
                        "@AvailableSeats",
                        availableSeats);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            lblMessage.Text =
                "Course added successfully.";

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            txtCourseName.Text = "";
            txtDescription.Text = "";
            txtDuration.Text = "";
            txtInstructor.Text = "";
            txtAvailableSeats.Text = "";

            LoadCourses();
        }

        // ==========================================
        // DELETE COURSE
        // ==========================================
        protected void gvCourses_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            int courseID =
                Convert.ToInt32(
                    gvCourses.DataKeys[e.RowIndex].Value);

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                // Check registrations first
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Registrations
                    WHERE CourseID = @CourseID";

                using (SqlCommand checkCmd =
                       new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    int registrationCount =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    if (registrationCount > 0)
                    {
                        lblMessage.Text =
                            "This course cannot be deleted because students are already registered for it.";

                        lblMessage.ForeColor =
                            System.Drawing.Color.Red;

                        return;
                    }
                }

                string deleteQuery = @"
                    DELETE FROM Courses
                    WHERE CourseID = @CourseID";

                using (SqlCommand deleteCmd =
                       new SqlCommand(deleteQuery, con))
                {
                    deleteCmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    deleteCmd.ExecuteNonQuery();
                }
            }

            lblMessage.Text =
                "Course deleted successfully.";

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            LoadCourses();
        }

        // ==========================================
        // EDIT COURSE
        // ==========================================
        protected void gvCourses_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvCourses.EditIndex =
                e.NewEditIndex;

            LoadCourses();
        }

        // ==========================================
        // CANCEL EDIT
        // ==========================================
        protected void gvCourses_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvCourses.EditIndex = -1;

            LoadCourses();
        }

        // ==========================================
        // UPDATE COURSE
        // ==========================================
        protected void gvCourses_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int courseID =
                Convert.ToInt32(
                    gvCourses.DataKeys[e.RowIndex].Value);

            GridViewRow row =
                gvCourses.Rows[e.RowIndex];

            // Get values from edit row
            string courseName =
                ((TextBox)row.Cells[1].Controls[0])
                .Text.Trim();

            string description =
                ((TextBox)row.Cells[2].Controls[0])
                .Text.Trim();

            string duration =
                ((TextBox)row.Cells[3].Controls[0])
                .Text.Trim();

            string instructor =
                ((TextBox)row.Cells[4].Controls[0])
                .Text.Trim();

            string seatsText =
                ((TextBox)row.Cells[5].Controls[0])
                .Text.Trim();

            // ==========================================
            // VALIDATION
            // ==========================================

            if (string.IsNullOrWhiteSpace(courseName))
            {
                lblMessage.Text =
                    "Course name is required.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                lblMessage.Text =
                    "Description is required.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (string.IsNullOrWhiteSpace(duration))
            {
                lblMessage.Text =
                    "Duration is required.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (string.IsNullOrWhiteSpace(instructor))
            {
                lblMessage.Text =
                    "Instructor is required.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            int availableSeats;

            if (!int.TryParse(
                seatsText,
                out availableSeats))
            {
                lblMessage.Text =
                    "Available seats must be a valid number.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            if (availableSeats <= 0)
            {
                lblMessage.Text =
                    "Available seats must be greater than 0.";

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                return;
            }

            // ==========================================
            // UPDATE DATABASE
            // ==========================================

            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "OnlineCourseDBConnection"
                ].ConnectionString;

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE Courses
                    SET
                        CourseName = @CourseName,
                        Description = @Description,
                        Duration = @Duration,
                        Instructor = @Instructor,
                        AvailableSeats = @AvailableSeats
                    WHERE CourseID = @CourseID";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@CourseID",
                        courseID);

                    cmd.Parameters.AddWithValue(
                        "@CourseName",
                        courseName);

                    cmd.Parameters.AddWithValue(
                        "@Description",
                        description);

                    cmd.Parameters.AddWithValue(
                        "@Duration",
                        duration);

                    cmd.Parameters.AddWithValue(
                        "@Instructor",
                        instructor);

                    cmd.Parameters.AddWithValue(
                        "@AvailableSeats",
                        availableSeats);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            // Exit edit mode
            gvCourses.EditIndex = -1;

            lblMessage.Text =
                "Course updated successfully.";

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            LoadCourses();
        }
    }
}