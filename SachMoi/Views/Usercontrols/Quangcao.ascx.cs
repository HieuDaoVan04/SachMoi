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
    public partial class Quangcao : System.Web.UI.UserControl
    {
        public string Loai = "ngaunhien"; // mặc định hiển thị ngẫu nhiên

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadQuangCao();
            }
        }

        private void LoadQuangCao()
        {
            string query = "";
            if (Loai == "conhan")
            {
                query = "SELECT * FROM QUANG_CAO WHERE Ngay_het_han >= GETDATE()";
            }
            else
            {
                query = "SELECT TOP 3 * FROM QUANG_CAO ORDER BY NEWID()";
            }

            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptQC.DataSource = dt;
                rptQC.DataBind();
            }
        }
    }
}