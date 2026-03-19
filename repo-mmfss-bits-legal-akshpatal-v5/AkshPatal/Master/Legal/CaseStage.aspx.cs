using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.MasterPage;
using System.Web.Services;
using System.Configuration;
//using ErrorLogwithPage;

namespace AkshPatal.Master.Legal
{
    public partial class CaseStage : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CaseStages objCaseStage = null;
        CaseStageBal objCaseStageBal = null;
        Common objCommon = null;
        // Sequence.WebService objsequence = new Sequence.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;

            MaserEventDefination();
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                GetNatureProceedingID();
                GetJudgmentCategory();

                if (Request.QueryString["SeqCode"] != null)
                {
                    lblFormName.Text = "CaseStage - Edit";
                    CaseStageDetails();
                    tr1.Visible = true;
                    lblActive.Visible = true;
                    chkdisable.Visible = true;
                    Label1.Visible = true;
                    //CourtDetails();
                    ddlNatureProceeding.Focus();

                }
                else if (Convert.ToString(Session["Event"]) == " : Add")
                {
                    lblFormName.Text = "CaseStage - Add";
                    lblCode.Visible = false;
                    Label2.Visible = false;
                    txtCode.Visible = false;
                }
                else
                {
                    Session["Event"] = "";
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                }
            }
        }

        #region MasterEvent
        private void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
        {
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = btnEdit;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = btnReport;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = btnSave;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = btnCancel;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = btnHelp;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = btnAdd;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = btnSearch;
        }

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Case Stage - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            string Err = string.Empty;
            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
            {
                // if (txtCode.Text == "")
                //{

                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Satge Code";
                //}
                if (txtName.Text == "")
                {

                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Stage Name";
                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Nature Proceeding";
                }
                else if (ddlCaseDescription.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Case Description";
                }
                else if (validEndDate())
                {
                    Insert();
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {

                if (txtCode.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Satge Code";
                }
                else if (txtName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Stage Name";
                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Nature Proceeding";
                }
                else if (ddlCaseDescription.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Case Description";
                }
                else if (chkdisable.Checked)
                {
                    if (txtDate.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {
                        update();
                    }
                }
                else if (validEndDate())
                {
                    update();
                }
            }
        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx");
        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "CaseStage - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Casestage - Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }

        #endregion

        public void MaserEventDefination()
        {
            AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
            ((AkshPatal.MasterPage.AkshPatal)this.Master).AddBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_AddBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).EditBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_EditBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).QueryBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_QueryBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).ReportBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_ReportBtnClicked);
            ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);

            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;

            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;
        }

        protected void GetNatureProceedingID()
        {
            try
            {
                string Err = string.Empty;
                DataTable dt = new DataTable();
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                dt = objCaseStageBal.GetNaturePreceding(ref Err);
                ddlNatureProceeding.DataSource = dt;
                ddlNatureProceeding.DataValueField = "NP_Code";
                ddlNatureProceeding.DataTextField = "NP_Name";
                ddlNatureProceeding.DataBind();
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void CaseStageDetails()
        {
            try
            {
                string Err = string.Empty;
                DataTable dt = new DataTable();
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                txtCode.Enabled = false;
                // txtName.Enabled = false;
                objCaseStage.Code = Request.QueryString["SeqCode"].ToString();
                // CSTGBO.CSTG_ID = Convert.ToInt32(HCaseStage_ID.Value);
                dt = objCaseStageBal.GetCaseStageDetail(objCaseStage, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {
                    txtName.Text = dt.Rows[0]["CSTG_Name"].ToString();
                    txtDetails.Text = dt.Rows[0]["CSTG_Discription"].ToString();
                    //txtStartDate.Text = Convert.ToDateTime(dt.Rows[0]["Start_Date"].ToString()).ToString("dd/MM/yyyy");
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    //ddlNatureProceeding.SelectedValue =dt.Rows[0]["NP_ID"].ToString()+"-"+ dt.Rows[0]["f_natureproceeding_seq"].ToString();
                    ddlNatureProceeding.SelectedValue = dt.Rows[0]["f_natureproceeding_seq"].ToString();
                    GetCaseDescription();
                    //ddlCaseDescription.SelectedValue =dt.Rows[0]["CD_ID"].ToString()+"-"+ dt.Rows[0]["F_casedescription_seq"].ToString();
                    ddlCaseDescription.SelectedValue = dt.Rows[0]["F_casedescription_seq"].ToString();
                    txtCode.Text = dt.Rows[0]["f_CaseStage_Seq"].ToString();
                    ddlJudge.SelectedValue = dt.Rows[0]["JudgementID"].ToString();
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chkdisable.Checked = true;
                        chkdisable.Enabled = false;
                    }
                    else
                    {
                        chkdisable.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }


        }

        private void GetCaseDescription()
        {
            try
            {
                string Err = string.Empty;
                objCommon = new Common();
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                DataTable dtC = new DataTable();
                if (ddlNatureProceeding.SelectedValue != "0")
                {
                    objCaseStage.NatureProceedingCode = ddlNatureProceeding.SelectedValue;//Convert.ToString(objCommon.GetCaseDescriptionSEQ(ddlNatureProceeding.SelectedValue.ToString(), ref Err));
                    dtC = objCaseStageBal.GetCaseDescriptionCode(objCaseStage, ref Err);
                    ddlCaseDescription.DataSource = dtC;
                    ddlCaseDescription.DataTextField = "CD_Name";
                    ddlCaseDescription.DataValueField = "CD_Code";
                    ddlCaseDescription.ToolTip = "Select Case Description";
                    ddlCaseDescription.DataBind();
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }

        protected void ddlNatureProceeding_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCaseDescription.Items.Clear();
            ddlCaseDescription.Items.Insert(0, "Please Select");
            GetCaseDescription();
        }

        protected void Insert()
        {
            try
            {
                string Err = string.Empty;
                string strSeq = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                objCommon = new Common();
                objCaseStage.Name = txtName.Text;
                objCaseStage.Code = "2";
                DataTable dt = new DataTable();
                objCaseStage.NP_Sequence = ddlNatureProceeding.SelectedValue.ToString();
                dt = objCaseStageBal.IsExistCaseStages(objCaseStage, ref Err);
                if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                {
                    //objCaseStage.Name = txtCode.Text;
                    //objCaseStage.Code = "1";
                    //dt = objCaseStageBal.IsExistCaseStages(objCaseStage, ref Err);
                    //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                    //{
                    ViewState["SequenceNo"] = "0";// objsequence.GetLegalSequenceForCaseStage();
                    //txtCode.Text = "CSS" + Convert.ToString(ViewState["SequenceNo"]);
                    //objCaseStage.NatureProceedingCode = //objCommon.GetCODE(ddlNatureProceeding.SelectedValue.ToString(), ref Err);
                    objCaseStage.NP_Sequence = ddlNatureProceeding.SelectedValue.ToString();//objCommon.GetSEQCode(ddlNatureProceeding.SelectedValue.ToString(), ref Err);
                    // objCaseStage.NatureProceedingID =Convert.ToString(objCommon.GetID(ddlNatureProceeding.SelectedValue.ToString(), ref Err));
                    objCaseStage.Details = txtDetails.Text;
                    objCaseStage.Seq1 = Convert.ToInt32(ViewState["SequenceNo"]);
                    objCaseStage.Abr = "CSS";
                    objCaseStage.SequenceNo = "CSS" + Convert.ToString(ViewState["SequenceNo"]);
                    objCaseStage.Name = txtName.Text;
                    //objCaseStage.CaseDescriptionCode =Convert.ToString(objCommon.GetCODE(ddlCaseDescription.SelectedValue.ToString(),ref Err));
                    objCaseStage.CD_Sequence = ddlCaseDescription.SelectedValue;//Convert.ToString(objCommon.GetSEQCode(ddlCaseDescription.SelectedValue.ToString(), ref Err));
                    //objCaseStage.CaseDescriptionID = Convert.ToString(objCommon.GetID(ddlCaseDescription.SelectedValue.ToString(), ref Err));
                    //objCaseStage.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
                    objCaseStage.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                    objCaseStage.Code = txtCode.Text;
                    objCaseStage.CreatedBy = objUserLogin.UserName;
                    objCaseStage.CreatedIP = objUserLogin.LoginIP;
                    objCaseStage.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    objCaseStage.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    if (chkdisable.Checked == false)
                    {
                        objCaseStage.Active = true;
                    }
                    else
                    {
                        objCaseStage.Active = false;
                    }

                    if (ddlJudge.SelectedIndex == 0)
                    {
                        objCaseStage.JudgeID = 0;
                    }
                    else
                    {
                        objCaseStage.JudgeID = Convert.ToInt32(ddlJudge.SelectedValue.ToString());
                    }

                    objCaseStage.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCaseStage.FormCode = objUserLogin.FormIDCode;
                    objCaseStage.CreatedByUName = objUserLogin.EntityName;
                    int result = objCaseStageBal.Save(objCaseStage, ref Err, ref strSeq);
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed :" + Err.ToString();
                    if (result > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stage Added Succesfully with Code : " + strSeq;
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        //((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed!!";
                    }
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stages Name already exists..";
                }
                //}
                //else 
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stages Name already exists.. ";
                //}

            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void update()
        {
            try
            {
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                objCommon = new Common();

                objCaseStage.Code = Request.QueryString["SeqCode"].ToString();
                //objCaseStage.NatureProceedingCode =objCommon.GetCODE(ddlNatureProceeding.SelectedValue.ToString(),ref Err);
                objCaseStage.NP_Sequence = ddlNatureProceeding.SelectedValue.ToString();
                //  objCaseStage.NatureProceedingID =Convert.ToString(objCommon.GetID(ddlNatureProceeding.SelectedValue.ToString(), ref Err));
                objCaseStage.Details = txtDetails.Text;
                objCaseStage.Name = txtName.Text;
                // objCaseStage.CaseDescriptionCode =objCommon.GetCODE(ddlCaseDescription.SelectedValue.ToString(),ref Err);
                // objCaseStage.CaseDescriptionID = Convert.ToString(objCommon.GetID(ddlCaseDescription.SelectedValue.ToString(), ref Err));
                objCaseStage.CD_Sequence = ddlCaseDescription.SelectedValue.ToString();

                objCaseStage.Code = txtCode.Text;
                objCaseStage.UpdatedBy = objUserLogin.UserName;
                objCaseStage.UpdatedIP = objUserLogin.LoginIP;
                objCaseStage.UpdatedByUName = objUserLogin.EntityName;
                if (chkdisable.Checked == false)
                {
                    objCaseStage.Active = true;
                    //objCaseStage.EndDate = DateTime.ParseExact("01/01/2999", "dd/MM/yyyy", null);
                }
                else
                {
                    objCaseStage.Active = false;
                    //objCaseStage.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);

                }
                if (ddlJudge.SelectedIndex == 0)
                {
                    objCaseStage.JudgeID = 0;
                }
                else
                {
                    objCaseStage.JudgeID = Convert.ToInt32(ddlJudge.SelectedValue.ToString());
                }
                objCaseStage.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objCaseStage.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objCaseStage.FormCode = objUserLogin.FormIDCode;

                objCaseStage.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                objCaseStage.UpdatedType = Convert.ToString(objUserLogin.EntityType);

                int result = objCaseStageBal.Modified(objCaseStage, ref Err);
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err.ToString();
                if (result > 0)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stage Updated Succesfully with Code : " + Request.QueryString["SeqCode"].ToString();
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void chkdisable_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (chkdisable.Checked)
            //    {

            //        lblDate.Visible = true;
            //        txtDate.Visible = true;
            //        imgDate.Visible = true;
            //        Label3.Visible = true;

            //    }
            //    else
            //    {
            //        lblDate.Visible = false;
            //        txtDate.Visible = false;
            //        imgDate.Visible = false;
            //        Label3.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{


            //}
        }

        protected void GetJudgmentCategory()
        {
            string Err = string.Empty;
            try
            {
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                DataTable dt = objCaseStageBal.GetJudgementCategory(ref Err);
                ddlJudge.DataSource = dt;
                ddlJudge.DataValueField = "JudgementID";
                ddlJudge.DataTextField = "JugementName";
                ddlJudge.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        bool validEndDate()
        {
            bool valid = true;
            if (string.IsNullOrEmpty(txtDate.Text.Trim()))
            {
                valid = false;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please provide active till date.";
            }
            else
            {
                DateTime endDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                if (endDate > DateTime.Now)
                    valid = true;
                else
                {
                    valid = false;
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Active till date should be greater than today's date.";
                }
            }
            return valid;
        }
    }
}