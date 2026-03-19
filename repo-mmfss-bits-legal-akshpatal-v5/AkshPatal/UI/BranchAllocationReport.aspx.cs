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
    public partial class BranchAllocationReport : System.Web.UI.Page
    {
        Label lblError = new Label();
        BranchRptBAL objBranchRptBAL = new BranchRptBAL();
        UserLoginBO objUserLoginBO = null;
        clsLegal objclsLegalBal = null;
        string strSapCode = string.Empty;
        string strStateCode = "0";
        string strBranchCode = "%";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {
                    BindDropDown();
                    BindDropdownState();
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    strSapCode = Convert.ToString(HttpContext.Current.Session["SapCode"]);
                    //  BindGrid(strSapCode, strStateCode, strBranchCode);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        private void BindGrid(string strSapCode, string strStateCode, string strBranchCode)
        {
            int monthNum = Convert.ToInt32(ddlMonth.SelectedValue);
            int Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
            DataTable dt = objBranchRptBAL.GetlegalEmpBranchWise(strSapCode.Trim(), strStateCode, strBranchCode, monthNum, Year);
            try
            {
                if (dt != null)
                {
                    pDetail.Visible = true;
                    DataRow DR = dt.NewRow();
                    dt.Rows.Add(DR);
                    gvData.Attributes.Add("style", "table-layout:fixed");
                    gvData.DataSource = dt;
                    gvData.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        MessageUpdate(Color.Red, "");
                        GroupColumn(gvData, 0);
                        GroupColumnBranch(gvData, 1);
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
                    gvData.DataSource = null;
                    gvData.DataBind();
                }
                // GroupColumn(gvData, 1);
                //GroupColumn(gvData, 2);
            }
            catch (Exception ex)
            {
                //   throw ex;
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void GroupColumn(DataGrid gvdata, int ColumnIndex)
        {
            try
            {
                int ItemIndex = 0;
                int coun = 0;
                string strState = string.Empty;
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
                            coun = 1;
                            strState = dgItem.Cells[ColumnIndex].Text;
                        }
                        else if (gvdata.Items[
                            dgItem.ItemIndex - 1].Cells[ColumnIndex].Visible == true)
                        {

                            ItemIndex = dgItem.ItemIndex;
                        }
                        else
                        {
                            coun = 0;
                            gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                             gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                            ItemIndex = dgItem.ItemIndex;
                        }
                    }
                    if (coun > 0)
                    {
                        //   GroupSubColumn(gvData, 1, ColumnIndex, strState);
                    }
                }



                gvdata.Items[gvdata.Items.Count - 1].Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }

        protected void GroupColumnBranch(DataGrid gvdata, int ColumnIndex)
        {
            try
            {
                int ItemIndex = 0;
                int coun = 0;
                string strState = string.Empty;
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
                            coun = 1;
                            strState = dgItem.Cells[ColumnIndex].Text;
                        }
                        else if (gvdata.Items[
                            dgItem.ItemIndex - 1].Cells[ColumnIndex].Visible == true)
                        {

                            ItemIndex = dgItem.ItemIndex;
                        }
                        else
                        {
                            coun = 0;
                            gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan =
                             gvdata.Items[ItemIndex].Cells[ColumnIndex].RowSpan + 1;
                            ItemIndex = dgItem.ItemIndex;
                        }
                    }
                    if (coun > 0)
                    {
                        //   GroupSubColumn(gvData, 1, ColumnIndex, strState);
                    }
                }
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

                if (ddlState.SelectedValue == "-1")
                {
                    MessageUpdate(Color.Red, "Please select State");
                }
                else if (ddlState.SelectedValue == "0" && ddlBranch.SelectedValue == "0")
                {
                    strStateCode = null; ;
                    BindGrid(strSapCode, null, null);
                }
                else if (ddlBranch.SelectedValue == "0" && ddlState.SelectedValue != "0")
                {
                    strStateCode = ddlState.SelectedValue;
                    BindGrid(strSapCode, strStateCode, null);
                }
                else if (ddlState.SelectedValue == "0" && ddlBranch.SelectedValue != "0")
                {
                    strStateCode = null; ;
                    strBranchCode = ddlBranch.SelectedValue;
                    BindGrid(strSapCode, null, strBranchCode);
                }

                else
                {

                    strStateCode = ddlState.SelectedValue;
                    strBranchCode = ddlBranch.SelectedValue;
                    BindGrid(strSapCode, strStateCode, strBranchCode);
                    MessageUpdate(Color.Red, "");
                }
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

        protected void ExportGrid()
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
                MessageUpdate(Color.Red, ex.Message.ToString());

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
                if (dt.Rows.Count > 0)
                {
                    ddlState.Items.Add(new ListItem("All", "0"));
                }
                ddlState.DataValueField = "StateId";
                ddlState.DataTextField = "StateName";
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
                return "";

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
                //if (dt.Rows.Count > 0)
                //{
                ddlBranch.Items.Add(new ListItem("All", "0"));
                //}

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
                BindBranch(ddlState.SelectedValue);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}