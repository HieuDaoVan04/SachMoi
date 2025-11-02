using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Pages
{
    public partial class Sachtheonxb : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["mnxb"] != null)
            {
                string mnxb = Request.QueryString["mnxb"];
                LoadTenNXB(mnxb);
                LoadSachTheoNXB(mnxb);
            }
        }

        private void LoadTenNXB(string mnxb)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = "SELECT Ten_nha_xuat_ban FROM NHA_XUAT_BAN WHERE Mnxb = @mnxb";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mnxb", mnxb);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    litNXB.Text = result.ToString();
            }
        }

        private void LoadSachTheoNXB(string mnxb)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = @"SELECT Ms, Ten_sach, Don_gia, Ngay_cap_nhat, Hinh_minh_hoa
                           FROM SACH WHERE Mnxb = @mnxb";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mnxb", mnxb);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptSach.DataSource = dt;
                rptSach.DataBind();
            }
        }
    }
}