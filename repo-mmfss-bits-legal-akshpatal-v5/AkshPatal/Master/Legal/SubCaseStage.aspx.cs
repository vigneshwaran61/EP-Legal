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
    public partial class SubCaseStage : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CaseStages objCaseStage = null;
        CaseStageBal objCaseStageBal = null;
        Common objCommon = null;
        // MFEKA_Sequence.MFEKA_SEQ_Service objMFEKA_Seq = new MFEKA_Sequence.MFEKA_SEQ_Service();
        // Sequence.WebService objsequence = new Sequence.WebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                //BindCaseStageMst();
                GetNatureProceedingID();
                if (Request.QueryString["SeqCode"] != null)
                {
                    Sub_CaseStageDetails();
                    lblFormName.Text = "SubCaseStage - Edit";
                    tr1.Visible = true;
                    lblActive.Visible = true;
                    chkdisable.Visible = true;
                    Label1.Visible = true;
                    //CourtDetails();
                }
                else if (Convert.ToString(Session["Event"]) == " : Add")
                {
                    lblFormName.Text = "SubCaseStage - Add";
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

        public void BindCaseStageMst()
        {
            string Err = string.Empty;
            objCaseStageBal = new CaseStageBal();
            DataTable dTable = new DataTable();
            objCaseStage = new CaseStages();
            objCaseStage.NP_Sequence = ddlNatureProceeding.SelectedValue.ToString();
            objCaseStage.CD_Sequence = ddlCaseDescription.SelectedValue.ToString();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                dTable = objCaseStageBal.Get_CASESTAGE_Details(objCaseStage, ref Err);
                ddlCaseStageName.DataSource = dTable;
                ddlCaseStageName.DataTextField = "CSTG_Name";
                ddlCaseStageName.DataValueField = "CaseStage_Seq";
                ddlCaseStageName.DataBind();
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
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
            lblFormName.Text = "SubCase Stage - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            string Err = string.Empty;
            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
            {
                if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Nature of Proceeding.";
                }
                else if (ddlCaseDescription.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Case Description.";
                }
                else if (ddlCaseStageName.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Case Satge.";
                }
                else if (txtName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Stage Name.";
                }
                else if (validEndDate())
                {
                    Insert();
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {
                if (ddlCaseStageName.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Case Satge";
                }
                else if (txtCode.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Satge Code";
                }
                else if (txtName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Case Stage Name";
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
            lblFormName.Text = "SubCaseStage - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "SubCasestage - Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }


        protected void Insert()
        {
            try
            {
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCaseStageBal = new CaseStageBal();
                objCaseStage = new CaseStages();
                objCommon = new Common();
                objCaseStage.Name = txtName.Text;
                objCaseStage.MstCaseStage_Seq = ddlCaseStageName.SelectedValue.ToString();
                objCaseStage.Code = "2";
                DataTable dt = new DataTable();
                dt = objCaseStageBal.IsExist_Sub_CaseStages(objCaseStage, ref Err);
                if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                {
                    objCaseStage.Abr = "SCS";
                    ViewState["SequenceNo"] = 0;// objMFEKA_Seq.GET_LGL_SUBCASESTAGE_SEQ();
                    objCaseStage.Seq1 = Convert.ToInt32(ViewState["SequenceNo"]);
                    objCaseStage.SequenceNo = "SCS" + Convert.ToString(ViewState["SequenceNo"]);
                    objCaseStage.MstCaseStage_Seq = ddlCaseStageName.SelectedValue;
                    txtCode.Text = "SCS" + Convert.ToString(ViewState["SequenceNo"]);
                    objCaseStage.Code = txtCode.Text;
                    objCaseStage.Name = txtName.Text;
                    objCaseStage.Details = txtDetails.Text;
                    objCaseStage.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    objCaseStage.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    objCaseStage.CreatedBy = objUserLogin.UserName;
                    objCaseStage.CreatedIP = objUserLogin.LoginIP;
                    objCaseStage.FormCode = objUserLogin.FormIDCode;
                    objCaseStage.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCaseStage.EndDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                    if (chkdisable.Checked == false)
                    {
                        objCaseStage.Active = true;
                    }
                    else
                    {
                        objCaseStage.Active = false;
                    }
                    objCaseStage.FormCode = objUserLogin.FormIDCode;
                    objCaseStage.CreatedByUName = objUserLogin.EntityName;

                    string strSEQ = string.Empty;
                    int result = objCaseStageBal.Save_Sub_CaseStages_mst(objCaseStage, ref Err, ref strSEQ);
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed :" + Err.ToString();
                    if (result > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubCase Stage Added Succesfully with Code : " + strSEQ;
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
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Sub Case Stage Name already exits.. ";
                }
                //}
                //else
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stages Name already exits.. ";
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
                DataTable dtable = new DataTable();
                // objCaseStage.SequenceNo = Request.QueryString["SeqCode"].ToString();
                objCaseStage.MstCaseStage_Seq = ddlCaseStageName.SelectedValue;
                objCaseStage.SequenceNo = txtCode.Text;
                objCaseStage.Name = txtName.Text;

                dtable = objCaseStageBal.Check_Update_Sub_CaseStage_dtl(objCaseStage, ref Err);
                if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                {
                    objCaseStage.Code = txtCode.Text;
                    objCaseStage.Details = txtDetails.Text;
                    if (chkdisable.Checked == false)
                    {
                        objCaseStage.Active = true;
                    }
                    else
                    {
                        objCaseStage.Active = false;
                    }

                    objCaseStage.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                    objCaseStage.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCaseStage.FormCode = objUserLogin.FormIDCode;

                    objCaseStage.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    objCaseStage.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    objCaseStage.UpdatedBy = objUserLogin.UserName;
                    objCaseStage.UpdatedIP = objUserLogin.LoginIP;
                    objCaseStage.UpdatedByUName = objUserLogin.EntityName;

                    int result = objCaseStageBal.Modified_Sub_CaseStage(objCaseStage, ref Err);
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err.ToString();
                    if (result > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubCase Stage Updated Succesfully with Code : " + Request.QueryString["SeqCode"].ToString();
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed!!";
                    }
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Stages Name already exits..";

                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void Sub_CaseStageDetails()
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
                dt = objCaseStageBal.Get_Sub_CaseStageDetail(objCaseStage, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {
                    objCaseStage.MstCaseStage_Seq = dt.Rows[0]["f_MstCaseStage_Seq"].ToString();
                    DataTable dtNPCD = new DataTable();
                    dtNPCD = objCaseStageBal.Get_NPCD_SubCaseStage(objCaseStage, ref Err);
                    if (dtNPCD.Rows.Count > 0)
                    {
                        ddlNatureProceeding.SelectedValue = dtNPCD.Rows[0]["f_NatureProceeding_Seq"].ToString();
                        GetCaseDescription();
                        ddlCaseDescription.SelectedValue = dtNPCD.Rows[0]["f_CaseDescription_Seq"].ToString();
                        BindCaseStageMst();
                        ddlCaseStageName.SelectedValue = dt.Rows[0]["f_MstCaseStage_Seq"].ToString();
                    }
                    txtName.Text = dt.Rows[0]["CSTG_Name"].ToString();
                    txtDetails.Text = dt.Rows[0]["CSTG_Discription"].ToString();
                    txtCode.Text = dt.Rows[0]["Code"].ToString();
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chkdisable.Checked = true;
                        chkdisable.Enabled = false;
                        txtCode.Enabled = false;
                        txtName.Enabled = false;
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

        #endregion

        protected void chkdisable_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkdisable.Checked)
            //{

            //    lblDate.Visible = true;
            //    txtDate.Visible = true;
            //    imgDate.Visible = true;
            //    Label3.Visible = true;

            //}
            //else
            //{
            //    lblDate.Visible = false;
            //    txtDate.Visible = false;
            //    imgDate.Visible = false;
            //    Label3.Visible = false;
            //}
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
            ddlCaseStageName.Items.Clear();
            ddlCaseStageName.Items.Insert(0, "Please Select");
        }

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCaseStageName.Items.Clear();
            ddlCaseStageName.Items.Insert(0, "Please Select");
            BindCaseStageMst();
        }
    }
}