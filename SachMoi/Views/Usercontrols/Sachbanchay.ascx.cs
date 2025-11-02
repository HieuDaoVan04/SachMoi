using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Usercontrols
{
    public partial class Sachbanchay : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSachBanChay();
            }
        }

        private void LoadSachBanChay()
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = "SELECT TOP 5 Ms, Ten_sach FROM SACH ORDER BY So_luong_ban DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                rptBanChay.DataSource = reader;
                rptBanChay.DataBind();
            }
        }
    }
}