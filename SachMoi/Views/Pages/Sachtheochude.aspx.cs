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
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string mcd = Request.QueryString["mcd"];
                if (!string.IsNullOrEmpty(mcd))
                {
                    LoadTenChuDe(mcd);
                    LoadSachTheoChuDe(mcd);
                }
            }
        }

        private void LoadTenChuDe(string mcd)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT Ten_chu_de FROM CHU_DE WHERE Mcd = @Mcd";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Mcd", mcd);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    litChuDe.Text = result.ToString();
                }
            }
        }

        private void LoadSachTheoChuDe(string mcd)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT Ms, Ten_sach, Don_gia, Don_vi_tinh, Ngay_cap_nhat, Hinh_minh_hoa 
                               FROM SACH WHERE Mcd = @Mcd";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Mcd", mcd);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptSach.DataSource = dt;
                rptSach.DataBind();
            }
        }
    }
}