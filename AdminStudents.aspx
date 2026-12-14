<%@ Page Title="Students" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminStudents.aspx.cs"
    Inherits="OnlineCourseRegistration.AdminStudents" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2>Registered Students</h2>

        <hr />

        <div class="row mb-3">

            <div class="col-md-5 mb-2">

                <asp:TextBox
                    ID="txtSearchName"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search by student name">
                </asp:TextBox>

            </div>

            <div class="col-md-5 mb-2">

                <asp:TextBox
                    ID="txtSearchEmail"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search by email">
                </asp:TextBox>

            </div>

            <div class="col-md-2 mb-2">

                <asp:Button
                    ID="btnSearch"
                    runat="server"
                    Text="Search"
                    CssClass="btn btn-primary"
                    CausesValidation="False"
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

        <asp:GridView
            ID="gvStudents"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-striped">

            <Columns>

                <asp:BoundField
                    DataField="StudentID"
                    HeaderText="Student ID" />

                <asp:BoundField
                    DataField="FullName"
                    HeaderText="Full Name" />

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email" />

                <asp:BoundField
                    DataField="Phone"
                    HeaderText="Phone" />

                <asp:BoundField
                    DataField="RegistrationDate"
                    HeaderText="Registration Date"
                    DataFormatString="{0:dd-MM-yyyy}" />

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>