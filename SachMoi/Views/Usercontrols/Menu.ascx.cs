using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi
{
    public partial class Menu : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KiemTraDangNhap();
            }
        }

        private void KiemTraDangNhap()
        {
            if (Session["username"] != null)
            {
                // Đã đăng nhập
                lnkLogin.Visible = false;
                lnkRegister.Visible = false;

                lnkAccount.Visible = true;
                btnLogout.Visible = true;

                lnkAccount.Text = "Xin chào, " + Session["username"].ToString();
            }
            else
            {
                // Chưa đăng nhập
                lnkLogin.Visible = true;
                lnkRegister.Visible = true;

                lnkAccount.Visible = false;
                btnLogout.Visible = false;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Views/Pages/DangNhap.aspx");
        }

    }
}