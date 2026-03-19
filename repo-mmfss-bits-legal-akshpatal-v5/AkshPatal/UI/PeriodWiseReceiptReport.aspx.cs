using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class PeriodWiseReceiptReport : System.Web.UI.Page
    {
        UploadContractDetailBO upload_contract_dtl = null;
        UploadContractDetailBAL upload_contract_dtl_BAL = null;
        string Err = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
                if (!IsPostBack)
                {
                    fillYYYYMMFrom();
                    fillYYYYMMTo();
                    pnlProcessDtl.Visible = false;
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        private void fillYYYYMMFrom()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.Getyyyymm();
                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymmFrom.DataSource = dtType;
                    ddlyyyymmFrom.DataTextField = "F_YYYYMM";
                    ddlyyyymmFrom.DataValueField = "F_ID";
                    ddlyyyymmFrom.DataBind();
                    ddlyyyymmFrom.Items.Insert(0, "----Select an option----");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        private void fillYYYYMMTo()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.Getyyyymm();
                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymmTo.DataSource = dtType;
                    ddlyyyymmTo.DataTextField = "F_YYYYMM";
                    ddlyyyymmTo.DataValueField = "F_ID";
                    ddlyyyymmTo.DataBind();
                    ddlyyyymmTo.Items.Insert(0, "----Select an option----");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }

        private bool Validation()
        {
            try
            {
                bool bl = true;
                if (ddlyyyymmFrom.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select From Notice Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    bl = false;
                }
                else if (ddlyyyymmTo.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select To Notice Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    bl = false;
                }

                return bl;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return false;

            }

        }
        private void BindGrid()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymmFrom = ddlyyyymmFrom.SelectedItem.Text;
                upload_contract_dtl.yyyymmTo = ddlyyyymmTo.SelectedItem.Text;
                upload_contract_dtl.Contract_No = txtContractNo.Text.Trim();

                DataTable dt = upload_contract_dtl_BAL.GetReceiptReport(upload_contract_dtl, ref Err);
                //if (dt.Rows.Count > 0)
                //{
                gvReport.DataSource = dt;
                gvReport.DataBind();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
            //}
        }
        private void Reset()
        {
            try
            {
                ddlyyyymmFrom.SelectedIndex = 0;
                ddlyyyymmTo.SelectedIndex = 0;
                txtContractNo.Text = string.Empty;
                pnlProcessDtl.Visible = false;
                pnldownloadReport.Visible = false;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void imgbtnValid_Click(object sender, ImageClickEventArgs e)
        {
            try
            {

                //Page.ClientScript.RegisterStartupScript(this.GetType(), "click", "", true);
                DownloadReport();


                //Page.Response.Redirect(Page.Request.Url.ToString(), true);
                // ShowPopup.Hide();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        private void DownloadReport()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymmFrom = ddlyyyymmFrom.SelectedItem.Text;
                upload_contract_dtl.yyyymmTo = ddlyyyymmTo.SelectedItem.Text;
                upload_contract_dtl.Contract_No = txtContractNo.Text.Trim();
                DataTable dt = upload_contract_dtl_BAL.GetReceiptReport(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    //Create a dummy GridView
                    GridView GridView1 = new GridView();
                    GridView1.RowDataBound += new GridViewRowEventHandler(GridView1_RowDataBound);
                    GridView1.AllowPaging = false;
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    Response.Clear();
                    string style = @"<style> TD { mso-number-format:\@; } </style>";
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition",
                            "attachment;filename=ReceiptReport.xls");

                    Response.Charset = "";
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.Write(style);
                    StringWriter sw = new StringWriter();
                    HtmlTextWriter hw = new HtmlTextWriter(sw);
                    GridView1.RenderControl(hw);
                    Response.Output.Write(sw.ToString());

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "click", "EnabledAprBtn();", true);
                    Response.Flush();
                    Response.End();

                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

              //  throw ex;
            }
        }
        void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Center;
                    e.Row.Cells[0].VerticalAlign = VerticalAlign.Middle;
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {

                if (Validation())
                {
                    if (!String.IsNullOrEmpty(txtContractNo.Text.Trim()))
                    {
                        pnlProcessDtl.Visible = true;
                        pnldownloadReport.Visible = false;
                        BindGrid();
                    }
                    else
                    {
                        pnlProcessDtl.Visible = false;
                        pnldownloadReport.Visible = true;
                    }

                }

            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.ToString();
                ((UpdatePanel)this.Master.FindControl("update")).Update();

                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                Reset();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlyyyymmFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                pnlProcessDtl.Visible = false;
                pnldownloadReport.Visible = false;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlyyyymmTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                pnlProcessDtl.Visible = false;
                pnldownloadReport.Visible = false;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}