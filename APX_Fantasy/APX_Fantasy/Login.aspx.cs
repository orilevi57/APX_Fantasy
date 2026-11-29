using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DALBL;
namespace APX_Fantasy
{
    public partial class Login : System.Web.UI.Page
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
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            UserDB userDb = new UserDB();
            User loggedUser = userDb.Login(userName, password);

            if (loggedUser != null)
            {
                Session["User"] = loggedUser;
                Response.Redirect("Default.aspx");
            }
            else
            {
                lblError.Text = "Invalid username or password. Please try again.";
            }
        }
    }
}