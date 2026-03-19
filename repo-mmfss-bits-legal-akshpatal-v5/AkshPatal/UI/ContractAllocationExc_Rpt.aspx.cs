using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.IO;
using System.Web.Services;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class ContractAllocationExc_Rpt : System.Web.UI.Page
    {
        static string month;
        static string year;
        static DataTable dtData;// = new DataTable();
        UserLoginBO objUserLoginBO = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                if (!IsPostBack)
                {
                    GetMonth();
                    GetYear();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        public void GetMonth()
        {
            try
            {
                string Err = string.Empty;
                ContractAllocationReportBAL objBAL = new ContractAllocationReportBAL();
                DataTable dt = objBAL.GetMonth(ref Err);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlMonth.DataSource = dt;
                        ddlMonth.DataTextField = "Month";
                        ddlMonth.DataValueField = "ID";
                        ddlMonth.DataBind();
                        ddlMonth.Items.Insert(0, "--Please Select--");
                    }
                    else
                        MessageUpdate(Color.Blue, "Data not found for Month");
                }
                else
                    MessageUpdate(Color.Red, Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        protected void MessageUpdate(Color objColor, string msg)
        {
            try
            {
                Label lblErr = (Label)Master.FindControl("lblErrormsg");
                lblErr.ForeColor = objColor;
                lblErr.Text = msg;
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        public void GetYear()
        {
            try
            {
                string Err = string.Empty;
                ContractAllocationReportBAL objBAL = new ContractAllocationReportBAL();
                DataTable dt = objBAL.GetYear(ref Err);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlYear.DataSource = dt;
                        ddlYear.DataTextField = "Year";
                        ddlYear.DataValueField = "Year";
                        ddlYear.DataBind();
                        ddlYear.Items.Insert(0, "--Please Select--");
                    }
                    else
                        MessageUpdate(Color.Blue, "Data not found for Year");
                }
                else
                    MessageUpdate(Color.Red, Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Blue, string.Empty);
                GetData();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void GetData()
        {
            try
            {
                btnExport.Visible = false;
                if (ddlMonth.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Please select month.");
                    return;
                }
                if (ddlYear.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Please select year.");
                    return;
                }
                #region Commented Code
                //if (ddlMonth.SelectedValue == month && ddlYear.SelectedValue == year)
                //{   
                //    string filter = string.Empty;
                //    if (!string.IsNullOrEmpty(txtEmployee.Text.Trim()))
                //        filter = "EMPLOYEE_CODE like '%" + txtEmployee.Text.Trim() + "%' or EMPLOYEE_NAME like '%" + txtEmployee.Text.Trim() + "%'";
                //    if (!string.IsNullOrEmpty(txtContract.Text.Trim()))
                //    {
                //        if (!string.IsNullOrEmpty(filter))
                //            filter = filter + " and ";
                //        filter = filter + " CONTRACT_CODE like '%" + txtContract.Text.Trim() + "%' or CONTRACT_NAME like '%" + txtContract.Text.Trim() + "%'";
                //    }
                //    DataTable dt1 = dtData.Select(filter).CopyToDataTable();
                //    grvData.DataSource = dt1;
                //    grvData.DataBind();
                //    return;
                //}
                #endregion
                trCount.Visible = false;
                grvData.DataSource = null;
                grvData.DataBind();
                month = ddlMonth.SelectedValue;
                year = ddlYear.SelectedValue;
                string Err = string.Empty;
                ContractAllocationReportBAL objBAL = new ContractAllocationReportBAL();
                string EmpCode = string.Empty;
                string ContractCode = string.Empty;
                string BranchCode = string.Empty;
                //if (!string.IsNullOrEmpty(txtEmployee.Text))
                EmpCode = objUserLoginBO.EntityCode;
                if (!string.IsNullOrEmpty(txtContract.Text))
                    ContractCode = txtContract.Text;
                if (ddlbranch.SelectedIndex > 0)
                    BranchCode = ddlbranch.SelectedValue;
                DataTable dt = objBAL.GetDataforLoginEmp(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue), EmpCode, ContractCode, BranchCode, ref Err);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        dtData = dt;
                        grvData.DataSource = dt;
                        grvData.DataBind();
                        btnExport.Visible = true;
                        object BDCount, DLCount, AgeCount;
                        BDCount = dt.Compute("COUNT([AGREEMENT NO.])", "[REASON FOR ALLOCATION] = 'BD'");
                        DLCount = dt.Compute("COUNT([AGREEMENT NO.])", "[REASON FOR ALLOCATION] = 'DL'");
                        AgeCount = dt.Compute("COUNT([AGREEMENT NO.])", "[REASON FOR ALLOCATION] like '%Age%'");
                        int count = dt.Rows.Count;
                        lblCount.Text = count.ToString();
                        lblBDCount.Text = Convert.ToString(BDCount);
                        lblDLCount.Text = Convert.ToString(DLCount);
                        lblAgeCount.Text = Convert.ToString(AgeCount);
                        trCount.Visible = true;
                    }
                    else MessageUpdate(Color.Blue, "Data not found for selected month and year.");
                }
                else
                    MessageUpdate(Color.Red, Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Blue, string.Empty);
                GridView GridView1 = new GridView();
                GridView1.AllowPaging = false;
                GridView1.DataSource = dtData;
                GridView1.DataBind();

                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition",
                    "attachment;filename=ContractAllocation.xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                HtmlTextWriter hw = new HtmlTextWriter(sw);
                GridView1.RenderControl(hw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        protected void grvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grvData.PageIndex = e.NewPageIndex;
                // GetData();
                grvData.DataSource = dtData;
                grvData.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}