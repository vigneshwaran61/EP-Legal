using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


namespace AkshPatal.UI
{
    public partial class Report : System.Web.UI.Page
    {
        PentahoDAL objDAL = null;
        string url = string.Empty;
        string reportkey, reporturl, AuthKey, Apiurl = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                objDAL = new PentahoDAL();
                DataTable dt = objDAL.GetPentahoParametrs(Session["FormIDCode"].ToString());

                if (dt != null && dt.Rows.Count > 0)
                {
                    string reportAPI = dt.Rows[0]["PHReportAPI_Url"].ToString();
                    string ReportServerIP = dt.Rows[0]["PHReportServerIP"].ToString();
                    string ReportURL = ReportServerIP + "" + dt.Rows[0]["PHReportURL"].ToString();
                    string reportkey = "&reportKey=";

                    string AuthKey = Session["SsoAuthKey"].ToString();

                    ReportURL = Server.UrlEncode(ReportURL);

                    url = reportAPI + AuthKey + reportkey + ReportURL;

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('" + url + "','_newtab');", true);
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}