using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Pages
{
    public partial class GioHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadGioHang();
        }

        private void LoadGioHang()
        {
            if (Session["GioHang"] != null)
            {
                DataTable dt = (DataTable)Session["GioHang"];
                rptGioHang.DataSource = dt;
                rptGioHang.DataBind();
                CapNhatTongTien();
            }
            else
            {
                rptGioHang.DataSource = null;
                rptGioHang.DataBind();
                lblTongTien.Text = "0 ₫";
            }
        }

        protected void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            RepeaterItem item = (RepeaterItem)txt.NamingContainer;
            int index = item.ItemIndex;

            DataTable dt = Session["GioHang"] as DataTable;

            if (dt != null && index >= 0 && index < dt.Rows.Count)
            {
                int soLuong = 1;
                if (!int.TryParse(txt.Text.Trim(), out soLuong) || soLuong <= 0)
                    soLuong = 1;

                dt.Rows[index]["SoLuong"] = soLuong;

                decimal donGia = Convert.ToDecimal(dt.Rows[index]["DonGia"]);
                dt.Rows[index]["ThanhTien"] = donGia * soLuong;

                Session["GioHang"] = dt;
                rptGioHang.DataSource = dt;
                rptGioHang.DataBind();
            }

            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal tongTien = 0;
            if (Session["GioHang"] != null)
            {
                DataTable dt = (DataTable)Session["GioHang"];
                foreach (DataRow row in dt.Rows)
                {
                    tongTien += Convert.ToDecimal(row["ThanhTien"]);
                }
            }

            lblTongTien.Text = tongTien.ToString("#,##0") + " VND";
        }

        protected void rptGioHang_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (Session["GioHang"] == null) return;

            DataTable dt = (DataTable)Session["GioHang"];
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Xoa")
            {
                dt.Rows.RemoveAt(index);
            }
            else if (e.CommandName == "CapNhat")
            {
                TextBox txtSoLuong = (TextBox)e.Item.FindControl("txtSoLuong");
                int soLuong = 1;
                if (int.TryParse(txtSoLuong.Text, out soLuong) && soLuong > 0)
                {
                    decimal donGia = Convert.ToDecimal(dt.Rows[index]["DonGia"]);
                    dt.Rows[index]["SoLuong"] = soLuong;
                    dt.Rows[index]["ThanhTien"] = soLuong * donGia;
                }
            }

            Session["GioHang"] = dt;
            LoadGioHang();
        }

        protected void btnMuaHang_Click(object sender, EventArgs e)
        {
            if (Session["GioHang"] != null && ((DataTable)Session["GioHang"]).Rows.Count > 0)
            {
                Response.Redirect("~/Views/Pages/XacNhanDonHang.aspx");
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Giỏ hàng rỗng.');", true);
            }
        }

    }
}
