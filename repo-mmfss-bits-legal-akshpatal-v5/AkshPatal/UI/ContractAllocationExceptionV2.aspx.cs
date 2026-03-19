using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Data;
using System.IO;
using System.Text;
using System.Configuration;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class ContractAllocationExceptionV2 : System.Web.UI.Page
    {
        ContractAllocationExceptionV2BAL objbal = null;
        ContractAllocationExceptionV2BO objbo = null;
        UserLoginBO objUserBO = null;
        clsLegal objclsLegal = null;
        string Err = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                pnlGrid.Visible = false;
                MessageUpdate(Color.Green, "");
                if (!IsPostBack)
                {
                    bindMonth();
                    bindYear();
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString(); //DateTime.Now.AddMonths(-2).Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    ddlMonth.Enabled = false;
                    ddlYear.Enabled = false;
                    bindState();
                }
                if (!Validate_Date())
                {
                    ModalPopupExtender1.Show();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void bindYear()
        {
            try
            {
                objbal = new ContractAllocationExceptionV2BAL();
                DataTable dt = objbal.GeYear();
                if (dt.Rows.Count > 0)
                {
                    ddlYear.Items.Clear();
                    ddlYear.DataSource = dt;
                    ddlYear.DataTextField = "f_Year";
                    ddlYear.DataValueField = "f_Year_No";
                    ddlYear.DataBind();
                    ddlYear.Items.Insert(0, "Select");
                }
                else
                {
                    MessageUpdate(Color.Red, "Record Not Found.");
                    ddlYear.Items.Clear();
                    ddlYear.Items.Insert(0, "Select");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void bindMonth()
        {
            try
            {
                objbal = new ContractAllocationExceptionV2BAL();
                DataTable dt = objbal.GeMonth();
                if (dt.Rows.Count > 0)
                {
                    ddlMonth.Items.Clear();
                    ddlMonth.DataSource = dt;
                    ddlMonth.DataTextField = "f_Month";
                    ddlMonth.DataValueField = "f_Month_No";
                    ddlMonth.DataBind();
                    ddlMonth.Items.Insert(0, "Select");
                }
                else
                {
                    MessageUpdate(Color.Red, "Record Not Found.");
                    ddlMonth.Items.Clear();
                    ddlMonth.Items.Insert(0, "Select");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        //protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlYear.SelectedValue != "Select")
        //    {
        //        bindState();
        //    }
        //    else
        //    {
        //        MessageUpdate(Color.Red, "Select Year.");
        //        ddlState.Items.Clear();
        //        ddlState.Items.Insert(0, "Select");
        //    }

        //}
        private void bindState()
        {
            try
            {
                if (ddlYear.SelectedValue != "Select")
                {
                    objbal = new ContractAllocationExceptionV2BAL();
                    objbo = new ContractAllocationExceptionV2BO();
                    objUserBO = (UserLoginBO)Session["UserLogin"];
                    objbo.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                    objbo.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                    objbo.EntityId1 = objUserBO.EntityCode;
                    DataTable dt = objbal.GetState(objbo, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        ddlState.Items.Clear();
                        ddlState.DataSource = dt;
                        ddlState.DataTextField = "f_StateNm";
                        ddlState.DataValueField = "f_StateSNCd";
                        ddlState.DataBind();
                        ddlState.Items.Insert(0, "Select");
                    }
                    else
                    {
                        MessageUpdate(Color.Red, "Record Not Found.");
                        ddlState.Items.Clear();
                        ddlState.Items.Insert(0, "Select");
                    }
                }
                else
                {
                    MessageUpdate(Color.Red, "Select Year.");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlState.SelectedValue != "Select")
                {
                    objbal = new ContractAllocationExceptionV2BAL();
                    objbo = new ContractAllocationExceptionV2BO();
                    objUserBO = (UserLoginBO)Session["UserLogin"];
                    objbo.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                    objbo.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                    objbo.StateCode = Convert.ToInt32(ddlState.SelectedValue);
                    objbo.EntityId1 = objUserBO.EntityCode;
                    DataTable dt = objbal.GetBranch(objbo, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        ddlbranchlist.Items.Clear();
                        ddlbranchlist.DataSource = dt;
                        ddlbranchlist.DataTextField = "f_BrnNm";
                        ddlbranchlist.DataValueField = "f_BrnCd";
                        ddlbranchlist.DataBind();
                        ddlbranchlist.Items.Insert(0, "Select");
                    }
                    else
                    {
                        MessageUpdate(Color.Red, "Record Not Found.");
                    }
                }
                else
                {
                    MessageUpdate(Color.Red, "Select State.");
                    ddlbranchlist.Items.Clear();
                    ddlbranchlist.Items.Insert(0, "Select");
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
                check();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void check()
        {
            try
            {
                if (ddlYear.SelectedValue == "Select")
                {
                    MessageUpdate(Color.Red, "Select Year.");
                }
                else if (ddlMonth.SelectedValue == "Select")
                {
                    MessageUpdate(Color.Red, "Select Month.");
                }
                else if (ddlState.SelectedValue == "Select")
                {
                    MessageUpdate(Color.Red, "Select State.");
                }
                else if (ddlbranchlist.SelectedValue == "Select")
                {
                    MessageUpdate(Color.Red, "Select Branch.");
                }
                else
                {
                    bindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void bindGrid()
        {
            try
            {
                objbo = new ContractAllocationExceptionV2BO();
                objbal = new ContractAllocationExceptionV2BAL();
                objbo.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                objbo.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                objbo.StateCode = Convert.ToInt32(ddlState.SelectedValue);
                objbo.Branchcode = ddlbranchlist.SelectedValue;
                DataTable dt = objbal.GetUnAllocatedContactNo(objbo, ref Err);
                DataTable dtResouces = objbal.GetUnAllocatedResource(objbo, ref Err);
                if (dt.Rows.Count > 0 && dtResouces.Rows.Count > 0)
                {
                    pnlGrid.Visible = true;
                    GrdVwUnAllocated.DataSource = dt;
                    Session["dt"] = dtResouces;
                    GrdVwUnAllocated.DataBind();

                }
                else
                {
                    MessageUpdate(Color.Red, "Record Not Found.");
                    pnlGrid.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void GrdVwUnAllocated_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DataTable dt = (DataTable)Session["dt"];
                    DropDownList ddlEmpCode = (DropDownList)e.Row.FindControl("ddlEmpCode");
                    ddlEmpCode.DataSource = dt;
                    ddlEmpCode.DataTextField = "Name";
                    ddlEmpCode.DataValueField = "EmpCode";
                    ddlEmpCode.DataBind();
                    ddlEmpCode.Items.Insert(0, "Select Employee");
                }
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
        string val = string.Empty;
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objbo = new ContractAllocationExceptionV2BO();
                for (int i = 0; i < GrdVwUnAllocated.Rows.Count; i++)
                {

                    val = ((DropDownList)GrdVwUnAllocated.Rows[i].FindControl("ddlEmpCode")).SelectedValue;
                    objbo.Contractcd = ((Label)GrdVwUnAllocated.Rows[i].FindControl("lblContractNo")).Text;
                    if (val != "Select Employee")
                    {
                        int s = insert();
                        if (s > 0)
                        {
                            MessageUpdate(Color.Blue, "Contracts Allocated Successfully.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        private int insert()
        {
            try
            {
                objbal = new ContractAllocationExceptionV2BAL();
                objUserBO = (UserLoginBO)Session["UserLogin"];
                objbo.CreatedIP1 = objUserBO.CreatedIp;
                objbo.CreatedBy1 = objUserBO.CreatedBy;
                objbo.FormCode1 = objUserBO.FormCode;
                objbo.FormId1 = Convert.ToString(objUserBO.FormID);
                objbo.Sessionid1 = objUserBO.SessionId;
                objbo.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                objbo.YEAR1 = ddlYear.SelectedItem.Text;
                objbo.SapCode1 = val;
                objbo.Branchcode = ddlbranchlist.SelectedValue;
                int i = objbal.InesrtContractAllocationExceptionData(objbo);
                return 1;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public bool Validate_Date()
        {
            try
            {
                DataTable dt_date = GetValidDate();
                if (dt_date.Rows.Count > 0)
                {
                    string msg = "This application will be accessible  From " + dt_date.Rows[0][0].ToString() + "-" + ddlMonth.SelectedValue + "-" + ddlYear.SelectedItem.Text.ToString() + " To  " + dt_date.Rows[0][1].ToString() + "-" + ddlMonth.SelectedValue + "-" + ddlYear.SelectedItem.Text;
                    int start = Convert.ToInt32(dt_date.Rows[0][0].ToString());
                    int end = Convert.ToInt32(dt_date.Rows[0][1].ToString());
                    int count = 0;
                    for (int counter = start; counter <= end; counter = counter + 1)
                    {
                        if (counter == DateTime.Now.Day)
                        {
                            count = 1;
                        }
                    }

                    if (count == 0)
                    {
                        lblvalidmsg.Text = msg;
                        //lblValidationmsg.Text = msg;
                        // MessageUpdate(Color.Red, msg);
                        return false;
                    }
                    else
                    {
                        lblvalidmsg.Text = msg;
                        //lblValidationmsg.Text = msg;
                        return true; ;
                    }

                }
                else
                {
                    return true; ;
                }

            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }
        public DataTable GetValidDate()
        {
            try
            {
                objclsLegal = new clsLegal();
                objclsLegal.Day = Convert.ToInt32(DateTime.Now.Day);
                objclsLegal.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text.ToString());
                objclsLegal.f_MainModNm = "EMCV2";
                DataTable dt_date = objclsLegal.GetValidDate(objclsLegal);
                return dt_date;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }
        protected void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("home.aspx", false);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}