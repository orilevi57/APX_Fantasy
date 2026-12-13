using DALBL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UI
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["User"] != null)
                {
                    btnHeroAction.Text = "Manage My Fantasy Team";
                }

                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            // טעינת קבוצות הפנטזי לטבלת הדירוג
            FantasyTeamDB teamDb = new FantasyTeamDB();
            FantasyTeamLst teams = teamDb.SelectAll();
            gvStandings.DataSource = teams;
            gvStandings.DataBind();

            // טעינת לוח המרוצים
            RaceDB raceDb = new RaceDB();
            RaceLst races = raceDb.SelectAll();
            gvRaces.DataSource = races;
            gvRaces.DataBind();
        }

        protected void btnHeroAction_Click(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {
                Response.Redirect("MyTeam.aspx");
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}