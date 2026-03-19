using System;
using System.Web;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using System.Diagnostics;

namespace AkshPatal.Master
{
    public partial class CommonSearchs : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        SearchType objSearchType = null;
        HearingUpdateBal objHearingUpdateBal = null;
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
                    if (objUserLogin.FormIDCode == "MBPSBM00650" || objUserLogin.FormIDCode == "MBPSBM00677")
                    {
                        SetMenuBarButtons(false, false, false, false, false, false, false);
                    }
                    else if (objUserLogin.FormIDCode == "MBPSBM00189" || objUserLogin.FormIDCode == "MBPSBM00145")
                    {
                        Branchlabel.Visible = true;
                        Branchlabel1.Visible = true;
                        Branchlabel2.Visible = true;
                        GetBranchDetails();
                        SetMenuBarButtons(false, false, false, false, false, false, false);
                    }
                    else if (objUserLogin.FormIDCode == "MBPSBM00187" || objUserLogin.FormIDCode == "MBPSBM00143")
                    {
                        SetMenuBarButtons(false, false, false, true, false, true, false);
                    }
                    if (objUserLogin.FormIDCode != "MBPSBM00189" || objUserLogin.FormIDCode == "MBPSBM00145")
                    {
                        BindGrid();
                    }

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
                if (objUserLogin.FormIDCode == "MBPSBM00184")//Court Type. LIVE : "MBPSBM00184"    TEST : "MBPSBM00140"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CourtType - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00185")//Court Name. LIVE : "MBPSBM00185"    TEST : "MBPSBM00141"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CourtName  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00181")//Case Description. LIVE : "MBPSBM00181"  TEST : "MBPSBM00137"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CaseDescription  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00183")//Case Stage. LIVE : "MBPSBM00183"    TEST : "MBPSBM00139"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add CaseStage  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00647")//Sub Case Stage LIVE : "MBPSBM00647"     TEST : "MBPSBM00674"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add SubCaseStage  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00180")//Nature Of Proceeding. LIVE : "MBPSBM00180"    TEST : "MBPSBM00136"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Nature of Proceeding  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00182")//Allegation. LIVE : "MBPSBM00182"    TEST : "MBPSBM00138"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Allegation  - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00648")//Sub Allegation LIVE : "MBPSBM00648"     TEST : "MBPSBM00673"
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
                else if (objUserLogin.FormIDCode == "MBPSBM02327" || objUserLogin.FormIDCode == "MBPSBM01647")
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Non Contract Case- Add";
                }
                string page = HttpContext.Current.Session["PageName"].ToString();
                //CHANGES - 28-11-2022
                if (Debugger.IsAttached)
                    page = page.Replace("/Akshpatal/", "/");
                Response.Redirect(page, false);
                //CHANGES - 28-11-2022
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
                //ExceptionLog.DefaultRoutes();
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });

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

        }

        public void GetTittle()
        {
            try
            {
                if (objUserLogin.FormIDCode == "MBPSBM00650" || objUserLogin.FormIDCode == "MBPSBM00677")
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Case Stage Movement- Search";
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
                //if (objUserLogin.FormIDCode == "MBPSBM00650")
                //{
                objHearingUpdateBal = new HearingUpdateBal();
                objSearchType = new SearchType();
                objSearchType.Case = "";
                objSearchType.CNR = "";
                objSearchType.Contract = "";
                if (objUserLogin.FormIDCode == "MBPSBM00189" || objUserLogin.FormIDCode == "MBPSBM00145")
                {
                    if (ddlouJuriBranch.SelectedValue == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Branch!!";
                        return;
                        //lblmsg.Text = "Please Select Branch!!";
                        //gvouCaseData.DataSource = dt;
                        // gvouCaseData.DataBind();
                        //gvouCaseData.Visible = false;
                    }
                }
                if (ddlSearch.SelectedItem.Text == "Contract Number")
                    objSearchType.Contract = txtSearch.Text;
                else if (ddlSearch.SelectedItem.Text == "Case Number")
                    objSearchType.Case = txtSearch.Text;
                else if (ddlSearch.SelectedItem.Text == "CNR Number")
                    objSearchType.CNR = txtSearch.Text;
                else if (ddlSearch.SelectedItem.Text == "Court Case Number")
                    objSearchType.CNR = txtSearch.Text;

                else if (ddlouJuriBranch.SelectedValue != "")
                {
                    objSearchType.JuridictionID = ddlouJuriBranch.SelectedValue.ToString().Trim();
                }
                dt = objHearingUpdateBal.GetSearchCourtType(objSearchType, ref Err, objUserLogin.FormIDCode);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();

                if (dt.Rows.Count > 0)
                {
                    Session.Add("GetData", dt);
                    if (objUserLogin.FormIDCode == "MBPSBM00189" || objUserLogin.FormIDCode == "MBPSBM00145")
                    {
                        gvData.DataSource = dt;
                        gvData.DataBind();
                    }
                    else
                    {
                        gvpending.DataSource = dt;
                        gvpending.DataBind();
                    }
                }
                else
                {
                    //Session.Add("GetData", dt);
                    //if (objUserLogin.FormIDCode == "MBPSBM00189")
                    //{
                    //    gvData.DataSource = null;
                    //    gvData.DataBind();
                    //}
                    //else
                    //{
                    //    gvpending.DataSource = null;
                    //    gvpending.DataBind();
                    //}
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Records Not Found!!";
                }
                //}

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

                if (ddlSearch.SelectedValue == "1" && (txtSearch.Text == "" || txtSearch.Text == null))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Contract Number   ";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "2" && (txtSearch.Text == "" || txtSearch.Text == null))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Case Number";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "3" && (txtSearch.Text == "" || txtSearch.Text == null))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter CNR Number";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "4" && (txtSearch.Text == "" || txtSearch.Text == null))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Court Case Number";
                    Res = false;
                }
                else if (ddlSearch.SelectedValue == "0" && (txtSearch.Text != "" || txtSearch.Text != null))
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
                if (e.CommandName != "Page")
                {
                    GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
                    HiddenField hdnContractNo = (HiddenField)row.FindControl("ContractNo");
                    HiddenField CASeTransaction_seq = (HiddenField)row.FindControl("f_CASeTransaction_seq");
                    string Code = Convert.ToString(CASeTransaction_seq.Value);

                    this.Session["Event"] = " : Edit";
                    string PageName = HttpContext.Current.Session["PageName"].ToString();

                    if (Debugger.IsAttached)
                        PageName = PageName.Replace("/Akshpatal/", "/");

                    Response.Redirect(PageName + "?SeqCode=" + Code, false);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void OnDataBound(object sender, EventArgs e)
        {
            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
            if (objUserLogin.FormIDCode != "MBPSBM00189" && objUserLogin.FormIDCode != "MBPSBM00145")
            {
                for (int i = 0; i < gvpending.Columns.Count; i++)
                {
                    TableHeaderCell cell = new TableHeaderCell();
                    TextBox txtSearch = new TextBox();
                    txtSearch.Attributes["placeholder"] = gvpending.Columns[i].HeaderText;
                    txtSearch.CssClass = "search_textbox";
                    cell.Controls.Add(txtSearch);
                    row.Controls.Add(cell);
                }
                gvpending.HeaderRow.Parent.Controls.AddAt(1, row);
            }
            else
            {
                for (int i = 0; i < gvData.Columns.Count; i++)
                {
                    TableHeaderCell cell = new TableHeaderCell();
                    TextBox txtSearch = new TextBox();
                    txtSearch.Attributes["placeholder"] = gvData.Columns[i].HeaderText;
                    txtSearch.CssClass = "search_textbox";
                    cell.Controls.Add(txtSearch);
                    row.Controls.Add(cell);
                }
                gvData.HeaderRow.Parent.Controls.AddAt(1, row);
            }
        }

        //protected void gvpending_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    gvpending.Columns[1].Visible = false;
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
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
        protected void gvpending_RowCommand1(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName != "Page")
            {
                GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                int RowId = row.RowIndex;

                HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
                HiddenField hdnContractNo = (HiddenField)row.FindControl("ContractNo");
                HiddenField CASeTransaction_seq = (HiddenField)row.FindControl("f_CASeTransaction_seq");
                string Code = Convert.ToString(CASeTransaction_seq.Value);
                if (objUserLogin.FormIDCode == "MBPSBM00187" || objUserLogin.FormIDCode == "MBPSBM00143")
                    this.Session["Event"] = " : Add";
                else
                    this.Session["Event"] = " : Edit";
                string PageName = HttpContext.Current.Session["PageName"].ToString();

                if (Debugger.IsAttached)
                    PageName = PageName.Replace("/Akshpatal/", "/");

                Response.Redirect(PageName + "?SeqCode=" + Code + "&Contract=" + Convert.ToString(hdnContractNo.Value), false);
            }

        }

        private void GetBranchDetails()
        {
            try
            {
                string Err = string.Empty;
                objUserLogin = new UserLogin();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                OrderUpdatesBal objOrderUpdatesBal = null;
                OrderUpdates objOrderUpdates = new OrderUpdates();
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                objOrderUpdates.UserName = Convert.ToString(objUserLogin.UserName);
                objOrderUpdates.EntityID = Convert.ToString(objUserLogin.EntityID);
                DataTable dt = objOrderUpdatesBal.GetJuridictionDetails(objOrderUpdates, ref Err);

                ddlouJuriBranch.DataSource = dt;
                ddlouJuriBranch.DataTextField = "BRNDES";
                ddlouJuriBranch.DataValueField = "branch";
                ddlouJuriBranch.ToolTip = "Select Jurisdiction";
                ddlouJuriBranch.DataBind();
                // ddlouJuriBranch.Items.Insert(0, "Please Select");

            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void gvpending_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindGrid();
            gvpending.PageIndex = e.NewPageIndex;
            gvpending.DataBind();
        }

        protected void gvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindGrid();
            gvData.PageIndex = e.NewPageIndex;
            gvData.DataBind();
        }
    }
}