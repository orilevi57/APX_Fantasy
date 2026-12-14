<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="UI.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .info-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 16px;
            margin-top: 10px;
        }
        .info-box {
            background-color: var(--bg-main);
            border: 1px solid var(--border-color);
            border-radius: 6px;
            padding: 14px 18px;
        }
        .info-label {
            font-size: 11px;
            text-transform: uppercase;
            letter-spacing: 0.8px;
            color: var(--text-secondary);
            display: block;
            margin-bottom: 4px;
        }
        .info-value {
            font-size: 16px;
            font-weight: 700;
            color: var(--text-primary);
        }
        .theme-switch-box {
            display: flex;
            align-items: center;
            justify-content: space-between;
            background-color: var(--bg-main);
            border: 1px solid var(--border-color);
            border-radius: 6px;
            padding: 14px 18px;
            margin-bottom: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="f1-container">
        <div class="profile-card">

            <!-- Header -->
            <div class="profile-header">
                <div class="profile-identity">
                    <asp:Image ID="imgProfileLarge" runat="server" CssClass="profile-avatar-lg" AlternateText="Manager Avatar" />
                    <div class="profile-title">
                        <h2><asp:Label ID="lblFullNameTitle" runat="server"></asp:Label></h2>
                        <span class="profile-username">@<asp:Label ID="lblUserNameDisplay" runat="server"></asp:Label></span>
                    </div>
                </div>

                <div style="display: flex; gap: 10px; align-items: center;">
                    <asp:Button ID="btnEnterEdit" runat="server" Text="Edit Profile" CssClass="btn-f1" OnClick="btnEnterEdit_Click" CausesValidation="false" />
                    <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-f1-outline" OnClick="btnLogout_Click" CausesValidation="false" />
                </div>
            </div>

            <!-- VIEW MODE -->
            <asp:Panel ID="pnlViewMode" runat="server">
                <div class="info-grid">
                    <div class="info-box">
                        <span class="info-label">Email Address</span>
                        <span class="info-value"><asp:Label ID="lblViewEmail" runat="server"></asp:Label></span>
                    </div>
                    <div class="info-box">
                        <span class="info-label">Gender</span>
                        <span class="info-value"><asp:Label ID="lblViewGender" runat="server"></asp:Label></span>
                    </div>
                    <div class="info-box">
                        <span class="info-label">Favorite Driver</span>
                        <span class="info-value"><asp:Label ID="lblViewFavDriver" runat="server"></asp:Label></span>
                    </div>
                    <div class="info-box">
                        <span class="info-label">Favorite Constructor</span>
                        <span class="info-value"><asp:Label ID="lblViewFavTeam" runat="server"></asp:Label></span>
                    </div>
                </div>
            </asp:Panel>

            <!-- EDIT MODE -->
            <asp:Panel ID="pnlEditMode" runat="server" Visible="false">
                
                <!-- Light / Dark Mode Switch -->
<div class="theme-switch-box">
    <div>
        <strong style="display:block; font-size:14px; color:var(--text-primary);">Appearance Theme</strong>
        <span style="font-size:12px; color:var(--text-secondary);">Saved personally to your manager profile</span>
    </div>
    <asp:DropDownList ID="ddlTheme" runat="server" CssClass="f1-input" style="width: 160px;">
        <asp:ListItem Text="Light Mode" Value="light"></asp:ListItem>
        <asp:ListItem Text="Dark Mode" Value="dark"></asp:ListItem>
    </asp:DropDownList>
</div>

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 18px;">
                    <div class="form-group">
                        <asp:Label ID="lblFirstName" runat="server" Text="First Name" AssociatedControlID="txtFirstName"></asp:Label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="f1-input"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ErrorMessage="First name is required" CssClass="validation-msg" Display="Dynamic" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblLastName" runat="server" Text="Last Name" AssociatedControlID="txtLastName"></asp:Label>
                        <asp:TextBox ID="txtLastName" runat="server" CssClass="f1-input"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName" ErrorMessage="Last name is required" CssClass="validation-msg" Display="Dynamic" />
                    </div>
                </div>

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 18px;">
                    <div class="form-group">
                        <asp:Label ID="lblEmail" runat="server" Text="Email Address" AssociatedControlID="txtEmail"></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="f1-input"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" CssClass="validation-msg" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ErrorMessage="Invalid email format" CssClass="validation-msg" Display="Dynamic" />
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

                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 18px;">
                    <div class="form-group">
                        <asp:Label ID="lblEditFavDriver" runat="server" Text="Favorite Driver" AssociatedControlID="ddlFavoriteDriver"></asp:Label>
                        <asp:DropDownList ID="ddlFavoriteDriver" runat="server" CssClass="f1-input">
                            <asp:ListItem Text="-- None --" Value=""></asp:ListItem>
                            <asp:ListItem Text="Max Verstappen" Value="Max Verstappen"></asp:ListItem>
                            <asp:ListItem Text="Charles Leclerc" Value="Charles Leclerc"></asp:ListItem>
                            <asp:ListItem Text="Lewis Hamilton" Value="Lewis Hamilton"></asp:ListItem>
                            <asp:ListItem Text="Lando Norris" Value="Lando Norris"></asp:ListItem>
                            <asp:ListItem Text="Oscar Piastri" Value="Oscar Piastri"></asp:ListItem>
                            <asp:ListItem Text="George Russell" Value="George Russell"></asp:ListItem>
                            <asp:ListItem Text="Fernando Alonso" Value="Fernando Alonso"></asp:ListItem>
                            <asp:ListItem Text="Carlos Sainz" Value="Carlos Sainz"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblEditFavTeam" runat="server" Text="Favorite Constructor" AssociatedControlID="ddlFavoriteTeam"></asp:Label>
                        <asp:DropDownList ID="ddlFavoriteTeam" runat="server" CssClass="f1-input">
                            <asp:ListItem Text="-- None --" Value=""></asp:ListItem>
                            <asp:ListItem Text="Red Bull Racing" Value="Red Bull Racing"></asp:ListItem>
                            <asp:ListItem Text="Ferrari" Value="Ferrari"></asp:ListItem>
                            <asp:ListItem Text="McLaren" Value="McLaren"></asp:ListItem>
                            <asp:ListItem Text="Mercedes" Value="Mercedes"></asp:ListItem>
                            <asp:ListItem Text="Aston Martin" Value="Aston Martin"></asp:ListItem>
                            <asp:ListItem Text="Williams" Value="Williams"></asp:ListItem>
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

                <div style="margin-top: 24px; display: flex; gap: 12px;">
                    <asp:Button ID="btnSave" runat="server" Text="Save Changes" OnClick="btnSave_Click" CssClass="btn-f1" />
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" CssClass="btn-f1-outline" CausesValidation="false" />
                </div>
            </asp:Panel>

            <div>
                <asp:Label ID="lblStatus" runat="server"></asp:Label>
            </div>

        </div>
    </div>
</asp:Content>