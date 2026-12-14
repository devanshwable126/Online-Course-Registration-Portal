<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    Inherits="OnlineCourseRegistration._Default" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-5">

        <div class="text-center">

            <h1>Online Course Registration Portal</h1>

            <p class="lead">
                Register for courses quickly and easily.
            </p>

            <hr />

            <p>
                Create your student account, login and explore
                available courses.
            </p>

            <br />

            <a href="Register.aspx"
               class="btn btn-primary me-2">
                Student Registration
            </a>

            <a href="Login.aspx"
               class="btn btn-success">
                Student Login
            </a>

        </div>

        <br /><br />

        <div class="row">

            <div class="col-md-4">

                <div class="card text-center mb-3">

                    <div class="card-body">

                        <h4>Register</h4>

                        <p>
                            Create your student account
                            using your basic details.
                        </p>

                        <a href="Register.aspx"
                           class="btn btn-primary">
                            Register Now
                        </a>

                    </div>

                </div>

            </div>

            <div class="col-md-4">

                <div class="card text-center mb-3">

                    <div class="card-body">

                        <h4>Explore Courses</h4>

                        <p>
                            View available courses,
                            instructors and seats.
                        </p>

                        <a href="Login.aspx"
                           class="btn btn-success">
                            View Courses
                        </a>

                    </div>

                </div>

            </div>

            <div class="col-md-4">

                <div class="card text-center mb-3">

                    <div class="card-body">

                        <h4>Course Registration</h4>

                        <p>
                            Login and register for
                            your preferred courses.
                        </p>

                        <a href="Login.aspx"
                           class="btn btn-info">
                            Get Started
                        </a>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>