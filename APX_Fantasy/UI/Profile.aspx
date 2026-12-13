<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="UI.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="f1-container">
        <div class="profile-card">
            
            <!-- Header: Avatar + Name + Logout Button -->
            <div class="profile-header">
                <div class="profile-identity">
                    <asp:Image ID="imgProfileLarge" runat="server" CssClass="profile-avatar-lg" AlternateText="Manager Avatar" />
                    <div class="profile-title">
                        <h2><asp:Label ID="lblFullNameTitle" runat="server"></asp:Label></h2>
                        <span class="profile-username">@<asp:Label ID="lblUserNameDisplay" runat="server"></asp:Label></span>
                    </div>
                </div>

                <div>
                    <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-f1-outline" OnClick="btnLogout_Click" CausesValidation="false" />
                </div>
            </div>

            <!-- Edit Details Form -->
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 18px;">
                <div class="form-group">
                    <asp:Label ID="lblFirstName" runat="server" Text="First Name" AssociatedControlID="txtFirstName"></asp:Label>
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="f1-input"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" 
                        ControlToValidate="txtFirstName" 
                        ErrorMessage="First name is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblLastName" runat="server" Text="Last Name" AssociatedControlID="txtLastName"></asp:Label>
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="f1-input"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLastName" runat="server" 
                        ControlToValidate="txtLastName" 
                        ErrorMessage="Last name is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>
            </div>

            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 18px;">
                <div class="form-group">
                    <asp:Label ID="lblEmail" runat="server" Text="Email Address" AssociatedControlID="txtEmail"></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="f1-input"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                        ControlToValidate="txtEmail" 
                        ErrorMessage="Email is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" 
                        ControlToValidate="txtEmail" 
                        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" 
                        ErrorMessage="Invalid email format" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RegularExpressionValidator>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblGender" runat="server" Text="Gender" AssociatedControlID="ddlGender"></asp:Label>
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="f1-input">
                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                        <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="lblNewPassword" runat="server" Text="New Password (leave blank to keep current)" AssociatedControlID="txtNewPassword"></asp:Label>
                <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="f1-input" placeholder="••••••••"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblProfilePic" runat="server" Text="Update Profile Picture (.jpg, .png)" AssociatedControlID="fuProfilePicture"></asp:Label>
                <asp:FileUpload ID="fuProfilePicture" runat="server" CssClass="f1-input" accept=".jpg,.jpeg,.png" />
            </div>

            <div style="margin-top: 24px;">
                <asp:Button ID="btnSave" runat="server" Text="Save Changes" OnClick="btnSave_Click" CssClass="btn-f1" />
            </div>

            <div>
                <asp:Label ID="lblStatus" runat="server"></asp:Label>
            </div>

        </div>
    </div>
</asp:Content>
