using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessObject;
using System.Configuration;

namespace AkshPatal.ExcelExport
{
    public partial class LinkToNoticeProcess : System.Web.UI.Page
    {
        string UserID = string.Empty;
        string sysCode = "PWDAPP00003";//TEST : "PWDAPP00003"   LIVE : "SANAPP00001"
        string URL = ConfigurationManager.AppSettings["LinkProcessURL"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            UserID = Convert.ToString(Session["UId"]);
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect(URL + "?UserId=" + UserID + "&SysCode=" + sysCode + "&PageName=Request");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect(URL + "?UserId=" + UserID + "&SysCode=" + sysCode + "&PageName=Confirm");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            Response.Redirect(URL + "?UserId=" + UserID + "&SysCode=" + sysCode + "&PageName=ConfirmUpl");
        }
    }
}