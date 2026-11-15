using DALBL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace test
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        private void BindGrid()
        {
            // 2. יצירת מופע של מחלקת ה-DB המתאימה ושליפת הנתונים
            RaceDB driverDb = new RaceDB();
            RaceLst drivers = driverDb.SelectAll();

            // 3. קישור הרשימה לפקד ה-GridView וביצוע DataBind
            GridView1.DataSource = drivers;
            GridView1.DataBind();
        }
    }
}