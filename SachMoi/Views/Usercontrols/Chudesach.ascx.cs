using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi
{
    public partial class Chudesach : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadChuDe();
            }
        }

        private void LoadChuDe()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["QLBanSachConnectionString"].ConnectionString;
            string query = "SELECT Mcd, Ten_chu_de FROM CHU_DE";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                rptChuDe.DataSource = reader;
                rptChuDe.DataBind();
            }
        }
    }
}