using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI.Notice
{
    public partial class CSOA_Recall : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindState();
                    BindPeriod();
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
             
            }
        }

        private void BindState()
        {
            try
            {
                UserLoginBO objUserLogin = (UserLoginBO)HttpContext.Current.Session["UserLogin"];
                CSOA_RecallBAL objBAL = new CSOA_RecallBAL();
                DataTable dtState = new DataTable();
                string Err = string.Empty;
                dtState = objBAL.GetStateByEmpCode(objUserLogin.EntityID, ref Err);
                if (dtState != null)
                {
                    if (dtState.Rows.Count > 0)
                    {
                        ddlState.DataValueField = "state_des";
                        ddlState.DataTextField = "state";
                        ddlState.DataSource = dtState;
                        ddlState.DataBind();
                        ddlState.Items.Insert(0, "-- Select State --");
                        ddlState.SelectedIndex = 0;
                    }
                    else
                        MessageUpdate(Color.Blue, "State not found.");
                }
                else
                    MessageUpdate(Color.Red, Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                
            }
        }

        private void BindPeriod()
        {
            try
            {
                CSOA_RecallBAL objBAL = new CSOA_RecallBAL();
                DataTable dtPeriod = new DataTable();
                string Err = string.Empty;
                dtPeriod = objBAL.GetPeriodFromLegalReminder(ref Err);
                if (dtPeriod != null)
                {
                    if (dtPeriod.Rows.Count > 0)
                    {
                        ddlPeriod.DataTextField = "yyyymm";
                        ddlPeriod.DataValueField = "yyyymm";
                        ddlPeriod.DataSource = dtPeriod;
                        ddlPeriod.DataBind();
                        ddlPeriod.Items.Insert(0, "-- Select Period--");
                        ddlPeriod.SelectedIndex = 0;
                    }
                    else
                        MessageUpdate(Color.Blue, "Period is not found");
                }
                else
                    MessageUpdate(Color.Red, Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }

        private void MessageUpdate(Color objColor, string msg)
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

        protected void btnGenerate1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlState.SelectedIndex == 0)
                    MessageUpdate(Color.Blue, "Please select state.");
                else if (ddlPeriod.SelectedIndex == 0)
                    MessageUpdate(Color.Blue, "Please select period.");
                else if (ddlNoticeType.SelectedIndex == 0)
                    MessageUpdate(Color.Blue, "Please select notice type.");
                else if (string.IsNullOrEmpty(txtBranch.Text.Trim()))
                    MessageUpdate(Color.Blue, "Please select branch.");
                else
                {

                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
    }
}