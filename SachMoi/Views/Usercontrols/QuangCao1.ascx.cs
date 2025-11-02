using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SachMoi.Views.Usercontrols
{
    public partial class QuangCao1 : System.Web.UI.UserControl
    {
        protected int index
        {
            get
            {
                return ViewState["qc_index"] != null ? (int)ViewState["qc_index"] : 0;
            }
            set
            {
                ViewState["qc_index"] = value;
            }
        }

        string[] qcImages = new string[]
        {
    "~/Assets/Images/QC_01.gif",
    "~/Assets/Images/QC_02.gif",
    "~/Assets/Images/QC_03.gif"
        };
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                imgQC.ImageUrl = qcImages[0];
                index = 0;
            }

        }
        protected void tmQC_Tick(object sender, EventArgs e)
        {
            index = (index + 1) % qcImages.Length;
            imgQC.ImageUrl = qcImages[index];
        }
    }
}