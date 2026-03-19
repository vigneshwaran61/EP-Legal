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
using System.Configuration;
//using ErrorLogwithPage;

namespace AkshPatal.Master.Legal
{
    public partial class CourtName : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CourtNames objCourtName = null;
        CourtNameBal objCourtNameBal = null;
        Common objCommon = null;
        // Sequence.WebService objSequence = new Sequence.WebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;

            MaserEventDefination();
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                //GetCourtType();
                BindNP();
                GetState();
                if (Request.QueryString["SEQCode"] != null)
                {
                    lblFormName.Text = "CourtName - Edit";
                    //    chkSelectAll.Visible = false;
                    CourtDetails();
                    Label1.Visible = true;
                    lblActive.Visible = true;
                    chkdisable.Visible = true;
                    ddlCourtType.Focus();
                }
                else if (Convert.ToString(Session["Event"]) == " : Add")
                {
                    lblFormName.Text = "CourtName - Add";
                    lblCode.Visible = false;
                    Label2.Visible = false;
                    txtcode.Visible = false;
                    //chkSelectAll.Visible = true;
                }
                else
                {
                    Session["Event"] = "";
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                }
            }
        }

        private void GetCourtType()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtNameBal = new CourtNameBal();
                objCourtName.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                objCourtName.CaseDescriptionCode = ddlCaseDescription.SelectedValue.ToString();
                DataTable dt = objCourtNameBal.GetCourtType(objCourtName, ref Err);
                if (dt.Rows.Count > 0)
                {
                    ddlCourtType.DataSource = dt;
                    ddlCourtType.DataValueField = "CODE";
                    ddlCourtType.DataTextField = "NAME";
                    ddlCourtType.DataBind();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "CourtType Not Found!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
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
            lblFormName.Text = "CourtName - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            string Err = string.Empty;
            if (Request.QueryString["SEQCode"] == null || Request.QueryString["SEQCode"] == "")
            {
                if (txtcnname.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Court Name ";
                }
                else if (ddlState.SelectedIndex == 0)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select State ";
                }
                else if (ddlCourtType.SelectedValue == " 0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Court Type ";
                }
                //else if (txtcode.Text == "")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter CourtTypeCode ";
                //}

                else if (validEndDate())
                {
                    Insert();
                }

            }
            else if (Request.QueryString["SEQCode"] != null || Request.QueryString["SEQCode"] != "")
            {
                if (txtcnname.Text == "" && txtcnname.Text == null)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Court Name ";
                }
                else if (txtcode.Text == "" && txtcode.Text == null)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Court Code ";
                }
                else if (ddlCourtType.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Type ";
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
                        ViewState["SEQCode"] = Request.QueryString["SEQCode"].ToString();
                        update();

                    }
                }
                else if (validEndDate())
                {
                    ViewState["SEQCode"] = Request.QueryString["SEQCode"].ToString();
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
            lblFormName.Text = "CourtName - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "CourtName - Search";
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
        private void GetState()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtNameBal = new CourtNameBal();
                objCourtName.ValSetID = "S";
                DataTable dtS = objCourtNameBal.GetState(objCourtName, ref Err);
                if (dtS.Rows.Count > 0)
                {
                    ddlState.DataSource = dtS;
                    ddlState.DataValueField = "Code";
                    ddlState.DataTextField = "Desc";
                    ddlState.DataBind();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "State Not Found!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }
        protected void CourtDetails()
        {
            string Err = string.Empty;
            DataTable dt = new DataTable();
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            //txtcnname.Enabled = false;
            txtcode.Enabled = false;
            objCourtName.SEQCODE = Request.QueryString["SEQCode"];
            dt = objCourtNameBal.CourtDetail(objCourtName, ref Err);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    objCourtName.CourtTypeCode = dt.Rows[0]["f_CourtType_Seq"].ToString();
                    DataTable dtNPCD = new DataTable();
                    dtNPCD = objCourtNameBal.Get_NPCD_CourtName(objCourtName, ref Err);
                    if (dtNPCD.Rows.Count > 0)
                    {
                        ddlNatureProceeding.SelectedValue = dtNPCD.Rows[0]["f_NatureProceeding_Seq"].ToString();
                        BindCaseDesc();
                        ddlCaseDescription.SelectedValue = dtNPCD.Rows[0]["f_CaseDescription_Seq"].ToString();
                        GetCourtType();
                        ddlCourtType.SelectedValue = dt.Rows[0]["f_CourtType_Seq"].ToString().Trim();
                    }
                    txtcode.Text = dt.Rows[0]["f_CourtName_Seq"].ToString();
                    txtcnname.Text = dt.Rows[0]["CN_Name"].ToString();
                    ViewState["CNID"] = dt.Rows[0]["CN_ID"].ToString();
                    txtRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString();
                    txtlandmark.Text = dt.Rows[0]["AD_LandMark"].ToString();
                    txtPostName.Text = dt.Rows[0]["AD_PostOfficeName"].ToString();
                    txtPinCode.Text = dt.Rows[0]["Pincode"].ToString();
                    GetState();
                    ddlState.SelectedValue = dt.Rows[0]["State_Map_Code"].ToString();

                    ViewState["SateID"] = dt.Rows[0]["State_Map_Code"].ToString();
                    GetDistrict();
                    //HDistrictID.Value = dt.Rows[0]["District_Geo_ID"].ToString();
                    ViewState["DistrictID"] = dt.Rows[0]["District_Geo_ID"].ToString();
                    ddlDistrict.SelectedValue = dt.Rows[0]["District_Geo_ID"].ToString();

                    //GetJurisdiction();
                    /// GetHiddenJurisdiction();

                    GetTaluka();

                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();

                    ddlTaluka.SelectedValue = dt.Rows[0]["Taluka_Geo_ID"].ToString();

                    txtRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString();
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    GetVillage();

                    ViewState["VillageID"] = dt.Rows[0]["Village_Geo_ID"].ToString();

                    ddlVillage.SelectedValue = dt.Rows[0]["Village_Geo_ID"].ToString();

                    //GetCourtRelatedDetails();

                    txtlandmark.Text = dt.Rows[0]["AD_LandMark"].ToString();
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chkdisable.Checked = true;
                        chkdisable.Enabled = false;
                    }
                    else
                    {
                        chkdisable.Checked = false;
                    }
                    objCourtName.SEQCODE = Request.QueryString["SEQCode"];
                    //dt = objCourtNameBal.GetJuriCourtLink(objCourtName, ref Err);
                    //if (dt.Rows.Count >= 1)
                    //{
                    //    ViewState["ViewJuriChecked"] = dt;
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
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }
        private void GetDistrict()
        {
            try
            {
                string Err = string.Empty;
                objCourtName.ValSetID = "D";
                objCourtName.StateID = ddlState.SelectedValue.ToString();
                DataTable dtD = objCourtNameBal.GetState(objCourtName, ref Err);
                if (dtD.Rows.Count > 0)
                {
                    ddlDistrict.Items.Clear();
                    ddlDistrict.DataSource = dtD;
                    ddlDistrict.DataValueField = "Code";
                    ddlDistrict.DataTextField = "Desc";
                    ddlDistrict.DataBind();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "District Not Found!!";
                }
                //ddlDistrict.Update();
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }
        //private void GetJurisdiction()
        //{
        //    try
        //    {
        //        this.ddlJurisdiction.DataSource = null;
        //        this.ddlJurisdiction.DataBind();
        //        string Err = string.Empty;
        //        objCourtName.ValSetID = "J";
        //        objCourtName.StateID = ddlState.SelectedValue.ToString();
        //        objCourtName.DistrictID = "";
        //        objCourtName.CityID = "";
        //        DataTable dtJ = objCourtNameBal.GetState(objCourtName, ref Err);
        //        if (dtJ.Rows.Count > 0)
        //        {
        //            ddlJurisdiction.DataSource = dtJ;
        //            ddlJurisdiction.DataTextField = "Desc";
        //            ddlJurisdiction.DataValueField = "Code";
        //            ddlJurisdiction.ToolTip = "Select Jurisdiction";
        //            ddlJurisdiction.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }

        //}
        private void GetTaluka()
        {
            try
            {
                string Err = string.Empty;
                DataTable dtT = new DataTable();
                objCourtName.ValSetID = "T";
                objCourtName.StateID = ddlState.SelectedValue.ToString();
                if (ddlDistrict.SelectedValue.ToString() != "")
                {
                    objCourtName.DistrictID = ddlDistrict.SelectedValue.ToString();
                    dtT = objCourtNameBal.GetState(objCourtName, ref Err);
                    ddlTaluka.Items.Clear();
                    ddlTaluka.DataSource = dtT;
                    ddlTaluka.DataValueField = "Code";
                    ddlTaluka.DataTextField = "Desc";
                    ddlTaluka.SelectedValue = null;
                    ddlTaluka.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }
        private void GetVillage()
        {
            try
            {
                string Err = string.Empty;
                DataTable dtV = new DataTable();
                objCourtName.ValSetID = "V";

                objCourtName.StateID = ddlState.SelectedValue.ToString();
                objCourtName.DistrictID = ddlDistrict.SelectedValue.ToString();
                if (ddlTaluka.SelectedValue.ToString() != "")
                {
                    objCourtName.TalukaID = ddlTaluka.SelectedValue.ToString();
                    //if (ViewState["TalukaID"] != "")
                    dtV = objCourtNameBal.GetState(objCourtName, ref Err);
                    ddlVillage.Items.Clear();
                    ddlVillage.DataSource = dtV;
                    ddlVillage.DataValueField = "Code";
                    ddlVillage.DataTextField = "Desc";
                    // ddlVillage.SelectedValue = null;
                    ddlVillage.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }
        //private void GetHiddenJurisdiction()
        //{
        //    this.ChkListJurisdictionFormData.DataSource = null;
        //    this.ChkListJurisdictionFormData.DataBind();
        //    string Err = string.Empty;
        //    objCourtName.ValSetID = "J";
        //    objCourtName.StateID = ddlState.SelectedValue.ToString();
        //    objCourtName.DistrictID = "";
        //    objCourtName.CityID = "";
        //    DataTable dtJ = objCourtNameBal.GetState(objCourtName, ref Err);
        //    if (dtJ.Rows.Count > 0)
        //    {
        //        ChkListJurisdictionFormData.DataSource = dtJ;
        //        ChkListJurisdictionFormData.DataTextField = "Desc";
        //        ChkListJurisdictionFormData.DataValueField = "Code";
        //        ChkListJurisdictionFormData.ToolTip = "Select Jurisdiction";
        //        ChkListJurisdictionFormData.DataBind();
        //    }




        //}

        //protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkSelectAll.Checked == true)
        //    {
        //        for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
        //        {
        //            if (ddlJurisdiction.Items[i].Selected == false)
        //            {
        //                ddlJurisdiction.Items[i].Selected = true;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
        //        {
        //            if (ddlJurisdiction.Items[i].Selected == true)
        //            {
        //                ddlJurisdiction.Items[i].Selected = false;
        //            }
        //        }
        //    }
        //}

        //protected void ddlJurisdiction_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    CheckBoxList target = (CheckBoxList)sender;
        //    HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
        //    cookie.Expires = DateTime.Now.AddYears(100);

        //    foreach (ListItem item in target.Items)
        //    {
        //        if (item.Selected)
        //        {
        //            cookie.Values.Add(item.Value, item.Text);
        //        }
        //    }

        //    Response.Cookies.Add(cookie);
        //}

        protected void ddlTaluka_DataBound(object sender, EventArgs e)
        {
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            objCourtName.TalukaID = ddlTaluka.SelectedValue.ToString();
            GetVillage();
        }

        protected void ddlDistrict_DataBound(object sender, EventArgs e)
        {
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            objCourtName.DistrictID = ddlDistrict.SelectedValue.ToString();
            GetTaluka();
        }

        protected void ddlTaluka_SelectedIndexChanged(object sender, EventArgs e)
        {
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            GetVillage();
            ddlVillage.Enabled = true;
            objCourtName.VillageID = ddlVillage.SelectedValue.ToString();
            // ddlJurisdiction.Focus();
        }

        protected void ddlDistrict_PreRender(object sender, EventArgs e)
        {

        }

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            GetTaluka();
            ddlTaluka.Enabled = true;
            objCourtName.DistrictID = ddlDistrict.SelectedValue.ToString();
            ddlTaluka.Focus();
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            objCourtName = new CourtNames();
            objCourtNameBal = new CourtNameBal();
            GetDistrict();
            // GetJurisdiction();
            ddlDistrict.Enabled = true;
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

        protected void Insert()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtNameBal = new CourtNameBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCommon = new Common();
                objCourtName.Name = txtcnname.Text;
                objCourtName.Code = "";
                DataTable dt = objCourtNameBal.CheckCourtExist(objCourtName, ref Err);
                if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                {
                    //objCourtName.Name = "";
                    //objCourtName.Code = txtcode.Text;
                    //dt = objCourtNameBal.CheckCourtExist(objCourtName, ref Err);
                    //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                    //{
                    ViewState["SequenceNo"] = 0;// objSequence.GetLegalSequenceForCourt();
                    txtcode.Text = "CUN" + Convert.ToString(ViewState["SequenceNo"]);
                    objCourtName.Name = txtcnname.Text;
                    // objCourtName.Code = txtcode.Text;
                    objCourtName.ABR = "CUN";
                    objCourtName.SEQ = Convert.ToInt32(ViewState["SequenceNo"]);
                    objCourtName.SEQCODE = objCourtName.ABR + objCourtName.SEQ.ToString();
                    objCourtName.StartDate = DateTime.Now;
                    objCourtName.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                    objCourtName.CreatedBy = objUserLogin.UserName;
                    objCourtName.CreatedByuname = objUserLogin.EntityName;
                    objCourtName.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    objCourtName.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    objCourtName.CreatedIP = objUserLogin.LoginIP;
                    if (chkdisable.Checked == false)
                    {
                        objCourtName.Active = true;
                    }
                    else
                    {
                        objCourtName.Active = false;
                    }
                    objCourtName.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCourtName.FormIDCode = objUserLogin.FormIDCode;
                    //objCourtName.CourtTypeCode = objCommon.GetCODE(ddlCourtType.SelectedValue.ToString(),ref Err);
                    //objCourtName.CTSECQODE = objCommon.GetSEQCode(ddlCourtType.SelectedValue.ToString(), ref Err);
                    //objCourtName.CourtTypeID = objCommon.GetID(ddlCourtType.SelectedValue.ToString(), ref Err);
                    objCourtName.CTSECQODE = ddlCourtType.SelectedValue.ToString();
                    if (ddlState.SelectedValue.ToString() == "0")
                    {
                        objCourtName.StateGeoID = "0";
                        objCourtName.StateMapCode = "0";
                        objCourtName.StateDescription = "";
                    }
                    else
                    {

                        objCourtName.StateMapCode = ddlState.SelectedValue.ToString();
                        objCourtName.StateDescription = ddlState.SelectedItem.ToString();
                        objCourtName.StateMmflCode = objCourtName.StateMapCode;
                        objCourtName.TalukaGeoCode = "";
                        objCourtName.SateGeoCode = "";
                        objCourtName.VillageGeoCode = "";
                        objCourtName.DistrictGeoCode = "";
                        objCourtName.Sell1 = 1;
                        objCourtName.Sell2 = 1;

                        dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                        if (dt.Rows.Count >= 1)
                        {
                            objCourtName.StateGeoID = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objCourtName.StateGeoID = "0";
                        }

                    }
                    if (ddlDistrict.SelectedValue.ToString() == "")
                    {
                        objCourtName.DistrictMapCode = "0";
                        objCourtName.DistrictGeoID = "0";
                        objCourtName.DistrictDescription = "";
                    }
                    else
                    {
                        objCourtName.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                        objCourtName.DistrictDescription = ddlDistrict.SelectedItem.Text;
                        objCourtName.StateMmflCode = "";
                        objCourtName.SateGeoCode = objCourtName.StateGeoID;
                        objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                        objCourtName.TalukaGeoCode = "";
                        objCourtName.VillageGeoCode = "";
                        objCourtName.Sell1 = 2;
                        objCourtName.Sell2 = 2;
                        dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                        if (dt.Rows.Count >= 1)
                        {
                            objCourtName.DistrictMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objCourtName.DistrictMapCode = "0";
                        }
                    }
                    if (ddlTaluka.SelectedValue.ToString() == "")
                    {
                        objCourtName.TalukaGeoID = "0";
                        objCourtName.TalukaMapCode = "0";
                        objCourtName.TalukaDescription = "";
                    }
                    else
                    {
                        objCourtName.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                        objCourtName.TalukaDescription = ddlTaluka.SelectedItem.Text;
                        objCourtName.StateMmflCode = "";
                        objCourtName.SateGeoCode = objCourtName.StateGeoID;
                        objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                        objCourtName.TalukaGeoCode = objCourtName.TalukaGeoID;
                        objCourtName.VillageGeoCode = "";
                        objCourtName.Sell1 = 2;
                        objCourtName.Sell2 = 3;
                        dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                        if (dt.Rows.Count >= 1)
                        {
                            objCourtName.TalukaMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objCourtName.TalukaMapCode = "0";
                        }

                    }

                    if (ddlVillage.SelectedValue.ToString() == "")
                    {
                        objCourtName.VillageMapCode = "0";
                        objCourtName.VillageGeoID = "0";
                        objCourtName.VillageDescription = "";
                    }
                    else
                    {
                        objCourtName.VillageGeoID = ddlVillage.SelectedValue.ToString();
                        objCourtName.VillageDescription = ddlVillage.SelectedItem.Text;
                        objCourtName.StateMmflCode = "";
                        objCourtName.SateGeoCode = objCourtName.StateGeoID;
                        objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                        objCourtName.TalukaGeoCode = objCourtName.TalukaGeoID;
                        objCourtName.VillageGeoCode = objCourtName.VillageGeoID;
                        objCourtName.Sell1 = 2;
                        objCourtName.Sell2 = 4;
                        dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                        if (dt != null)
                        {
                            if (dt.Rows.Count >= 1)
                            {
                                objCourtName.VillageMapCode = dt.Rows[0][0].ToString();
                            }
                            else
                            {
                                objCourtName.VillageMapCode = "0";
                            }
                        }
                        else
                        {
                            objCourtName.VillageMapCode = "0";
                        }
                    }

                    objCourtName.PostOfficeName = txtPostName.Text;
                    objCourtName.LandMark = txtlandmark.Text;
                    objCourtName.RoadName = txtRoadName.Text;
                    objCourtName.PinCode = txtPinCode.Text;

                    dt = objCourtNameBal.Insert(objCourtName, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Name Added Succesfully with Code : " + dt.Rows[0]["CourtName_Seq"].ToString();
                        //foreach (ListItem item in ddlJurisdiction.Items)
                        //{
                        //    if (item.Selected)
                        //    {
                        //        objCourtName.CourtNameID = Convert.ToInt32(dt.Rows[0]["CN_ID"].ToString());
                        //        objCourtName.JuridictionID = item.Value;
                        //        objCourtName.JuridictionDescription = item.Text;
                        //        objCourtName.Code = dt.Rows[0]["CourtName_Seq"].ToString();
                        //        objCourtName.Active = true;
                        //        objCourtName.CreatedBy = objUserLogin.UserName;
                        //        objCourtName.CreatedIP = objUserLogin.LoginIP;
                        //        objCourtName.CreatedByuname = objUserLogin.EntityName;
                        //        objCourtName.CreatedID = Convert.ToString(objUserLogin.EntityID);
                        //        objCourtName.CreatedType = Convert.ToString(objUserLogin.EntityType);
                        //        objCourtName.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                        //        try
                        //        {
                        //            int result = objCourtNameBal.InsertJuridiction(objCourtName, ref Err);
                        //            if (result == 1)
                        //            {
                        //                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        //                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Name Added Succesfully with Code : " + dt.Rows[0]["CourtName_Seq"].ToString();
                        //            }
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                        //            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        //            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Error : " + Err;
                        //        }
                        //    }
                        //   // ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        //    //((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Name Added Succesfully with Code : " + objCourtName.SEQCODE.ToString();
                        //}

                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
                    }
                    //}
                    //else
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Code already exits..";
                    //}
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Name already exits..";
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void update()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtNameBal = new CourtNameBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCommon = new Common();
                DataTable dt = new DataTable();
                objCourtName.SEQCODE = Convert.ToString(ViewState["SEQCode"]);
                objCourtName.Name = txtcnname.Text;
                objCourtName.Code = txtcode.Text;
                objCourtName.StartDate = DateTime.Now;
                objCourtName.UpdatedBy = objUserLogin.UserName;
                objCourtName.UpdatedByUname = objUserLogin.EntityName;

                objCourtName.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                objCourtName.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                objCourtName.UpdatedIP = objUserLogin.LoginIP;
                if (chkdisable.Checked == false)
                {
                    objCourtName.Active = true;
                }
                else
                {
                    objCourtName.Active = false;
                }
                objCourtName.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objCourtName.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objCourtName.FormIDCode = objUserLogin.FormIDCode;
                objCourtName.CourtTypeCode = null;// objCommon.GetCODE(ddlCourtType.SelectedValue.ToString(), ref Err);
                objCourtName.CourtTypeID = 0; //objCommon.GetID(ddlCourtType.SelectedValue.ToString(),ref Err);
                // objCourtName.CTSECQODE = objCommon.GetSEQCode(ddlCourtType.SelectedValue.ToString(),ref Err);
                objCourtName.CTSECQODE = ddlCourtType.SelectedValue.ToString();
                if (ddlState.SelectedValue.ToString() == "")
                {
                    objCourtName.StateGeoID = "0";
                    objCourtName.StateMapCode = "0";
                    objCourtName.StateDescription = "";
                }
                else
                {
                    objCourtName.StateMapCode = ddlState.SelectedValue.ToString();
                    objCourtName.StateDescription = ddlState.SelectedItem.ToString();
                    objCourtName.StateMmflCode = objCourtName.StateMapCode;
                    objCourtName.TalukaGeoCode = "";
                    objCourtName.SateGeoCode = "";
                    objCourtName.VillageGeoCode = "";
                    objCourtName.DistrictGeoCode = "";
                    objCourtName.Sell1 = 1;
                    objCourtName.Sell2 = 1;

                    dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objCourtName.StateGeoID = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objCourtName.StateGeoID = "0";
                    }

                }

                if (ddlDistrict.SelectedValue.ToString() == "")
                {
                    objCourtName.DistrictMapCode = "0";
                    objCourtName.DistrictGeoID = "0";
                    objCourtName.DistrictDescription = "";
                }
                else
                {
                    objCourtName.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                    objCourtName.DistrictDescription = ddlDistrict.SelectedItem.Text;
                    objCourtName.StateMmflCode = "";
                    objCourtName.SateGeoCode = objCourtName.StateGeoID;
                    objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                    objCourtName.TalukaGeoCode = "";
                    objCourtName.VillageGeoCode = "";
                    objCourtName.Sell1 = 2;
                    objCourtName.Sell2 = 2;
                    dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objCourtName.DistrictMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objCourtName.DistrictMapCode = "0";
                    }
                }

                if (ddlTaluka.SelectedValue.ToString() == "")
                {
                    objCourtName.TalukaGeoID = "0";
                    objCourtName.TalukaMapCode = "0";
                    objCourtName.TalukaDescription = "";
                }
                else
                {
                    objCourtName.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                    objCourtName.TalukaDescription = ddlTaluka.SelectedItem.Text;
                    objCourtName.StateMmflCode = "";
                    objCourtName.SateGeoCode = objCourtName.StateGeoID;
                    objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                    objCourtName.TalukaGeoCode = objCourtName.TalukaGeoID;
                    objCourtName.VillageGeoCode = "";
                    objCourtName.Sell1 = 2;
                    objCourtName.Sell2 = 3;
                    dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objCourtName.TalukaMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objCourtName.TalukaMapCode = "0";
                    }

                }


                if (ddlVillage.SelectedValue.ToString() == "")
                {
                    objCourtName.VillageMapCode = "0";
                    objCourtName.VillageGeoID = "0";
                    objCourtName.VillageDescription = "";
                }
                else
                {
                    objCourtName.VillageGeoID = ddlVillage.SelectedValue.ToString();
                    objCourtName.VillageDescription = ddlVillage.SelectedItem.Text;
                    objCourtName.StateMmflCode = "";
                    objCourtName.SateGeoCode = objCourtName.StateGeoID;
                    objCourtName.DistrictGeoCode = objCourtName.DistrictGeoID;
                    objCourtName.TalukaGeoCode = objCourtName.TalukaGeoID;
                    objCourtName.VillageGeoCode = objCourtName.VillageGeoID;
                    objCourtName.Sell1 = 2;
                    objCourtName.Sell2 = 4;
                    dt = objCourtNameBal.GetGeoMapCodes(objCourtName, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count >= 1)
                        {
                            objCourtName.VillageMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objCourtName.VillageMapCode = "0";
                        }
                    }
                }


                objCourtName.PostOfficeName = txtPostName.Text;
                objCourtName.LandMark = txtlandmark.Text;
                objCourtName.RoadName = txtRoadName.Text;
                objCourtName.PinCode = txtPinCode.Text;

                int result = objCourtNameBal.Update(objCourtName, ref Err);
                if (result == 1)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = " CourtName Updated Successfully with Code : " + Convert.ToString(ViewState["SEQCode"]);

                    objCourtName.SEQCODE = Convert.ToString(ViewState["SEQCode"]);
                    objCourtName.UpdatedBy = objUserLogin.UserName;
                    objCourtName.UpdatedByUname = objUserLogin.EntityName;
                    objCourtName.UpdatedIP = objUserLogin.LoginIP;
                    objCourtName.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    //objCourtName.FormID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("HFormID")).Value);
                    objCourtName.CreatedBy = objUserLogin.UserName;
                    objCourtName.CreatedIP = objUserLogin.LoginIP;
                    objCourtName.CreatedByuname = objUserLogin.EntityName;
                    objCourtName.CourtNameID = Convert.ToInt32(ViewState["CNID"]);
                    //if (ddlState.SelectedValue.ToString() != Convert.ToString(ViewState["SateID"]))
                    //{
                    //    foreach (ListItem item in ChkListJurisdictionFormData.Items)
                    //    {
                    //        if (item.Selected)
                    //        {
                    //            objCourtName.JuridictionID = item.Value;
                    //            objCourtName.Active = false;
                    //            objCourtName.JuridictionDescription = item.Text;
                    //            objCourtName.Code = txtcode.Text;

                    //            objCourtName.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    //            objCourtName.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    //            result = objCourtNameBal.UpdateJuridiction(objCourtName, ref Err);
                    //            if (result == 1)
                    //            {
                    //                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                ((Label)Page.Master.FindControl("lblErrormsg")).Text = " CourtName Updated Successfully with Code : " + Convert.ToString(ViewState["SEQCode"]);
                    //                //((Label)ContentPlaceHolder1.FindControl("lblGV")).Text = "Succesfully Updated Court ";
                    //            }
                    //        }
                    //    }

                    //    foreach (ListItem item in ddlJurisdiction.Items)
                    //    {
                    //        if (item.Selected)
                    //        {

                    //            objCourtName.JuridictionID = item.Value;
                    //            objCourtName.Active = true;
                    //            objCourtName.JuridictionDescription = item.Text;
                    //            objCourtName.Code = txtcode.Text;

                    //            objCourtName.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    //            objCourtName.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    //            try
                    //            {
                    //                result = objCourtNameBal.InsertJuridiction(objCourtName, ref Err);
                    //                if (result == 1)
                    //                {
                    //                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = " CourtName Updated Successfully with Code : " + Convert.ToString(ViewState["SEQCode"]);
                    //                }
                    //            }
                    //            catch (Exception ee)
                    //            {
                    //                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                    //                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Error ";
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
                    //                        objCourtName.JuridictionID = ddlJurisdiction.Items[p].Value;
                    //                        objCourtName.Active = true;
                    //                        objCourtName.JuridictionDescription = ddlJurisdiction.Items[p].Text;
                    //                        objCourtName.Code = txtcode.Text;
                    //                        objCourtName.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    //                        objCourtName.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    //                        objCourtName.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    //                        objCourtName.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    //                        result = objCourtNameBal.InsertJuridiction(objCourtName, ref Err);
                    //                        if (result == 1)
                    //                        {
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = " CourtName Updated Successfully with Code : " + Convert.ToString(ViewState["SEQCode"]);
                    //                        }
                    //                        else
                    //                        {
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Error ";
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
                    //                        objCourtName.JuridictionID = ChkListJurisdictionFormData.Items[q].Value;
                    //                        objCourtName.Active = false;
                    //                        objCourtName.Code = txtcode.Text;

                    //                        objCourtName.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    //                        objCourtName.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                    //                        objCourtName.JuridictionDescription = ChkListJurisdictionFormData.Items[q].Text;
                    //                        result = objCourtNameBal.UpdateJuridiction(objCourtName, ref Err);
                    //                        if (result == 1)
                    //                        {
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = " CourtName Updated Successfully with Code : " + Convert.ToString(ViewState["SEQCode"]);
                    //                        }
                    //                        else
                    //                        {
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Error ";
                    //                        }

                    //                    }
                    //                }

                    //            }
                    //        }
                    //    }
                    //}

                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);

                }

                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed :" + Err;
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

        private DataTable GetNaturePreceding()
        {
            string Err = string.Empty;
            objCourtNameBal = new CourtNameBal();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objCourtNameBal.GetNaturePreceding(ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
            }
            finally
            {

            }
            return dTable;
        }

        private DataTable GetCaseDesc()
        {
            if (ddlNatureProceeding.SelectedValue != "")
            {
                string Err = string.Empty;
                objCourtNameBal = new CourtNameBal();
                objCourtName = new CourtNames();
                DataTable dTable = new DataTable();
                objCourtName.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                try
                {
                    dTable = objCourtNameBal.GetCaseDescription(objCourtName, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                catch (Exception ee)
                {
                    ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
                }
                finally
                {
                    objCourtNameBal = null;
                }
                return dTable;
            }
            else
                return null;
        }

        private void BindNP()
        {
            ddlNatureProceeding.DataSource = GetNaturePreceding();
            ddlNatureProceeding.DataValueField = "NP_Code";
            ddlNatureProceeding.DataTextField = "NP_Name";
            ddlNatureProceeding.DataBind();
        }

        private void BindCaseDesc()
        {
            ddlCaseDescription.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCaseDescription.Items.Add(li);
            ddlCaseDescription.DataSource = GetCaseDesc();
            ddlCaseDescription.DataTextField = "CD_Name";
            ddlCaseDescription.DataValueField = "CD_Code";
            ddlCaseDescription.ToolTip = "Select Case Description";
            ddlCaseDescription.DataBind();
        }

        protected void ddlNatureProceeding_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ddlCourtType.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCourtType.Items.Add(li);
            BindCaseDesc();
        }

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCourtType.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCourtType.Items.Add(li);
            GetCourtType();
        }

        protected void ddlCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // GetCourtRelatedDetails();
        }

        //protected void GetCourtRelatedDetails()
        //{
        //        string Err = string.Empty;
        //        objCourtNameBal = new CourtNameBal();
        //        objCourtName = new CourtNames();
        //        DataTable dTable = new DataTable();
        //        objCourtName.CourtTypeCode = ddlCourtType.SelectedValue.ToString();
        //        try
        //        {
        //            dTable = objCourtNameBal.GetCourtRelatedDetails(objCourtName, ref Err);
        //            if(dTable!=null)
        //            {
        //                lblCourtTypeLevel.Visible = true;
        //                lblCityType.Visible = true;
        //                lblCourtTypeLevelVal.Text = dTable.Rows[0]["f_Court_Type_Desc"].ToString();
        //                lblCityTypeVal.Text = dTable.Rows[0]["f_CityType_Desc"].ToString();
        //            }
        //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
        //        }
        //        catch (Exception ee)
        //        {
        //            ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //            ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
        //        }
        //        finally
        //        {
        //            objCourtNameBal = null;
        //        }
        //}
    }
}