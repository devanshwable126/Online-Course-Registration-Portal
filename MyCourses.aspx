<%@ Page Title="My Courses" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyCourses.aspx.cs"
    Inherits="OnlineCourseRegistration.MyCourses" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>My Courses</h2>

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

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>

        <asp:GridView
            ID="gvMyCourses"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped"
            DataKeyNames="RegistrationID"
            OnRowCommand="gvMyCourses_RowCommand">

            <Columns>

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
                    DataField="RegistrationDate"
                    HeaderText="Registration Date"
                    DataFormatString="{0:dd-MM-yyyy}" />

                <asp:TemplateField HeaderText="Action">

                    <ItemTemplate>

                        <asp:Button
                            ID="btnCancel"
                            runat="server"
                            Text="Cancel"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="CancelCourse"
                            CommandArgument='<%# Eval("RegistrationID") %>'
                            OnClientClick="return confirm('Are you sure you want to cancel this course registration?');" />

                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>