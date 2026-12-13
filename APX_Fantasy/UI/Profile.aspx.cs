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
            // הגנת גישה - רק למשתמש מחובר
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

            txtFirstName.Text = currentUser.FirstName;
            txtLastName.Text = currentUser.LastName;
            txtEmail.Text = currentUser.Email;

            if (ddlGender.Items.FindByValue(currentUser.Gender) != null)
            {
                ddlGender.SelectedValue = currentUser.Gender;
            }

            if (!string.IsNullOrEmpty(currentUser.ProfilePicture))
            {
                imgProfileLarge.ImageUrl = ResolveUrl("~/" + currentUser.ProfilePicture);
            }
            else
            {
                imgProfileLarge.ImageUrl = ResolveUrl("~/Images/ProfileImages/default-driver.png");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            User currentUser = (User)Session["User"];

            currentUser.FirstName = txtFirstName.Text.Trim();
            currentUser.LastName = txtLastName.Text.Trim();
            currentUser.Email = txtEmail.Text.Trim();
            currentUser.Gender = ddlGender.SelectedValue;

            // עדכון סיסמה רק אם המשתמש הזין סיסמה חדשה
            if (!string.IsNullOrEmpty(txtNewPassword.Text))
            {
                currentUser.PassWord = txtNewPassword.Text;
            }

            // עדכון תמונת פרופיל אם הועלה קובץ חדש
            if (fuProfilePicture.HasFile)
            {
                string extension = Path.GetExtension(fuProfilePicture.FileName).ToLower();
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                {
                    string folderPath = Server.MapPath("~/Images/ProfileImages/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + extension;
                    fuProfilePicture.SaveAs(Path.Combine(folderPath, uniqueFileName));

                    currentUser.ProfilePicture = "Images/ProfileImages/" + uniqueFileName;
                }
                else
                {
                    lblStatus.CssClass = "validation-msg";
                    lblStatus.Text = "Only .jpg, .jpeg, or .png files are allowed.";
                    return;
                }
            }

            UserDB userDb = new UserDB();
            int rowsAffected = userDb.Update(currentUser);

            if (rowsAffected > 0)
            {
                // עדכון ה-Session ורענון הדף כדי שגם ה-Navbar יתעדכן מיד
                Session["User"] = currentUser;
                LoadUserProfile();
                Site1 master = this.Master as Site1;
                if (master != null)
                {
                    master.RefreshNavbar();
                }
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