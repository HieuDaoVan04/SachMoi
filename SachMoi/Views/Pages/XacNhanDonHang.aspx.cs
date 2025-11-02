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
    public partial class XacNhanDonHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null || Session["GioHang"] == null)
            {
                Response.Redirect(ResolveUrl("~/Views/Pages/DangNhap.aspx"));
                return;
            }

            if (!IsPostBack)
                LoadGioHang();
        }

        private void LoadGioHang()
        {
            DataTable dt = (DataTable)Session["GioHang"];
            rptGioHang.DataSource = dt;
            rptGioHang.DataBind();

            decimal tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }

            lblTongTien.Text = tongTien.ToString("#,##0") + " VND";
        }

        protected void btnDatHang_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                    // 1. Lấy Mkh từ Ten_dang_nhap
                    string sqlGetMkh = "SELECT Mkh FROM KHACH_HANG WHERE Ten_dang_nhap = @tdn";
                    SqlCommand cmdMkh = new SqlCommand(sqlGetMkh, conn, trans);
                    cmdMkh.Parameters.AddWithValue("@tdn", Session["username"].ToString());

                    int mkh = (int)cmdMkh.ExecuteScalar();

                    // Lưu MaKH vào Session để dùng toàn site
                    Session["MaKH"] = mkh;

                    // 2. Tính tổng tiền
                    DataTable dt = (DataTable)Session["GioHang"];
                    decimal tongTien = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        tongTien += Convert.ToDecimal(row["ThanhTien"]);
                    }

                    // 3. Đếm số đơn để cập nhật Session["SoDonHang"]
                    string countSql = "SELECT COUNT(*) FROM DON_DAT_HANG WHERE Mkh = @mkh";
                    SqlCommand cmdCount = new SqlCommand(countSql, conn, trans);
                    cmdCount.Parameters.AddWithValue("@mkh", mkh);
                    int soDonHienTai = (int)cmdCount.ExecuteScalar();
                    Session["SoDonHang"] = soDonHienTai + 1;

                    // 4. Thêm vào DON_DAT_HANG và lấy Sdh mới
                    string sqlDon = @"INSERT INTO DON_DAT_HANG (Mkh, Ngay_dat_hang, Tri_gia, Da_giao_hang)
                                      OUTPUT INSERTED.Sdh
                                      VALUES (@Mkh, @NgayDat, @TriGia, 0)";
                    SqlCommand cmdDon = new SqlCommand(sqlDon, conn, trans);
                    cmdDon.Parameters.AddWithValue("@Mkh", mkh);
                    cmdDon.Parameters.AddWithValue("@NgayDat", DateTime.Now);
                    cmdDon.Parameters.AddWithValue("@TriGia", tongTien);
                    int sdh = (int)cmdDon.ExecuteScalar();

                    // 5. Thêm từng dòng vào CT_DAT_HANG
                    foreach (DataRow row in dt.Rows)
                    {
                        string sqlCT = @"INSERT INTO CT_DAT_HANG (Sdh, Ms, So_luong, Don_gia, Thanh_tien)
                                         VALUES (@Sdh, @Ms, @SL, @DonGia, @ThanhTien)";
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@Sdh", sdh);
                        cmdCT.Parameters.AddWithValue("@Ms", row["Ms"]);
                        cmdCT.Parameters.AddWithValue("@SL", row["SoLuong"]);
                        cmdCT.Parameters.AddWithValue("@DonGia", row["DonGia"]);
                        cmdCT.Parameters.AddWithValue("@ThanhTien", row["ThanhTien"]);
                        cmdCT.ExecuteNonQuery();
                    }

                    // Thành công
                    trans.Commit();

                    Session["GioHang"] = null;
                    Session["DonHangMoi"] = sdh;

                    lblThongBao.ForeColor = System.Drawing.Color.Green;
                    lblThongBao.Text = "Đặt hàng thành công!";
                    btnDatHang.Enabled = false;

                    Response.Redirect("~/Views/Pages/Index.aspx");
                }
                catch (Exception ex)
                {
                    // Chỉ rollback nếu còn transaction
                    if (trans != null && trans.Connection != null)
                    {
                        trans.Rollback();
                    }

                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                    lblThongBao.Text = "Đặt hàng thất bại! Vui lòng thử lại.";
                }
            }
        }
    }
}