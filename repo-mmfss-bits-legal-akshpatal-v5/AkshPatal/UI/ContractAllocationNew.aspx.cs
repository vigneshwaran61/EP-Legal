using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Configuration;
using DatabaseAccess;
using System.Text;
using System.Web.SessionState;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class ContractAllocationNew : System.Web.UI.Page
    {
        #region Global Var


        HttpSessionState objsession = HttpContext.Current.Session;
        string strCheckedRows = string.Empty;
        clsLegal objclsLegal = new clsLegal();
        DataTable dt = new DataTable();
        string SearchText;
        int ID;
        int SearchID;
        bool result;
        DataSet dsRecord = new DataSet();
        Label lblError = new Label();
        int Chk_status = 0;
        DataTable dtSaveRT = null;
        DataTable dtRT = null;
        #endregion

        #region Var_for_Control

        DBConnect objDBConnect = new DBConnect();
        string connStr = string.Empty;
        ContractAllocationExceptionBO objCAEX = null;
        ContractAllocationExceptionBO objCAEXR = null;
        ContractAllocationExceptionBAL objCAExBal = null;

        #endregion

        #region Page_Load Event

        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = "";
                ClientScript.GetPostBackEventReference(this, string.Empty);
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Exceptional Contract Mapping";
                btn_Add.Attributes.Add("onclick", "return AddConfirm()");

                btn_Remove.Attributes.Add("onclick", "return RemoveConfirm()");


                if (!IsPostBack)
                {
                    ddlState.Focus();
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    // connStr = objDBConnect.GetConnectionString_legal_Live();
                    BindDropDownListMonth();
                    BindDropDownListYear();
                    //BindDropDownType();
                    ddlMonth.SelectedValue = "2";// DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    BindDropDownListState(Convert.ToInt32(ddlMonth.SelectedValue), ddlYear.SelectedItem.ToString());

                    //if (!Validate_Date())
                    //{
                    //    ModalPopupExtender1.Show();
                    //}
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }



        }

        #endregion

        #region Controll Event


        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblFormName")).Text = "";
                if (ddlState.SelectedIndex.ToString() == "0")
                {
                    //lblError.Text = "Please select state.";       
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Please select state.") + "';", true);
                }
                else if (ddlbranchlist.SelectedIndex.ToString() == "0")
                {
                    // lblError.Text = "Please select branch.";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Please select branch.") + "';", true);
                }
                //else if (ddltype.SelectedIndex.ToString() == "0")
                //{
                //    //lblError.Text = "Please select type.";
                //    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Please select type.") + "';", true);
                //}
                else if (ddlemployee.SelectedIndex.ToString() == "0")
                {
                    // lblError.Text = "Please select employee.";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Please select employee.") + "';", true);
                }
                else
                {



                }


                //if (Chk_status == 0)
                //{
                //    lblError.Text = "please checked chech box ..";
                //}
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
                FieldsetUNAExceptionalContract.Visible = false;
                FieldsetAExceptionalContract.Visible = false;
                // ddltype.SelectedIndex = 0;
                ddlbranchlist.Items.Clear();
                ddlemployee.Items.Clear();
                BindDropDownListBranchData(ddlState.SelectedValue.ToString(), Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString());

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

               // throw;
            }
        }

        //protected void ddltype_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        FieldsetUNAExceptionalContract.Visible = false;
        //        FieldsetAExceptionalContract.Visible = false;
        //        BindDropDownListEmployee(ddlbranchlist.SelectedValue.ToString(), Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString());
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        protected void ddlbranchlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FieldsetUNAExceptionalContract.Visible = false;
                FieldsetAExceptionalContract.Visible = false;
                // ddltype.SelectedIndex = 0;
                ddlemployee.Items.Clear();

                BindDropDownListEmployee(ddlbranchlist.SelectedValue.ToString(), Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

               // throw;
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
                objclsLegal.f_MainModNm = "EMC";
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

        //protected void ddlemployee_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //   try
        //    { 
        //       FieldsetUNAExceptionalContract.Visible = false;
        //            FieldsetAExceptionalContract.Visible = false;

        //        //if (ddltype.SelectedValue == "0")
        //        //{
        //        //   // lblError.Text = "please select type ..";
        //        //    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("please select type ..") + "';", true);
        //        //}
        //        //else
        //        //{

        //            BindGridViewUNAExceptionalContractData(Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString(), ddlemployee.SelectedValue.ToString(),ddlbranchlist.SelectedValue.ToString());
        //            BindGridViewAExceptionalContractData(Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString(), ddlemployee.SelectedValue.ToString(), ddlbranchlist.SelectedValue.ToString());
        //       // }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        protected void btncancel_Click(object sender, EventArgs e)
        {

        }

        protected void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                int UChk_Box = 0;
                string msg = "Would you  like to  allocate selected contract!";
                dtRT = (DataTable)ViewState["gvRT"];
                dtSaveRT = (DataTable)ViewState["gvSaveRT"];

                DataColumn[] dc1 = new DataColumn[1];
                dc1[0] = dtRT.Columns["ContractNo"];
                dtRT.PrimaryKey = dc1;

                DataColumn[] dc2 = new DataColumn[1];
                dc2[0] = dtSaveRT.Columns["ContractNo"];
                dtSaveRT.PrimaryKey = dc2;


                foreach (GridViewRow row in gvUNAExceptionalContract.Rows)
                {
                    if (((CheckBox)row.FindControl("chkSelect")).Checked)
                    {
                        UChk_Box = 1;
                        dtSaveRT.ImportRow(dtRT.Rows.Find(gvUNAExceptionalContract.DataKeys[row.RowIndex].Value));
                        dtRT.Rows.Remove(dtRT.Rows.Find(gvUNAExceptionalContract.DataKeys[row.RowIndex].Value));
                    }

                }

                ViewState["gvRT"] = dtRT;
                ViewState["gvSaveRT"] = dtSaveRT;


                if (UChk_Box == 1)
                {

                    //if (System.Windows.Forms.MessageBox.Show(msg, "Confirm Box", System.Windows.Forms.MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                    //{

                    objCAEX = new ContractAllocationExceptionBO();

                    foreach (GridViewRow gr in gvUNAExceptionalContract.Rows)
                    {
                        CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;

                        if (cb.Checked)
                        {
                            string ContractCode = ((Label)gr.Cells[0].FindControl("lblContractNo")).Text;
                            string ContractName = ((Label)gr.Cells[0].FindControl("lblContractName")).Text;
                            Chk_status = 1;
                            //for insert
                            objCAEX.MonthId = Convert.ToInt32(ddlMonth.SelectedValue.ToString());
                            objCAEX.Year = ddlYear.SelectedItem.ToString();
                            objCAEX.SapCode = ddlemployee.SelectedValue.ToString();
                            objCAEX.ContractCode = ((Label)gr.Cells[0].FindControl("lblContractNo")).Text;
                            objCAEX.BranchCode = ddlbranchlist.SelectedValue.ToString();
                            objCAEX.CreatedIP = Request.UserHostAddress;
                            objCAEX.CreatedBy = Convert.ToString(HttpContext.Current.Session["username"]);
                            objCAEX.FormCode = Convert.ToString(HttpContext.Current.Session["FormIDCode"]);//MBPSBM00220
                            objCAEX.Sessionid = Convert.ToString(HttpContext.Current.Session["SessionID"]);
                            InesrtContractAllocationExceptionData(objCAEX);
                        }

                    }

                    gvUNAExceptionalContract.DataSource = dtRT;
                    gvUNAExceptionalContract.DataBind();
                    gvAExceptionalContract.DataSource = dtSaveRT;
                    gvAExceptionalContract.DataBind();
                    gvUNAExceptionalContract.Visible = true;
                    gvAExceptionalContract.Visible = true;
                    FieldsetUNAExceptionalContract.Visible = true;
                    FieldsetAExceptionalContract.Visible = true;
                    //}
                    //else
                    //{
                    //    foreach (GridViewRow gr in gvUNAExceptionalContract.Rows)
                    //    {
                    //        CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;
                    //        if (cb.Checked)
                    //        {
                    //            cb.Checked = false;
                    //        }
                    //    }

                    //}

                }
                else
                {
                    //lblError.Text = "please select unallocated contract ..";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("please select unallocated contract ..") + "';", true);

                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void btn_Remove_Click(object sender, EventArgs e)
        {
            try
            {
                int AChk_Box = 0;


                dtRT = (DataTable)ViewState["gvRT"];
                dtSaveRT = (DataTable)ViewState["gvSaveRT"];

                DataColumn[] dc1 = new DataColumn[1];
                dc1[0] = dtRT.Columns["ContractNo"];
                dtRT.PrimaryKey = dc1;

                DataColumn[] dc2 = new DataColumn[1];
                dc2[0] = dtSaveRT.Columns["ContractNo"];
                dtSaveRT.PrimaryKey = dc2;

                foreach (GridViewRow row in gvAExceptionalContract.Rows)
                {
                    if (((CheckBox)row.FindControl("chkSelect")).Checked)
                    {
                        AChk_Box = 1;
                        dtRT.ImportRow(dtSaveRT.Rows.Find(gvAExceptionalContract.DataKeys[row.RowIndex].Value));
                        dtSaveRT.Rows.Remove(dtSaveRT.Rows.Find(gvAExceptionalContract.DataKeys[row.RowIndex].Value));
                    }

                }

                ViewState["gvRT"] = dtRT;
                ViewState["gvSaveRT"] = dtSaveRT;
                string msg = "Would you  like to remove selected contract!";

                if (AChk_Box == 1)
                {

                    //if (System.Windows.Forms.MessageBox.Show(msg, "Confirm Box", System.Windows.Forms.MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                    //{
                    objCAEXR = new ContractAllocationExceptionBO();
                    foreach (GridViewRow gr in gvAExceptionalContract.Rows)
                    {
                        CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;
                        if (cb.Checked)
                        {
                            //for Remove
                            objCAEXR.MonthId = Convert.ToInt32(ddlMonth.SelectedValue.ToString());
                            objCAEXR.Year = ddlYear.SelectedItem.ToString();
                            objCAEXR.SapCode = Convert.ToString(ddlemployee.SelectedValue);
                            objCAEXR.ContractCode = ((Label)gr.Cells[0].FindControl("lblContractNo")).Text;
                            objCAEXR.BranchCode = ddlbranchlist.SelectedValue.ToString();
                            Remove_UnAllocatedContracts(objCAEXR);
                        }
                    }

                    gvUNAExceptionalContract.DataSource = dtRT;
                    gvUNAExceptionalContract.DataBind();
                    gvAExceptionalContract.DataSource = dtSaveRT;
                    gvAExceptionalContract.DataBind();
                    gvUNAExceptionalContract.Visible = true;
                    gvAExceptionalContract.Visible = true;
                    FieldsetUNAExceptionalContract.Visible = true;
                    FieldsetAExceptionalContract.Visible = true;
                    //}
                    //else
                    //{
                    //    foreach (GridViewRow gr in gvAExceptionalContract.Rows)
                    //    {
                    //        CheckBox cb = gr.Cells[0].FindControl("chkSelect") as CheckBox;
                    //        if (cb.Checked)
                    //        {
                    //            cb.Checked = false;
                    //        }
                    //    }

                    //}


                }
                else
                {
                    //lblError.Text = "please select allocated contract ..";

                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("please select allocated contract ..") + "';", true);

                }


            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }



        #endregion

        #region function


        public void BindDropDownListMonth()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = objDBConnect.GeMonth();
                ddlMonth.DataSource = dt;
                ddlMonth.DataBind();
                // ddlMonth.SelectedValue = DateTime.Now.Month.ToString();           
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
             //   throw ex;
            }
        }

        public void BindDropDownListState(int MonthId, string Year)
        {
            try
            {
                string sapcode = Convert.ToString(HttpContext.Current.Session["SapCode"]);
                DataTable dt = new DataTable();
                dt = new ContractAllocationExceptionBAL().GetStateData(sapcode, MonthId, Year);
                if (dt.Rows.Count > 1)
                {
                    ddlState.DataSource = dt;
                    ddlState.DataBind();
                }
                else
                {
                    lblError.Text = "State not found..";
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw ex;
            }
        }

        public void BindDropDownListBranchData(string StateId, int MonthId, string Year)
        {
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.ForeColor = System.Drawing.Color.Red;
            try
            {
                DataTable dt = new DataTable();
                dt = new ContractAllocationExceptionBAL().GetBranchData(StateId, MonthId, Year);
                if (dt.Rows.Count > 1)
                {
                    ddlbranchlist.DataSource = dt;
                    ddlbranchlist.DataBind();
                }
                else
                {
                    // lblError.Text = "Branch not found..";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Branch not found..") + "';", true);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }

        public void BindDropDownListEmployee(string BranchId, int MonthId, string Year)
        {
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.ForeColor = System.Drawing.Color.Red;
            try
            {
                DataTable dt = new DataTable();
                dt = new ContractAllocationExceptionBAL().GetEmployeeData(BranchId, MonthId, Year);
                if (dt.Rows.Count > 1)
                {
                    ddlemployee.DataSource = dt;
                    ddlemployee.DataBind();
                }

                else
                {
                    // lblError.Text = "Employee not found..";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Employee not found..") + "';", true);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }

        }

        public void BindDropDownListYear()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = objDBConnect.GeYear();
                ddlYear.DataSource = dt;
                ddlYear.DataBind();
                //ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }

        }

        //public void BindDropDownType()
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        dt = new ContractAllocationExceptionBAL().GetTypeData();
        //        ddltype.DataSource = dt;
        //        ddltype.DataBind();
        //        //ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        public void BindGridViewUNAExceptionalContractData(int MonthId, string Year, string empCode, string BranchCode)
        {

            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.ForeColor = System.Drawing.Color.Red;
            try
            {

                dtRT = new ContractAllocationExceptionBAL().GetUNAExceptionalContractData(MonthId, Year, empCode, BranchCode);
                ViewState["gvRT"] = dtRT;
                if (dtRT.Rows.Count > 0)
                {
                    gvUNAExceptionalContract.Visible = true;
                    gvUNAExceptionalContract.DataSource = dtRT;
                    gvUNAExceptionalContract.DataBind();
                    FieldsetUNAExceptionalContract.Visible = true;
                    btn_Add.Visible = true;
                    btn_Remove.Visible = true;

                }

                else
                {
                    gvUNAExceptionalContract.Visible = false;
                    //btn_Add.Visible = false;
                    //btn_Remove.Visible = false;
                    //lblError.Text = "Record not found..";
                    ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "OnLoad", "window." + ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ClientID + ".innerHTML = '" + Server.HtmlEncode("Record not found..") + "';", true);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }

        }

        public void BindGridViewAExceptionalContractData(int MonthId, string Year, string empCode, string BranchCode)
        {

            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.ForeColor = System.Drawing.Color.Red;
            try
            {
                dtSaveRT = new ContractAllocationExceptionBAL().GetAExceptionalContractData(MonthId, Year, empCode, BranchCode);
                ViewState["gvSaveRT"] = dtSaveRT;
                ViewState["CurrentRT"] = dtSaveRT;
                if (dtSaveRT.Rows.Count > 0)
                {

                    gvAExceptionalContract.DataSource = dtSaveRT;
                    gvAExceptionalContract.DataBind();
                    gvAExceptionalContract.Visible = true;
                    FieldsetAExceptionalContract.Visible = true;
                    btn_Add.Visible = true;
                    btn_Remove.Visible = true;

                }

                else
                {
                    gvAExceptionalContract.Visible = false;
                    //btn_Add.Visible = false;
                    //btn_Remove.Visible = false;
                    // lblError.Text = "Record not found..";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
              //  throw ex;
            }

        }

        public void InesrtContractAllocationExceptionData(ContractAllocationExceptionBO ovjConAlcExce)
        {
            string Err = string.Empty;
            objCAExBal = new ContractAllocationExceptionBAL();

            try
            {
                objCAExBal.InesrtContractAllocationExceptionData_07022013(ovjConAlcExce);
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
                // throw;

            }

        }

        public int Remove_UnAllocatedContracts(ContractAllocationExceptionBO ovjConAlcExce)
        {
            objCAExBal = new ContractAllocationExceptionBAL();
            int res;
            try
            {
                res = objCAExBal.Remove_UnAllocatedContracts_07022013(ovjConAlcExce);
                return res;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;

              //  throw;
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

        #endregion

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                FieldsetUNAExceptionalContract.Visible = false;
                FieldsetAExceptionalContract.Visible = false;



                BindGridViewUNAExceptionalContractData(Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString(), ddlemployee.SelectedValue.ToString(), ddlbranchlist.SelectedValue.ToString());
                BindGridViewAExceptionalContractData(Convert.ToInt32(ddlMonth.SelectedValue.ToString()), ddlYear.SelectedItem.ToString(), ddlemployee.SelectedValue.ToString(), ddlbranchlist.SelectedValue.ToString());
                // }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

                //throw ex;
            }
        }
    }
}