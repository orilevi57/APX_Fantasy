<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="UI.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-wrapper">
        <div class="auth-card">
            <h2>Driver Login</h2>
            <p class="auth-subtitle">Enter the paddock to manage your F1 Fantasy lineup</p>

            <div class="form-group">
                <asp:Label ID="lblUserName" runat="server" Text="Username" AssociatedControlID="txtUserName"></asp:Label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="f1-input" placeholder="Enter your username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUserName" runat="server" 
                    ControlToValidate="txtUserName" 
                    ErrorMessage="Username is required" 
                    CssClass="validation-msg" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Password" AssociatedControlID="txtPassword"></asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="f1-input" placeholder="Enter your password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" 
                    ControlToValidate="txtPassword" 
                    ErrorMessage="Password is required" 
                    CssClass="validation-msg" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>

            <div style="margin-top: 24px;">
                <asp:Button ID="btnLogin" runat="server" Text="Sign In" OnClick="btnLogin_Click" CssClass="btn-f1 btn-full" />
            </div>

            <div style="margin-top: 12px;">
                <asp:Label ID="lblError" runat="server" CssClass="validation-msg"></asp:Label>
            </div>

            <div class="auth-footer">
                New to APX Fantasy? <a href="Register.aspx">Create an Account</a>
            </div>
        </div>
    </div>
</asp:Content>