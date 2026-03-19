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
    public partial class BranchAllocationAuth1 : System.Web.UI.Page
    {
        Label lblError = new Label();
        clsLegal objclsLegal = new clsLegal();
        DBConnect objDBConnect = new DBConnect();
        // string connStr = string.Empty;
        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";

                    // connStr = objDBConnect.GetConnectionString_legal_Live();
                    BindMonth();
                    BindYear();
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
                ViewState["BranchCode"] = null;
                string Branchdtl = Request.Form[hdBranch.UniqueID].ToString();
                lblError.Text = "Please select proper State";

                if (Branchdtl == "")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Font.Bold = true;
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select proper Branch";
                }
                else
                {
                    ViewState["BranchCode"] = Branchdtl;
                    LinkEmployee();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                
            }
        }
        protected void txtState_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ViewState["StateID"] = null;
                ViewState["StateCode"] = null;
                string[] Statedtl = Request.Form[hfStateId.UniqueID].ToString().Split('|');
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

                }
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
                    foreach (GridViewRow row in gvLnkEmp.Rows) //gvCapital is the id of gridview control 
                    {
                        CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect");
                        chk.Checked = true;
                    }
                    lnkButton.Text = "Unselect";
                }
                else if (lnkButton.Text == "Unselect")
                {
                    foreach (GridViewRow row in gvLnkEmp.Rows) //gvCapital is the id of gridview control 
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
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool intRes = false;
                int intCount = 0;
                for (int i = 0; i < gvLnkEmp.Rows.Count; i++)
                {
                    CheckBox objCheck = (CheckBox)gvLnkEmp.Rows[i].FindControl("chkSelect");

                    if (objCheck.Checked)
                    {
                        objclsLegal.ID = Convert.ToInt64(gvLnkEmp.DataKeys[i].Value);
                        objclsLegal.Updatedby = Convert.ToString(HttpContext.Current.Session["username"]);
                        objclsLegal.Updatedip = Convert.ToString(Request.UserHostAddress);
                        intRes = objclsLegal.UpdateLegalEmployeeLnkBranchAuth1(objclsLegal);
                        intCount = intCount + 1;
                    }
                }
                if (intCount > 0)
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Font.Bold = true;
                    lblError.ForeColor = System.Drawing.Color.Blue;
                    lblError.Text = intCount + " No of Record Authorized for Level 1";
                    LinkEmployee();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        #endregion
        #region  Function
        public void LinkEmployee()
        {
            try
            {
                fEmpBranch.Visible = true;
                objclsLegal.Year = Convert.ToInt32(ddlYear.SelectedItem.Text.ToString().Trim());
                objclsLegal.Month = Convert.ToString(ddlMonth.SelectedItem.Text);
                objclsLegal.StateCd = Convert.ToString(ViewState["StateCode"]);
                objclsLegal.BrnCd = Convert.ToString(ViewState["BranchCode"]);
                DataTable dtLnkEmp = objclsLegal.GetlnkLegalEmployeeForAuth1(objclsLegal);
                if (dtLnkEmp.Rows.Count > 0)
                {
                    gvLnkEmp.DataSource = dtLnkEmp;
                    gvLnkEmp.DataBind();
                    btnSave.Visible = true;
                }
                else
                {
                    gvLnkEmp.DataSource = null;
                    gvLnkEmp.DataBind();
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
                DataTable dt = new DataTable();
                dt = objDBConnect.GeMonth();
                ddlMonth.DataSource = dt;

                ddlMonth.DataBind();

                // ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        public void BindYear()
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
        #endregion
    }
}