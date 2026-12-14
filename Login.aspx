<%@ Page Title="Student Login" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Login.aspx.cs"
    Inherits="OnlineCourseRegistration.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">

        <h2>Student Login</h2>

        <hr />

        <div class="form-group mb-3">
            <label>Email</label>

            <asp:TextBox ID="txtEmail" runat="server"
                CssClass="form-control"
                TextMode="Email"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvEmail"
                runat="server"
                ControlToValidate="txtEmail"
                ErrorMessage="Email is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <asp:RegularExpressionValidator
                ID="revEmail"
                runat="server"
                ControlToValidate="txtEmail"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                ErrorMessage="Enter a valid email address."
                ForeColor="Red">
            </asp:RegularExpressionValidator>
        </div>

        <div class="form-group mb-3">
            <label>Password</label>

            <asp:TextBox ID="txtPassword" runat="server"
                CssClass="form-control"
                TextMode="Password"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvPassword"
                runat="server"
                ControlToValidate="txtPassword"
                ErrorMessage="Password is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>
        </div>

        <asp:Button ID="btnLogin" runat="server"
            Text="Login"
            CssClass="btn btn-primary"
            OnClick="btnLogin_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

    </div>

</asp:Content>