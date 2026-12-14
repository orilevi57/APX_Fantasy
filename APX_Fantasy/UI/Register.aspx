<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="UI.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-wrapper">
        <div class="auth-card" style="max-width: 520px;">
            <h2>Join the Grid</h2>
            <p class="auth-subtitle">Create your account and build your F1 Fantasy team</p>

            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px;">
                <div class="form-group">
                    <asp:Label ID="lblFirstName" runat="server" Text="First Name" AssociatedControlID="txtFirstName"></asp:Label>
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="f1-input" placeholder="e.g. Max"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" 
                        ControlToValidate="txtFirstName" 
                        ErrorMessage="First name is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblLastName" runat="server" Text="Last Name" AssociatedControlID="txtLastName"></asp:Label>
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="f1-input" placeholder="e.g. Verstappen"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLastName" runat="server" 
                        ControlToValidate="txtLastName" 
                        ErrorMessage="Last name is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="lblUserName" runat="server" Text="Username" AssociatedControlID="txtUserName"></asp:Label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="f1-input" placeholder="Choose a username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUserName" runat="server" 
                    ControlToValidate="txtUserName" 
                    ErrorMessage="Username is required" 
                    CssClass="validation-msg" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Email Address" AssociatedControlID="txtEmail"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="f1-input" placeholder="driver@example.com"></asp:TextBox>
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
                    <asp:ListItem Text="-- Select Gender --" Value=""></asp:ListItem>
                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                    <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvGender" runat="server" 
                    ControlToValidate="ddlGender" 
                    InitialValue=""
                    ErrorMessage="Please select a gender" 
                    CssClass="validation-msg" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px;">
    <div class="form-group">
        <asp:Label ID="lblFavDriver" runat="server" Text="Favorite Driver" AssociatedControlID="ddlFavoriteDriver"></asp:Label>
        <asp:DropDownList ID="ddlFavoriteDriver" runat="server" CssClass="f1-input">
            <asp:ListItem Text="-- Select Driver --" Value=""></asp:ListItem>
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
        <asp:Label ID="lblFavTeam" runat="server" Text="Favorite Constructor" AssociatedControlID="ddlFavoriteTeam"></asp:Label>
        <asp:DropDownList ID="ddlFavoriteTeam" runat="server" CssClass="f1-input">
            <asp:ListItem Text="-- Select Team --" Value=""></asp:ListItem>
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
                <asp:Label ID="lblProfilePic" runat="server" Text="Profile Picture (Optional)" AssociatedControlID="fuProfilePicture"></asp:Label>
                <asp:FileUpload ID="fuProfilePicture" runat="server" CssClass="f1-input" accept=".jpg,.jpeg,.png" />
            </div>

            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px;">
                <div class="form-group">
                    <asp:Label ID="lblPassword" runat="server" Text="Password" AssociatedControlID="txtPassword"></asp:Label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="f1-input" placeholder="Create password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" 
                        ControlToValidate="txtPassword" 
                        ErrorMessage="Password is required" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password" AssociatedControlID="txtConfirmPassword"></asp:Label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="f1-input" placeholder="Repeat password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" 
                        ControlToValidate="txtConfirmPassword" 
                        ErrorMessage="Confirm password" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cvPassword" runat="server" 
                        ControlToValidate="txtConfirmPassword" 
                        ControlToCompare="txtPassword" 
                        ErrorMessage="Passwords do not match" 
                        CssClass="validation-msg" 
                        Display="Dynamic">
                    </asp:CompareValidator>
                </div>
            </div>

            <div style="margin-top: 24px;">
                <asp:Button ID="btnRegister" runat="server" Text="Create Account" OnClick="btnRegister_Click" CssClass="btn-f1 btn-full" />
            </div>

            <div style="margin-top: 12px;">
                <asp:Label ID="lblMessage" runat="server" CssClass="validation-msg"></asp:Label>
            </div>

            <div class="auth-footer">
                Already have an account? <a href="Login.aspx">Sign In</a>
            </div>
        </div>
    </div>
</asp:Content>