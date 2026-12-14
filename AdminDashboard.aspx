<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="OnlineCourseRegistration.AdminDashboard" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>Admin Dashboard</h2>

        <p>
            Welcome,
            <strong>
                <asp:Label
                    ID="lblAdminUsername"
                    runat="server">
                </asp:Label>
            </strong>
        </p>

        <hr />

        <!-- Statistics -->

        <div class="row mb-4">

            <div class="col-md-3 mb-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">

                        <h5>Total Students</h5>

                        <h2>
                            <asp:Label
                                ID="lblTotalStudents"
                                runat="server">
                            </asp:Label>
                        </h2>

                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">

                        <h5>Total Courses</h5>

                        <h2>
                            <asp:Label
                                ID="lblTotalCourses"
                                runat="server">
                            </asp:Label>
                        </h2>

                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">

                        <h5>Total Registrations</h5>

                        <h2>
                            <asp:Label
                                ID="lblTotalRegistrations"
                                runat="server">
                            </asp:Label>
                        </h2>

                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card text-center shadow-sm">
                    <div class="card-body">

                        <h5>Available Seats</h5>

                        <h2>
                            <asp:Label
                                ID="lblAvailableSeats"
                                runat="server">
                            </asp:Label>
                        </h2>

                    </div>
                </div>
            </div>

        </div>

        <!-- Admin Options -->

        <div class="row">

            <div class="col-md-4 mb-3">

                <div class="card shadow-sm">

                    <div class="card-body">

                        <h5 class="card-title">
                            Manage Courses
                        </h5>

                        <p class="card-text">
                            Add, edit and delete courses.
                        </p>

                        <a href="AdminCourses.aspx"
                           class="btn btn-primary">
                            Manage Courses
                        </a>

                    </div>

                </div>

            </div>

            <div class="col-md-4 mb-3">

                <div class="card shadow-sm">

                    <div class="card-body">

                        <h5 class="card-title">
                            View Students
                        </h5>

                        <p class="card-text">
                            View all registered students.
                        </p>

                        <a href="AdminStudents.aspx"
                           class="btn btn-primary">
                            View Students
                        </a>

                    </div>

                </div>

            </div>

            <div class="col-md-4 mb-3">

                <div class="card shadow-sm">

                    <div class="card-body">

                        <h5 class="card-title">
                            View Registrations
                        </h5>

                        <p class="card-text">
                            View all course registrations.
                        </p>

                        <a href="AdminRegistrations.aspx"
                           class="btn btn-primary">
                            View Registrations
                        </a>

                    </div>

                </div>

            </div>

        </div>

        <br />

        <a href="AdminLogout.aspx"
           class="btn btn-danger"
           onclick="return confirm('Are you sure you want to logout from the admin panel?');">
            Admin Logout
        </a>

    </div>

</asp:Content>