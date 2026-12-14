<%@ Page Title="Manage Courses" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="AdminCourses.aspx.cs"
    Inherits="OnlineCourseRegistration.AdminCourses" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>Manage Courses</h2>

        <hr />

        <h4>Add New Course</h4>

        <div class="form-group mb-3">

            <label>Course Name</label>

            <asp:TextBox
                ID="txtCourseName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvCourseName"
                runat="server"
                ControlToValidate="txtCourseName"
                ErrorMessage="Course name is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group mb-3">

            <label>Description</label>

            <asp:TextBox
                ID="txtDescription"
                runat="server"
                TextMode="MultiLine"
                Rows="3"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvDescription"
                runat="server"
                ControlToValidate="txtDescription"
                ErrorMessage="Description is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group mb-3">

            <label>Duration</label>

            <asp:TextBox
                ID="txtDuration"
                runat="server"
                CssClass="form-control"
                placeholder="Example: 3 Months">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvDuration"
                runat="server"
                ControlToValidate="txtDuration"
                ErrorMessage="Duration is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group mb-3">

            <label>Instructor</label>

            <asp:TextBox
                ID="txtInstructor"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvInstructor"
                runat="server"
                ControlToValidate="txtInstructor"
                ErrorMessage="Instructor name is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group mb-3">

            <label>Available Seats</label>

            <asp:TextBox
                ID="txtAvailableSeats"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvSeats"
                runat="server"
                ControlToValidate="txtAvailableSeats"
                ErrorMessage="Available seats are required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <asp:RegularExpressionValidator
                ID="revSeats"
                runat="server"
                ControlToValidate="txtAvailableSeats"
                ValidationExpression="^[1-9][0-9]*$"
                ErrorMessage="Enter a valid number greater than 0."
                ForeColor="Red">
            </asp:RegularExpressionValidator>

        </div>

        <asp:Button
            ID="btnAddCourse"
            runat="server"
            Text="Add Course"
            CssClass="btn btn-primary"
            OnClick="btnAddCourse_Click" />

        <br /><br />

        <asp:Label
            ID="lblMessage"
            runat="server">
        </asp:Label>

        <hr />

        <h4>Existing Courses</h4>

        <asp:GridView
    ID="gvCourses"
    runat="server"
    AutoGenerateColumns="False"
    CssClass="table table-bordered table-striped"
    OnRowDeleting="gvCourses_RowDeleting"
    OnRowEditing="gvCourses_RowEditing"
    OnRowCancelingEdit="gvCourses_RowCancelingEdit"
    OnRowUpdating="gvCourses_RowUpdating"
    DataKeyNames="CourseID">

    <Columns>

        <asp:BoundField
            DataField="CourseID"
            HeaderText="Course ID"
            ReadOnly="True" />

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

        <asp:CommandField
            ShowEditButton="True"
            ShowDeleteButton="True"
            CausesValidation="False"
            HeaderText="Action" />

    </Columns>

</asp:GridView>

    </div>

</asp:Content>