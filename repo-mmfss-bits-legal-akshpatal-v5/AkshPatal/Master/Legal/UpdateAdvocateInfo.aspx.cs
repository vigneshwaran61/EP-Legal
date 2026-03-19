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
using System.Text;
using System.IO;
using AkshPatal.Transfer;

namespace AkshPatal.Master.Legal
{
    public partial class UpdateAdvocateInfo : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        AdvocateMasters objAdvocateMaster = null;
        AdvocateMasterBal objAdvocateMasterBal = null;
        protected void Page_Load(object sender, EventArgs e)
        {

            Page.Form.Attributes.Add("enctype", "multipart/form-data");

            PostBackTrigger p = new PostBackTrigger();
            p.ControlID = "ddlState";


            // ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "UAD";

            if (Session["FileUpload1"] == null && fuPassPort.HasFile)
            {
                Session["FileUpload1"] = fuPassPort;
                lblPPImg.Text = fuPassPort.FileName;
            }
            else if (Session["FileUpload1"] != null && (!fuPassPort.HasFile))
            {
                fuPassPort = (FileUpload)Session["FileUpload1"];
                lblPPImg.Text = fuPassPort.FileName;
            }
            else if (fuPassPort.HasFile)
            {
                Session["FileUpload1"] = fuPassPort;
                lblPPImg.Text = fuPassPort.FileName;
            }


            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
            MaserEventDefination();
            // txtStartDate.Attributes.Add("ReadOnly", "True");
            // txtEndDate.Attributes.Add("ReadOnly", "True");
            try
            {
                string eventTarget = Request["__EVENTTARGET"] ?? string.Empty;
                string eventArgument = Request["__EVENTARGUMENT"] ?? string.Empty;
                switch (eventTarget)
                {
                    case "MyConfirmationPostBackEventTarget":
                        if (Convert.ToBoolean(eventArgument))
                        {
                            Update();
                            //trPassportUpload.Visible = true;
                            trPassportDownload.Visible = true;

                        }
                        break;
                    case "MyConfirmationPostBackEventTarget1":
                        if (Convert.ToBoolean(eventArgument))
                        {
                            Insert();
                        }
                        break;
                    case "MyConfirmationPostBackEventTarget2":
                        if (Convert.ToBoolean(eventArgument))
                        {
                        }
                        break;

                }

                if (!IsPostBack)
                {
                    GetState();
                    GetConstitution();
                    GetAdvocateType();
                    ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        lblFormName.Text = "Update Advocate - Edit";
                        chlDisable.Visible = true;
                        trPassportDownload.Visible = true;
                        AdvocateDetails();
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Update Advocate - Add";
                        lblCode.Visible = false;
                        Label4.Visible = false;
                        txtcode.Visible = false;
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }

                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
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
            lblFormName.Text = "Update Advocate - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
            {
                //if (txtcode.Text == "")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
                //}
                if (txtFirstName.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
                }
                else if (ddlConstitution.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
                }
                else if (ddlState.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
                }
                else if (lblGlCode.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Link With Account";
                }
                else if (ddlAdvocateType.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
                }
                else if (string.IsNullOrEmpty(txtCounsilNo.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Council No";
                }
                else if (validEndDate())
                {
                    var name = lblName.Text.ToLower().Trim();
                    var fName = txtFirstName.Text.ToLower().Trim();

                    if (!(name.Contains(fName)))
                    {
                        ConfirmInsert();
                    }
                    else
                    {
                        Insert();
                    }
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {

                if (txtcode.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
                }
                else if (txtFirstName.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
                }

                else if (ddlConstitution.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
                }
                else if (ddlState.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
                }
                else if (lblGlCode.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Link With Account";
                }
                else if (ddlAdvocateType.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
                }
                else if (chlDisable.Checked)
                {
                    if (txtDate.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {
                        var name = lblName.Text.ToLower().Trim();
                        var fName = txtFirstName.Text.ToLower().Trim();

                        if (!(name.Contains(fName)))
                        {
                            Confirm();
                        }
                        else
                        {
                            Update();
                        }
                    }
                }
                else if (validEndDate())
                {
                    var name = lblName.Text.ToLower().Trim();
                    var fName = txtFirstName.Text.ToLower().Trim();

                    if (!(name.Contains(fName)))
                    {
                        Confirm();
                    }
                    else
                    {
                        Update();
                    }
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
            lblFormName.Text = "Update Advocate Info - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Update Advocate Info -Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }

        #endregion

        public void ConfirmInsert()
        {

            string strMsg = "We found Advocate Name and Account Name is not matching.";

            var sb = new StringBuilder();
            sb.AppendFormat("var foo = window.confirm('" + strMsg + " ?');\n");
            sb.Append("if (foo)\n");
            sb.Append("__doPostBack('MyConfirmationPostBackEventTarget1', foo);\n");
            ClientScript.RegisterStartupScript(GetType(), "MyScriptKey2", sb.ToString(), true);
        }

        public void Confirm()
        {

            string strMsg = "We found Advocate Name and Account Name is not matching.";

            var sb = new StringBuilder();
            sb.AppendFormat("var foo = window.confirm('" + strMsg + " ?');\n");
            sb.Append("if (foo)\n");
            sb.Append("__doPostBack('MyConfirmationPostBackEventTarget', foo);\n");
            ClientScript.RegisterStartupScript(GetType(), "MyScriptKey1", sb.ToString(), true);
        }

        public void ConfirmBox()
        {

            string strMsg = "We found Advocate Name and Account Name is not matching.";

            var sb = new StringBuilder();
            sb.AppendFormat(" window.alert('" + strMsg + " ');");

            ScriptManager.RegisterStartupScript(Page, GetType(), "err_msg", "alert('" + strMsg + "');", true);
        }

        protected void GetState()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "S";
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlState.Items.Clear();
                        ddlState.DataSource = dt;
                        ddlState.DataValueField = "Code";
                        ddlState.DataTextField = "Desc";
                        ddlState.DataMember = "Code";
                        ddlState.DataBind();
                        ddlState.Items.Insert(0, "---Please Select---");
                        ddlState.Items[0].Value = "0";

                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "State Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void GetConstitution()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                dt = objAdvocateMasterBal.GetConstitution(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlConstitution.Items.Clear();
                        ddlConstitution.DataSource = dt;
                        ddlConstitution.DataValueField = "Code";
                        ddlConstitution.DataTextField = "Description";
                        ddlConstitution.DataBind();
                        ddlConstitution.Items.Insert(0, "--Please Select--");
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Constitution Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }

        protected void GetAdvocateType()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                dt = objAdvocateMasterBal.GetAdvocateType(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlAdvocateType.Items.Clear();
                        ddlAdvocateType.DataSource = dt;
                        ddlAdvocateType.DataValueField = "Advocate_Type";
                        ddlAdvocateType.DataTextField = "Advocate_Desc";
                        ddlAdvocateType.DataBind();
                        ddlAdvocateType.Items.Insert(0, "Select Type");
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void AdvocateDetails()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                txtcode.Enabled = false;
                objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
                dt = objAdvocateMasterBal.GetAdvocateDetails(objAdvocateMaster, ref Err);

                if (dt.Rows[0][0].ToString() != "")
                {
                    lblGlCode.Text = dt.Rows[0]["GLCode"].ToString();
                    lblSubGlCode.Text = dt.Rows[0]["SubGLCode"].ToString();
                    objAdvocateMaster.GLCode = lblGlCode.Text;
                    objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                    DataTable dtgl = objAdvocateMasterBal.GetGLAdvocateDetails(objAdvocateMaster, ref Err);
                    //----------------------
                    if (dtgl.Rows.Count > 0)
                    {
                        lblPartyCode.Text = lblSubGlCode.Text;//dtgl.Rows[0]["GL_CODE"].ToString();
                        lblName.Text = dtgl.Rows[0]["NAME"].ToString();
                        lblCertificateName.Text = dtgl.Rows[0]["CERT_NAME"].ToString();
                        lblPhone.Text = dtgl.Rows[0]["PHONE"].ToString();
                        lblPremises.Text = dtgl.Rows[0]["PREMESIS"].ToString();//gvGlData.Rows[RowId].Cells[6].Text;
                        lblPostBoxNo.Text = dtgl.Rows[0]["POSTBOX_NO"].ToString(); //gvGlData.Rows[RowId].Cells[7].Text;
                        lblRoadName.Text = dtgl.Rows[0]["ROAD_NAME"].ToString(); //gvGlData.Rows[RowId].Cells[8].Text;
                        lblPlaceLandMark.Text = dtgl.Rows[0]["PLACE_LANDMARK"].ToString(); //gvGlData.Rows[RowId].Cells[9].Text;
                        lblCITY_VILLAGE.Text = dtgl.Rows[0]["CITY_VILLAGE"].ToString(); //gvGlData.Rows[RowId].Cells[10].Text;
                        lblTALUK.Text = dtgl.Rows[0]["TALUK"].ToString(); //gvGlData.Rows[RowId].Cells[11].Text;
                        lblDISTRICT.Text = dtgl.Rows[0]["DISTRICT"].ToString();  //gvGlData.Rows[RowId].Cells[12].Text;
                        lblSTATE.Text = dtgl.Rows[0]["STATE"].ToString();  //gvGlData.Rows[RowId].Cells[13].Text;
                        lblPINCODE.Text = dtgl.Rows[0]["PINCODE"].ToString(); //gvGlData.Rows[RowId].Cells[14].Text;
                        lblCST.Text = dtgl.Rows[0]["CST"].ToString(); //gvGlData.Rows[RowId].Cells[15].Text;
                        lblST.Text = dtgl.Rows[0]["ST"].ToString(); //gvGlData.Rows[RowId].Cells[16].Text;
                        lblCONTACT.Text = dtgl.Rows[0]["CONTACT"].ToString(); //gvGlData.Rows[RowId].Cells[17].Text;
                        lblITAX_PAN.Text = dtgl.Rows[0]["ITAX_PAN"].ToString();
                    }
                    //--------------------------
                    txtCounsilNo.Text = dt.Rows[0]["f_BarCounsilNo"].ToString();
                    txtPassportNo.Text = dt.Rows[0]["f_PassportNo"].ToString();//nilesh p 26-8-2014
                    string ImgPassport = dt.Rows[0]["f_FileName"].ToString() + dt.Rows[0]["f_FileExtnsion"].ToString();
                    ViewState["ImgPassport"] = ImgPassport;
                    //

                    txtPanNo.Text = dt.Rows[0]["AD_PanNo"].ToString();
                    txtCstNo.Text = dt.Rows[0]["AD_CstNo"].ToString();
                    txtStNo.Text = dt.Rows[0]["AD_StNo"].ToString();
                    txtContactPerson.Text = dt.Rows[0]["AD_CompanyContactPerson"].ToString();
                    txtFirstName.Text = dt.Rows[0]["AD_FName"].ToString();
                    txtMiddleName.Text = dt.Rows[0]["AD_MName"].ToString();
                    txtLastName.Text = dt.Rows[0]["AD_LName"].ToString();
                    ViewState["ADID"] = dt.Rows[0]["AD_ID"].ToString();
                    ddlConstitution.SelectedValue = dt.Rows[0]["AD_ConstitutionCd"].ToString();
                    ddlAdvocateType.SelectedValue = dt.Rows[0]["AD_Type"].ToString();
                    txtPremises.Text = dt.Rows[0]["AD_Premise"].ToString();
                    txtPostOfficeName.Text = dt.Rows[0]["AD_PostOfficeName"].ToString();
                    txtRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString();
                    txtLandMark.Text = dt.Rows[0]["AD_LandMark"].ToString();
                    txtPinCode.Text = dt.Rows[0]["Pincode"].ToString();
                    txtResidencePhoneNo.Text = dt.Rows[0]["ResidencePhno"].ToString();
                    txtMobileNo.Text = dt.Rows[0]["Mobileno"].ToString();
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    ddlState.SelectedValue = dt.Rows[0]["State_Map_Code"].ToString();
                    ViewState["StateID"] = dt.Rows[0]["State_Map_Code"].ToString();
                    GetDistrict();
                    //GetJurisdiction();
                    //GetHiddenJurisdiction();
                    ddlDistrict.SelectedValue = dt.Rows[0]["District_Geo_ID"].ToString();
                    GetTaluka();
                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();
                    ddlTaluka.SelectedValue = Convert.ToString(ViewState["TalukaID"]);

                    GetVillage();
                    ViewState["VillageID"] = dt.Rows[0]["Village_Geo_ID"].ToString();
                    ddlVillage.SelectedValue = Convert.ToString(ViewState["VillageID"]);

                    //txtStartDate.Text = Convert.ToDateTime(dt.Rows[0]["Start_Date"].ToString()).ToString("dd/MM/yyyy");
                    //txtEndDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    txtcode.Text = dt.Rows[0]["f_Advocate_Seq"].ToString();
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chlDisable.Checked = true;
                        chlDisable.Enabled = false;
                    }
                    else
                    {
                        chlDisable.Checked = false;
                    }
                    objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
                    //dt = objAdvocateMasterBal.GetJuriAdvocateLink(objAdvocateMaster, ref Err);
                    //if (dt.Rows.Count >= 1)
                    //{
                    //    foreach (DataRow dr in dt.Rows)
                    //    {
                    //        foreach (ListItem item in ddlJurisdiction.Items)
                    //        {
                    //            if (dr["JurisdictionID"].ToString() == item.Value)
                    //            {
                    //                item.Selected = true;
                    //            }
                    //        }

                    //    }
                    //    foreach (DataRow dr in dt.Rows)
                    //    {
                    //        foreach (ListItem item in ChkListJurisdictionFormData.Items)
                    //        {
                    //            if (dr["JurisdictionID"].ToString() == item.Value)
                    //            {
                    //                item.Selected = true;
                    //            }
                    //        }
                    //    }
                    //}
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }


        protected void lnkPassportView_Click(object sender, EventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                if (ViewState["ImgPassport"] != null)
                {
                    string ImageUrl = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + ViewState["ImgPassport"].ToString().Trim();

                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                    {
                        if (File.Exists(Server.MapPath(ImageUrl)))
                        {
                            imgView.Visible = true;
                            imgView.Src = ImageUrl;
                            dvPImg.Visible = true;
                        }
                        else
                        {
                            lblimgmsg.Visible = true; lblimgmsg.Text = "Image Not Available";
                        }
                    }
                    //if (File.Exists(Server.MapPath(ImageUrl)))
                    //{
                    //    imgView.Visible = true;
                    //    imgView.Src = ImageUrl;
                    //    dvPImg.Visible = true;
                    //}
                    //else
                    //{
                    //    lblimgmsg.Visible = true; lblimgmsg.Text = "Image Not Available";
                    //}
                    lnkUploadNew.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }


        protected void GetDistrict()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "D";
                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                if (dt.Rows.Count > 0)
                {
                    ddlDistrict.Items.Clear();
                    ddlDistrict.DataSource = dt;
                    ddlDistrict.DataValueField = "Code";
                    ddlDistrict.DataTextField = "Desc";
                    ddlDistrict.DataBind();
                    ddlDistrict.Items.Insert(0, "--Please Select--");
                    ddlDistrict.Items[0].Value = "0";
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "District Not Found!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        //protected void GetJurisdiction()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objAdvocateMaster = new AdvocateMasters();
        //        objAdvocateMasterBal = new AdvocateMasterBal();
        //        DataTable dt = new DataTable();
        //        objAdvocateMaster.Var = "J";
        //        objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
        //        objAdvocateMaster.DistrictCode = "";

        //        dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);

        //        this.ddlJurisdiction.DataSource = null;
        //        this.ddlJurisdiction.DataBind();
        //        //this.ddlJurisdiction.Update();
        //        ddlJurisdiction.DataSource = dt;
        //        ddlJurisdiction.DataTextField = "Desc";
        //        ddlJurisdiction.DataValueField = "Code";
        //        ddlJurisdiction.ToolTip = "Select Jurisdiction";
        //        ddlJurisdiction.DataBind();

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }

        //}

        //protected void GetHiddenJurisdiction()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objAdvocateMaster = new AdvocateMasters();
        //        objAdvocateMasterBal = new AdvocateMasterBal();
        //        DataTable dt = new DataTable();
        //        objAdvocateMaster.Var = "J";

        //        objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
        //        objAdvocateMaster.DistrictCode = "";

        //        dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);

        //        this.ChkListJurisdictionFormData.DataSource = null;
        //        this.ChkListJurisdictionFormData.DataBind();
        //        ChkListJurisdictionFormData.DataSource = dt;
        //        ChkListJurisdictionFormData.DataTextField = "Desc";
        //        ChkListJurisdictionFormData.DataValueField = "Code";
        //        ChkListJurisdictionFormData.ToolTip = "Select Jurisdiction";
        //        ChkListJurisdictionFormData.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }

        //}

        protected void GetTaluka()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "T";
                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                objAdvocateMaster.DistrictCode = ddlDistrict.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                ddlTaluka.Items.Clear();
                ddlTaluka.DataSource = dt;
                ddlTaluka.DataValueField = "Code";
                ddlTaluka.DataTextField = "Desc";
                ddlTaluka.DataBind();
                ddlTaluka.Items.Insert(0, "--Please Select--");
                ddlTaluka.Items[0].Value = "0";

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void GetVillage()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "V";

                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                objAdvocateMaster.DistrictCode = ddlDistrict.SelectedValue.ToString();
                objAdvocateMaster.TalukaCode = ddlTaluka.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                ddlVillage.Items.Clear();
                ddlVillage.DataSource = dt;
                ddlVillage.DataValueField = "Code";
                ddlVillage.DataTextField = "Desc";
                ddlVillage.DataBind();
                ddlVillage.Items.Insert(0, "--Please Select--");
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDistrict();
            ddlDistrict.Enabled = true;
            // GetJurisdiction();
            ddlDistrict.Focus();
            //if (ddlJurisdiction.Items.Count > 0)
            //{
            //    chkSelectAll.Visible = true;
            //}
            //else
            //{
            //    chkSelectAll.Visible = false;
            //}

        }

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTaluka();
            ddlTaluka.Enabled = true;
            // BO.District_ID = DropDownDistrict.SelectedValue.ToString();
            ddlTaluka.Focus();
        }

        protected void ddlTaluka_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetVillage();
            ddlVillage.Enabled = true;
            // UpdropVillage.Update();
            // BO.Village_ID = DropDownVillage.SelectedValue.ToString();
            ddlVillage.Focus();
        }

        protected void ddlJurisdiction_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckBoxList target = (CheckBoxList)sender;
            HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
            cookie.Expires = DateTime.Now.AddYears(100);

            foreach (ListItem item in target.Items)
            {
                if (item.Selected)
                {
                    cookie.Values.Add(item.Value, item.Text);
                }
            }

            Response.Cookies.Add(cookie);
        }
        protected void hyper_click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                LinkButton lk = (LinkButton)gvGlData.Rows[RowId].FindControl("hyper");
                DataTable dt = new DataTable();
                ViewState["GLCODE"] = lk.Text;
                lblName.Text = gvGlData.Rows[RowId].Cells[3].Text;
                lblSubGlCode.Text = gvGlData.Rows[RowId].Cells[2].Text;

                lblGlCode.Text = Convert.ToString(ViewState["GLCODE"]);
                lblPartyCode.Text = gvGlData.Rows[RowId].Cells[1].Text;
                lblName.Text = gvGlData.Rows[RowId].Cells[3].Text;
                lblCertificateName.Text = gvGlData.Rows[RowId].Cells[4].Text;
                lblPhone.Text = gvGlData.Rows[RowId].Cells[5].Text;
                lblPremises.Text = ((Label)gvGlData.Rows[RowId].FindControl("PREMESIS")).Text;//gvGlData.Rows[RowId].Cells[6].Text;
                lblPostBoxNo.Text = ((Label)gvGlData.Rows[RowId].FindControl("POSTBOX_NO")).Text; //gvGlData.Rows[RowId].Cells[7].Text;

                lblRoadName.Text = ((Label)gvGlData.Rows[RowId].FindControl("ROAD_NAME")).Text; //gvGlData.Rows[RowId].Cells[8].Text;
                lblPlaceLandMark.Text = ((Label)gvGlData.Rows[RowId].FindControl("PLACE_LANDMARK")).Text; //gvGlData.Rows[RowId].Cells[9].Text;
                lblCITY_VILLAGE.Text = ((Label)gvGlData.Rows[RowId].FindControl("CITY_VILLAGE")).Text; //gvGlData.Rows[RowId].Cells[10].Text;
                lblTALUK.Text = ((Label)gvGlData.Rows[RowId].FindControl("TALUK")).Text; //gvGlData.Rows[RowId].Cells[11].Text;
                lblDISTRICT.Text = ((Label)gvGlData.Rows[RowId].FindControl("DISTRICT")).Text; //gvGlData.Rows[RowId].Cells[12].Text;
                lblSTATE.Text = ((Label)gvGlData.Rows[RowId].FindControl("STATE")).Text; //gvGlData.Rows[RowId].Cells[13].Text;
                lblPINCODE.Text = ((Label)gvGlData.Rows[RowId].FindControl("PINCODE")).Text; //gvGlData.Rows[RowId].Cells[14].Text;
                lblCST.Text = ((Label)gvGlData.Rows[RowId].FindControl("CST")).Text; //gvGlData.Rows[RowId].Cells[15].Text;
                lblST.Text = ((Label)gvGlData.Rows[RowId].FindControl("ST")).Text;//gvGlData.Rows[RowId].Cells[16].Text;
                lblCONTACT.Text = ((Label)gvGlData.Rows[RowId].FindControl("CONTACT")).Text; //gvGlData.Rows[RowId].Cells[17].Text;
                lblITAX_PAN.Text = ((Label)gvGlData.Rows[RowId].FindControl("ITAX_PAN")).Text; //gvGlData.Rows[RowId].Cells[18].Text;
                ModalPopupAcc.Hide();
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }


        }

        protected void lnkAdvocateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                string Err = string.Empty;
                if ((txtFirstName.Text == "") && (txtMiddleName.Text == "") && (txtLastName.Text == ""))
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "key", "alert('Please enter name.');", true);
                }

                else
                {
                    ModalPopupAcc.Show();

                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    objAdvocateMaster = new AdvocateMasters();
                    objAdvocateMasterBal = new AdvocateMasterBal();
                    string Name = txtFirstName.Text + ' ' + txtMiddleName.Text + ' ' + txtLastName.Text;
                    string LoginEntityId = objUserLogin.EntityID;
                    string AD_Code = txtcode.Text.Trim();

                    DataTable dt = new DataTable();
                    dt = objAdvocateMasterBal.GetGLCodeList_UpdateAdvocate(Name, AD_Code, LoginEntityId, ref Err);
                    gvGlData.DataSource = dt;
                    gvGlData.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }

        protected void btnCancel_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ModalPopupAcc.Hide();
        }

        protected void lnkProcess_Click(object sender, EventArgs e)
        {
            try
            {
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                objAdvocateMaster.Name = txtSearch.Text;
                DataTable dt = new DataTable();
                string Name = txtSearch.Text;
                string LoginEntityId = objUserLogin.EntityID;
                string AD_Code = txtcode.Text.Trim();

                dt = objAdvocateMasterBal.GetGLCodeList_UpdateAdvocate(Name, AD_Code, LoginEntityId, ref Err);
                gvGlData.DataSource = dt;
                gvGlData.DataBind();
                ModalPopupAcc.Show();
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void Insert()
        {
            //chnages done by nilesh pawar in Proc and code//12-9-2014

            try
            {
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                //objAdvocateMaster.Code = txtcode.Text;
                //dt = objAdvocateMasterBal.CheckAdvocateCodeExist(objAdvocateMaster, ref Err);
                //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                //{
                ViewState["SequenceNo"] = 0;// objServices.GetLegalSequenceForAdvocateMaster();
                txtcode.Text = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
                objAdvocateMaster.Code = txtcode.Text;
                objAdvocateMaster.Abr = "ADV";
                objAdvocateMaster.Seq = Convert.ToInt32(ViewState["SequenceNo"]); ;
                objAdvocateMaster.SequenceNo = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
                objAdvocateMaster.CreatedBy = objUserLogin.UserName;
                objAdvocateMaster.CreatedByUname = objUserLogin.EntityName;
                objAdvocateMaster.AdvocateFirstName = txtFirstName.Text;
                objAdvocateMaster.AdvocateLastName = txtLastName.Text;
                objAdvocateMaster.AdvocateMiddleName = txtMiddleName.Text;
                objAdvocateMaster.BarCounsilNo = txtCounsilNo.Text;
                if (ddlConstitution.SelectedIndex != 0)
                {
                    objAdvocateMaster.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
                    objAdvocateMaster.Constitution = ddlConstitution.SelectedItem.Text;
                }
                objAdvocateMaster.LandMark = txtLandMark.Text;
                objAdvocateMaster.PostOfficeName = txtPostOfficeName.Text;
                objAdvocateMaster.Premises = txtPremises.Text;
                objAdvocateMaster.RoadName = txtRoadName.Text;
                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
                objAdvocateMaster.MobileNo = txtMobileNo.Text;
                objAdvocateMaster.ResidencePhone = txtResidencePhoneNo.Text;
                objAdvocateMaster.PinCode = txtPinCode.Text;

                objAdvocateMaster.PanNo = txtPanNo.Text;
                objAdvocateMaster.CstNo = txtCstNo.Text;
                objAdvocateMaster.StNo = txtStNo.Text;
                objAdvocateMaster.CompanyContactPerson = txtContactPerson.Text;

                if (ddlState.SelectedIndex == 0)
                {
                    objAdvocateMaster.StateGeoID = "0";
                    objAdvocateMaster.SateMapCode = "0";
                    objAdvocateMaster.StateDescription = "";
                }
                else
                {
                    objAdvocateMaster.SateMapCode = ddlState.SelectedValue.ToString();
                    objAdvocateMaster.StateDescription = ddlState.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = objAdvocateMaster.SateMapCode;
                    objAdvocateMaster.StateGeoCode = "";
                    objAdvocateMaster.DistrictGeoCode = "";
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 1;
                    objAdvocateMaster.Sell2 = 1;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.StateGeoID = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.StateGeoID = "0";
                    }
                }
                if (ddlDistrict.SelectedIndex == 0)
                {
                    objAdvocateMaster.DistrictMapCode = "0";
                    objAdvocateMaster.DistrictGeoID = "0";
                    objAdvocateMaster.DistrictDescription = "";
                }
                else
                {
                    objAdvocateMaster.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                    objAdvocateMaster.DistrictDescription = ddlDistrict.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 2;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.DistrictMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.DistrictMapCode = "0";
                    }

                }

                if (ddlTaluka.SelectedIndex == 0)
                {
                    objAdvocateMaster.TalukaGeoID = "0";
                    objAdvocateMaster.TalukaMapCode = "0";
                    objAdvocateMaster.TalukaDescription = "";

                }
                else
                {
                    objAdvocateMaster.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                    objAdvocateMaster.TalukaDescription = ddlTaluka.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 3;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.TalukaMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.TalukaMapCode = "0";
                    }
                }

                if (ddlVillage.SelectedIndex == 0)
                {
                    objAdvocateMaster.VillageMapCode = "0";
                    objAdvocateMaster.VillageGeoID = "0";
                    objAdvocateMaster.VillageDescription = "";
                }
                else
                {
                    objAdvocateMaster.VillageGeoID = ddlVillage.SelectedValue.ToString();
                    objAdvocateMaster.VillageDescription = ddlVillage.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = objAdvocateMaster.VillageGeoID;
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 4;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count >= 1)
                        {
                            objAdvocateMaster.VillageMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objAdvocateMaster.VillageMapCode = "0";
                        }
                    }
                    else
                    {
                        objAdvocateMaster.VillageMapCode = "0";
                    }


                }
                if (ddlAdvocateType.SelectedIndex != 0)
                {
                    objAdvocateMaster.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
                    objAdvocateMaster.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
                }
                //  objAdvocateMaster.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
                objAdvocateMaster.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);

                objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;
                if (chlDisable.Checked == false)
                {
                    objAdvocateMaster.Active = true;
                }
                else
                {
                    objAdvocateMaster.Active = false;
                }
                objAdvocateMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                //objAdvocateMaster.FormID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("HFormID")).Value);
                objAdvocateMaster.FormCode = objUserLogin.FormIDCode;
                objAdvocateMaster.CreatedID = Convert.ToString(objUserLogin.EntityID);
                objAdvocateMaster.CreatedType = Convert.ToString(objUserLogin.EntityType);
                objAdvocateMaster.GLCode = lblGlCode.Text;
                objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                objAdvocateMaster.Vendor_Code = lblSubGlCode.Text;

                objAdvocateMaster.PassPortNo = txtPassportNo.Text.Trim();//nilesh p:26-8-2014
                string ErrMsg = string.Empty;
                dt = objAdvocateMasterBal.Insert(objAdvocateMaster, out ErrMsg, ref Err);
                if (dt.Rows.Count >= 1)
                {
                    //foreach (ListItem item in ddlJurisdiction.Items)
                    //{
                    //    if (item.Selected)
                    //    {
                    //        objAdvocateMaster.AdvocateID = Convert.ToInt32(dt.Rows[0]["AD_ID"].ToString());
                    //        objAdvocateMaster.JurisdictionID = item.Value;
                    //        objAdvocateMaster.JurisdictionDesc = item.Text;
                    //        // objAdvocateMaster.SequenceNo=
                    //        objAdvocateMaster.Code = txtcode.Text;
                    //        objAdvocateMaster.Active = true;
                    //        objAdvocateMaster.CreatedBy = objUserLogin.UserName;
                    //        objAdvocateMaster.CreatedByUname = objUserLogin.EntityName;
                    //        objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;
                    //        try
                    //        {
                    //            int result = objAdvocateMasterBal.InsertJuris(objAdvocateMaster, ref Err);
                    //            if (result == 1)
                    //            {
                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Added Succesfully with Code : " + "ADV"+dt.Rows[0]["AD_ID"].ToString();
                    //            }
                    //        }
                    //        catch
                    //        {
                    //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error : " + Err;
                    //        }
                    //    }

                    //}
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Added Succesfully with Code : " + objAdvocateMaster.SequenceNo.ToString();
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);

                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
                }
                //}

                //else
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Code Already Exist!!";

                //}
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
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();


                objAdvocateMaster.GLCode = lblGlCode.Text;
                objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                objAdvocateMaster.Vendor_Code = lblSubGlCode.Text;

                objAdvocateMaster.Code = txtcode.Text;
                objAdvocateMaster.SequenceNo = Request.QueryString["SeqCode"];
                //objAdvocateMaster.AdvocateID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("hdfadID")).Value);
                objAdvocateMaster.AdvocateFirstName = txtFirstName.Text;
                objAdvocateMaster.AdvocateLastName = txtLastName.Text;
                objAdvocateMaster.AdvocateMiddleName = txtMiddleName.Text;
                if (ddlConstitution.SelectedIndex != 0)
                {
                    objAdvocateMaster.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
                    objAdvocateMaster.Constitution = ddlConstitution.SelectedItem.Text;
                }
                objAdvocateMaster.LandMark = txtLandMark.Text;
                objAdvocateMaster.PostOfficeName = txtPostOfficeName.Text;
                objAdvocateMaster.Premises = txtPremises.Text;
                objAdvocateMaster.RoadName = txtRoadName.Text;
                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
                objAdvocateMaster.MobileNo = txtMobileNo.Text;
                objAdvocateMaster.ResidencePhone = txtResidencePhoneNo.Text;
                objAdvocateMaster.PinCode = txtPinCode.Text;
                objAdvocateMaster.PanNo = txtPanNo.Text;
                objAdvocateMaster.CstNo = txtCstNo.Text;
                objAdvocateMaster.StNo = txtStNo.Text;
                objAdvocateMaster.CompanyContactPerson = txtContactPerson.Text;

                if (ddlState.SelectedIndex == 0)
                {
                    objAdvocateMaster.StateGeoID = "0";
                    objAdvocateMaster.SateMapCode = "0";
                    objAdvocateMaster.StateDescription = "";
                }
                else
                {
                    objAdvocateMaster.SateMapCode = ddlState.SelectedValue.ToString();
                    objAdvocateMaster.StateDescription = ddlState.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = objAdvocateMaster.SateMapCode;
                    objAdvocateMaster.StateGeoCode = "";
                    objAdvocateMaster.DistrictGeoCode = "";
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 1;
                    objAdvocateMaster.Sell2 = 1;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.StateGeoID = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.StateGeoID = "0";
                    }
                }

                if (ddlDistrict.SelectedIndex == 0)
                {
                    objAdvocateMaster.DistrictMapCode = "0";
                    objAdvocateMaster.DistrictGeoID = "0";
                    objAdvocateMaster.DistrictDescription = "";
                }
                else
                {
                    objAdvocateMaster.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                    objAdvocateMaster.DistrictDescription = ddlDistrict.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 2;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.DistrictMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.DistrictMapCode = "0";
                    }

                }
                if (ddlTaluka.SelectedIndex == 0)
                {
                    objAdvocateMaster.TalukaGeoID = "0";
                    objAdvocateMaster.TalukaMapCode = "0";
                    objAdvocateMaster.TalukaDescription = "";
                }
                else
                {
                    objAdvocateMaster.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                    objAdvocateMaster.TalukaDescription = ddlTaluka.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 3;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.TalukaMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.TalukaMapCode = "0";
                    }
                }

                if (ddlVillage.SelectedIndex == 0)
                {
                    objAdvocateMaster.VillageMapCode = "0";
                    objAdvocateMaster.VillageGeoID = "0";
                    objAdvocateMaster.VillageDescription = "";
                }
                else
                {
                    objAdvocateMaster.VillageGeoID = ddlVillage.SelectedValue.ToString();
                    objAdvocateMaster.VillageDescription = ddlVillage.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = objAdvocateMaster.VillageGeoID;
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 4;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count >= 1)
                        {
                            objAdvocateMaster.VillageMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objAdvocateMaster.VillageMapCode = "0";
                        }
                    }
                    else
                    {
                        objAdvocateMaster.VillageMapCode = "0";
                    }


                }
                if (ddlAdvocateType.SelectedIndex != 0)
                {
                    objAdvocateMaster.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
                    objAdvocateMaster.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
                }
                //objAdvocateMaster.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
                // objAdvocateMaster.EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", null);
                objAdvocateMaster.UpdateBy = objUserLogin.UserName;
                objAdvocateMaster.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                objAdvocateMaster.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                objAdvocateMaster.UpdatedIP = objUserLogin.LoginIP;
                objAdvocateMaster.UpdatedByUname = objUserLogin.EntityName;

                if (chlDisable.Checked == false)
                {
                    objAdvocateMaster.Active = true;
                }
                else
                {
                    objAdvocateMaster.Active = false;
                }
                objAdvocateMaster.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objAdvocateMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objAdvocateMaster.FormCode = objUserLogin.FormIDCode;
                objAdvocateMaster.GLCode = lblGlCode.Text;
                objAdvocateMaster.SubGLCode = lblSubGlCode.Text;


                objAdvocateMaster.PassPortNo = txtPassportNo.Text.Trim();//nilesh p:26-8-2014

                objAdvocateMaster.BarCounsilNo = txtCounsilNo.Text;
                if (fuPassPort.HasFile)
                {
                    string FileExtension = string.Empty;
                    FileExtension = Path.GetExtension(fuPassPort.FileName).ToLower();

                    if (FileExtension == ".jpg" || FileExtension == ".jpeg" || FileExtension == ".png")
                    {
                        Int64 ImgMaxSize = Convert.ToInt64(ConfigurationManager.AppSettings["ImgMaxSize"].ToString());

                        int FileSize = fuPassPort.PostedFile.ContentLength;
                        if (FileSize > ImgMaxSize)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only file with " + (ImgMaxSize / 1024).ToString() + "kb size can be uploaded.";
                            return;
                        }

                        string FileName = objAdvocateMaster.SequenceNo + "_Passport_Img_" + DateTime.Now.ToString("ddMMyyyyhhss");
                        string UploadedFileName = fuPassPort.PostedFile.FileName;

                        string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";

                        string FileLocation = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + FileName + FileExtension;

                        //string FileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + FileName + FileExtension;


                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            String FilePath = Server.MapPath(FileLocation);
                            fuPassPort.SaveAs(FilePath);
                        }
                        //fuPassPort.SaveAs(FilePath);

                        objAdvocateMaster.FilePath = FileLocation;
                        objAdvocateMaster.FileName = FileName;
                        objAdvocateMaster.FileExtension = FileExtension;
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only [.jpg/.img] file can be Uploaded.";
                        return;
                    }
                }

                //chnages done by nilesh pawar in Proc and code//12-9-2014
                string ErrMsg = string.Empty;
                int result = objAdvocateMasterBal.Update(objAdvocateMaster, out ErrMsg, ref Err);
                Session["FileUpload1"] = null;
                dvPImg.Visible = false;
                if (result == 1)
                {
                    //objAdvocateMaster.AD_ID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("hdfadID")).Value);
                    objAdvocateMaster.UpdateBy = objUserLogin.UserName;
                    objAdvocateMaster.UpdatedByUname = objUserLogin.EntityName;
                    objAdvocateMaster.UpdatedIP = objUserLogin.LoginIP;
                    objAdvocateMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objAdvocateMaster.FormCode = objUserLogin.FormIDCode;
                    objAdvocateMaster.CreatedBy = objUserLogin.UserName;
                    objAdvocateMaster.CreatedByUname = objUserLogin.UserName;
                    objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;

                    //if (ddlState.SelectedValue != Convert.ToString(ViewState["StateID"]))
                    //{
                    //    //Directly UnActive All Record from Sys_AdvJuriLink 
                    //    foreach (ListItem item in ChkListJurisdictionFormData.Items)
                    //    {
                    //        if (item.Selected)
                    //        {
                    //            objAdvocateMaster.JurisdictionID = item.Value;
                    //            objAdvocateMaster.Active = false;
                    //            objAdvocateMaster.Code = txtcode.Text;
                    //            //ABO.JurisdictionID = item.Value;
                    //            try
                    //            {
                    //                result = objAdvocateMasterBal.UpdateJuridiction(objAdvocateMaster, ref Err);
                    //                if (result == 1)
                    //                {
                    //                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                    //                }
                    //            }
                    //            catch
                    //            {
                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!! ";
                    //            }
                    //        }
                    //    }

                    //    // And Insert new Record in Sys_AdvJuriLink Active
                    //    foreach (ListItem item in ddlJurisdiction.Items)
                    //    {
                    //        if (item.Selected)
                    //        {
                    //            objAdvocateMaster.JurisdictionID = item.Value;
                    //            objAdvocateMaster.AdvocateID = Convert.ToInt32(ViewState["ADID"]);
                    //            objAdvocateMaster.Active = true;
                    //            objAdvocateMaster.JurisdictionDesc = item.Text;
                    //            objAdvocateMaster.Code = txtcode.Text;
                    //            try
                    //            {
                    //                result = objAdvocateMasterBal.InsertJuris(objAdvocateMaster, ref Err);
                    //                if (result == 1)
                    //                {
                    //                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                    //                }
                    //            }
                    //            catch
                    //            {
                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
                    //            }
                    //        }
                    //    }
                    //}
                    //else
                    //{

                    //    for (int p = 0; p < ddlJurisdiction.Items.Count; p++)
                    //    {
                    //        if (ddlJurisdiction.Items[p].Selected == true)
                    //        {
                    //            for (int q = 0; q < ChkListJurisdictionFormData.Items.Count; q++)
                    //            {
                    //                if (p == q)
                    //                {
                    //                    if (ChkListJurisdictionFormData.Items[q].Selected == false)
                    //                    {
                    //                        objAdvocateMaster.JurisdictionID = ddlJurisdiction.Items[p].Value;
                    //                        objAdvocateMaster.Active = true;
                    //                        objAdvocateMaster.Code = txtcode.Text;
                    //                        objAdvocateMaster.AdvocateID = Convert.ToInt32(ViewState["ADID"]);
                    //                        objAdvocateMaster.JurisdictionDesc = ddlJurisdiction.Items[p].Text;
                    //                        objAdvocateMaster.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    //                        objAdvocateMaster.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    //                        result = objAdvocateMasterBal.InsertJuris(objAdvocateMaster, ref Err);
                    //                        if (result == 1)
                    //                        {
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                    //                        }
                    //                        else
                    //                        {
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
                    //                        }
                    //                    }
                    //                }

                    //            }
                    //        }
                    //        else
                    //        {
                    //            for (int q = 0; q < ChkListJurisdictionFormData.Items.Count; q++)
                    //            {
                    //                if (p == q)
                    //                {
                    //                    if (ChkListJurisdictionFormData.Items[q].Selected == true)
                    //                    {
                    //                        objAdvocateMaster.JurisdictionID = ChkListJurisdictionFormData.Items[q].Value;
                    //                        objAdvocateMaster.Active = false;
                    //                        objAdvocateMaster.Code = txtcode.Text;
                    //                        objAdvocateMaster.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    //                        objAdvocateMaster.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    //                        result = objAdvocateMasterBal.UpdateJuridiction(objAdvocateMaster, ref Err);
                    //                        if (result == 1)
                    //                        {
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                    //                        }
                    //                        else
                    //                        {
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
                    //                        }
                    //                    }
                    //                }

                    //            }
                    //        }
                    //    }
                    //}
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void chlDisable_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (chlDisable.Checked)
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

        protected void lnkUploadNew_Click(object sender, EventArgs e)
        {
            imgView.Visible = false;
            trPassportDownload.Visible = false;
            trPassportUpload.Visible = true;
        }

        protected void lnkPassportView0_Click(object sender, EventArgs e)
        {
            dvPImg.Visible = false;
        }


    }


}