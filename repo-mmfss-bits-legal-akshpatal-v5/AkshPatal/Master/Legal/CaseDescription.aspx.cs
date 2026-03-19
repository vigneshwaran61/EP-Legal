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
    public partial class CaseDescription : System.Web.UI.Page
    {
        //Sequence.WebService objSequence = new Sequence.WebService();
        HttpSessionState objsession = null;
        Common objCommon = null;
        UserLogin objUserLogin = new UserLogin();
        CaseDescriptionBal objCaseDescriptionBal = null;
        CaseDescriptions objCaseDescription = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();

            if (!IsPostBack)
            {
                GetNatureProcessing();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                try
                {
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        lblFormName.Text = "CaseDescription - Edit";
                        CaseDescriptionDetails();
                        tr1.Visible = true;
                        cbActive.Visible = true;
                        lblAcive.Visible = true;
                        Label1.Visible = true;
                        ddlNatureProceeding.Focus();
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "CaseDescription - Add";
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
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CaseDescription Name";
                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select NatureProceeding";
                }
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
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CaseDescription Name";
                }
                else if (txtCode.Text == "" && txtCode.Text == null)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CaseDescription Code";
                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select NatureProceeding";
                }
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
            lblFormName.Text = "CaseDescription - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "CaseDescription - Search";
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
                objCaseDescription = new CaseDescriptions();
                objCaseDescriptionBal = new CaseDescriptionBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCaseDescription.CaseDiscriptionName = txtName.Text;
                objCaseDescription.CaseDescriptionCode = "2";
                DataTable dt = new DataTable();
                objCommon = new Common();
                dt = objCaseDescriptionBal.ExistCaseDescriptionDetails(objCaseDescription, ref Err);
                if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                {
                    //objCaseDescription.CaseDiscriptionName = txtCode.Text;
                    //objCaseDescription.CaseDescriptionCode = "1";
                    //dt = objCaseDescriptionBal.ExistCaseDescriptionDetails(objCaseDescription, ref Err);

                    //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                    //{
                    ViewState["SequenceNo"] = 0;//objSequence.GetLegalSequenceForCaseDesc();
                                                // txtCode.Text = "CSD" + ViewState["SequenceNo"].ToString();
                    objCaseDescription.CaseDiscriptionName = txtName.Text;
                    objCaseDescription.CaseDescriptionCode = txtCode.Text;
                    objCaseDescription.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                    objCaseDescription.Abr = "CSD";
                    objCaseDescription.SequenceNo = "CSD" + ViewState["SequenceNo"].ToString();
                    objCaseDescription.CaseDiscriptionDetail = txtDetails.Text;
                    //objCaseDescription.NatureProceedingID =Convert.ToInt32(objCommon.GetID(ddlNatureProceeding.SelectedValue.ToString(),ref Err));

                    //dt = objCaseDescriptionBal.GetNaturePreceding(ref Err);

                    //objCaseDescription.NatureProceedingCode =objCommon.GetCODE(ddlNatureProceeding.SelectedValue.ToString(),ref Err); //dt.Rows[0][0].ToString();
                    objCaseDescription.NatureProceedinseq = ddlNatureProceeding.SelectedValue.ToString(); //objCommon.GetSEQCode(ddlNatureProceeding.SelectedValue.ToString(), ref Err);
                                                                                                          //objCaseDescription.StartDate = DateTime.ParseExact(txtstartdate.Text, "dd/MM/yyyy", null);

                    objCaseDescription.CreatedIP = objUserLogin.LoginIP;
                    objCaseDescription.CreatedBy = objUserLogin.UserName;
                    if (cbActive.Checked == false)
                    {
                        objCaseDescription.Active = true;
                        // objCaseDescription.EndDate = DateTime.ParseExact("01/01/2999", "dd/MM/yyyy", null);
                    }
                    else
                    {
                        if (txtDate.Text != "")
                        {
                            objCaseDescription.Active = false;
                            //objCaseDescription.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                        }
                    }
                    objCaseDescription.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                    objCaseDescription.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCaseDescription.FormCode = objUserLogin.FormIDCode;
                    objCaseDescription.CreatedByUname = objUserLogin.EntityName;

                    // Coded by Vinayak Pevekar 12 mar 12
                    // Start
                    objCaseDescription.CreatedID = objUserLogin.EntityID;
                    objCaseDescription.CreatedType = objUserLogin.EntityType;
                    // Finish

                    string seq = string.Empty;
                    int result = objCaseDescriptionBal.Save(objCaseDescription, ref Err, ref seq);
                    if (result > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Description Added Succesfully with Code : " + seq;
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed";
                    }
                    //}
                    //else
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "CaseDescription Code Already Exist!!";
                    //}


                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "CaseDescription Name Already Exist!!";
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


                objCaseDescription = new CaseDescriptions();
                objCaseDescriptionBal = new CaseDescriptionBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                DataTable dt = new DataTable();
                objCaseDescription.CaseDescriptionID = Convert.ToInt32(ViewState["CDID"].ToString());
                objCaseDescription.CaseDiscriptionName = txtName.Text;
                // objCaseDescription.CaseDescriptionCode = txtCode.Text;
                objCaseDescription.SequenceNo = Request.QueryString["SeqCode"];
                objCaseDescription.CaseDiscriptionDetail = txtDetails.Text;

                //objCaseDescription.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();


                // dt = objCaseDescriptionBal.GetNaturePreceding(ref Err);
                // objCaseDescription.NatureProceedingCode =objCommon.GetCODE(ddlNatureProceeding.SelectedValue.ToString(),ref Err); //dt.Rows[0][0].ToString();
                //objCaseDescription.StartDate = DateTime.ParseExact(txtstartdate.Text, "dd/MM/yyyy", null);
                //objCaseDescription.EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", null);


                // objCaseDescription.NatureProceedingID = objCommon.GetID(ddlNatureProceeding.SelectedValue.ToString(), ref Err);

                objCaseDescription.NatureProceedinseq = ddlNatureProceeding.SelectedValue.ToString();//objCommon.GetSEQCode(ddlNatureProceeding.SelectedValue.ToString(), ref Err);
                objCaseDescription.UpdatedIP = objUserLogin.LoginIP;
                objCaseDescription.UpdateBy = objUserLogin.UserName;
                objCaseDescription.UpdatedByUName = objUserLogin.EntityName;

                // Coded by Vinayak Pevekar 12 mar 12
                // Start
                objCaseDescription.UpdatedID = objUserLogin.EntityID;
                objCaseDescription.UpdatedType = objUserLogin.EntityType;
                // Finish

                if (cbActive.Checked == false)
                {
                    objCaseDescription.Active = true;
                    //objCaseDescription.EndDate = DateTime.ParseExact("01/01/2999", "dd/MM/yyyy", null);
                }
                else
                {
                    objCaseDescription.Active = false;
                    //objCaseDescription.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                }
                objCaseDescription.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objCaseDescription.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objCaseDescription.FormCode = objUserLogin.FormIDCode;
                //  objCaseDescription.CreatedByUname = objUserLogin.EntityName;

                if (cbActive.Checked == true)
                {

                    //objCaseDescription.Val = "1";
                    //dt = objCaseDescriptionBal.CheckDependency(objCaseDescription, ref Err);
                    //if (dt.Rows.Count == 0)
                    //{
                    //objCaseDescription.Val = "2";
                    //dt = objCaseDescriptionBal.CheckDependency(objCaseDescription, ref Err);
                    //if (dt.Rows.Count == 0)
                    //{
                    int result = objCaseDescriptionBal.Modified(objCaseDescription, ref Err);
                    if (result == 1)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Description Updated Succesfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    else
                    {

                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed";
                    }
                    //}
                    //else
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Remove This CaseDescription from Allegation";
                    //}
                    //}
                    //else
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Remove This CaseDescription from Case Stage";
                    //}
                }
                else
                {
                    int result = objCaseDescriptionBal.Modified(objCaseDescription, ref Err);
                    if (result == 1)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Description Updated Succesfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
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
        protected void CaseDescriptionDetails()
        {
            try
            {
                string Err = string.Empty;
                objCaseDescription = new CaseDescriptions();
                objCaseDescriptionBal = new CaseDescriptionBal();
                DataTable dt = new DataTable();
                txtCode.Enabled = false;
                //txtName.Enabled = false;
                ViewState["Code"] = Request.QueryString["SeqCode"].ToString();

                objCaseDescription.CaseDescriptionCode = ViewState["Code"].ToString();
                dt = objCaseDescriptionBal.GetCaseDescription(objCaseDescription, ref Err);


                if (dt.Rows[0][0].ToString() != "")
                {
                    ViewState["CDID"] = dt.Rows[0]["CD_ID"].ToString();
                    string NP_ID = dt.Rows[0]["NP_ID"].ToString();
                    txtCode.Text = dt.Rows[0]["f_CaseDescription_Seq"].ToString();
                    txtName.Text = dt.Rows[0]["CD_Name"].ToString();
                    txtDetails.Text = dt.Rows[0]["CD_Detail"].ToString();
                    string NP_Seq = dt.Rows[0]["f_natureproceeding_seq"].ToString();
                    string ddlval = dt.Rows[0]["f_natureproceeding_seq"].ToString();//NP_ID + "-" + dt.Rows[0]["NP_Code"].ToString() + "-" + NP_Seq;
                    ddlNatureProceeding.SelectedValue = ddlval;// dt.Rows[0]["NP_Code"].ToString();
                                                               //txtstartdate.Text = Convert.ToDateTime(dt.Rows[0]["START_DATE"].ToString()).ToString("dd/MM/yyyy");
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

        public void GetNatureProcessing()
        {
            try
            {
                string Err = string.Empty;
                objCaseDescription = new CaseDescriptions();
                objCaseDescriptionBal = new CaseDescriptionBal();
                DataTable dt = new DataTable();
                dt = objCaseDescriptionBal.GetNaturePreceding(ref Err);
                ddlNatureProceeding.DataSource = dt;
                ddlNatureProceeding.DataValueField = "NP_Code";
                ddlNatureProceeding.DataTextField = "NP_Name";
                ddlNatureProceeding.DataBind();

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