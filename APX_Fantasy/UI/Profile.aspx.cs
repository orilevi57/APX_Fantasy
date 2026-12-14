using DALBL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UI
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            User currentUser = (User)Session["User"];

            lblFullNameTitle.Text = currentUser.FirstName + " " + currentUser.LastName;
            lblUserNameDisplay.Text = currentUser.UserName;

            // מילוי נתוני מצב תצוגה
            lblViewEmail.Text = currentUser.Email;
            lblViewGender.Text = currentUser.Gender;
            lblViewFavDriver.Text = string.IsNullOrEmpty(currentUser.FavoriteDriver) ? "Not selected" : currentUser.FavoriteDriver;
            lblViewFavTeam.Text = string.IsNullOrEmpty(currentUser.FavoriteTeam) ? "Not selected" : currentUser.FavoriteTeam;

            // מילוי שדות מצב עריכה
            txtFirstName.Text = currentUser.FirstName;
            txtLastName.Text = currentUser.LastName;
            txtEmail.Text = currentUser.Email;

            if (ddlGender.Items.FindByValue(currentUser.Gender) != null)
                ddlGender.SelectedValue = currentUser.Gender;

            if (ddlFavoriteDriver.Items.FindByValue(currentUser.FavoriteDriver) != null)
                ddlFavoriteDriver.SelectedValue = currentUser.FavoriteDriver;

            if (ddlFavoriteTeam.Items.FindByValue(currentUser.FavoriteTeam) != null)
                ddlFavoriteTeam.SelectedValue = currentUser.FavoriteTeam;

            if (!string.IsNullOrEmpty(currentUser.ProfilePicture))
                imgProfileLarge.ImageUrl = ResolveUrl("~/" + currentUser.ProfilePicture);
            else
                imgProfileLarge.ImageUrl = ResolveUrl("~/Images/ProfileImages/default-driver.png");

            if (ddlTheme.Items.FindByValue(currentUser.Theme) != null)
                ddlTheme.SelectedValue = currentUser.Theme;
            else
                ddlTheme.SelectedValue = "light";
        }

        protected void btnEnterEdit_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            pnlViewMode.Visible = false;
            pnlEditMode.Visible = true;
            btnEnterEdit.Visible = false;
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            LoadUserProfile();
            pnlEditMode.Visible = false;
            pnlViewMode.Visible = true;
            btnEnterEdit.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            User currentUser = (User)Session["User"];
            string newProfilePic = currentUser.ProfilePicture;

            if (fuProfilePicture.HasFile)
            {
                string extension = Path.GetExtension(fuProfilePicture.FileName).ToLower();
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                {
                    string folderPath = Server.MapPath("~/Images/ProfileImages/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string uniqueFileName = Guid.NewGuid().ToString() + extension;
                    fuProfilePicture.SaveAs(Path.Combine(folderPath, uniqueFileName));
                    newProfilePic = "Images/ProfileImages/" + uniqueFileName;
                }
                else
                {
                    lblStatus.CssClass = "validation-msg";
                    lblStatus.Text = "Only .jpg, .jpeg, or .png files are allowed.";
                    return;
                }
            }

            User updatedUser = new User(
                currentUser.ID,
                currentUser.UserName,
                string.IsNullOrEmpty(txtNewPassword.Text) ? currentUser.PassWord : txtNewPassword.Text,
                txtEmail.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                newProfilePic,
                ddlGender.SelectedValue,
                ddlFavoriteDriver.SelectedValue,
                ddlFavoriteTeam.SelectedValue,
                ddlTheme.SelectedValue
            );

            UserDB userDb = new UserDB();
            int rowsAffected = userDb.Update(updatedUser);

            if (rowsAffected > 0)
            {
                Session["User"] = updatedUser;
                LoadUserProfile();

                Site1 master = this.Master as Site1;
                if (master != null)
                    master.RefreshNavbar();

                pnlEditMode.Visible = false;
                pnlViewMode.Visible = true;
                btnEnterEdit.Visible = true;

                lblStatus.CssClass = "success-msg";
                lblStatus.Text = "Profile updated successfully.";
            }
            else
            {
                lblStatus.CssClass = "validation-msg";
                lblStatus.Text = "Failed to update profile. Please try again.";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }
    }
}