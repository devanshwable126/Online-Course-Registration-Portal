<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Register.aspx.cs"
    Inherits="OnlineCourseRegistration.Register" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">

        <h2>Student Registration</h2>

        <hr />

        <div class="form-group mb-3">
            <label>Full Name</label>

            <asp:TextBox ID="txtFullName" runat="server"
                CssClass="form-control"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvFullName"
                runat="server"
                ControlToValidate="txtFullName"
                ErrorMessage="Full Name is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>
        </div>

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

            <asp:RegularExpressionValidator
                ID="revPassword"
                runat="server"
                ControlToValidate="txtPassword"
                ValidationExpression="^.{6,}$"
                ErrorMessage="Password must contain at least 6 characters."
                ForeColor="Red">
            </asp:RegularExpressionValidator>
        </div>

        <div class="form-group mb-3">
            <label>Phone</label>

            <asp:TextBox ID="txtPhone" runat="server"
                CssClass="form-control"
                MaxLength="10"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvPhone"
                runat="server"
                ControlToValidate="txtPhone"
                ErrorMessage="Phone number is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <asp:RegularExpressionValidator
                ID="revPhone"
                runat="server"
                ControlToValidate="txtPhone"
                ValidationExpression="^[0-9]{10}$"
                ErrorMessage="Phone number must contain exactly 10 digits."
                ForeColor="Red">
            </asp:RegularExpressionValidator>
        </div>

        <asp:Button ID="btnRegister" runat="server"
            Text="Register"
            CssClass="btn btn-primary"
            OnClick="btnRegister_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

    </div>

</asp:Content>