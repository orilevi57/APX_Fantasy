<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="APX_Fantasy.Login" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="max-width: 400px; margin: 40px auto; padding: 20px; border: 1px solid #ccc; border-radius: 8px; direction: ltr; text-align: left;">
        <h2>Login to APX Fantasy</h2>

        <div style="margin-bottom: 15px;">
            <asp:Label ID="lblUserName" runat="server" Text="Username:" AssociatedControlID="txtUserName"></asp:Label><br />
            <asp:TextBox ID="txtUserName" runat="server" Width="100%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" 
                ControlToValidate="txtUserName" 
                ErrorMessage="Username is required" 
                ForeColor="Red" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>

        <div style="margin-bottom: 15px;">
            <asp:Label ID="lblPassword" runat="server" Text="Password:" AssociatedControlID="txtPassword"></asp:Label><br />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="100%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" 
                ControlToValidate="txtPassword" 
                ErrorMessage="Password is required" 
                ForeColor="Red" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>

        <div style="margin-bottom: 15px;">
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" Width="100%" />
        </div>

        <div>
            <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
        </div>

        <div style="margin-top: 15px;">
            Don't have an account? <a href="Register.aspx">Register here</a>
        </div>
    </div>
</asp:Content>