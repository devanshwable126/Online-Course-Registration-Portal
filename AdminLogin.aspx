<%@ Page Title="Admin Login" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs"
    Inherits="OnlineCourseRegistration.AdminLogin" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-5">

        <div class="row justify-content-center">

            <div class="col-md-6">

                <h2>Admin Login</h2>

                <hr />

                <div class="form-group mb-3">

                    <label>Username</label>

                    <asp:TextBox
                        ID="txtUsername"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="rfvUsername"
                        runat="server"
                        ControlToValidate="txtUsername"
                        ErrorMessage="Username is required."
                        ForeColor="Red">
                    </asp:RequiredFieldValidator>

                </div>

                <div class="form-group mb-3">

                    <label>Password</label>

                    <asp:TextBox
                        ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="rfvPassword"
                        runat="server"
                        ControlToValidate="txtPassword"
                        ErrorMessage="Password is required."
                        ForeColor="Red">
                    </asp:RequiredFieldValidator>

                </div>

                <asp:Button
                    ID="btnAdminLogin"
                    runat="server"
                    Text="Admin Login"
                    CssClass="btn btn-primary"
                    OnClick="btnAdminLogin_Click" />

                <br /><br />

                <asp:Label
                    ID="lblMessage"
                    runat="server">
                </asp:Label>

            </div>

        </div>

    </div>

</asp:Content>