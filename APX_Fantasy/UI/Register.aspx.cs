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
            string profilePicPath = "Images/ProfileImages/default-driver.png"; // תמונת ברירת מחדל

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

                    // יצירת שם קובץ ייחודי כדי למנוע דריסת תמונות של משתמשים אחרים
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

            // יצירת עצם המשתמש החדש עם כל התכונות והכנסתו למסד הנתונים
            User newUser = new User(userName, password, email, firstName, lastName, profilePicPath, gender);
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



