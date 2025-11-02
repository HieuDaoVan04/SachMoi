using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Pages
{
    public partial class DangNhap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Không làm gì khi load lần đầu
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;

            // ✅ Lấy cả Mkh và tên KH
            string sql = "SELECT Mkh FROM KHACH_HANG WHERE Ten_dang_nhap = @username AND Mat_khau = @password";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    // ✅ result chính là Mkh
                    string maKH = result.ToString();

                    Session["MaKH"] = maKH;                  // 🔥 mã khách hàng duy nhất
                    Session["username"] = username;          // tên đăng nhập
                    Session["TenDangNhap"] = username;

                    Response.Redirect("~/Views/Pages/TaiKhoan.aspx");
                }
                else
                {
                    lblThongBao.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                }
            }
        }

    }
}
