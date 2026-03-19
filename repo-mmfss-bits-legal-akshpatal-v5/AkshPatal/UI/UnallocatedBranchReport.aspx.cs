using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class UnallocatedBranchReport : System.Web.UI.Page
    {
        clsLegal objclsLegalBal = new clsLegal();
        Label lblError = new Label();
        BranchRptBAL objBranchRptBAL = new BranchRptBAL();
        UserLoginBO objUserLoginBO = null;
        string strSapCode = string.Empty;
        string strStateCode = "0";
        string strBranchCode = "%";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    strStateCode = "0";
                    objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                    BindDropDown();
                    BindDropdownState();
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    strSapCode = objUserLoginBO.EntityCode;
                    //  BindGrid(strSapCode, strStateCode, strBranchCode);

                }
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        protected void BindDropdownState()
        {
            try
            {
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                objclsLegalBal = new clsLegal();
                DataTable dt = objclsLegalBal.Get_LegalStateHead(objUserLoginBO.EntityCode, "%");
                ddlState.DataValueField = "StateId";
                ddlState.DataTextField = "StateName";
                ddlState.Items.Add(new ListItem("All", "0"));
                ViewState["State"] = dt;
                ddlState.DataSource = dt;
                ddlState.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        private void BindGrid(string strSapCode, string strStateCode, string strBranchCode)
        {
            objUserLoginBO = (UserLoginBO)Session["UserLogin"];
            strSapCode = objUserLoginBO.EntityCode;
            int monthNum = Convert.ToInt32(ddlMonth.SelectedValue);
            int Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
            DataTable dt = objBranchRptBAL.GetUnAllocatedBranch_Report(strSapCode.Trim(), strStateCode.Trim(), strBranchCode.Trim(), monthNum, Year);
            if (dt.Rows.Count != 0)
            {
                trDetails.Visible = true;
                try
                {
                    if (dt != null)
                    {
                        pDetail.Visible = true;
                        DataRow DR = dt.NewRow();

                        gvData.Attributes.Add("style", "table-layout:fixed");
                        dt.Rows.Add(DR);
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        if (dt.Rows.Count > 0)
                        {
                            MessageUpdate(Color.Red, "");
                            GroupColumn(gvData, 0);
                        }
                        else
                        {
                            MessageUpdate(Color.Red, "No Record Found");
                            gvData.DataSource = null;
                            gvData.DataBind();
                        }
                    }
                    else
                    {
                        MessageUpdate(Color.Red, "No Record Found");
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLog.LogException(ex, ex.Source);
                  //  throw ex;
                }
            }
            else
            {
                trDetails.Visible = false;
                MessageUpdate(Color.Red, "No Record Found");
                gvData.DataSource = null;
                gvData.DataBind();
            }
        }
        public void GroupColumn(DataGrid gvdata, int ColumnIndex)
        {
            try
            {
                int ItemIndex = 0;

                foreach (DataGridItem dgItem in gvdata.Items)
                {
                    if (dgItem.ItemIndex > 0)
                    {

                        if (dgItem.Cells[ColumnIndex].Text ==
                          gvdata.Items[dgItem.ItemIndex - 1].Cells[ColumnIndex].Text)
                        {
                            dgItem.Cells[ColumnIndex].Visible = false;
                            gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                            gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                            // GroupSubColumn(gvData, 1, ColumnIndex, dgItem.Cells[ColumnIndex].Text);

                        }
                        else if (gvdata.Items[
                            dgItem.ItemIndex - 1].Cells[ColumnIndex].Visible == true)
                        {

                            ItemIndex = dgItem.ItemIndex;
                        }
                        else
                        {
                            gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                             gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                            ItemIndex = dgItem.ItemIndex;
                        }
                    }
                }



                gvdata.Items[gvdata.Items.Count - 1].Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           

        }
        public void GroupSubColumn(DataGrid gvdata, int ColumnIndex, int previndex, string prevColumnData)
        {
            try
            {
                int ItemIndex = 0;

                foreach (DataGridItem dgItem in gvdata.Items)
                {
                    if (dgItem.ItemIndex > 0)
                    {
                        if (dgItem.Cells[previndex].Text == prevColumnData)
                        {
                            if (dgItem.Cells[ColumnIndex].Text ==
                              gvdata.Items[dgItem.ItemIndex - 1].Cells[ColumnIndex].Text)
                            {
                                dgItem.Cells[ColumnIndex].Visible = false;
                                gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                                gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                                GroupSubColumn(gvData, ColumnIndex + 1, ColumnIndex, dgItem.Cells[ColumnIndex].Text);

                            }
                            else if (gvdata.Items[
                                dgItem.ItemIndex - 1].Cells[ColumnIndex].Visible == true)
                            {

                                ItemIndex = dgItem.ItemIndex;
                            }
                            else
                            {
                                gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                                 gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                                ItemIndex = dgItem.ItemIndex;
                            }
                        }
                    }
                }
                //remove the extra row - might be good to know why i have to add an 

                //extra row.

                gvdata.Items[gvdata.Items.Count - 1].Visible = false;
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
            
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                strSapCode = Convert.ToString(HttpContext.Current.Session["SapCode"]);

                lblError.Text = "Please select proper State";
                if (ddlState.SelectedValue == "-1")
                {
                    MessageUpdate(Color.Red, "Please select");
                }
                else if (ddlBranch.SelectedValue == "0")
                {
                    strStateCode = Convert.ToString(ddlState.SelectedValue);
                    BindGrid(strSapCode, strStateCode, "%");
                }

                else
                {

                    strStateCode = Convert.ToString(ddlState.SelectedValue);
                    strBranchCode = Convert.ToString(ddlBranch.SelectedValue);
                    BindGrid(strSapCode, strStateCode, strBranchCode);
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                }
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
                ExportGrid();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        public override void VerifyRenderingInServerForm(Control control)
        {

            /* Verifies that the control is rendered */

        }


        public void ExportGrid()
        {
            try
            {
                Response.Clear();
                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "FileName"));
                Response.Charset = "";
                Response.ContentType = "application/vnd.xls";
                StringWriter stringWrite = new StringWriter();
                HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                gvData.RenderControl(htmlWrite);
                Response.Write(stringWrite.ToString());
                Response.End();


                //=====================
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void BindDropDown()
        {
            try
            {
                objclsLegalBal = new clsLegal();
                DataTable dtMonth = objclsLegalBal.GeMonth();

                ddlMonth.DataSource = dtMonth;
                ddlMonth.DataTextField = "f_month";
                ddlMonth.DataValueField = "f_Month_No";
                ddlMonth.DataBind();


                DataTable dtYear = objclsLegalBal.GetYear();
                ddlYear.DataSource = dtYear;
                ddlYear.DataTextField = "f_Year";
                ddlYear.DataValueField = "f_Year";
                ddlYear.DataBind();


            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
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
        protected string GetStateCode(string StateId)
        {
            try
            {
                string strState = string.Empty;
                if (ViewState["State"] != null)
                {
                    DataTable dt = (DataTable)ViewState["State"];
                    DataRow[] dr = dt.Select("StateId='" + StateId + "'");
                    if (dr.Length > 0)
                    {
                        ViewState["StateCode"] = strState = dr[0]["StateCode"].ToString();
                    }
                }
                return strState;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            
          
        }
        protected void BindBranch(string StateId)
        {
            try
            {
                ddlBranch.Items.Clear();
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                objclsLegalBal = new clsLegal();

                DataTable dt = objclsLegalBal.GetBrancheByStateID(StateId);
                ddlBranch.DataValueField = "BranchCode";
                ddlBranch.DataTextField = "BranchName";
                ddlBranch.Items.Add(new ListItem("All", "0"));
                ViewState["Branch"] = dt;
                ddlBranch.DataSource = dt;
                ddlBranch.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlState.SelectedIndex == 1)
                    BindBranch(string.Empty);
                else
                    BindBranch(ddlState.SelectedValue);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
    }
}