<%@ Page Title="Course Registrations" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminRegistrations.aspx.cs"
    Inherits="OnlineCourseRegistration.AdminRegistrations" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>Course Registrations</h2>

        <hr />

        <div class="row mb-3">

            <div class="col-md-4 mb-2">

                <asp:TextBox
                    ID="txtSearchStudent"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search student name">
                </asp:TextBox>

            </div>

            <div class="col-md-4 mb-2">

                <asp:TextBox
                    ID="txtSearchCourse"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search course name">
                </asp:TextBox>

            </div>

            <div class="col-md-4 mb-2">

                <asp:TextBox
                    ID="txtSearchEmail"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search email">
                </asp:TextBox>

            </div>

        </div>

        <div class="mb-3">

            <asp:Button
                ID="btnSearch"
                runat="server"
                Text="Search"
                CssClass="btn btn-primary me-2"
                CausesValidation="False"
                OnClick="btnSearch_Click" />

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

        <asp:GridView
            ID="gvRegistrations"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped">

            <Columns>

                <asp:BoundField
                    DataField="RegistrationID"
                    HeaderText="Registration ID" />

                <asp:BoundField
                    DataField="StudentName"
                    HeaderText="Student Name" />

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email" />

                <asp:BoundField
                    DataField="CourseName"
                    HeaderText="Course" />

                <asp:BoundField
                    DataField="Instructor"
                    HeaderText="Instructor" />

                <asp:BoundField
                    DataField="RegistrationDate"
                    HeaderText="Registration Date"
                    DataFormatString="{0:dd-MM-yyyy}" />

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>