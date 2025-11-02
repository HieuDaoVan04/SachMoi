using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Usercontrols
{
    public partial class Nhaxuatban : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadNXB();
        }

        private void LoadNXB()
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = "SELECT Mnxb, Ten_nha_xuat_ban FROM NHA_XUAT_BAN";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptNXB.DataSource = dt;
                rptNXB.DataBind();
            }
        }
    }
}