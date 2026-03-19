using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using System.Data;
using BusinessObject;
using System.Web.SessionState;
using System.IO;

namespace AkshPatal.UI
{
    public partial class CaseTranRpt : System.Web.UI.Page
    {
        PentahoDAL objDAL = null;
        string url = string.Empty;
        string reportkey, reporturl, AuthKey, Apiurl = string.Empty;
        DataTable dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objDAL = new PentahoDAL();
                //DataTable dt = objDAL.GetPentahoParametrs(Session["FormIDCode"].ToString());

                string LoginID = Convert.ToString(((UserLoginBO)Session["UserLogin"]).EntityCode);//((System.Web.UI.WebControls.Label)this.Master.FindControl("lblcode")).Text.Trim();
                //"24002012";
                if (!IsPostBack)
                {
                    dt = objDAL.GetReport("All", LoginID);
                    if (dt.Rows.Count > 0)
                    {
                        btnExportToExcel.Visible = true;
                        Session["Dt"] = dt;

                        DataView dataView = new DataView(dt);
                        GridView1.DataSource = dataView;
                        GridView1.DataBind();

                        //GridView1.DataSource = dt;
                        //GridView1.DataBind();
                    }
                    else
                    {
                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "No Record Found";
                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        btnExportToExcel.Visible = false;
                        GridView1.EmptyDataText = "No Record Found";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    string reportAPI = dt.Rows[0]["PHReportAPI_Url"].ToString();
            //    string ReportServerIP = dt.Rows[0]["PHReportServerIP"].ToString();
            //    string ReportURL = ReportServerIP + "" + dt.Rows[0]["PHReportURL"].ToString();
            //    string reportkey = "&reportKey=";

            //    string AuthKey = Session["SsoAuthKey"].ToString();

            //    ReportURL = Server.UrlEncode(ReportURL);

            //    url = reportAPI + AuthKey + reportkey + ReportURL;

            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('" + url + "','_newtab');", true);
            //}
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                dt = (DataTable)Session["Dt"];
                GridView1.PageIndex = e.NewPageIndex;
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        public void ExportDataSetToExcel(DataTable dt, string filename)
        {
            try
            {
                HttpResponse response = HttpContext.Current.Response;
                HttpSessionState objsession = HttpContext.Current.Session;

                response.Clear();
                response.Charset = "";
                response.ContentType = "application/ms-Excel";
                response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", filename));

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {

                        DataGrid dg = new DataGrid();
                        dg.DataSource = dt;
                        dg.DataBind();
                        dg.RenderControl(htw);
                        response.Write(sw.ToString());
                        response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                ExportDataSetToExcel((DataTable)Session["Dt"], "Case_Tran_Report");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }




       

        //1000001246
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                PentahoDAL objDAL = new PentahoDAL();
                if (e.CommandName == "Heasing")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string Contract_NO = row.Cells[2].Text;
                    string Case_NO = row.Cells[3].Text;
                    string Type = "1";
                    DataTable dtRPT = new DataTable();
                    //dtRPT = objDAL.GetReportforpoppupHeasing(Contract_NO, Case_NO, Type);
                    Gridpopup.DataSource = dtRPT;
                    Gridpopup.DataBind();

                    if (dtRPT.Rows.Count == 0)
                    {
                        lblhearing.Visible = true;
                        lblhearing.Text = "No Data Found.";
                    }
                    this.ModalPopupExtender1.Show();
                }
                if (e.CommandName == "cases")
                {

                    GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                    string Contract_NO = row.Cells[2].Text;
                    string Case_NO = row.Cells[3].Text;
                    string Type = "2";
                    DataTable dtRPT = new DataTable();
                    //dtRPT = objDAL.GetReportforpoppupHeasing(Contract_NO, Case_NO, Type);
                    Gridpopup.DataSource = dtRPT;
                    Gridpopup.DataBind();
                    if (dtRPT.Rows.Count == 0)
                    {
                        lblhearing.Visible = true;
                        lblhearing.Text = "No Data Found.";
                    }
                    this.ModalPopupExtender1.Show();

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.ModalPopupExtender1.Hide();
                lblhearing.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
         

    }
}