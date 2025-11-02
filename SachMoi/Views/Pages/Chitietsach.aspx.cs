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
    public partial class Chitietsach : System.Web.UI.Page
    {
        string ms;
        protected void Page_Load(object sender, EventArgs e)
        {
            ms = Request.QueryString["ms"];
            if (!IsPostBack && !string.IsNullOrEmpty(ms))
            {
                LoadChiTietSach(ms);
            }
        }

        private void LoadChiTietSach(string ms)
        {
            string connStr = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT s.Ten_sach, s.Don_gia, s.Mo_ta, s.Hinh_minh_hoa, n.Ten_nha_xuat_ban " +
              "FROM SACH s JOIN NHA_XUAT_BAN n ON s.Mnxb = n.Mnxb WHERE s.Ms = @Ms";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ms", ms);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Page.Title = reader["Ten_sach"].ToString();
                    lblTenSach.Text = reader["Ten_sach"].ToString();
                    lblGia.Text = string.Format("{0:#,##0} VND", reader["Don_gia"]);
                    lblMoTa.Text = reader["Mo_ta"].ToString();
                    lblNXB.Text = reader["Ten_nha_xuat_ban"].ToString();
                    imgSach.Src = "~/Assets/Images/Upload/" + reader["Hinh_minh_hoa"].ToString() +".jpg";                  
                    pnlSach.Visible = true;
                }
                else
                {
                    lblThongBao.Text = "Không tìm thấy sách.";
                }
            }
        }

        protected void btnThemGio_Click(object sender, EventArgs e)
        {
            // Tạo giỏ nếu chưa có
            DataTable gioHang;
            if (Session["GioHang"] == null)
            {
                gioHang = new DataTable();
                gioHang.Columns.Add("Ms");
                gioHang.Columns.Add("TenSach");
                gioHang.Columns.Add("DonGia", typeof(decimal));
                gioHang.Columns.Add("SoLuong", typeof(int));
                gioHang.Columns.Add("ThanhTien", typeof(decimal));
            }
            else
            {
                gioHang = (DataTable)Session["GioHang"];
            }

            // Kiểm tra sách đã có trong giỏ chưa
            DataRow row = gioHang.Select("Ms='" + ms + "'").FirstOrDefault();
            if (row != null)
            {
                row["SoLuong"] = Convert.ToInt32(row["SoLuong"]) + 1;
                row["ThanhTien"] = Convert.ToDecimal(row["DonGia"]) * Convert.ToInt32(row["SoLuong"]);
            }
            else
            {
                DataRow newRow = gioHang.NewRow();
                newRow["Ms"] = ms;
                newRow["TenSach"] = lblTenSach.Text;
                newRow["DonGia"] = decimal.Parse(lblGia.Text.Replace(" VND", "").Replace(",", ""));
                newRow["SoLuong"] = 1;
                newRow["ThanhTien"] = newRow["DonGia"];
                gioHang.Rows.Add(newRow);
            }

            Session["GioHang"] = gioHang;
            lblThongBao.Text = "Đã thêm vào giỏ hàng!";
        }
    }
}