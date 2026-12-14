using System;
using System.IO;
using System.Web.UI;
using DALBL;

namespace UI
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["User"] != null)
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string userName = txtUserName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string gender = ddlGender.SelectedValue;
            string favoriteDriver = ddlFavoriteDriver.SelectedValue;
            string favoriteTeam = ddlFavoriteTeam.SelectedValue;
            string password = txtPassword.Text;

            UserDB userDb = new UserDB();

            // בדיקה אם שם המשתמש כבר קיים במערכת
            UserLst allUsers = userDb.SelectAll();
            foreach (User u in allUsers)
            {
                if (u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Username is already taken. Please choose another.";
                    return;
                }
            }

            // טיפול בהעלאת תמונת פרופיל לתיקייה מקומית
            string profilePicPath = "Images/ProfileImages/default-driver.png";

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

                    profilePicPath = "Images/ProfileImages/" + uniqueFileName;
                }
                else
                {
                    lblMessage.Text = "Only .jpg, .jpeg, or .png files are allowed for profile picture.";
                    return;
                }
            }

            // יצירת עצם המשתמש החדש כולל הנהג והקבוצה המועדפת
            User newUser = new User(
                userName,
                password,
                email,
                firstName,
                lastName,
                profilePicPath,
                gender,
                favoriteDriver,
                favoriteTeam
            );

            int rowsAffected = userDb.Insert(newUser);

            if (rowsAffected > 0)
            {
                Session["User"] = newUser;
                Response.Redirect("Default.aspx");
            }
            else
            {
                lblMessage.Text = "Registration failed. Please try again later.";
            }
        }
    }
}