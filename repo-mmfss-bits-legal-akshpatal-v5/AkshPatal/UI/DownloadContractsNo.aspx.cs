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
    public partial class DownloadContractsNos : System.Web.UI.Page
    {
        UploadContractDetailBO upload_contract_dtl = null;
        UploadContractDetailBAL upload_contract_dtl_BAL = null;
        string Err = string.Empty;
        int flag = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
                if (!IsPostBack)
                {
                    fillYYYYMM();
                    tr_ValidInvalid.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                
            }
        }
        protected void ddlyyyymm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlyyyymm.SelectedItem.Text != "Please Select")
                {
                    fillddlRefNo();
                    pnldownloadContract.Visible = false;
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select YYYYMM.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    pnldownloadContract.Visible = false;
                    ddlRefNo.Items.Clear();
                    ddlRefNo.Items.Insert(0, "Please Select");
                    tr_ValidInvalid.Visible = false;

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void fillYYYYMM()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.Getyyyymm();
                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymm.DataSource = dtType;
                    ddlyyyymm.DataTextField = "F_YYYYMM";
                    ddlyyyymm.DataValueField = "F_ID";
                    ddlyyyymm.DataBind();
                    ddlyyyymm.Items.Insert(0, "Please Select");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        private void fillddlRefNo()
        {
            try
            {

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                ddlRefNo.Items.Clear();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                DataTable dtType = upload_contract_dtl_BAL.GetRefNo(upload_contract_dtl, ref Err);
                if (dtType.Rows.Count > 0)
                {
                    ddlRefNo.DataSource = dtType;
                    ddlRefNo.DataTextField = "f_Reference_No";
                    ddlRefNo.DataValueField = "f_Reference_No";
                    ddlRefNo.DataBind();
                    ddlRefNo.Items.Insert(0, "Please Select");

                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Reference No Found For Selected Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    ddlRefNo.Items.Clear();
                    ddlRefNo.Items.Insert(0, "Please Select");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        protected void ddlRefNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlRefNo.SelectedItem.Text != "Please Select")
                {
                    pnldownloadContract.Visible = true;
                    tr_ValidInvalid.Visible = true;
                    GetValidInvalidCnt();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Reference No.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    pnldownloadContract.Visible = false;

                }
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
                flag = 1;
                DownloadContractsNo(flag);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void DownloadContractsNo(int flag)
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
                upload_contract_dtl.IsValid = flag;
                DataTable dt = upload_contract_dtl_BAL.GetContractNo(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    if (flag == 1)
                    {
                        Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Valid.xls", Page.Response);
                    }
                    else
                    {
                        Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Invalid.xls", Page.Response);
                    }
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
               // throw ex;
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
        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                flag = 0;
                DownloadContractsNo(flag);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void GetValidInvalidCnt()
        {
            try
            {
                lblValid.Text = "0";
                lblInvalid.Text = "0";
                lblDuplicate.Text = "0";
                string Err = String.Empty;
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text.Trim();
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text.Trim();

                DataTable dt = upload_contract_dtl_BAL.GetValidInvalidCnt(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    lblValid.Text = dt.Rows[0].ItemArray[0].ToString();
                    lblInvalid.Text = dt.Rows[0].ItemArray[1].ToString();
                    lblDuplicate.Text = dt.Rows[0].ItemArray[2].ToString();

                }
                else
                {
                    lblValid.Text = "0";
                    lblInvalid.Text = "0";
                    lblDuplicate.Text = "0";
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
              //  throw ex;
            }
        }
        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DownloadDuplicateNo();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void DownloadDuplicateNo()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
                upload_contract_dtl.IsValid = flag;
                DataTable dt = upload_contract_dtl_BAL.GetDuplicateNo(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Duplicate.xls", Page.Response);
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
               // throw ex;
            }
        }
        protected void imgbtnAll_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataSet ds = upload_contract_dtl_BAL.GetAllContractNo(upload_contract_dtl, ref Err);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Export2Excel.DataTableToExcel(ds.Tables[0], "All_Contracts", Page.Response);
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
    }
}