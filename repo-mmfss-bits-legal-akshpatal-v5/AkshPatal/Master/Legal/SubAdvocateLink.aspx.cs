//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.SessionState;
//using System.Web.UI.WebControls;
//using System.Data;
//using BusinessAnalysis;
//using BusinessObject;
//using AkshPatal.MasterPage;
//using System.Web.Services;
//using System.Configuration;
////using ErrorLogwithPage;

//namespace AkshPatal.Master.Legal
//{
//    public partial class SubAdvocateMaster : System.Web.UI.Page
//    {
//        HttpSessionState objsession = null;
//        UserLogin objUserLogin = new UserLogin();
//        SubAdvocateMasterBO objSubAdvocateMasterBO = null;
//        SubAdvocateMasterBAL objSubAdvocateMasterBAL = null;
//        //Sequence.WebService objServices = new Sequence.WebService();
//        //LA_Sequence2.MMFSL_SEQUENCESoapClient objLASeq = new LA_Sequence2.MMFSL_SEQUENCESoapClient();

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            objsession = HttpContext.Current.Session;
//            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;

//            MaserEventDefination();
//            // txtStartDate.Attributes.Add("ReadOnly", "True");
//            // txtEndDate.Attributes.Add("ReadOnly", "True");
//            try
//            {
//                if (!IsPostBack)
//                {
//                    txtDate.Attributes.Add("ReadOnly", "ReadOnly");
//                    GetState();
//                    GetConstitution();
//                    GetAdvocateType();
//                    //GetFirmType();
//                    if (Request.QueryString["SeqCode"] != null)
//                    {
//                        //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
//                        lblFormName.Text = "Advocate - Edit";
//                        chlDisable.Visible = true;
//                        AdvocateDetails();
//                    }
//                    else if (Convert.ToString(Session["Event"]) == " : Add")
//                    {
//                        lblFormName.Text = "Advocate - Add";
//                        lblCode.Visible = false;
//                        Label4.Visible = false;
//                        txtcode.Visible = false;
//                    }
//                    else
//                    {
//                        Session["Event"] = "";
//                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
//                    }

//                }
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        public void MaserEventDefination()
//        {
//            AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).AddBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_AddBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).EditBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_EditBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).QueryBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_QueryBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).ReportBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_ReportBtnClicked);
//            ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);

//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;

//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;
//        }

//        #region MasterEvent

//        private void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
//        {
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = btnEdit;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = btnReport;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = btnSave;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = btnCancel;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = btnHelp;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = btnAdd;
//            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = btnSearch;
//        }

//        protected void Master_AddBtnClicked(object sender, EventArgs e)
//        {
//            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
//            lblFormName.Text = "Advocate - Add";
//        }

//        protected void Master_SaveBtnClicked(object sender, EventArgs e)
//        {
//            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

//            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
//            {
//                //if (txtcode.Text == "")
//                //{
//                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
//                //}
//                if (txtFirstName.Text == "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
//                }
//                else if (ddlConstitution.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
//                }
//                else if (ddlState.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
//                }
//                else if (ddlAdvocateType.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
//                }
//                //else if (ddlFirmType.SelectedIndex == 0)
//                //{
//                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Firm Type";
//                //}

//                else
//                {
//                    Insert();
//                }
//            }
//            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
//            {
//                if (txtcode.Text == "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
//                }
//                else if (txtFirstName.Text == "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
//                }

//                else if (ddlConstitution.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
//                }
//                else if (ddlState.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
//                }
//                else if (ddlAdvocateType.SelectedIndex == 0)
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
//                }
//                //else if (ddlFirmType.SelectedIndex == 0)
//                //{
//                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Firm Type";
//                //}
//                else if (chlDisable.Checked)
//                {
//                    if (txtDate.Text == "")
//                    {
//                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
//                    }
//                    else
//                    {
//                        Update();
//                    }
//                }
//                else
//                {
//                    Update();
//                }
//            }
//        }

//        protected void Master_EditBtnClicked(object sender, EventArgs e)
//        {

//        }

//        protected void Master_CancelBtnClicked(object sender, EventArgs e)
//        {
//            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx");
//        }

//        protected void Master_QueryBtnClicked(object sender, EventArgs e)
//        {
//            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
//            lblFormName.Text = "Advocate - Search";
//        }

//        protected void Master_ReportBtnClicked(object sender, EventArgs e)
//        {

//        }

//        protected void Master_SearchBtnClicked(object sender, EventArgs e)
//        {
//            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
//            lblFormName.Text = "Advocate -Search";
//            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
//        }

//        #endregion

//        protected void GetState()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                objSubAdvocateMasterBO.Var = "S";
//                dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);
//                if (Err != "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
//                }
//                else
//                {
//                    if (dt.Rows.Count > 0)
//                    {
//                        ddlState.Items.Clear();
//                        ddlState.DataSource = dt;
//                        ddlState.DataValueField = "Code";
//                        ddlState.DataTextField = "Desc";
//                        ddlState.DataMember = "Code";
//                        ddlState.DataBind();
//                        ddlState.Items.Insert(0, "---Please Select---");

//                    }
//                    else
//                    {
//                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "State Not Found!!";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void GetConstitution()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                dt = objSubAdvocateMasterBAL.GetConstitution(ref Err);
//                if (Err != "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
//                }
//                else
//                {
//                    if (dt.Rows.Count > 0)
//                    {
//                        ddlConstitution.Items.Clear();
//                        ddlConstitution.DataSource = dt;
//                        ddlConstitution.DataValueField = "Code";
//                        ddlConstitution.DataTextField = "Description";
//                        ddlConstitution.DataBind();
//                        ddlConstitution.Items.Insert(0, "--Please Select--");
//                    }
//                    else
//                    {
//                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Constitution Not Found!!";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }

//        }

//        protected void GetAdvocateType()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                dt = objSubAdvocateMasterBAL.GetAdvocateType(ref Err);
//                if (Err != "")
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
//                }
//                else
//                {
//                    if (dt.Rows.Count > 0)
//                    {
//                        ddlAdvocateType.Items.Clear();
//                        ddlAdvocateType.DataSource = dt;
//                        ddlAdvocateType.DataValueField = "Advocate_Type";
//                        ddlAdvocateType.DataTextField = "Advocate_Desc";
//                        ddlAdvocateType.DataBind();
//                        ddlAdvocateType.Items.Insert(0, "Select Type");
//                    }
//                    else
//                    {
//                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Not Found!!";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }

//        }

//        //protected void GetFirmType()
//        //{
//        //    try
//        //    {
//        //        string Err = string.Empty;
//        //        objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//        //        objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//        //        DataTable dt = new DataTable();
//        //        dt = objSubAdvocateMasterBAL.GetFirmType(ref Err);
//        //        if (Err != "")
//        //        {
//        //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
//        //        }
//        //        else
//        //        {
//        //            if (dt != null)
//        //            {
//        //                if (dt.Rows.Count > 0)
//        //                {
//        //                    ddlFirmType.Items.Clear();
//        //                    ddlFirmType.DataSource = dt;
//        //                    ddlFirmType.DataValueField = "SEQ";
//        //                    ddlFirmType.DataTextField = "FirmType_DESC";
//        //                    ddlFirmType.DataBind();
//        //                    ddlFirmType.Items.Insert(0, "Select Type");
//        //                }
//        //                else
//        //                {
//        //                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Firm Not Found!!";
//        //                }
//        //            }
//        //            else
//        //            {
//        //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Firm Not Found!!";
//        //            }
//        //        }
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//        //    }

//        //}

//        protected void AdvocateDetails()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                txtcode.Enabled = false;
//                objSubAdvocateMasterBO.Code = Request.QueryString["SeqCode"].ToString();
//                dt = objSubAdvocateMasterBAL.GetAdvocateDetails(objSubAdvocateMasterBO, ref Err);

//                if (dt.Rows[0][0].ToString() != "")
//                {
//                    //objSubAdvocateMasterBO.GLCode = dt.Rows[0]["GLCode"].ToString();
//                    //objSubAdvocateMasterBO.SubGLCode = dt.Rows[0]["SubGLCode"].ToString();
//                    //objSubAdvocateMasterBO.GLCode = lblGlCode.Text;
//                    //objSubAdvocateMasterBO.SubGLCode = lblSubGlCode.Text;
//                    //DataTable dtgl = objSubAdvocateMasterBAL.GetGLAdvocateDetails(objSubAdvocateMasterBO, ref Err);
//                    ////----------------------
//                    //if (dtgl.Rows.Count > 0)
//                    //{
//                    //    lblPartyCode.Text = lblSubGlCode.Text;//dtgl.Rows[0]["GL_CODE"].ToString();
//                    //    lblName.Text = dtgl.Rows[0]["NAME"].ToString();
//                    //    lblCertificateName.Text = dtgl.Rows[0]["CERT_NAME"].ToString();
//                    //    lblPhone.Text = dtgl.Rows[0]["PHONE"].ToString();
//                    //    lblPremises.Text = dtgl.Rows[0]["PREMESIS"].ToString();//gvGlData.Rows[RowId].Cells[6].Text;
//                    //    lblPostBoxNo.Text = dtgl.Rows[0]["POSTBOX_NO"].ToString(); //gvGlData.Rows[RowId].Cells[7].Text;
//                    //    lblRoadName.Text = dtgl.Rows[0]["ROAD_NAME"].ToString(); //gvGlData.Rows[RowId].Cells[8].Text;
//                    //    lblPlaceLandMark.Text = dtgl.Rows[0]["PLACE_LANDMARK"].ToString(); //gvGlData.Rows[RowId].Cells[9].Text;
//                    //    lblCITY_VILLAGE.Text = dtgl.Rows[0]["CITY_VILLAGE"].ToString(); //gvGlData.Rows[RowId].Cells[10].Text;
//                    //    lblTALUK.Text = dtgl.Rows[0]["TALUK"].ToString(); //gvGlData.Rows[RowId].Cells[11].Text;
//                    //    lblDISTRICT.Text = dtgl.Rows[0]["DISTRICT"].ToString();  //gvGlData.Rows[RowId].Cells[12].Text;
//                    //    lblSTATE.Text = dtgl.Rows[0]["STATE"].ToString();  //gvGlData.Rows[RowId].Cells[13].Text;
//                    //    lblPINCODE.Text = dtgl.Rows[0]["PINCODE"].ToString(); //gvGlData.Rows[RowId].Cells[14].Text;
//                    //    lblCST.Text = dtgl.Rows[0]["CST"].ToString(); //gvGlData.Rows[RowId].Cells[15].Text;
//                    //    lblST.Text = dtgl.Rows[0]["ST"].ToString(); //gvGlData.Rows[RowId].Cells[16].Text;
//                    //    lblCONTACT.Text = dtgl.Rows[0]["CONTACT"].ToString(); //gvGlData.Rows[RowId].Cells[17].Text;
//                    //    lblITAX_PAN.Text = dtgl.Rows[0]["ITAX_PAN"].ToString();
//                    //}
//                    //--------------------------
//                    txtPanNo.Text = dt.Rows[0]["AD_PanNo"].ToString();
//                    txtCstNo.Text = dt.Rows[0]["AD_CstNo"].ToString();
//                    txtStNo.Text = dt.Rows[0]["AD_StNo"].ToString();
//                    txtContactPerson.Text = dt.Rows[0]["AD_CompanyContactPerson"].ToString();
//                    txtFirstName.Text = dt.Rows[0]["AD_FName"].ToString();
//                    txtMiddleName.Text = dt.Rows[0]["AD_MName"].ToString();
//                    txtLastName.Text = dt.Rows[0]["AD_LName"].ToString();
//                    ViewState["ADID"] = dt.Rows[0]["AD_ID"].ToString();
//                    ddlConstitution.SelectedValue = dt.Rows[0]["AD_ConstitutionCd"].ToString();
//                    ddlAdvocateType.SelectedValue = dt.Rows[0]["AD_Type"].ToString();
//                    //ddlFirmType.SelectedValue = dt.Rows[0]["f_TypefrmSeq"].ToString();
//                    txtPremises.Text = dt.Rows[0]["AD_Premise"].ToString();
//                    txtPostOfficeName.Text = dt.Rows[0]["AD_PostOfficeName"].ToString();
//                    txtRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString();
//                    txtLandMark.Text = dt.Rows[0]["AD_LandMark"].ToString();
//                    txtPinCode.Text = dt.Rows[0]["Pincode"].ToString();
//                    txtResidencePhoneNo.Text = dt.Rows[0]["ResidencePhno"].ToString();
//                    txtMobileNo.Text = dt.Rows[0]["Mobileno"].ToString();

//                    ddlState.SelectedValue = dt.Rows[0]["State_Map_Code"].ToString();
//                    ViewState["StateID"] = dt.Rows[0]["State_Map_Code"].ToString();
//                    GetDistrict();
//                    //GetJurisdiction();
//                    //GetHiddenJurisdiction();
//                    ddlDistrict.SelectedValue = dt.Rows[0]["District_Geo_ID"].ToString();
//                    GetTaluka();
//                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();
//                    ddlTaluka.SelectedValue = Convert.ToString(ViewState["TalukaID"]);

//                    GetVillage();
//                    ViewState["VillageID"] = dt.Rows[0]["Village_Geo_ID"].ToString();
//                    ddlVillage.SelectedValue = Convert.ToString(ViewState["VillageID"]);

//                    //txtStartDate.Text = Convert.ToDateTime(dt.Rows[0]["Start_Date"].ToString()).ToString("dd/MM/yyyy");
//                    //txtEndDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
//                    txtcode.Text = dt.Rows[0]["f_SubAdvocate_Seq"].ToString();
//                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
//                    {
//                        chlDisable.Checked = true;
//                        chlDisable.Enabled = false;
//                    }
//                    else
//                    {
//                        chlDisable.Checked = false;
//                    }
//                    objSubAdvocateMasterBO.Code = Request.QueryString["SeqCode"].ToString();
//                    //dt = objSubAdvocateMasterBAL.GetJuriAdvocateLink(objSubAdvocateMasterBO, ref Err);
//                    //if (dt.Rows.Count >= 1)
//                    //{
//                    //    foreach (DataRow dr in dt.Rows)
//                    //    {
//                    //        foreach (ListItem item in ddlJurisdiction.Items)
//                    //        {
//                    //            if (dr["JurisdictionID"].ToString() == item.Value)
//                    //            {
//                    //                item.Selected = true;
//                    //            }
//                    //        }

//                    //    }
//                    //    foreach (DataRow dr in dt.Rows)
//                    //    {
//                    //        foreach (ListItem item in ChkListJurisdictionFormData.Items)
//                    //        {
//                    //            if (dr["JurisdictionID"].ToString() == item.Value)
//                    //            {
//                    //                item.Selected = true;
//                    //            }
//                    //        }

//                    //    }
//                    //}
//                }
//                else
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
//                }
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void GetDistrict()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                objSubAdvocateMasterBO.Var = "D";
//                objSubAdvocateMasterBO.StateCode = ddlState.SelectedValue.ToString();
//                dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);
//                if (dt.Rows.Count > 0)
//                {
//                    ddlDistrict.Items.Clear();
//                    ddlDistrict.DataSource = dt;
//                    ddlDistrict.DataValueField = "Code";
//                    ddlDistrict.DataTextField = "Desc";
//                    ddlDistrict.DataBind();
//                    ddlDistrict.Items.Insert(0, "--Please Select--");
//                }
//                else
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "District Not Found!!";
//                }
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        //protected void GetJurisdiction()
//        //{
//        //    try
//        //    {
//        //        string Err = string.Empty;
//        //        objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//        //        objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//        //        DataTable dt = new DataTable();
//        //        objSubAdvocateMasterBO.Var = "J";
//        //        objSubAdvocateMasterBO.StateCode = ddlState.SelectedValue.ToString();
//        //        objSubAdvocateMasterBO.DistrictCode = "";

//        //        dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);

//        //        this.ddlJurisdiction.DataSource = null;
//        //        this.ddlJurisdiction.DataBind();
//        //        //this.ddlJurisdiction.Update();
//        //        ddlJurisdiction.DataSource = dt;
//        //        ddlJurisdiction.DataTextField = "Desc";
//        //        ddlJurisdiction.DataValueField = "Code";
//        //        ddlJurisdiction.ToolTip = "Select Jurisdiction";
//        //        ddlJurisdiction.DataBind();

//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//        //    }

//        //}

//        //protected void GetHiddenJurisdiction()
//        //{
//        //    try
//        //    {
//        //        string Err = string.Empty;
//        //        objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//        //        objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//        //        DataTable dt = new DataTable();
//        //        objSubAdvocateMasterBO.Var = "J";

//        //        objSubAdvocateMasterBO.StateCode = ddlState.SelectedValue.ToString();
//        //        objSubAdvocateMasterBO.DistrictCode = "";

//        //        dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);

//        //        this.ChkListJurisdictionFormData.DataSource = null;
//        //        this.ChkListJurisdictionFormData.DataBind();
//        //        ChkListJurisdictionFormData.DataSource = dt;
//        //        ChkListJurisdictionFormData.DataTextField = "Desc";
//        //        ChkListJurisdictionFormData.DataValueField = "Code";
//        //        ChkListJurisdictionFormData.ToolTip = "Select Jurisdiction";
//        //        ChkListJurisdictionFormData.DataBind();
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//        //    }

//        //}

//        protected void GetTaluka()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                objSubAdvocateMasterBO.Var = "T";
//                objSubAdvocateMasterBO.StateCode = ddlState.SelectedValue.ToString();
//                objSubAdvocateMasterBO.DistrictCode = ddlDistrict.SelectedValue.ToString();
//                dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);
//                ddlTaluka.Items.Clear();
//                ddlTaluka.DataSource = dt;
//                ddlTaluka.DataValueField = "Code";
//                ddlTaluka.DataTextField = "Desc";
//                ddlTaluka.DataBind();
//                ddlTaluka.Items.Insert(0, "--Please Select--");

//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void GetVillage()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                objSubAdvocateMasterBO.Var = "V";

//                objSubAdvocateMasterBO.StateCode = ddlState.SelectedValue.ToString();
//                objSubAdvocateMasterBO.DistrictCode = ddlDistrict.SelectedValue.ToString();
//                objSubAdvocateMasterBO.TalukaCode = ddlTaluka.SelectedValue.ToString();
//                dt = objSubAdvocateMasterBAL.GetGeography(objSubAdvocateMasterBO, ref Err);
//                ddlVillage.Items.Clear();
//                ddlVillage.DataSource = dt;
//                ddlVillage.DataValueField = "Code";
//                ddlVillage.DataTextField = "Desc";
//                ddlVillage.DataBind();
//                ddlVillage.Items.Insert(0, "--Please Select--");
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            GetDistrict();
//            ddlDistrict.Enabled = true;
//            //GetJurisdiction();
//            ddlDistrict.Focus();
//            //if (ddlJurisdiction.Items.Count > 0)
//            //{
//            //    chkSelectAll.Visible = true;
//            //}
//            //else
//            //{
//            //    chkSelectAll.Visible = false;
//            //}
//        }

//        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            GetTaluka();
//            ddlTaluka.Enabled = true;
//            // BO.District_ID = DropDownDistrict.SelectedValue.ToString();
//            ddlTaluka.Focus();
//        }

//        protected void ddlTaluka_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            GetVillage();
//            ddlVillage.Enabled = true;
//            // UpdropVillage.Update();
//            // BO.Village_ID = DropDownVillage.SelectedValue.ToString();
//            ddlVillage.Focus();
//        }

//        protected void ddlJurisdiction_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            CheckBoxList target = (CheckBoxList)sender;
//            HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
//            cookie.Expires = DateTime.Now.AddYears(100);

//            foreach (ListItem item in target.Items)
//            {
//                if (item.Selected)
//                {
//                    cookie.Values.Add(item.Value, item.Text);
//                }
//            }

//            Response.Cookies.Add(cookie);
//        }

//        //protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
//        //{
//        //    if (chkSelectAll.Checked == true)
//        //    {
//        //        for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
//        //        {
//        //            if (ddlJurisdiction.Items[i].Selected == false)
//        //            {
//        //                ddlJurisdiction.Items[i].Selected = true;
//        //            }
//        //        }
//        //    }
//        //    else
//        //    {
//        //        for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
//        //        {
//        //            if (ddlJurisdiction.Items[i].Selected == true)
//        //            {
//        //                ddlJurisdiction.Items[i].Selected = false;
//        //            }
//        //        }
//        //    }
//        //}

//        protected void btnCancel_Click(object sender, System.Web.UI.ImageClickEventArgs e)
//        {
//            //ModalPopupAcc.Hide();
//        }

//        //protected void lnkProcess_Click(object sender, EventArgs e)
//        //{
//        //    try
//        //    {
//        //        string Err = string.Empty;
//        //        //objUserLogin = (UserLogin)Session["objUserLogin"];
//        //        objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//        //        objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//        //        //objSubAdvocateMasterBO.Name = txtSearch.Text;
//        //        DataTable dt = new DataTable();
//        //        // string Name = txtSearch.Text;
//        //        // string LoginEntityId = objUserLogin.EntityID;

//        //        dt = objSubAdvocateMasterBAL.GetGLCodeList(objSubAdvocateMasterBO, ref Err);
//        //        //gvGlData.DataSource = dt;
//        //        //gvGlData.DataBind();
//        //        //ModalPopupAcc.Show();
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//        //    }
//        //}

//        protected void Insert()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objUserLogin = (UserLogin)Session["objUserLogin"];
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();
//                //objSubAdvocateMasterBO.Code = txtcode.Text;
//                //dt = objSubAdvocateMasterBAL.CheckAdvocateCodeExist(objSubAdvocateMasterBO, ref Err);
//                //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
//                //{
//                ViewState["SequenceNo"] = "0";
//                txtcode.Text = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
//                objSubAdvocateMasterBO.Code = txtcode.Text;
//                objSubAdvocateMasterBO.Abr = "ADV";
//                objSubAdvocateMasterBO.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
//                objSubAdvocateMasterBO.SequenceNo = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
//                objSubAdvocateMasterBO.CreatedBy = objUserLogin.UserName;
//                objSubAdvocateMasterBO.CreatedByUname = objUserLogin.EntityName;
//                objSubAdvocateMasterBO.AdvocateFirstName = txtFirstName.Text;
//                objSubAdvocateMasterBO.AdvocateLastName = txtLastName.Text;
//                objSubAdvocateMasterBO.AdvocateMiddleName = txtMiddleName.Text;
//                if (ddlConstitution.SelectedIndex != 0)
//                {
//                    objSubAdvocateMasterBO.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.Constitution = ddlConstitution.SelectedItem.Text;
//                }
//                objSubAdvocateMasterBO.LandMark = txtLandMark.Text;
//                objSubAdvocateMasterBO.PostOfficeName = txtPostOfficeName.Text;
//                objSubAdvocateMasterBO.Premises = txtPremises.Text;
//                objSubAdvocateMasterBO.RoadName = txtRoadName.Text;
//                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
//                objSubAdvocateMasterBO.MobileNo = txtMobileNo.Text;
//                objSubAdvocateMasterBO.ResidencePhone = txtResidencePhoneNo.Text;
//                objSubAdvocateMasterBO.PinCode = txtPinCode.Text;

//                objSubAdvocateMasterBO.PanNo = txtPanNo.Text;
//                objSubAdvocateMasterBO.CstNo = txtCstNo.Text;
//                objSubAdvocateMasterBO.StNo = txtStNo.Text;
//                objSubAdvocateMasterBO.CompanyContactPerson = txtContactPerson.Text;

//                if (ddlState.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.StateGeoID = "0";
//                    objSubAdvocateMasterBO.SateMapCode = "0";
//                    objSubAdvocateMasterBO.StateDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.SateMapCode = ddlState.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.StateDescription = ddlState.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = objSubAdvocateMasterBO.SateMapCode;
//                    objSubAdvocateMasterBO.StateGeoCode = "";
//                    objSubAdvocateMasterBO.DistrictGeoCode = "";
//                    objSubAdvocateMasterBO.TalukaGeoCode = "";
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 1;
//                    objSubAdvocateMasterBO.Sell2 = 1;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.StateGeoID = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.StateGeoID = "0";
//                    }
//                }
//                if (ddlDistrict.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.DistrictMapCode = "0";
//                    objSubAdvocateMasterBO.DistrictGeoID = "0";
//                    objSubAdvocateMasterBO.DistrictDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.DistrictDescription = ddlDistrict.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = "";
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 2;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.DistrictMapCode = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.DistrictMapCode = "0";
//                    }
//                }
//                if (ddlTaluka.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.TalukaGeoID = "0";
//                    objSubAdvocateMasterBO.TalukaMapCode = "0";
//                    objSubAdvocateMasterBO.TalukaDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.TalukaDescription = ddlTaluka.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = objSubAdvocateMasterBO.TalukaGeoID;
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 3;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.TalukaMapCode = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.TalukaMapCode = "0";
//                    }
//                }

//                if (ddlVillage.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.VillageMapCode = "0";
//                    objSubAdvocateMasterBO.VillageGeoID = "0";
//                    objSubAdvocateMasterBO.VillageDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.VillageGeoID = ddlVillage.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.VillageDescription = ddlVillage.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = objSubAdvocateMasterBO.TalukaGeoID;
//                    objSubAdvocateMasterBO.VillageGeoCode = objSubAdvocateMasterBO.VillageGeoID;
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 4;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt != null)
//                    {
//                        if (dt.Rows.Count >= 1)
//                        {
//                            objSubAdvocateMasterBO.VillageMapCode = dt.Rows[0][0].ToString();
//                        }
//                        else
//                        {
//                            objSubAdvocateMasterBO.VillageMapCode = "0";
//                        }
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.VillageMapCode = "0";
//                    }
//                }

//                if (ddlAdvocateType.SelectedIndex != 0)
//                {
//                    objSubAdvocateMasterBO.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
//                }
//                //if (ddlFirmType.SelectedIndex != 0)
//                //{
//                //    objSubAdvocateMasterBO.FirmSeq = ddlFirmType.SelectedValue.ToString();
//                //    objSubAdvocateMasterBO.FirmDesc = ddlFirmType.SelectedItem.Text;
//                //}
//                // objSubAdvocateMasterBO.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
//                // objSubAdvocateMasterBO.EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", null);
//                objSubAdvocateMasterBO.EndDate = DateTime.ParseExact("31/12/2099", "dd/MM/yyyy", null);
//                objSubAdvocateMasterBO.CreatedIP = objUserLogin.LoginIP;
//                if (chlDisable.Checked == false)
//                {
//                    objSubAdvocateMasterBO.Active = true;
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.Active = false;
//                }
//                objSubAdvocateMasterBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
//                //objSubAdvocateMasterBO.FormID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("HFormID")).Value);
//                objSubAdvocateMasterBO.FormCode = objUserLogin.FormIDCode;
//                objSubAdvocateMasterBO.CreatedID = Convert.ToString(objUserLogin.EntityID);
//                objSubAdvocateMasterBO.CreatedType = Convert.ToString(objUserLogin.EntityType);
//                objSubAdvocateMasterBO.GLCode = objSubAdvocateMasterBO.GLCode;
//                objSubAdvocateMasterBO.SubGLCode = objSubAdvocateMasterBO.SubGLCode;

//                dt = objSubAdvocateMasterBAL.Insert(objSubAdvocateMasterBO, ref Err);
//                if (dt.Rows.Count >= 1)
//                {
//                    //foreach (ListItem item in ddlJurisdiction.Items)
//                    //{
//                    //    if (item.Selected)
//                    //    {
//                    //        objSubAdvocateMasterBO.AdvocateID = Convert.ToInt32(dt.Rows[0]["AD_ID"].ToString());
//                    //        objSubAdvocateMasterBO.JurisdictionID = item.Value;
//                    //        objSubAdvocateMasterBO.JurisdictionDesc = item.Text;
//                    //        // objSubAdvocateMasterBO.SequenceNo=
//                    //        objSubAdvocateMasterBO.Code = txtcode.Text;
//                    //        objSubAdvocateMasterBO.Active = true;
//                    //        objSubAdvocateMasterBO.CreatedBy = objUserLogin.UserName;
//                    //        objSubAdvocateMasterBO.CreatedByUname = objUserLogin.EntityName;
//                    //        objSubAdvocateMasterBO.CreatedIP = objUserLogin.LoginIP;
//                    //        try
//                    //        {
//                    //            int result = objSubAdvocateMasterBAL.InsertJuris(objSubAdvocateMasterBO, ref Err);
//                    //            if (result == 1)
//                    //            {
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Added Succesfully with Code : " + objSubAdvocateMasterBO.SequenceNo.ToString();
//                    //            }
//                    //        }
//                    //        catch
//                    //        {
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error : " + Err;
//                    //        }
//                    //    }
//                    //}
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Added Succesfully with Code : " + objSubAdvocateMasterBO.SequenceNo.ToString();
//                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
//                }
//                else
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
//                }
//                //}

//                //else
//                //{
//                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Code Already Exist!!";

//                //}
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void Update()
//        {
//            try
//            {
//                string Err = string.Empty;
//                objUserLogin = (UserLogin)Session["objUserLogin"];
//                objSubAdvocateMasterBO = new SubAdvocateMasterBO();
//                objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
//                DataTable dt = new DataTable();

//                objSubAdvocateMasterBO.Code = txtcode.Text;
//                objSubAdvocateMasterBO.SequenceNo = Request.QueryString["SeqCode"];
//                // objSubAdvocateMasterBO.AdvocateID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("hdfadID")).Value);
//                objSubAdvocateMasterBO.AdvocateFirstName = txtFirstName.Text;
//                objSubAdvocateMasterBO.AdvocateLastName = txtLastName.Text;
//                objSubAdvocateMasterBO.AdvocateMiddleName = txtMiddleName.Text;
//                if (ddlConstitution.SelectedIndex != 0)
//                {
//                    objSubAdvocateMasterBO.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.Constitution = ddlConstitution.SelectedItem.Text;
//                }
//                objSubAdvocateMasterBO.LandMark = txtLandMark.Text;
//                objSubAdvocateMasterBO.PostOfficeName = txtPostOfficeName.Text;
//                objSubAdvocateMasterBO.Premises = txtPremises.Text;
//                objSubAdvocateMasterBO.RoadName = txtRoadName.Text;
//                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
//                objSubAdvocateMasterBO.MobileNo = txtMobileNo.Text;
//                objSubAdvocateMasterBO.ResidencePhone = txtResidencePhoneNo.Text;
//                objSubAdvocateMasterBO.PinCode = txtPinCode.Text;
//                objSubAdvocateMasterBO.PanNo = txtPanNo.Text;
//                objSubAdvocateMasterBO.CstNo = txtCstNo.Text;
//                objSubAdvocateMasterBO.StNo = txtStNo.Text;
//                objSubAdvocateMasterBO.CompanyContactPerson = txtContactPerson.Text;

//                if (ddlState.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.StateGeoID = "0";
//                    objSubAdvocateMasterBO.SateMapCode = "0";
//                    objSubAdvocateMasterBO.StateDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.SateMapCode = ddlState.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.StateDescription = ddlState.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = objSubAdvocateMasterBO.SateMapCode;
//                    objSubAdvocateMasterBO.StateGeoCode = "";
//                    objSubAdvocateMasterBO.DistrictGeoCode = "";
//                    objSubAdvocateMasterBO.TalukaGeoCode = "";
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 1;
//                    objSubAdvocateMasterBO.Sell2 = 1;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.StateGeoID = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.StateGeoID = "0";
//                    }
//                }

//                if (ddlDistrict.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.DistrictMapCode = "0";
//                    objSubAdvocateMasterBO.DistrictGeoID = "0";
//                    objSubAdvocateMasterBO.DistrictDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.DistrictDescription = ddlDistrict.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = "";
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 2;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.DistrictMapCode = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.DistrictMapCode = "0";
//                    }

//                }
//                if (ddlTaluka.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.TalukaGeoID = "0";
//                    objSubAdvocateMasterBO.TalukaMapCode = "0";
//                    objSubAdvocateMasterBO.TalukaDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.TalukaDescription = ddlTaluka.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = objSubAdvocateMasterBO.TalukaGeoID;
//                    objSubAdvocateMasterBO.VillageGeoCode = "";
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 3;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt.Rows.Count >= 1)
//                    {
//                        objSubAdvocateMasterBO.TalukaMapCode = dt.Rows[0][0].ToString();
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.TalukaMapCode = "0";
//                    }
//                }

//                if (ddlVillage.SelectedIndex == 0)
//                {
//                    objSubAdvocateMasterBO.VillageMapCode = "0";
//                    objSubAdvocateMasterBO.VillageGeoID = "0";
//                    objSubAdvocateMasterBO.VillageDescription = "";
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.VillageGeoID = ddlVillage.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.VillageDescription = ddlVillage.SelectedItem.Text;

//                    objSubAdvocateMasterBO.StatemmflCode = "";
//                    objSubAdvocateMasterBO.StateGeoCode = objSubAdvocateMasterBO.StateGeoID;
//                    objSubAdvocateMasterBO.DistrictGeoCode = objSubAdvocateMasterBO.DistrictGeoID;
//                    objSubAdvocateMasterBO.TalukaGeoCode = objSubAdvocateMasterBO.TalukaGeoID;
//                    objSubAdvocateMasterBO.VillageGeoCode = objSubAdvocateMasterBO.VillageGeoID;
//                    objSubAdvocateMasterBO.Sell1 = 2;
//                    objSubAdvocateMasterBO.Sell2 = 4;
//                    //ABO.
//                    dt = objSubAdvocateMasterBAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
//                    if (dt != null)
//                    {
//                        if (dt.Rows.Count >= 1)
//                        {
//                            objSubAdvocateMasterBO.VillageMapCode = dt.Rows[0][0].ToString();
//                        }
//                        else
//                        {
//                            objSubAdvocateMasterBO.VillageMapCode = "0";
//                        }
//                    }
//                    else
//                    {
//                        objSubAdvocateMasterBO.VillageMapCode = "0";
//                    }
//                }

//                if (ddlAdvocateType.SelectedIndex != 0)
//                {
//                    objSubAdvocateMasterBO.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
//                    objSubAdvocateMasterBO.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
//                }
//                //if (ddlFirmType.SelectedIndex != 0)
//                //{
//                //    objSubAdvocateMasterBO.FirmSeq = ddlFirmType.SelectedValue.ToString();
//                //    objSubAdvocateMasterBO.FirmDesc = ddlFirmType.SelectedItem.Text;
//                //}
//                //objSubAdvocateMasterBO.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
//                // objSubAdvocateMasterBO.EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", null);
//                objSubAdvocateMasterBO.UpdateBy = objUserLogin.UserName;
//                objSubAdvocateMasterBO.UpdatedID = Convert.ToString(objUserLogin.EntityID);
//                objSubAdvocateMasterBO.UpdatedType = Convert.ToString(objUserLogin.EntityType);
//                objSubAdvocateMasterBO.UpdatedIP = objUserLogin.LoginIP;
//                objSubAdvocateMasterBO.UpdatedByUname = objUserLogin.EntityName;

//                if (chlDisable.Checked == false)
//                {
//                    objSubAdvocateMasterBO.Active = true;
//                    objSubAdvocateMasterBO.EndDate = DateTime.ParseExact("31/12/2099", "dd/MM/yyyy", null);
//                }
//                else
//                {
//                    objSubAdvocateMasterBO.Active = false;
//                    objSubAdvocateMasterBO.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
//                }
//                objSubAdvocateMasterBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
//                objSubAdvocateMasterBO.FormCode = objUserLogin.FormIDCode;
//                objSubAdvocateMasterBO.GLCode = objSubAdvocateMasterBO.GLCode;
//                objSubAdvocateMasterBO.SubGLCode = objSubAdvocateMasterBO.SubGLCode;

//                int result = objSubAdvocateMasterBAL.Update(objSubAdvocateMasterBO, ref Err);
//                if (result == 1)
//                {
//                    //objSubAdvocateMasterBO.AD_ID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("hdfadID")).Value);
//                    objSubAdvocateMasterBO.UpdateBy = objUserLogin.UserName;
//                    objSubAdvocateMasterBO.UpdatedByUname = objUserLogin.EntityName;
//                    objSubAdvocateMasterBO.UpdatedIP = objUserLogin.LoginIP;
//                    objSubAdvocateMasterBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
//                    objSubAdvocateMasterBO.FormCode = objUserLogin.FormIDCode;
//                    objSubAdvocateMasterBO.CreatedBy = objUserLogin.UserName;
//                    objSubAdvocateMasterBO.CreatedByUname = objUserLogin.UserName;
//                    objSubAdvocateMasterBO.CreatedIP = objUserLogin.LoginIP;

//                    //if (ddlState.SelectedValue != Convert.ToString(ViewState["StateID"]))
//                    //{
//                    //Directly UnActive All Record from Sys_AdvJuriLink 
//                    //foreach (ListItem item in ChkListJurisdictionFormData.Items)
//                    //{
//                    //    if (item.Selected)
//                    //    {
//                    //        objSubAdvocateMasterBO.JurisdictionID = item.Value;
//                    //        objSubAdvocateMasterBO.Active = false;
//                    //        objSubAdvocateMasterBO.Code = txtcode.Text;
//                    //        //ABO.JurisdictionID = item.Value;
//                    //        try
//                    //        {
//                    //            result = objSubAdvocateMasterBAL.UpdateJuridiction(objSubAdvocateMasterBO, ref Err);
//                    //            if (result == 1)
//                    //            {
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
//                    //            }
//                    //        }
//                    //        catch
//                    //        {
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!! ";
//                    //        }
//                    //    }
//                    //}
//                    //// And Insert new Record in Sys_AdvJuriLink Active
//                    //foreach (ListItem item in ddlJurisdiction.Items)
//                    //{
//                    //    if (item.Selected)
//                    //    {
//                    //        objSubAdvocateMasterBO.JurisdictionID = item.Value;
//                    //        objSubAdvocateMasterBO.AdvocateID = Convert.ToInt32(ViewState["ADID"]);
//                    //        objSubAdvocateMasterBO.Active = true;
//                    //        objSubAdvocateMasterBO.JurisdictionDesc = item.Text;
//                    //        objSubAdvocateMasterBO.Code = txtcode.Text;
//                    //        try
//                    //        {
//                    //            result = objSubAdvocateMasterBAL.InsertJuris(objSubAdvocateMasterBO, ref Err);
//                    //            if (result == 1)
//                    //            {
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    //                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
//                    //            }
//                    //        }
//                    //        catch
//                    //        {
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    //            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
//                    //        }
//                    //    }
//                    //}
//                    //}
//                    //else
//                    //{

//                    //    for (int p = 0; p < ddlJurisdiction.Items.Count; p++)
//                    //    {
//                    //        if (ddlJurisdiction.Items[p].Selected == true)
//                    //        {
//                    //            for (int q = 0; q < ChkListJurisdictionFormData.Items.Count; q++)
//                    //            {
//                    //                if (p == q)
//                    //                {
//                    //                    if (ChkListJurisdictionFormData.Items[q].Selected == false)
//                    //                    {
//                    //                        objSubAdvocateMasterBO.JurisdictionID = ddlJurisdiction.Items[p].Value;
//                    //                        objSubAdvocateMasterBO.Active = true;
//                    //                        objSubAdvocateMasterBO.Code = txtcode.Text;
//                    //                        objSubAdvocateMasterBO.AdvocateID = Convert.ToInt32(ViewState["ADID"]);
//                    //                        objSubAdvocateMasterBO.JurisdictionDesc = ddlJurisdiction.Items[p].Text;
//                    //                        objSubAdvocateMasterBO.CreatedID = Convert.ToString(objUserLogin.EntityID);
//                    //                        objSubAdvocateMasterBO.CreatedType = Convert.ToString(objUserLogin.EntityType);
//                    //                        result = objSubAdvocateMasterBAL.InsertJuris(objSubAdvocateMasterBO, ref Err);
//                    //                        if (result == 1)
//                    //                        {
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
//                    //                        }
//                    //                        else
//                    //                        {
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
//                    //                        }
//                    //                    }
//                    //                }

//                    //            }
//                    //        }
//                    //        else
//                    //        {
//                    //            for (int q = 0; q < ChkListJurisdictionFormData.Items.Count; q++)
//                    //            {
//                    //                if (p == q)
//                    //                {
//                    //                    if (ChkListJurisdictionFormData.Items[q].Selected == true)
//                    //                    {
//                    //                        objSubAdvocateMasterBO.JurisdictionID = ChkListJurisdictionFormData.Items[q].Value;
//                    //                        objSubAdvocateMasterBO.Active = false;
//                    //                        objSubAdvocateMasterBO.Code = txtcode.Text;
//                    //                        objSubAdvocateMasterBO.UpdatedID = Convert.ToString(objUserLogin.EntityID);
//                    //                        objSubAdvocateMasterBO.UpdatedType = Convert.ToString(objUserLogin.EntityType);
//                    //                        result = objSubAdvocateMasterBAL.UpdateJuridiction(objSubAdvocateMasterBO, ref Err);
//                    //                        if (result == 1)
//                    //                        {
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
//                    //                        }
//                    //                        else
//                    //                        {
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    //                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Error!!";
//                    //                        }
//                    //                    }
//                    //                }

//                    //            }
//                    //        }
//                    //    }
//                    //}
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
//                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
//                }
//                else
//                {
//                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
//                }
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
//                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
//                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
//            }
//        }

//        protected void chlDisable_CheckedChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (chlDisable.Checked)
//                {

//                    lblDate.Visible = true;
//                    txtDate.Visible = true;
//                    imgDate.Visible = true;
//                    Label3.Visible = true;

//                }
//                else
//                {
//                    lblDate.Visible = false;
//                    txtDate.Visible = false;
//                    imgDate.Visible = false;
//                    Label3.Visible = false;
//                }
//            }
//            catch (Exception ex)
//            {
//            }

//        }
//    }
//}