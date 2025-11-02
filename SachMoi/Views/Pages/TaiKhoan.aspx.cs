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
    public partial class TaiKhoan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblTen.Text = Session["username"].ToString();
                LoadThongTinNguoiDung();
            }
        }

        private void LoadThongTinNguoiDung()
        {
            string username = Session["username"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string sql = "SELECT Ho_ten, Email, Dien_thoai FROM KHACH_HANG WHERE Ten_dang_nhap = @username";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblHoTen.Text = reader["Ho_ten"].ToString();
                    lblEmail.Text = reader["Email"].ToString();
                    lblDienThoai.Text = reader["Dien_thoai"].ToString();
                }
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Views/Pages/DangNhap.aspx");
        }
    }
}