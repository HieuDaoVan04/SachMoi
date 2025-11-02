using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Usercontrols
{
    public partial class Giohang : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
                HienThiThongTinGioHang();
                DemSoDonHang();
            }
        }

        private void HienThiThongTinGioHang()
        {
            if (Session["GioHang"] != null)
            {
                DataTable dt = (DataTable)Session["GioHang"];
                int tongSoLuong = 0;
                decimal tongTien = 0;

                foreach (DataRow row in dt.Rows)
                {
                    tongSoLuong += Convert.ToInt32(row["SoLuong"]);
                    tongTien += Convert.ToDecimal(row["DonGia"]) * Convert.ToInt32(row["SoLuong"]);
                }

                lblSoLuong.Text = tongSoLuong.ToString();
                lblTongTien.Text = tongTien.ToString("#,##0");
            }
            
            else
            {
                lblSoLuong.Text = "0";
                lblTongTien.Text = "0";
              
            }
            if (Session["SoDonHang"] != null)
            {
                lblSoDonHang.Text = Session["SoDonHang"].ToString();
            }
            else
            {
                lblSoDonHang.Text = "0";
            }


        }

        private void DemSoDonHang()
        {
            if (Session["MaKH"] != null)
            {
                string maKH = Session["MaKH"].ToString();
                string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT COUNT(*) FROM DON_DAT_HANG WHERE Mkh = @mkh";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@mkh", maKH);
                    conn.Open();
                    int soDon = (int)cmd.ExecuteScalar();

                    lblSoDonHang.Text = soDon.ToString();
                    Session["SoDonHang"] = soDon;
                }
            }
            else
            {
                lblSoDonHang.Text = "0";
            }
        }

    }
}