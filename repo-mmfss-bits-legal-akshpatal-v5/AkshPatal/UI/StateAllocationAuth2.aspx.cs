using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Configuration;
//using BITSBindDatatoGrid;
using DatabaseAccess;
using System.Text;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class StateAllocationAuth2 : System.Web.UI.Page
    {
        clsLegal objclsLegalBal = new clsLegal();
        StateWiseContractAllocationBO objSWCA = new StateWiseContractAllocationBO();
        Label lblError = new Label();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindDropDown();

                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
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
                ViewState["StateID"] = null;
                ViewState["StateCode"] = null;
                string[] Statedtl = Request.Form[hfCustomerId.UniqueID].ToString().Split('|');
                if (Statedtl[0] == "")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Font.Bold = true;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select proper State";
                }
                else
                {
                    ViewState["StateID"] = Statedtl[0].ToString().Trim();
                    ViewState["StateCode"] = Statedtl[1].ToString().Trim();
                    Session["StateCode"] = Statedtl[1].ToString().Trim();
                    ViewState["State"] = txtState.Text.ToString();
                    if ((ViewState["StateCode"] == null) || (Convert.ToString(ViewState["StateCode"]) == "0"))
                    {
                        lblError = (Label)Master.FindControl("lblErrormsg");
                        lblError.ForeColor = System.Drawing.Color.Red;
                        lblError.Text = "Please select proper State";
                        // lblMessage.ForeColor = System.Drawing.Color.Red;
                        // lblMessage.Text = "Please select proper State";
                    }
                    else
                    {
                        BindData();
                    }
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }

        }
        //
        protected void BindData()
        {
            try
            {

                objclsLegalBal = new clsLegal();
                bool validate = Validate_Date();
                if (validate)
                {
                    DataTable dt = objclsLegalBal.GetStateWiseContractAllocatedEmployeeForAuth2(ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text, Convert.ToString(ViewState["StateCode"]));
                    if (dt.Rows.Count > 0)
                    {
                        btnProcess.Visible = true;
                        gvEmployeeList.DataSource = dt;
                        gvEmployeeList.DataBind();
                        btnSave.Visible = true;
                    }
                    else
                    {
                        gvEmployeeList.DataSource = null;
                        gvEmployeeList.DataBind();
                        lblError.Text = "No Record to Update";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }

        }
        protected void btnALL_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lnkButton = (LinkButton)gvEmployeeList.HeaderRow.Cells[0].FindControl("lnkAll");

                if (lnkButton.Text == "Select All")
                {
                    foreach (GridViewRow row in gvEmployeeList.Rows) //gvCapital is the id of gridview control 
                    {
                        CheckBox chk = (CheckBox)row.Cells[0].FindControl("cb");
                        chk.Checked = true;
                    }
                    lnkButton.Text = "Unselect All";
                }
                else if (lnkButton.Text == "Unselect All")
                {
                    foreach (GridViewRow row in gvEmployeeList.Rows) //gvCapital is the id of gridview control 
                    {
                        CheckBox chk = (CheckBox)row.Cells[0].FindControl("cb");
                        chk.Checked = false;
                    }

                    lnkButton.Text = "Select All";
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        protected void gvEmployeeList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                string Branch = string.Empty;

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DataRowView d = (DataRowView)e.Row.DataItem;

                    Branch = d["BranchName"].ToString();
                    objclsLegalBal = new clsLegal();

                    DataSet ds = objclsLegalBal.GetBranchEmpLegalCount(Convert.ToString(ViewState["StateCode"]), txtState.Text, Branch);

                    Label lbAge = (Label)e.Row.FindControl("lblAge");
                    Label lbBD = (Label)e.Row.FindControl("lblBD");
                    Label lbDL = (Label)e.Row.FindControl("lblDL");


                    lbAge.Text = ds.Tables[0].Rows[0]["AgeGreaterThan_12"].ToString();
                    lbBD.Text = ds.Tables[1].Rows[0]["BD_Count"].ToString();
                    lbDL.Text = ds.Tables[2].Rows[0]["DL_Count"].ToString();

                }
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


                //DataTable dtState = objclsLegalBal.GetState();
                //ddlState.DataSource = dtState;
                //ddlState.DataTextField = "StateName";
                //ddlState.DataValueField = "StateCode";
                //ddlState.DataBind();

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int intRes = 0;
                int intCount = 0;
                for (int i = 0; i < gvEmployeeList.Rows.Count; i++)
                {
                    Label lblEmpID = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPID");
                    Label lblEmpCode = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPCode");
                    Label lblEmpName = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPName");
                    Label lblBranchCode = (Label)gvEmployeeList.Rows[i].FindControl("lblBranchCode");
                    Label lblStateID = (Label)gvEmployeeList.Rows[i].FindControl("lblStateID");
                    //
                    string Branch = gvEmployeeList.Rows[i].Cells[3].Text;
                    ViewState["Branch"] = gvEmployeeList.Rows[i].Cells[3].Text;
                    objSWCA.StateID = lblStateID.Text;
                    objSWCA.StateCode = Convert.ToString(ViewState["StateCode"]);
                    objSWCA.StateName = txtState.Text;
                    objSWCA.BranchName = Branch;
                    objSWCA.BranchCode = lblBranchCode.Text;
                    objSWCA.EMPID = lblEmpID.Text;
                    objSWCA.EMPCode = lblEmpCode.Text;
                    objSWCA.EmpName = lblEmpName.Text;
                    CheckBox objCheck = (CheckBox)gvEmployeeList.Rows[i].FindControl("cb");

                    if (objCheck.Checked)
                    {
                        objclsLegalBal.StateSNCd = lblStateID.Text;
                        objclsLegalBal.BrnCd = lblBranchCode.Text;
                        objclsLegalBal.SAPCd = lblEmpCode.Text;
                        objclsLegalBal.Month = ddlMonth.SelectedItem.Text;
                        objclsLegalBal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                        objclsLegalBal.Updatedby = Convert.ToString(HttpContext.Current.Session["username"]);
                        objclsLegalBal.Updatedip = Convert.ToString(Request.UserHostAddress);
                        intRes = objclsLegalBal.UpdateContractAllocation(objclsLegalBal);
                        intCount = intCount + 1;
                    }
                }
                if (intCount > 0)
                {
                    BindGrid();
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Font.Bold = true;
                    lblError.ForeColor = System.Drawing.Color.Blue;
                    lblError.Text = " Record(s) Authorized for Level 2";

                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        public bool Validate_Date()
        {
            try
            {
                DataTable dt_date = GetValidDate();
                if (dt_date.Rows.Count > 0)
                {
                    if ((Convert.ToInt32(dt_date.Rows[0][1].ToString()) < Convert.ToInt32(DateTime.Now.Day)) && (Convert.ToInt32(dt_date.Rows[0][0].ToString()) > Convert.ToInt32(DateTime.Now.Day)))
                    {
                        lblError = (Label)Master.FindControl("lblErrormsg");
                        lblError.ForeColor = System.Drawing.Color.Red;
                        lblError.Text = "This application will be accessible  Between From " + dt_date.Rows[0][0].ToString() + "-" + ddlMonth.SelectedValue + "-" + ddlYear.SelectedItem.Text.ToString() + " To  " + dt_date.Rows[0][1].ToString() + "-" + ddlMonth.SelectedValue + "-" + ddlYear.SelectedItem.Text;
                        return false;
                    }
                    else
                    {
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
                ExceptionLog.LogException(ex, ex.Source);
                return false;
               // throw ex;
            }
        }
        public DataTable GetValidDate()
        {
            try
            {
                objclsLegalBal.Day = Convert.ToInt32(DateTime.Now.Day);
                objclsLegalBal.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                objclsLegalBal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text.ToString());
                objclsLegalBal.f_MainModNm = "LnkState";
                DataTable dt_date = objclsLegalBal.GetValidDate(objclsLegalBal);
                return dt_date;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }
        protected void BindGrid()
        {
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.Font.Bold = true;
            lblError.ForeColor = System.Drawing.Color.Red;
            lblError.Text = "";
            try
            {

                objclsLegalBal = new clsLegal();
                bool validate = Validate_Date();
                if (validate)
                {
                    DataTable dt = objclsLegalBal.GetStateWiseContractAllocatedEmployeeForAuth2(ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text, Convert.ToString(ViewState["StateCode"]));
                    if (dt.Rows.Count > 0)
                    {
                        btnProcess.Visible = true;
                        gvEmployeeList.DataSource = dt;
                        gvEmployeeList.DataBind();
                        btnSave.Visible = true;
                    }
                    else
                    {
                        gvEmployeeList.DataSource = null;
                        gvEmployeeList.DataBind();
                    }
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