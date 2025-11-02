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
    public partial class LichSuDon : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadDonHang();
        }

        private void LoadDonHang()
        {
            if (Session["MaKH"] == null) return;

            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = "SELECT Sdh, Ngay_dat_hang, Tri_gia, Da_giao_hang FROM DON_DAT_HANG WHERE Mkh = @mkh ORDER BY Ngay_dat_hang DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mkh", Session["MaKH"]);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                rptDonHang.DataSource = reader;
                rptDonHang.DataBind();
            }
        }
        protected void rptDonHang_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            int sdh = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (e.CommandName == "HuyDon")
                {
                    // 1. Xóa chi tiết đơn
                    string sqlCT = "DELETE FROM CT_DAT_HANG WHERE Sdh = @sdh";
                    SqlCommand cmdCT = new SqlCommand(sqlCT, conn);
                    cmdCT.Parameters.AddWithValue("@sdh", sdh);
                    cmdCT.ExecuteNonQuery();

                    // 2. Xóa đơn
                    string sqlDon = "DELETE FROM DON_DAT_HANG WHERE Sdh = @sdh";
                    SqlCommand cmdDon = new SqlCommand(sqlDon, conn);
                    cmdDon.Parameters.AddWithValue("@sdh", sdh);
                    cmdDon.ExecuteNonQuery();

                    // 3. Trừ số đơn trong session
                    if (Session["SoDonHang"] != null)
                    {
                        int soDon = Convert.ToInt32(Session["SoDonHang"]);
                        Session["SoDonHang"] = Math.Max(0, soDon - 1);
                    }

                    // Reload lại dữ liệu
                    LoadDonHang();
                }
                else if (e.CommandName == "ThanhToan")
                {
                    // Cập nhật trạng thái đã thanh toán (tuỳ CSDL)
                    string sqlUpdate = "UPDATE DON_DAT_HANG SET Da_giao_hang = 1 WHERE Sdh = @sdh";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@sdh", sdh);
                    cmdUpdate.ExecuteNonQuery();

                    LoadDonHang();
                }
            }
        }

    }
}