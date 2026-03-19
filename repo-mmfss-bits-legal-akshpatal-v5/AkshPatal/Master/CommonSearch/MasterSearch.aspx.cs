using System;
using System.Web;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using System.Diagnostics;

namespace AkshPatal.Master.CommonSearch
{
    public partial class MasterSearch : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CourtTypes objCourtTypes = null;
        CourtNames objCourtName = null;
        CourtNameBal objCourtNameBal = null;
        CourtTypesBal objCourtTypesBal = null;
        CaseDescriptionBal objCaseDescriptionBal = null;
        CaseDescriptions objCaseDescription = null;
        CaseStages objCaseStage = null;
        CaseStageBal objCaseStageBal = null;
        NatureProceedings objNatureProceedings = null;
        NatureProceedingBal objNatureProceedingBal = null;
        Alligations objAllegation = null;
        AllegationBal objAllegationBal = null;
        AdvocateMasters objAdvocateMaster = null;
        AdvocateMasterBal objAdvocateMasterBal = null;
        SubAdvocateMasterBO objSubAdvocateMasterBO = null;
        SubAdvocateMasterBAL objSubAdvocateMasterBAL = null;
        ClassificationMasterBAL objClassificationMasterBAL = null;
        Classification_Master objClassificationMaster = null;
        protected void Page_Load(object sender, EventArgs e)
        {

            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                Response.Redirect("~/Error/ErrorPage.aspx", false);
                //return;
            }

            objUserLogin = (UserLogin)Session["objUserLogin"];
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            MaserEventDefination();
            GetTittle();
            if (!IsPostBack)
            {
                try
                {
                    if (objUserLogin.FormIDCode == "MBPSBM01609" || objUserLogin.FormIDCode == "MBPSBM01486" || objUserLogin.FormIDCode == "MBPSBM01915") //Nilesh Pawar 12062017//  Live : MBPSBM01486    Test :MBPSBM01609
                    {
                        SetMenuBarButtons(false, false, false, true, false, false, true);
                    }
                    else { SetMenuBarButtons(false, false, false, true, false, true, true); }

                    if (Request.QueryString["msg"] != null)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = Convert.ToString(Request.QueryString["msg"]);
                    }

                }
                catch (Exception ex)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ExceptionLog.LogException(ex, ex.Source);
                }

            }
            if (objUserLogin.FormIDCode == "MBPSBM00428" || objUserLogin.FormIDCode == "MBPSBM01911")//Live : "MBPSBM00428"     Test : "MBPSBM00504"
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
            }


            if (objUserLogin.FormIDCode == "MBPSBM01609" || objUserLogin.FormIDCode == "MBPSBM01486" || objUserLogin.FormIDCode == "MBPSBM01915") //Nilesh Pawar 12062017 //  Live : MBPSBM01486 UAT :MBPSBM01609
            {
                SetMenuBarButtons(false, false, false, true, false, false, true);
            }
            else { SetMenuBarButtons(false, false, false, true, false, true, true); }

            if (Request.QueryString["msg"] != null)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = Convert.ToString(Request.QueryString["msg"]);
            }

        }

        private void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = btnEdit;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = btnReport;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = btnSave;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = btnCancel;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = btnHelp;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = btnAdd;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = btnSearch;


            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void MaserEventDefination()
        {
            try
            {
                AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;

                ((AkshPatal.MasterPage.AkshPatal)this.Master).AddBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_AddBtnClicked);

                ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).EditBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_EditBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).QueryBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_QueryBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).ReportBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_ReportBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            try
            {
                if (objUserLogin.FormIDCode == "MBPSBM00184" || objUserLogin.FormIDCode == "MBPSBM01908")//Court Type. LIVE : "MBPSBM00184"    TEST : "MBPSBM00140"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CourtType - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00185" || objUserLogin.FormIDCode == "MBPSBM01909")//Court Name. LIVE : "MBPSBM00185"    TEST : "MBPSBM00141"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CourtName  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00181" || objUserLogin.FormIDCode == "MBPSBM01905")//Case Description. LIVE : "MBPSBM00181"  TEST : "MBPSBM00137"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CaseDescription  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00183" || objUserLogin.FormIDCode == "MBPSBM01907")//Case Stage. LIVE : "MBPSBM00183"    TEST : "MBPSBM00139"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CaseStage  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00647" || objUserLogin.FormIDCode == "MBPSBM01912")//Sub Case Stage LIVE : "MBPSBM00647"     TEST : "MBPSBM00674"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add SubCaseStage  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00180" || objUserLogin.FormIDCode == "MBPSBM01904")//Nature Of Proceeding. LIVE : "MBPSBM00180"    TEST : "MBPSBM00136"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Nature of Proceeding  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00182" || objUserLogin.FormIDCode == "MBPSBM01906")//Allegation. LIVE : "MBPSBM00182"    TEST : "MBPSBM00138"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Allegation  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00648" || objUserLogin.FormIDCode == "MBPSBM00648")//Sub Allegation LIVE : "MBPSBM00648"     TEST : "MBPSBM00673"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "SubAllegation  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00186")//Live : "MBPSBM00186"    Test : "MBPSBM00142"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Advocate  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00428")//Live : "MBPSBM00428"  Test : "MBPSBM00504"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Update Advocate Info- Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM02333")//Live : "MBPSBM00428"  Test : "MBPSBM00504"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Classification Master- Add";
                }
                string page = HttpContext.Current.Session["PageName"].ToString();
                //CHANGES - 28-11-2022
                if (Debugger.IsAttached)
                    page = page.Replace("/Akshpatal/", "/");
                Response.Redirect(page, false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute(ExceptionLog.RegisterRoutes(page));
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            try
            {
                //CHANGES - 28-11-2022
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx", false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                if (Validate())
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void GetTittle()
        {
            try
            {
                if (objUserLogin.FormIDCode == "MBPSBM00184")//Court Type. LIVE : "MBPSBM00184"    TEST : "MBPSBM00140"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " CourtType- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00185")//Court Name. LIVE : "MBPSBM00185"    TEST : "MBPSBM00141"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " CourtName- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00181")//Case Description. LIVE : "MBPSBM00181"  TEST : "MBPSBM00137"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " CaseDescription- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00183")//Case Stage. LIVE : "MBPSBM00183"    TEST : "MBPSBM00139"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " CaseStage- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00647")//Sub Case Stage LIVE : "MBPSBM00647"   TEST : "MBPSBM00674"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " SubCaseStage- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00180")//Nature Of Proceeding. LIVE : "MBPSBM00180"    TEST : "MBPSBM00136"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Nature of Proceeding- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00182")//Allegation. LIVE : "MBPSBM00182"    TEST : "MBPSBM00138"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Allegation- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00648")//Sub Allegation LIVE : "MBPSBM00648"     TEST : "MBPSBM00673"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "SubAllegation- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00186")//Live : "MBPSBM00186"     Test : "MBPSBM00142"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Advocate- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00428")//Live : "MBPSBM00428"      Test : "MBPSBM00504"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Update Advocate Info- Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM01609" || objUserLogin.FormIDCode == "MBPSBM01486")//Nilesh Pawar 12062017//  Live : MBPSBM01486    Test :MBPSBM01609
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Advocate - Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM02333")//Live : "MBPSBM00428"      Test : "MBPSBM00504"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Classification Master- Search";
                }


            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void BindGrid()
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (objUserLogin.FormIDCode == "MBPSBM00184" || objUserLogin.FormIDCode == "MBPSBM00140" || objUserLogin.FormIDCode == "MBPSBM01908")//Court Type. LIVE : "MBPSBM00184"    TEST : "MBPSBM00140"
                {
                    objCourtTypesBal = new CourtTypesBal();
                    objCourtTypes = new CourtTypes();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objCourtTypes.Code = txtSearch.Text;
                        objCourtTypes.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objCourtTypes.Name = txtSearch.Text;
                        objCourtTypes.Code = "";
                    }
                    else
                    {
                        objCourtTypes.Code = "";
                        objCourtTypes.Name = "";
                    }
                    dt = objCourtTypesBal.GetSearchCourtType(objCourtTypes, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Court Type Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        Label2.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }

                }
                else if (objUserLogin.FormIDCode == "MBPSBM00185" || objUserLogin.FormIDCode == "MBPSBM00141" || objUserLogin.FormIDCode == "MBPSBM01909")//Court Name. LIVE : "MBPSBM00185"    TEST : "MBPSBM00141"
                {

                    objCourtName = new CourtNames();
                    objCourtNameBal = new CourtNameBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objCourtName.Code = txtSearch.Text;
                        objCourtName.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objCourtName.Name = txtSearch.Text;
                        objCourtName.Code = "";
                    }
                    else
                    {
                        Label2.Visible = true;
                        Label2.Text = "This is Top Ten Court Name Information.";
                        objCourtName.Code = "";
                        objCourtName.Name = "";
                    }
                    dt = objCourtNameBal.GetSearchCourtName(objCourtName, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        //if (dt.Rows.Count == 10)
                        //{
                        //    Label2.Visible = true;
                        //    Label2.Text = "This is Top Ten Court Name Information.";
                        //}
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        Label2.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00181" || objUserLogin.FormIDCode == "MBPSBM00137")//Case Description. LIVE : "MBPSBM00181"  TEST : "MBPSBM00137"
                {
                    objCaseDescription = new CaseDescriptions();
                    objCaseDescriptionBal = new CaseDescriptionBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objCaseDescription.CaseDescriptionCode = txtSearch.Text;
                        objCaseDescription.CaseDiscriptionName = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objCaseDescription.CaseDiscriptionName = txtSearch.Text;
                        objCaseDescription.CaseDescriptionCode = "";
                    }
                    else
                    {
                        objCaseDescription.CaseDescriptionCode = "";
                        objCaseDescription.CaseDiscriptionName = "";
                    }
                    dt = objCaseDescriptionBal.SearchCaseDescription(objCaseDescription, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Case Description Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00183" || objUserLogin.FormIDCode == "MBPSBM00139")//Case Stage. LIVE : "MBPSBM00183"    TEST : "MBPSBM00139"
                {
                    objCaseStage = new CaseStages();
                    objCaseStageBal = new CaseStageBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objCaseStage.Code = txtSearch.Text;
                        objCaseStage.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objCaseStage.Name = txtSearch.Text;
                        objCaseStage.Code = "";
                    }
                    else
                    {
                        objCaseStage.Code = "";
                        objCaseStage.Name = "";
                    }
                    dt = objCaseStageBal.SearchCaseStage(objCaseStage, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Case Stage Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00647" || objUserLogin.FormIDCode == "MBPSBM00674")//Sub Case Stage LIVE : "MBPSBM00647"     TEST : "MBPSBM00674"
                {
                    objCaseStage = new CaseStages();
                    objCaseStageBal = new CaseStageBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objCaseStage.Code = txtSearch.Text;
                        objCaseStage.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objCaseStage.Name = txtSearch.Text;
                        objCaseStage.Code = "";
                    }
                    else
                    {
                        objCaseStage.Code = "";
                        objCaseStage.Name = "";
                    }
                    dt = objCaseStageBal.Search_Sub_CaseStage(objCaseStage, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0 && dt != null)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten SubCase Stage Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00180" || objUserLogin.FormIDCode == "MBPSBM00136")//Nature Of Proceeding. LIVE : "MBPSBM00180"    TEST : "MBPSBM00136"
                {
                    objNatureProceedings = new NatureProceedings();
                    objNatureProceedingBal = new NatureProceedingBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objNatureProceedings.Code = txtSearch.Text;
                        objNatureProceedings.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objNatureProceedings.Name = txtSearch.Text;
                        objNatureProceedings.Code = "";
                    }
                    else
                    {
                        objNatureProceedings.Code = "";
                        objNatureProceedings.Name = "";
                    }
                    dt = objNatureProceedingBal.SearchNatureProceeding(objNatureProceedings, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Nature Proceeding Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }

                else if (objUserLogin.FormIDCode == "MBPSBM00182" || objUserLogin.FormIDCode == "MBPSBM00138")//Allegation. LIVE : "MBPSBM00182"    TEST : "MBPSBM00138"
                {
                    objAllegation = new Alligations();
                    objAllegationBal = new AllegationBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objAllegation.Code = txtSearch.Text;
                        objAllegation.AllegationName = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objAllegation.AllegationName = txtSearch.Text;
                        objAllegation.Code = "";
                    }
                    else
                    {
                        objAllegation.Code = "";
                        objAllegation.AllegationName = "";
                    }
                    dt = objAllegationBal.SearchAllegation(objAllegation, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Allegation Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }

                }
                else if (objUserLogin.FormIDCode == "MBPSBM00648" || objUserLogin.FormIDCode == "MBPSBM00673")//Sub Allegation LIVE : "MBPSBM00648"     TEST : "MBPSBM00673"
                {
                    objAllegation = new Alligations();
                    objAllegationBal = new AllegationBal();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objAllegation.Code = txtSearch.Text;
                        objAllegation.SubAllegationName = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objAllegation.SubAllegationName = txtSearch.Text;
                        objAllegation.Code = "";
                    }
                    else
                    {
                        objAllegation.Code = "";
                        objAllegation.SubAllegationName = "";
                    }
                    dt = objAllegationBal.Search_Sub_Allegation(objAllegation, ref Err);
                    if (dt.Rows.Count > 0 && dt != null)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Sub Allegation Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }

                }
                else if (objUserLogin.FormIDCode == "MBPSBM00186" || objUserLogin.FormIDCode == "MBPSBM00142" || objUserLogin.FormIDCode == "MBPSBM01609" || objUserLogin.FormIDCode == "MBPSBM01486")//12062017 Nilesh Pawar(MBPSBM01609) //Advocate Master    :   Live : "MBPSBM00186"   Test : "MBPSBM00142"
                {
                    objAdvocateMasterBal = new AdvocateMasterBal();
                    objAdvocateMaster = new AdvocateMasters();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objAdvocateMaster.Code = txtSearch.Text;
                        objAdvocateMaster.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objAdvocateMaster.Name = txtSearch.Text;
                        objAdvocateMaster.Code = "";
                    }
                    else
                    {
                        objAdvocateMaster.Code = "";
                        objAdvocateMaster.Name = "";
                    }
                    dt = objAdvocateMasterBal.SearchAdvocate(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Advocate  Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00713")
                {
                    objSubAdvocateMasterBAL = new SubAdvocateMasterBAL();
                    objSubAdvocateMasterBO = new SubAdvocateMasterBO();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objSubAdvocateMasterBO.Code = txtSearch.Text;
                        objSubAdvocateMasterBO.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objSubAdvocateMasterBO.Name = txtSearch.Text;
                        objSubAdvocateMasterBO.Code = "";
                    }
                    else
                    {
                        objSubAdvocateMasterBO.Code = "";
                        objSubAdvocateMasterBO.Name = "";
                    }
                    dt = objSubAdvocateMasterBAL.SearchAdvocate(objSubAdvocateMasterBO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Advocate  Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00428" || objUserLogin.FormIDCode == "MBPSBM00504")//Live : "MBPSBM00428"    Test : "MBPSBM00504"
                {
                    objAdvocateMasterBal = new AdvocateMasterBal();
                    objAdvocateMaster = new AdvocateMasters();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objAdvocateMaster.Code = txtSearch.Text;
                        objAdvocateMaster.Name = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objAdvocateMaster.Name = txtSearch.Text;
                        objAdvocateMaster.Code = "";
                    }
                    else
                    {
                        objAdvocateMaster.Code = "";
                        objAdvocateMaster.Name = "";
                    }
                    dt = objAdvocateMasterBal.SearchAdvocate(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Advocate  Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }
                else if (objUserLogin.FormIDCode == "MBPSBM02333")
                {
                    objClassificationMasterBAL = new ClassificationMasterBAL();
                    objClassificationMaster = new Classification_Master();
                    if (ddlSearch.SelectedItem.Text == "Code")
                    {
                        objClassificationMaster.ClassificationMst_Seq = txtSearch.Text;
                        objClassificationMaster.ClassifName = "";
                    }
                    else if (ddlSearch.SelectedItem.Text == "Name")
                    {
                        objClassificationMaster.ClassifName = txtSearch.Text;
                        objClassificationMaster.ClassificationMst_Seq = "";
                    }
                    else
                    {
                        objClassificationMaster.ClassificationMst_Seq = "";
                        objClassificationMaster.ClassifName = "";
                    }
                    dt = objClassificationMasterBAL.SearchClassificationMstDescription(objClassificationMaster, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows.Count > 9)
                        {
                            Label2.Visible = true;
                            Label2.Text = "This is Top Ten Advocate  Information.";
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        Label2.Visible = false;
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                    }
                }


            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public bool Validate()
        {
            bool Res = true;
            try
            {

                if (ddlSearch.SelectedValue == "2" && txtSearch.Text == "" && txtSearch.Text == null)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CourtType Name";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "1" && txtSearch.Text == "" && txtSearch.Text == null)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CourtType Code";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "0" && txtSearch.Text != "" && txtSearch.Text != null)
                {

                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return Res;
        }

        protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string Code = Convert.ToString(e.CommandArgument);
                this.Session["Event"] = " : Edit";
                string PageName = HttpContext.Current.Session["PageName"].ToString();

                if (Debugger.IsAttached)
                    PageName = PageName.Replace("/Akshpatal/", "/");

                Response.Redirect(PageName + "?SeqCode=" + Code);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}