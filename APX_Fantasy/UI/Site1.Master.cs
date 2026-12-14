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
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // זיהוי שם העמוד הנוכחי והסתרת הקישור אליו בתפריט
            string currentPage = Path.GetFileName(Request.Path).ToLower();

            hlHome.Visible = (currentPage != "default.aspx" && currentPage != "");
            hlLogin.Visible = (currentPage != "login.aspx");
            hlRegister.Visible = (currentPage != "register.aspx");
            hlMyTeam.Visible = (currentPage != "myteam.aspx");

            if (Session["User"] != null)
            {
                User currentUser = (User)Session["User"];
                pnlGuest.Visible = false;
                pnlLoggedIn.Visible = true;

                if (!string.IsNullOrEmpty(currentUser.ProfilePicture))
                {
                    imgNavProfile.ImageUrl = ResolveUrl("~/" + currentUser.ProfilePicture);
                }
                else
                {
                    imgNavProfile.ImageUrl = ResolveUrl("~/Images/ProfileImages/default-driver.png");
                }
            }
            else
            {
                pnlGuest.Visible = true;
                pnlLoggedIn.Visible = false;
            }

            bodyTag.Attributes["data-theme"] = CurrentTheme;
            RefreshNavbar();//בשביל עדכון תמונת פרופיל
        }
        public void RefreshNavbar()
        {
            bodyTag.Attributes["data-theme"] = CurrentTheme;
            if (Session["User"] != null)
            {
                User currentUser = (User)Session["User"];
                pnlGuest.Visible = false;
                pnlLoggedIn.Visible = true;

                if (!string.IsNullOrEmpty(currentUser.ProfilePicture))
                {
                    imgNavProfile.ImageUrl = ResolveUrl("~/" + currentUser.ProfilePicture);
                }
                else
                {
                    imgNavProfile.ImageUrl = ResolveUrl("~/Images/ProfileImages/default-driver.png");
                }
            }
            else
            {
                pnlGuest.Visible = true;
                pnlLoggedIn.Visible = false;
            }
        }
        public string CurrentTheme
        {
            get
            {
                if (Session["User"] != null)
                {
                    User u = (User)Session["User"];
                    return string.IsNullOrEmpty(u.Theme) ? "light" : u.Theme;
                }
                return "light"; // ברירת מחדל לאורחים
            }
        }
    }
}