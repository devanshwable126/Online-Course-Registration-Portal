<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Courses.aspx.cs"
    Inherits="OnlineCourseRegistration.Courses" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>Available Courses</h2>

        <p>
            Welcome,
            <strong>
                <asp:Label
                    ID="lblStudentName"
                    runat="server">
                </asp:Label>
            </strong>
        </p>

        <hr />

        <!-- Search -->

        <div class="row mb-3">

            <div class="col-md-5 mb-2">

                <asp:TextBox
                    ID="txtSearchCourse"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search by course name">
                </asp:TextBox>

            </div>

            <div class="col-md-5 mb-2">

                <asp:TextBox
                    ID="txtSearchInstructor"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search by instructor">
                </asp:TextBox>

            </div>

            <div class="col-md-2 mb-2">

                <asp:Button
                    ID="btnSearch"
                    runat="server"
                    Text="Search"
                    CssClass="btn btn-primary me-1"
                    OnClick="btnSearch_Click" />

            </div>

        </div>

        <div class="mb-3">

            <asp:Button
                ID="btnClearSearch"
                runat="server"
                Text="Clear Search"
                CssClass="btn btn-secondary"
                CausesValidation="False"
                OnClick="btnClearSearch_Click" />

        </div>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>

        <!-- Course List -->

        <asp:GridView
            ID="gvCourses"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped">

            <Columns>

                <asp:BoundField
                    DataField="CourseID"
                    HeaderText="Course ID" />

                <asp:BoundField
                    DataField="CourseName"
                    HeaderText="Course Name" />

                <asp:BoundField
                    DataField="Description"
                    HeaderText="Description" />

                <asp:BoundField
                    DataField="Duration"
                    HeaderText="Duration" />

                <asp:BoundField
                    DataField="Instructor"
                    HeaderText="Instructor" />

                <asp:BoundField
                    DataField="AvailableSeats"
                    HeaderText="Available Seats" />

                <asp:TemplateField
                    HeaderText="Action">

                    <ItemTemplate>

                        <asp:Button
                            ID="btnRegisterCourse"
                            runat="server"
                            Text="Register"
                            CssClass="btn btn-primary"
                            CommandName="RegisterCourse"
                            CommandArgument='<%# Eval("CourseID") %>'
                            OnCommand="btnRegisterCourse_Command" />

                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>