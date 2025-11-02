using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;

namespace SachMoi.Views.Pages
{
    public partial class ChiTietDonHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["sdh"] != null)
            {
                string sdh = Request.QueryString["sdh"];
                LoadThongTinDon(sdh);
                LoadChiTietDon(sdh);
            }
        }

        private void LoadThongTinDon(string sdh)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT Sdh, Ngay_dat_hang, Tri_gia FROM DON_DAT_HANG WHERE Sdh = @sdh";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sdh", sdh);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblSdh.Text = reader["Sdh"].ToString();
                    lblNgayDat.Text = Convert.ToDateTime(reader["Ngay_dat_hang"]).ToString("dd/MM/yyyy");
                    lblTriGia.Text = Convert.ToDecimal(reader["Tri_gia"]).ToString("#,##0");
                }
            }
        }

        private void LoadChiTietDon(string sdh)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT s.Ten_sach,s.Hinh_minh_hoa, c.Don_gia, c.So_luong, c.Thanh_tien
                    FROM CT_DAT_HANG c
                    INNER JOIN SACH s ON c.Ms = s.Ms
                    WHERE c.Sdh = @sdh";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sdh", sdh);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptChiTiet.DataSource = dt;
                rptChiTiet.DataBind();
            }
        }
        
    }
}