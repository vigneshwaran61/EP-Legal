using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BusinessAnalysis;
using BusinessObject;


namespace AkshPatal.UI
{
    public partial class StateWiseContractAllocation : System.Web.UI.Page
    {
        clsLegal objclsLegalBal = new clsLegal();
        StateWiseContractAllocationBO objSWCA = new StateWiseContractAllocationBO();
        Label lblError = new Label();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                CallConfirm();
                lblFormName.Text = "State Wise Contract Allocation";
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
              //  throw ex;
            }
        }


        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {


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
                    string StateCode = Convert.ToString(ViewState["StateCode"]);
                    string StateName = txtState.Text.ToString();
                    string BranchName = Branch;

                    DataSet ds = objclsLegalBal.GetBranchEmpLegalCount(StateCode.Trim(), StateName.Trim(), BranchName.Trim());

                    LinkButton lbAge = (LinkButton)e.Row.FindControl("lblAge");
                    LinkButton lbBD = (LinkButton)e.Row.FindControl("lblBD");
                    LinkButton lbDL = (LinkButton)e.Row.FindControl("lblDL");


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
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.Font.Bold = true;
            lblError.Text = "";
            int chkCount = 0;
            int TotalSum = 0;
            int SumContract = 0;
            try
            {

                for (int i = 0; i < gvEmployeeList.Rows.Count; i++)
                {
                    CheckBox cb = (CheckBox)gvEmployeeList.Rows[i].FindControl("cb");
                    Label lblEmpID = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPID");
                    Label lblEmpCode = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPCode");
                    Label lblEmpName = (Label)gvEmployeeList.Rows[i].FindControl("lblEMPName");
                    Label lblBranchCode = (Label)gvEmployeeList.Rows[i].FindControl("lblBranchCode");
                    Label lblStateID = (Label)gvEmployeeList.Rows[i].FindControl("lblStateID");
                    LinkButton lblAge = (LinkButton)gvEmployeeList.Rows[i].FindControl("lblAge");
                    LinkButton lblBD = (LinkButton)gvEmployeeList.Rows[i].FindControl("lblBD");
                    LinkButton lblDL = (LinkButton)gvEmployeeList.Rows[i].FindControl("lblDL");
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
                    if (cb.Checked == true)
                    {
                        int intage = Convert.ToInt32(lblAge.Text);
                        int intBD = Convert.ToInt32(lblBD.Text);
                        int intDL = Convert.ToInt32(lblDL.Text);
                        DataSet ds = objclsLegalBal.GetBranchEmpLegalCount(Convert.ToString(ViewState["StateCode"]), txtState.Text, Branch);
                        SumContract = intage + intBD + intDL;
                        TotalSum = TotalSum + SumContract;
                        chkCount = chkCount + 1;
                    }
                    else
                    {

                    }
                }
                if (chkCount == 0)
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select atleast one Employee";
                }
                else
                {
                    //  lblError.ForeColor = System.Drawing.Color.Red;
                    //  lblError.ForeColor = System.Drawing.Color.Blue;
                    // lblError.Text = chkCount + " record Updated sucessfully";
                }


                if (TotalSum > 0)
                {
                    Confirm(TotalSum);
                    ViewState["TotalSum"] = TotalSum;
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw ex;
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
        protected void imgbtnAge_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btndetails = sender as LinkButton;

                GridViewRow gvrow = (GridViewRow)btndetails.NamingContainer;
                Label lblBranchCode = (Label)gvrow.FindControl("lblBranchCode");
                Session["StateCode"] = Convert.ToString(ViewState["StateCode"]);
                Session["StateName"] = txtState.Text;
                //Session["BranchCode"] = lblBranchCode.Text;
                Session["BranchCode"] = gvrow.Cells[3].Text.ToString().Trim();
                Session["Status"] = "1";

                this.ModalPopupExtender1.Show();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        protected void imgbtnBD_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btndetails = sender as LinkButton;
                GridViewRow gvrow = (GridViewRow)btndetails.NamingContainer;
                Label lblBranchCode = (Label)gvrow.FindControl("lblBranchCode");
                Session["StateCode"] = Convert.ToString(ViewState["StateCode"]);
                Session["StateName"] = txtState.Text;
                // Session["BranchCode"] = lblBranchCode.Text;
                // Session["BranchCode"] = gvrow.Cells[3].Text.ToString().Trim();
                Session["BranchCode"] = gvrow.Cells[3].Text.ToString().Trim();
                Session["Status"] = "2";

                this.ModalPopupExtender1.Show();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        protected void imgbtnDL_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btndetails = sender as LinkButton;
                GridViewRow gvrow = (GridViewRow)btndetails.NamingContainer;
                Label lblBranchCode = (Label)gvrow.FindControl("lblBranchCode");
                Session["StateCode"] = Convert.ToString(ViewState["StateCode"]);
                Session["StateName"] = txtState.Text;
                // Session["BranchCode"] = lblBranchCode.Text;
                Session["BranchCode"] = gvrow.Cells[3].Text.ToString().Trim();
                Session["Status"] = "3";

                this.ModalPopupExtender1.Show();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        public void Insert()
        {
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.Font.Bold = true;
            lblError.Text = "";
            int chkCount = 0;
            try
            {
                int SumContract = 0;

                int Result = 0;
                for (int i = 0; i < gvEmployeeList.Rows.Count; i++)
                {
                    CheckBox cb = (CheckBox)gvEmployeeList.Rows[i].FindControl("cb");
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

                    if (cb.Checked == true)
                    {
                        DataSet ds = objclsLegalBal.GetBranchEmpLegalCount(Convert.ToString(ViewState["StateCode"]), txtState.Text, Branch);
                        SumContract = ds.Tables[0].Rows.Count + ds.Tables[0].Rows.Count + ds.Tables[0].Rows.Count;

                        if (ds.Tables[3].Rows.Count != 0)
                        {
                            for (int j = 0; j < ds.Tables[3].Rows.Count; j++)
                            {
                                objSWCA.ContractCode = ds.Tables[3].Rows[j]["New_HPANO"].ToString();
                                objSWCA.ContractName = ds.Tables[3].Rows[j]["NAME"].ToString();
                                objSWCA.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                                objSWCA.Month = ddlMonth.SelectedItem.Text;
                                objSWCA.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                                objSWCA.CreatedBy = Convert.ToString(HttpContext.Current.Session["username"]);
                                objSWCA.CreatedIP = Request.UserHostAddress;

                                objSWCA.FormID = Convert.ToString(HttpContext.Current.Session["FormID"]);
                                objSWCA.FormCode = Convert.ToString(HttpContext.Current.Session["FormIDCode"]);
                                objSWCA.SessionID = Convert.ToString(HttpContext.Current.Session["SessionID"]);
                                Result = objclsLegalBal.SaveContractAllocation(objSWCA);
                            }
                        }
                        if (ds.Tables[4].Rows.Count != 0)
                        {
                            for (int k = 0; k < ds.Tables[4].Rows.Count; k++)
                            {

                                objSWCA.ContractCode = ds.Tables[4].Rows[k]["New_HPANO"].ToString();
                                objSWCA.ContractName = ds.Tables[4].Rows[k]["NAME"].ToString();
                                objSWCA.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                                objSWCA.Month = ddlMonth.SelectedItem.Text;
                                objSWCA.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                                objSWCA.CreatedBy = Convert.ToString(HttpContext.Current.Session["username"]);
                                objSWCA.CreatedIP = Request.UserHostAddress;
                                objSWCA.FormID = Convert.ToString(HttpContext.Current.Session["FormID"]);
                                objSWCA.FormCode = Convert.ToString(HttpContext.Current.Session["FormIDCode"]);
                                objSWCA.SessionID = Convert.ToString(HttpContext.Current.Session["SessionID"]);
                                Result = objclsLegalBal.SaveContractAllocation(objSWCA);
                                Result = objclsLegalBal.SaveContractAllocation(objSWCA);
                            }
                        }
                        if (ds.Tables[5].Rows.Count != 0)
                        {
                            for (int l = 0; l < ds.Tables[5].Rows.Count; l++)
                            {

                                objSWCA.ContractCode = ds.Tables[5].Rows[l]["New_HPANO"].ToString();
                                objSWCA.ContractName = ds.Tables[5].Rows[l]["NAME"].ToString();
                                objSWCA.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                                objSWCA.Month = ddlMonth.SelectedItem.Text;
                                objSWCA.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                                objSWCA.CreatedBy = HttpContext.Current.Session["username"].ToString(); ;
                                objSWCA.CreatedIP = Request.UserHostAddress;
                                objSWCA.FormID = Convert.ToString(HttpContext.Current.Session["FormID"]);
                                objSWCA.FormCode = Convert.ToString(HttpContext.Current.Session["FormIDCode"]);
                                objSWCA.SessionID = Convert.ToString(HttpContext.Current.Session["SessionID"]);
                                Result = objclsLegalBal.SaveContractAllocation(objSWCA);
                            }
                        }
                        cb.Checked = false;
                        chkCount = chkCount + 1;
                    }
                    else
                    {


                    }

                }
                if (chkCount == 0)
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select atleast one Employee";
                }
                else
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.ForeColor = System.Drawing.Color.Blue;
                    lblError.Text = ViewState["TotalSum"].ToString() + " Contract allocated sucessfully";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        public void Confirm(int count)
        {
            try
            {
                string strMsg = "You are about to Allocate " + count.ToString() + " number of contracts to your executive would you like to continue? ";
                var sb = new StringBuilder();
                sb.AppendFormat("var foo = window.confirm('" + strMsg + " ?');\n");
                sb.Append("if (foo)\n");
                sb.Append("__doPostBack('MyConfirmationPostBackEventTarget', foo);\n");
                ClientScript.RegisterStartupScript(GetType(), "MyScriptKey1", sb.ToString(), true);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
              
            }
        }
        public void CallConfirm()
        {
            try
            {
                string eventTarget = Request["__EVENTTARGET"] ?? string.Empty;
                string eventArgument = Request["__EVENTARGUMENT"] ?? string.Empty;
                switch (eventTarget)
                {
                    case "MyConfirmationPostBackEventTarget":
                        if (Convert.ToBoolean(eventArgument))
                        {
                            Insert();
                        }
                        break;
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
                        return true; 
                    }

                }
                else
                {
                    return true; 
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
              //  throw ex;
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
        protected void btn_go_Click(object sender, EventArgs e)
        {
            try
            {
                btnProcess.Focus();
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
                    ViewState["StateID"] = Statedtl[1].ToString().Trim();
                    ViewState["StateCode"] = Statedtl[0].ToString().Trim();
                    Session["StateCode"] = Statedtl[0].ToString().Trim();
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
        protected void BindData()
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
                    DataTable dt = objclsLegalBal.GetBranchEmployeeMapping(ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text, Convert.ToString(ViewState["StateCode"]));
                    if (dt.Rows.Count > 0)
                    {
                        btnProcess.Visible = true;
                        gvEmployeeList.DataSource = dt;
                        gvEmployeeList.DataBind();

                    }
                    else
                    {
                        gvEmployeeList.DataSource = null;
                        gvEmployeeList.DataBind();
                        btnProcess.Visible = false;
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
    }
}