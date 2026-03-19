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
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class EmployeeBranchLink_New : System.Web.UI.Page
    {
        clsLegal objclsLegal = null;
        UserLoginBO objUserLoginBO = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {

                    ((UpdateProgress)this.Master.FindControl("upProgClaimantSearch")).AssociatedUpdatePanelID = updateData.UniqueID;
                    BindMonth();
                    BindYear();
                    ddlMonth.SelectedValue = DateTime.Now.AddMonths(-1).Month.ToString(); // DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    BindDropdown();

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
        protected void BindDropdown()
        {
            try
            {
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                objclsLegal = new clsLegal();
                DataTable dt = objclsLegal.Get_LegalStateHead(objUserLoginBO.EntityCode, "%");
                ddlState.DataValueField = "StateId";
                ddlState.DataTextField = "StateName";
                ddlState.Items.Add(new ListItem("Please select", "0"));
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
        protected void gvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)ViewState["Data"];
                gvData.PageIndex = e.NewPageIndex;
                gvData.DataSource = dt;
                gvData.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void gvBranch_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                if (ViewState["BranchData"] != null)
                {
                    gvBranch.PageIndex = e.NewPageIndex;
                    gvBranch.DataSource = (DataTable)ViewState["BranchData"];
                    gvBranch.DataBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void chkId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int i = 0;
                // objclsLegal = new clsLegal();
                foreach (GridViewRow row in gvData.Rows)
                {
                    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chk.Checked)
                    {
                        objclsLegal = new clsLegal();
                        objclsLegal.Month = ddlMonth.SelectedItem.Text;
                        objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                        objclsLegal.StateSNCd = ddlState.SelectedValue;
                        Session["EmpCode"] = objclsLegal.HrisCd = row.Cells[1].Text.ToString().Trim();
                        LinkEmployee(objclsLegal.HrisCd);
                        // BindBranch(objclsLegal.HrisCd);
                        BindBranch(Session["EmpCode"].ToString());
                    }
                    else
                    {
                        chk.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        public void LinkEmployee(string strEmpCode)
        {
            try
            {
                objclsLegal = new clsLegal();
                pBrach.Visible = true;
                pMappingDetails.Visible = true;
                objclsLegal.Month = ddlMonth.SelectedItem.Text;
                objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                objclsLegal.HrisCd = strEmpCode;
                objclsLegal.StateSNCd = ddlState.SelectedValue;  //Convert.ToString(ViewState["StateCode"]);
                DataTable dtLnkEmp = objclsLegal.GetLnklegalEmpByState(objclsLegal);
                if (dtLnkEmp.Rows.Count > 0)
                {
                    pMappingDetails.Visible = true;
                    gvLnkEmp.DataSource = dtLnkEmp;
                    gvLnkEmp.DataBind();
                    BindBranch(objclsLegal.HrisCd);
                    btnRemove.Visible = true;
                }
                else
                {
                    pMappingDetails.Visible = false;
                    gvLnkEmp.DataSource = null;
                    gvLnkEmp.DataBind();
                }
                pLnkGrid.Update();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void BindBranch(string strEmpCode)
        {
            lblBranchName.Visible = true;
            btnSerachBranch.Visible = true;
            txtSearchBranch.Visible = true;
            string strStateCode = string.Empty;
            string strSearchText = txtSearchBranch.Text.ToString().Trim();
            try
            {
                gvBranch.DataSource = null;
                gvBranch.DataBind();
                DataTable dt = new DataTable();
                objclsLegal = new clsLegal();
                dt = objclsLegal.GetBranchData(ddlState.SelectedValue, strSearchText, strEmpCode);
                ViewState["BranchData"] = dt;
                gvBranch.DataSource = dt;
                gvBranch.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                objclsLegal = new clsLegal();
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                int chkCout = 0;
                if (gvLnkEmp.Rows.Count > 0)
                {
                    for (int a = 0; a < gvLnkEmp.Rows.Count; a++)
                    {
                        CheckBox chk = (CheckBox)gvLnkEmp.Rows[a].Cells[0].FindControl("chkSelect");
                        if (chk.Checked)
                        {
                            objclsLegal.ID = Convert.ToInt32(gvLnkEmp.DataKeys[a].Value);
                            objclsLegal.UpdatedType = objUserLoginBO.EntityType;
                            objclsLegal.UpdatedID = objUserLoginBO.EntityCode;
                            objclsLegal.Updatedby = objUserLoginBO.username;
                            objclsLegal.UpdatedByUname = objUserLoginBO.EntityName;
                            objclsLegal.Updatedip = objUserLoginBO.LoginIP;

                            int res = objclsLegal.DeleteLegalEmployeeLnkBranch(objclsLegal);

                            BindBranch(gvLnkEmp.Rows[a].Cells[1].Text.ToString());

                            objclsLegal.Month = ddlMonth.SelectedItem.Text;
                            objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text);
                            objclsLegal.StateSNCd = ddlState.SelectedValue;//ViewState["StateCode"].ToString();
                            objclsLegal.SAPCd = gvLnkEmp.Rows[a].Cells[1].Text.ToString();
                            chkCout++;
                        }
                        else
                        {

                        }
                    }
                    if (chkCout == 0)
                    {
                        MessageUpdate(Color.Red, "please select record");
                    }
                    else
                    {
                        LinkEmployee(objclsLegal.SAPCd);
                    }
                }
                else
                {
                    MessageUpdate(Color.Red, "No Record Found");
                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        public void BindLegalEmployeeDtl(string strSelect)
        {
            objclsLegal = new clsLegal();
            try
            {
                objclsLegal.StateCd = ddlState.SelectedValue;
                DataTable dt = objclsLegal.GetlegalEmpBranchWise(objclsLegal);
                ViewState["Data"] = dt;
                gvData.DataSource = dt;
                gvData.DataBind();
                foreach (GridViewRow row in gvData.Rows) //gvCapital is the id of gridview control 
                {
                    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (row.Cells[1].Text == strSelect)
                    {
                        chk.Checked = true;
                    }
                    else
                    {
                        chk.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        protected void btnSerachBranch_Click(object sender, EventArgs e)
        {
            try
            {
                objclsLegal = new clsLegal();
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                BindBranch(objUserLoginBO.EntityCode);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in gvData.Rows) //gvCapital is the id of gridview control 
                {
                    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chk.Checked)
                    {
                        chk.Checked = false;
                    }
                    else
                    {
                        chk.Enabled = true;
                    }
                }
                pBrach.Visible = false;
                btnRemove.Visible = false;
                EmptyMainGrid();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void EmptyMainGrid()
        {
            try
            {
                ViewState["LegalLnkData"] = null;
                gvLnkEmp.DataSource = null;
                gvLnkEmp.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void EmptyData()
        {
            try
            {
                ViewState["LegalLnkData"] = null;
                gvLnkEmp.DataSource = null;
                gvLnkEmp.DataBind();
                ViewState["Data"] = null;
                gvData.DataSource = null;
                gvData.DataBind();
                ViewState["BranchData"] = null;
                gvBranch.DataSource = null;
                gvBranch.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnALL_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lnkButton = (LinkButton)gvLnkEmp.HeaderRow.Cells[0].FindControl("lnkAll");

                if (lnkButton.Text == "Select")
                {
                    foreach (GridViewRow row in gvLnkEmp.Rows)
                    {
                        CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                        chk.Checked = true;
                    }
                    lnkButton.Text = "Unselect";
                }
                else if (lnkButton.Text == "Unselect")
                {
                    foreach (GridViewRow row in gvLnkEmp.Rows)
                    {
                        CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                        chk.Checked = false;
                    }

                    lnkButton.Text = "Select";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void BindMonth()
        {
            try
            {
                objclsLegal = new clsLegal();
                DataTable dt = new DataTable();
                dt = objclsLegal.GeMonth();
                ddlMonth.DataSource = dt;
                ddlMonth.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void BindYear()
        {
            try
            {
                objclsLegal = new clsLegal();
                DataTable dt = new DataTable();
                dt = objclsLegal.GetYear();
                ddlYear.DataSource = dt;

                ddlYear.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {

                EmptyData();
                pHeader.Visible = true;
                pSearch.Visible = false;
                pDetail.Visible = true;
                pBrach.Visible = false;
                if (ddlState.SelectedValue == "0")
                {
                    MessageUpdate(Color.Red, "Please select proper State");

                }
                else
                {
                    Session["StateCode"] = ddlState.SelectedValue;
                    lblMonth.Text = ddlMonth.SelectedItem.Text;
                    lblYear.Text = ddlYear.SelectedItem.Text;
                    lblState.Text = ddlState.SelectedItem.Text;

                    //bool validate_Date = Validate_Date();

                    //    if (validate_Date)
                    //    {

                    BindLegalEmployeeDtl();

                    // }

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public bool ValidationOnSave()
        {
            try
            {
                bool chkInput = false;
                if (ddlState.SelectedValue == "0")
                {
                    MessageUpdate(Color.Red, "Please enter State.");

                }

                else
                {
                    chkInput = true;
                }
                return chkInput;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;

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
                        lblValidationmsg.Text = msg;
                        // MessageUpdate(Color.Red, msg);
                        return false;
                    }
                    else
                    {
                        lblvalidmsg.Text = msg;
                        lblValidationmsg.Text = msg;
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
                objclsLegal.f_MainModNm = "LnkBranch";
                DataTable dt_date = objclsLegal.GetValidDate(objclsLegal);
                return dt_date;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }

        public void BindLegalEmployeeDtl()
        {
            try
            {
                objclsLegal = new clsLegal();
                objclsLegal.StateCd = ddlState.SelectedValue;
                DataTable dt = objclsLegal.GetlegalEmpBranchWise(objclsLegal);
                ViewState["Data"] = dt;
                gvData.DataSource = dt;
                gvData.DataBind();
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void lnkSelectAnother_Click(object sender, EventArgs e)

        {
            try
            {
                pHeader.Visible = false;
                pDetail.Visible = false;
                pSearch.Visible = true;
                pMappingDetails.Visible = false;
                EmptyData();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveData();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void SaveData()
        {
            try
            {
                objclsLegal = new clsLegal();
                string strUpdatedEmp = string.Empty;
                string EmpID = string.Empty;
                string EmpCode = string.Empty;
                string EmpName = string.Empty;
                string strBranch = string.Empty;
                string strSelect = string.Empty;
                string strSelectEmp = string.Empty;
                string strMsg = string.Empty;
                string strEmpName = string.Empty;
                string strBranchName = string.Empty;
                string Err = string.Empty;
                int Count = 0;

                bool chkVal = ValidationOnSave();
                if (chkVal)
                {

                    int chkEmpCount = 0;
                    int chkcount = 0;
                    for (int i = 0; i < gvData.Rows.Count; i++)
                    {
                        CheckBox objCheck = (CheckBox)gvData.Rows[i].FindControl("chkSelect");

                        if (objCheck.Checked)
                        {
                            chkEmpCount = 1;
                            EmpID = gvData.DataKeys[i].Value.ToString().Trim();
                            EmpCode = gvData.Rows[i].Cells[1].Text.ToString().Trim();
                            EmpName = gvData.Rows[i].Cells[2].Text.ToString().Trim();
                            objclsLegal.Month = ddlMonth.SelectedItem.Text.ToString().Trim();
                            objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text.ToString().Trim());
                            objclsLegal.StateSNCd = ddlState.SelectedValue;
                            objclsLegal.HrisCd = gvData.Rows[i].Cells[1].Text.ToString().Trim();
                            for (int j = 0; j < gvBranch.Rows.Count; j++)
                            {
                                CheckBox objCheckBranch = (CheckBox)gvBranch.Rows[j].FindControl("chkSelect");
                                if (objCheckBranch.Checked)
                                {
                                    InsertLegalEmpLnkBranch(EmpID, EmpCode, EmpName, gvBranch.Rows[j], ref Err);
                                    chkcount++;
                                }

                            }
                            if (!string.IsNullOrEmpty(Err))
                            {
                                MessageUpdate(Color.Red, Err);
                            }
                            else if (chkcount > 0)
                            {
                                MessageUpdate(Color.Blue, "Branches Mapped successfully");
                            }
                            LinkEmployee(EmpCode);
                            ViewState["EmpCode"] = EmpCode;

                            BindBranch(EmpCode);
                            BindLegalEmployeeDtl(EmpCode); ;
                            strSelectEmp += i + "|";
                            ViewState["chkSelectedEmp"] = strSelectEmp;
                        }

                    }
                    if (chkEmpCount == 0)
                    {
                        MessageUpdate(Color.Red, "Select  Employee");
                    }
                    else if (chkcount == 0)
                    {
                        MessageUpdate(Color.Red, "Select  Branch");
                    }
                    else
                    {
                        MessageUpdate(Color.Red, "");
                    }
                    ViewState["LegalLnkData"] = null;
                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void InsertLegalEmpLnkBranch(string empID, string empCode, string EmpName, GridViewRow row, ref string Err)
        {
            bool Res = false;
            DataTable dt = new DataTable();
            objUserLoginBO = (UserLoginBO)Session["UserLogin"];
            try
            {
                objclsLegal.HrisCd = empCode;
                objclsLegal.SAPCd = empID;
                objclsLegal.EmpName = EmpName;
                objclsLegal.BrnCd = row.Cells[1].Text.ToString().Trim();
                objclsLegal.BrnNm = row.Cells[2].Text.ToString().Trim();

                objclsLegal.StateCd = ddlState.SelectedValue;
                objclsLegal.StateSNCd = GetStateCode(objclsLegal.StateCd);
                objclsLegal.StateNm = ddlState.SelectedItem.Text;
                objclsLegal.Month = ddlMonth.SelectedItem.Text.ToString().Trim();
                objclsLegal.MonthId = Convert.ToInt32(ddlMonth.SelectedValue);
                objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text.ToString().Trim());
                objclsLegal.Createdby = HttpContext.Current.Session["username"].ToString();
                objclsLegal.Updatedby = HttpContext.Current.Session["username"].ToString();
                objclsLegal.SessionID = Convert.ToInt64(HttpContext.Current.Session["SessionID"]);
                objclsLegal.Createdip = Request.UserHostAddress;
                objclsLegal.Updatedip = Request.UserHostAddress;
                objclsLegal.CreatedbyUname = objUserLoginBO.EntityName;
                objclsLegal.CreatediD = objUserLoginBO.EntityCode;
                objclsLegal.CreatedType = objUserLoginBO.EntityType;
                if (HttpContext.Current.Session["FormID"] != "")
                {
                    objclsLegal.FormID = Convert.ToInt64("1111");
                }
                if (HttpContext.Current.Session["FormIDCode"] != null)
                {
                    objclsLegal.FormIDCode = HttpContext.Current.Session["FormIDCode"].ToString();
                }
                Res = objclsLegal.InsertLegalEmployeeLnkBranch(objclsLegal, ref Err);
                if (ViewState["LegalLnkData"] == null)
                {
                    dt = LinkDataTable();
                }
                else
                {
                    dt = (DataTable)ViewState["LegalLnkData"];

                }
                dt.NewRow();
                objclsLegal.BrnCd = row.Cells[1].Text.ToString().Trim();
                dt.Rows.Add(objclsLegal.HrisCd.ToString(), objclsLegal.SAPCd.ToString(), objclsLegal.BrnCd.ToString(),
                objclsLegal.BrnNm.ToString(), objclsLegal.StateCd.ToString(), objclsLegal.StateSNCd.ToString(), objclsLegal.StateNm.ToString(), objclsLegal.Month.ToString(),
                Convert.ToInt32(objclsLegal.Year));
                ViewState["LegalLnkData"] = dt;
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public DataTable LinkDataTable()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("EmpCode", typeof(string));
                dt.Columns.Add("EmpName", typeof(string));
                dt.Columns.Add("BrnCd", typeof(string));
                dt.Columns.Add("Branch_Name", typeof(string));
                dt.Columns.Add("StateCd", typeof(string));
                dt.Columns.Add("StateSNCd", typeof(string));
                dt.Columns.Add("State", typeof(string));
                dt.Columns.Add("Month", typeof(string));
                dt.Columns.Add("Year", typeof(int));
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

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
        protected void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            string Err = string.Empty;
            string EmpCode = string.Empty;
            string BranchCode = string.Empty;
            BranchCode = txtSearchBranch.Text.Trim();
            EmpCode = Session["EmpCode"].ToString();
            try
            {
                if (cbSelectAll.Checked == true)
                {
                    gvBranch.DataSource = null;
                    gvBranch.DataBind();
                    objclsLegal = new clsLegal();
                    DataTable dt = new DataTable();
                    dt = objclsLegal.GetBranchDetails(EmpCode.Trim(), BranchCode, ddlMonth.SelectedValue, ref Err);
                    ViewState["BranchData"] = dt;
                    gvBranch.DataSource = dt;
                    gvBranch.DataBind();
                }
                else
                {
                    BindBranch(EmpCode);
                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}