using BusinessAnalysis;
using BusinessObject;
//using ErrorLogwithPage;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AkshPatal.Master.Legal
{
    public partial class ClassificationMaster : System.Web.UI.Page
    {
        Sequence.WebService objSequence = new Sequence.WebService();
        HttpSessionState objsession = null;
        Common objCommon = null;
        UserLogin objUserLogin = new UserLogin();
        Classification_Master objClassificationMaster = null;
        ClassificationMasterBAL objClassificationMasterBAL = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();

            if (!IsPostBack)
            {
                //GetNatureProcessing();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                try
                {
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        lblFormName.Text = "ClassificationMaster - Edit";
                        ClassificationMstDetails();
                        tr1.Visible = true;
                        cbActive.Visible = true;
                        lblAcive.Visible = true;
                        Label1.Visible = true;
                        //ddlNatureProceeding.Focus();
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "ClassificationMaster - Add";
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
                catch (Exception ex)
                {
                    ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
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
            lblFormName.Text = "CaseDescription - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
            {
                // if (txtCode.Text == "")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CaseDescription Code";
                //}
                if (txtName.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter ClassificationMaster Name";
                }
                //else if (ddlNatureProceeding.SelectedValue == "0")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select NatureProceeding";
                //}
                else if (validEndDate())
                {
                    Insert();
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {
                if (txtName.Text == "" && txtName.Text == null)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter ClassificationMaster Name";
                }
                else if (txtCode.Text == "" && txtCode.Text == null)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter ClassificationMaster Code";
                }
                //else if (ddlNatureProceeding.SelectedValue == "0")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select NatureProceeding";
                //}
                else if (cbActive.Checked)
                {

                    if (txtDate.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {
                        Update();
                    }
                }
                else if (validEndDate())
                {
                    Update();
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
            lblFormName.Text = "ClassificationMaster - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "ClassificationMaster - Search";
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

        protected void Insert()
        {
            try
            {
                string Err = string.Empty;
                objClassificationMasterBAL = new ClassificationMasterBAL();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objClassificationMaster = new Classification_Master();
                DataTable dt = new DataTable();
                objCommon = new Common();
                objClassificationMaster.ClassifName = txtName.Text;
                objClassificationMaster.CreatedIP = objUserLogin.LoginIP;
                objClassificationMaster.CreatedBy = objUserLogin.UserName;
                if (cbActive.Checked == false)
                {
                    objClassificationMaster.Active = true;
                }
                else
                {
                    if (txtDate.Text != "")
                    {
                        objClassificationMaster.Active = false;
                    }
                }
                objClassificationMaster.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objClassificationMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objClassificationMaster.FormCode = objUserLogin.FormIDCode;
                objClassificationMaster.CreatedByUName = objUserLogin.EntityName;
                string outMsg = string.Empty;
                int result = objClassificationMasterBAL.Save(objClassificationMaster, out outMsg, ref Err);
                if (result > 0)
                {
                    outMsg.Contains("Record inserted successfully");
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = outMsg;
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "CLassification Master Code Already Exist!!"; ;
                }
            }
            catch (Exception ex)
            {

                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void Update()
        {
            try
            {
                string Err = string.Empty;
                objCommon = new Common();
                objClassificationMasterBAL = new ClassificationMasterBAL();
                objClassificationMaster = new Classification_Master();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                DataTable dt = new DataTable();
                objClassificationMaster.ClassificationMstID = Convert.ToInt32(ViewState["CLASSIFICATION_id"].ToString());
                objClassificationMaster.ClassifName = txtName.Text;
                objClassificationMaster.SequenceNo = Request.QueryString["SeqCode"];
                objClassificationMaster.UpdatedIp = objUserLogin.LoginIP;
                objClassificationMaster.UpdatedBy = objUserLogin.UserName;
                objClassificationMaster.UpdatedByUName = objUserLogin.EntityName;
                if (cbActive.Checked == false)
                {
                    objClassificationMaster.Active = true;
                }
                else
                {
                    objClassificationMaster.Active = false;
                }
                objClassificationMaster.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objClassificationMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objClassificationMaster.FormCode = objUserLogin.FormIDCode;
                if (cbActive.Checked == true)
                {
                    int result = objClassificationMasterBAL.Modified(objClassificationMaster, ref Err);
                    if (result == 1)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Classification Master Updated Succesfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    }
                    else
                    {

                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed";
                    }
                }
                else
                {
                    int result = objClassificationMasterBAL.Modified(objClassificationMaster, ref Err);
                    if (result == 1)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Classification Master Updated Succesfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed :" + Err;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }
        protected void ClassificationMstDetails()
        {
            try
            {
                string Err = string.Empty;
                objClassificationMasterBAL = new ClassificationMasterBAL();
                objClassificationMaster = new Classification_Master();
                DataTable dt = new DataTable();
                txtCode.Enabled = false;
                //txtName.Enabled = false;
                ViewState["Code"] = Request.QueryString["SeqCode"].ToString();
                objClassificationMaster.ClassificationMst_Seq = ViewState["Code"].ToString();
                dt = objClassificationMasterBAL.GetClassificationDescription(objClassificationMaster, ref Err);


                if (dt.Rows[0][0].ToString() != "")
                {
                    ViewState["CLASSIFICATION_id"] = dt.Rows[0]["f_PkClassifId"].ToString();
                    txtCode.Text = dt.Rows[0]["f_ClassificationMst_Seq"].ToString();
                    txtName.Text = dt.Rows[0]["f_classifname"].ToString();
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["END_DATE"].ToString()).ToString("dd/MM/yyyy");
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        cbActive.Checked = true;
                    }
                    else
                    {
                        cbActive.Checked = false;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }


        }

        protected void cbActive_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (cbActive.Checked)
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