using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Pages
{
    public partial class DangKy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();
            string hoten = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string dienthoai = txtDienThoai.Text.Trim();

            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1. Kiểm tra trùng tên đăng nhập
                string checkSql = "SELECT COUNT(*) FROM KHACH_HANG WHERE Ten_dang_nhap = @username";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@username", username);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    lblThongBao.Text = "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.";
                    return;
                }

                // 2. Thêm tài khoản mới
                string insertSql = @"INSERT INTO KHACH_HANG (Ten_dang_nhap, Mat_khau, Ho_ten, Email, Dien_thoai)
                                     VALUES (@username, @password, @hoten, @email, @dienthoai)";
                SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                insertCmd.Parameters.AddWithValue("@username", username);
                insertCmd.Parameters.AddWithValue("@password", password);
                insertCmd.Parameters.AddWithValue("@hoten", hoten);
                insertCmd.Parameters.AddWithValue("@email", email);
                insertCmd.Parameters.AddWithValue("@dienthoai", dienthoai);

                int rows = insertCmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    lblThongBao.ForeColor = System.Drawing.Color.Green;
                    lblThongBao.Text = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
                }
                else
                {
                    lblThongBao.Text = "Có lỗi xảy ra khi đăng ký. Vui lòng thử lại.";
                }
            }
        }
    }
}