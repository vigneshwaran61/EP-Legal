using BusinessAnalysis;
using BusinessObject;
//using ErrorLogwithPage;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AkshPatal.Master.Legal
{
    public partial class CourtBranchMapping : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CourtNames objCourtName = null;
        CourtBranchMapBAL objCourtBranchMapBal = null;
        Common objCommon = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Court Branch Link";
            MaserEventDefination();
            SetMenuBarButtons(false, false, true, true, false, false, false);
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                BindNP();
                
            }
        }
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

                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;

                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;

            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            try
            {
                
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                Save();

            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Reset();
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
        private void BindNP()
        {
            ddlNatureProceeding.DataSource = GetNaturePreceding();
            ddlNatureProceeding.DataValueField = "NP_Code";
            ddlNatureProceeding.DataTextField = "NP_Name";
            ddlNatureProceeding.DataBind();
        }
        private DataTable GetNaturePreceding()
        {
            string Err = string.Empty;
            objCourtBranchMapBal = new CourtBranchMapBAL();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objCourtBranchMapBal.GetNaturePreceding(ref Err);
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

        private void GetCourtType()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtBranchMapBal = new CourtBranchMapBAL();
                objCourtName.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                objCourtName.CaseDescriptionCode = ddlCaseDescription.SelectedValue.ToString();
                DataTable dt = objCourtBranchMapBal.GetCourtType(objCourtName, ref Err);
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

        //private DataTable GetCaseDesc()
        //{
        //    if (ddlNatureProceeding.SelectedValue != "")
        //    {
        //        string Err = string.Empty;
        //        objCourtBranchMapBal = new CourtBranchMapBAL();
        //        objCourtName = new CourtNames();
        //        DataTable dTable = new DataTable();
        //        objCourtName.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
        //        try
        //        {
        //            dTable = objCourtBranchMapBal.GetCaseDescription(objCourtName, ref Err);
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
        //            objCourtBranchMapBal = null;
        //        }
        //        return dTable;
        //    }
        //    else
        //        return null;
        //}
        //private void BindCaseDesc()
        //{
        //    ddlCaseDescription.Items.Clear();
        //    ListItem li = new ListItem();
        //    li.Value = "0";
        //    li.Text = "Please Select";
        //    ddlCaseDescription.Items.Add(li);
        //    ddlCaseDescription.DataSource = GetCaseDesc();
        //    ddlCaseDescription.DataTextField = "CD_Name";
        //    ddlCaseDescription.DataValueField = "CD_Code";
        //    ddlCaseDescription.ToolTip = "Select Case Description";
        //    ddlCaseDescription.DataBind();
        //}
        private void GetCaseDesc()
        {
            try
            {
                if (ddlNatureProceeding.SelectedValue != "")
                {
                    string Err = string.Empty;
                    objCourtBranchMapBal = new CourtBranchMapBAL();
                    objCourtName = new CourtNames();
                    DataTable dTable = new DataTable();
                    objCourtName.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                    dTable = objCourtBranchMapBal.GetCaseDescription(objCourtName, ref Err);
                    if (dTable.Rows.Count > 0)
                    {
                        ddlCaseDescription.DataSource = dTable;
                        ddlCaseDescription.DataValueField = "CD_CODE";
                        ddlCaseDescription.DataTextField = "CD_NAME";
                        ddlCaseDescription.DataBind();
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Description Not Found!!";
                    }
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Nature of proceeding!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
            }

        }
        private void GetCourtName()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtBranchMapBal = new CourtBranchMapBAL();
                objCourtName.CourtTypeCode = ddlCourtType.SelectedValue.ToString();
                DataTable dt = objCourtBranchMapBal.GetCourtName(objCourtName, ref Err);
                if (dt.Rows.Count > 0)
                {
                    ddlCourtName.DataSource = dt;
                    ddlCourtName.DataValueField = "CODE";
                    ddlCourtName.DataTextField = "NAME";
                    ddlCourtName.DataBind();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "CourtName Not Found!!";
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
            }

        }
        private void GetState()
        {
            try
            {
                string Err = string.Empty;
                objCourtName = new CourtNames();
                objCourtBranchMapBal = new CourtBranchMapBAL();
                objCourtName.ValSetID = "S";
                DataTable dtS = objCourtBranchMapBal.GetState(objCourtName, ref Err);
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
        protected void ddlNatureProceeding_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            ddlCaseDescription.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCaseDescription.Items.Add(li);
            GetCaseDesc();
        }

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            ddlCourtType.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCourtType.Items.Add(li);
            GetCourtType();
        }

       

        protected void ddlCourtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetState();
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            //ddlCourtName.Items.Clear();
            //ListItem li = new ListItem();
            //li.Value = "0";
            //li.Text = "Please Select";
            //ddlCourtName.Items.Add(li);
            LoadBranch();
        }

        public void LoadBranch()
        {
            try
            {
                string Err = string.Empty;
                CourtBranchMapBAL UBAL = new CourtBranchMapBAL();
                //17112018
                //DataSet ds = UBAL.LoadBranch(Convert.ToString(ddlState.SelectedValue), Convert.ToString(ddlAdvocate.SelectedValue));
                objCourtName = new CourtNames();
                objCourtName.CourtName_Seq = ddlCourtName.SelectedValue.ToString();
                objCourtName.StateID = ddlState.SelectedValue.ToString();

                DataSet ds = UBAL.GetMappedUnmapped_Data(objCourtName,ref Err);
                DataTable dtnull = new DataTable();
              //  divbranch.Style.Add("display", "none");
                if (ds.Tables.Count > 0)
                {
                    tblmapunmap.Visible = true;
                    gvUnMappedBranch.PageIndex = 0;

                    gvUnMappedBranch.DataSource = ds.Tables[0];
                    gvUnMappedBranch.DataBind();
                    ViewState["UnMappedBranch"] = ds.Tables[0];

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                       // divbranch.Style.Add("display", "block");
                        btnLeft.Visible = true;
                    }
                    else
                    {
                        gvUnMappedBranch.EmptyDataText = "No Branch Found";
                        btnLeft.Visible = true;
                        //btnLeft.Visible = false;

                    }
                }
                if (ds.Tables.Count > 1)
                {
                    gvMappedBranch.PageIndex = 0;

                    gvMappedBranch.DataSource = ds.Tables[1];
                    gvMappedBranch.DataBind();
                    ViewState["MappedBranch"] = ds.Tables[1];

                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        //divbranch.Style.Add("display", "block");
                        btnRight.Visible = true;

                    }
                    else
                    {
                        gvMappedBranch.EmptyDataText = "No Branch Found";
                        btnRight.Visible = true;
                      // btnRight.Visible = false;

                    }
                }

                
            }
            catch (Exception ex)
            {

                
            }


        }

        protected void chkboxSelectAllUnMapped_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkALl = sender as CheckBox;
            if (chkALl.Checked)
            {
                foreach (GridViewRow row in gvUnMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (!chkSelect.Checked)
                    {
                        chkSelect.Checked = true;
                    }
                }
            }
            else
            {
                foreach (GridViewRow row in gvUnMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        chkSelect.Checked = false;
                    }
                }
            }

        }
        protected void chkboxSelectAllMapped_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkALl = sender as CheckBox;
            if (chkALl.Checked)
            {
                foreach (GridViewRow row in gvMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (!chkSelect.Checked)
                    {
                        chkSelect.Checked = true;
                    }
                }
            }
            else
            {
                foreach (GridViewRow row in gvMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        chkSelect.Checked = false;
                    }
                }
            }

        }
        protected void gvUnMappedBranch_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            gvUnMappedBranch.PageIndex = e.NewPageIndex;

            DataTable dtUnMappedBranch = new DataTable();
            dtUnMappedBranch = ViewState["UnMappedBranch"] as DataTable;

            gvUnMappedBranch.DataSource = dtUnMappedBranch;
            gvUnMappedBranch.DataBind();
            gvUnMappedBranch.EmptyDataText = "No Branch Found";
        }

        protected void gvMappedBranch_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMappedBranch.PageIndex = e.NewPageIndex;

            DataTable dtMappedBranch = new DataTable();
            dtMappedBranch = ViewState["MappedBranch"] as DataTable;

            gvMappedBranch.DataSource = dtMappedBranch;
            gvMappedBranch.DataBind();
            gvMappedBranch.EmptyDataText = "No Branch Found";
        }
        protected void btnLeft_Click(object sender, EventArgs e)
        {
            Label lblmsg = Page.Master.FindControl("lblErrormsg") as Label;
            lblmsg.Text = "";
            int count = 0;
            foreach (GridViewRow row in gvUnMappedBranch.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                if (chkSelect.Checked)
                {
                    count = 1;

                }

            }

            if (count == 0)
            {
                lblmsg.ForeColor = System.Drawing.Color.Green;
                lblmsg.Text = "Select Branch.";
                lblmsg.Focus();
                return;
            }

            DataTable dtMappedBranch = new DataTable();
            DataTable dtUnMappedBranch = new DataTable();

            if (ViewState["UnMappedBranch"] != null && !ViewState["UnMappedBranch"].Equals("-1"))
            {
                dtUnMappedBranch = ViewState["UnMappedBranch"] as DataTable;
            }

            string FilterBranch = string.Empty;

            if (ViewState["MappedBranch"] != null && !ViewState["MappedBranch"].Equals("-1"))
            {
                dtMappedBranch = ViewState["MappedBranch"] as DataTable;

                //dtUnMappedBranch.Rows.Clear();


                foreach (GridViewRow row in gvUnMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    string BRANCH = gvUnMappedBranch.DataKeys[row.RowIndex].Values["BRANCH"].ToString();
                    string BRNDES = row.Cells[1].Text;

                    if (chkSelect.Checked)
                    {

                        if (FilterBranch == string.Empty)
                        {
                            FilterBranch = "'" + BRANCH + "'";
                        }
                        else
                        {
                            FilterBranch = FilterBranch + "," + "'" + BRANCH + "'";
                        }

                        DataRow dr = dtMappedBranch.NewRow();
                        dr["BRANCH"] = BRANCH;
                        dr["BRNDES"] = BRNDES;
                        dtMappedBranch.Rows.Add(dr);
                    }
                    // else
                    // {




                    //string BRANCH = gvUnMappedBranch.DataKeys[row.RowIndex].Values["BRANCH"].ToString();
                    //string BRNDES = row.Cells[1].Text;

                    //DataRow dr = dtUnMappedBranch.NewRow();
                    //dr["BRANCH"] = BRANCH;
                    //dr["BRNDES"] = BRNDES;

                    //dtUnMappedBranch.Rows.Add(dr);
                    // }
                }
            }

            if (FilterBranch != string.Empty)
            {
                DataView dv = new DataView(dtUnMappedBranch, "BRANCH not in (" + FilterBranch + ")", "", DataViewRowState.CurrentRows);
                DataTable dtcopyUnMappedBranch = dv.ToTable();
                dtUnMappedBranch = dtcopyUnMappedBranch;
            }



            ViewState["UnMappedBranch"] = dtUnMappedBranch;
            ViewState["MappedBranch"] = dtMappedBranch;

            if (dtUnMappedBranch.Rows.Count > 0)
            {
                btnLeft.Visible = true;
            }
            else
            {
                btnLeft.Visible = false;
            }
            if (dtMappedBranch.Rows.Count > 0)
            {
                btnRight.Visible = true;
            }
            else
            {
                btnRight.Visible = false;
            }

            if (Convert.ToString(Session["pindex"]) != "")
            {
                gvUnMappedBranch.PageIndex = Convert.ToInt32(Session["pindex"]);
            }

            gvUnMappedBranch.DataSource = dtUnMappedBranch;
            gvUnMappedBranch.DataBind();
            gvUnMappedBranch.EmptyDataText = "No Branch Found";

            gvMappedBranch.DataSource = dtMappedBranch;
            gvMappedBranch.DataBind();
            gvMappedBranch.EmptyDataText = "No Branch Found";



        }
        protected void btnRight_Click(object sender, EventArgs e)
        {
            Label lblmsg = Page.Master.FindControl("lblErrormsg") as Label;
            lblmsg.Text = "";
            int count = 0;

            foreach (GridViewRow row in gvMappedBranch.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                if (chkSelect.Checked)
                {
                    count = 1;

                }

            }

            if (count == 0)
            {
                lblmsg.ForeColor = System.Drawing.Color.Green;
                lblmsg.Text = "Select Branch.";
                lblmsg.Focus();
                return;
            }

            DataTable dtMappedBranch = new DataTable();
            DataTable dtUnMappedBranch = new DataTable();

            if (ViewState["MappedBranch"] != null && !ViewState["MappedBranch"].Equals("-1"))
            {
                dtMappedBranch = ViewState["MappedBranch"] as DataTable;
            }

            string FilterBranch = string.Empty;

            if (ViewState["UnMappedBranch"] != null && !ViewState["UnMappedBranch"].Equals("-1"))
            {
                dtUnMappedBranch = ViewState["UnMappedBranch"] as DataTable;

                //dtMappedBranch.Rows.Clear();
                foreach (GridViewRow row in gvMappedBranch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    string BRANCH = gvMappedBranch.DataKeys[row.RowIndex].Values["BRANCH"].ToString();
                    string BRNDES = row.Cells[1].Text;

                    if (chkSelect.Checked)
                    {

                        if (FilterBranch == string.Empty)
                        {
                            FilterBranch = "'" + BRANCH + "'";
                        }
                        else
                        {
                            FilterBranch = FilterBranch + "," + "'" + BRANCH + "'";
                        }

                        DataRow dr = dtUnMappedBranch.NewRow();
                        dr["BRANCH"] = BRANCH;
                        dr["BRNDES"] = BRNDES;

                        dtUnMappedBranch.Rows.Add(dr);
                    }
                    else
                    {


                        //string BRANCH = gvMappedBranch.DataKeys[row.RowIndex].Values["BRANCH"].ToString();
                        // string BRNDES = row.Cells[1].Text;

                        //DataRow dr = dtMappedBranch.NewRow();
                        //dr["BRANCH"] = BRANCH;
                        //dr["BRNDES"] = BRNDES;

                        //dtMappedBranch.Rows.Add(dr);
                    }
                }
            }
            if (FilterBranch != string.Empty)
            {
                DataView dv = new DataView(dtMappedBranch, "BRANCH not in (" + FilterBranch + ")", "", DataViewRowState.CurrentRows);
                DataTable dtcopyMappedBranch = dv.ToTable();
                dtMappedBranch = dtcopyMappedBranch;
            }

            ViewState["UnMappedBranch"] = dtUnMappedBranch;
            ViewState["MappedBranch"] = dtMappedBranch;

            if (dtUnMappedBranch.Rows.Count > 0)
            {
                btnLeft.Visible = true;
            }
            else
            {
                btnLeft.Visible = false;
            }
            if (dtMappedBranch.Rows.Count > 0)
            {
                btnRight.Visible = true;
            }
            else
            {
                btnRight.Visible = false;
            }


            gvUnMappedBranch.DataSource = dtUnMappedBranch;
            gvUnMappedBranch.DataBind();
            gvUnMappedBranch.EmptyDataText = "No Branch Found";

            gvMappedBranch.DataSource = dtMappedBranch;
            gvMappedBranch.DataBind();
            gvMappedBranch.EmptyDataText = "No Branch Found";
        }

        protected void Save()
        {
           
            string ErrorMsg = string.Empty;
            try
            {
                Label lblmsg = Page.Master.FindControl("lblErrormsg") as Label;
                lblmsg.Text = "";
                int count = 0;
                DataTable dtUnMappedBranch = new DataTable();
                DataTable dtMappedBranch = new DataTable();
                string ErrMsg = string.Empty;
                Dictionary<string, string> paraList = new Dictionary<string, string>();
                StringBuilder sbUnMappedBranch = new StringBuilder();
                StringBuilder sbMappedBranch = new StringBuilder();
                dtUnMappedBranch = ViewState["UnMappedBranch"] as DataTable;
                dtMappedBranch = ViewState["MappedBranch"] as DataTable;


                sbUnMappedBranch.Append("<Root>");
                for (int i = 0; i < dtUnMappedBranch.Rows.Count; i++)
                {

                    count = 1;
                    sbUnMappedBranch.Append("<Branch Branch='" + xmlspecial(Convert.ToString(dtUnMappedBranch.Rows[i]["BRANCH"])) +
                                      "' Branch_Des='" + xmlspecial(Convert.ToString(dtUnMappedBranch.Rows[i]["BRNDES"])) + "'  />");

                }
                sbUnMappedBranch.Append("</Root>");

                //-------------
                sbMappedBranch.Append("<Root>");
                for (int i = 0; i < dtMappedBranch.Rows.Count; i++)
                {

                    count = 1;
                    sbMappedBranch.Append("<Branch Branch='" + xmlspecial(Convert.ToString(dtMappedBranch.Rows[i]["BRANCH"])) +
                                      "' Branch_Des='" + xmlspecial(Convert.ToString(dtMappedBranch.Rows[i]["BRNDES"])) + "'  />");

                }
                sbMappedBranch.Append("</Root>");

                paraList.Add("CourtName_Seq", ddlCourtName.SelectedValue.ToString());
                paraList.Add("XMLUnMappedBranch", Convert.ToString(sbUnMappedBranch));
                paraList.Add("XMLMappedBranch", Convert.ToString(sbMappedBranch));
                CourtBranchMapBAL UBAL = new CourtBranchMapBAL();
                DataTable dt = UBAL.Save(paraList,ref ErrMsg);
                ErrorMsg = ErrMsg;
                if (string.IsNullOrEmpty(ErrMsg))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Convert.ToString(dt.Rows[0]["Status"]) == "0")
                        {
                            lblmsg.ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = Convert.ToString(dt.Rows[0]["Msg"]);
                            lblmsg.Focus();
                            return;
                        }
                        else
                        {
                            Reset();
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Green;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = Convert.ToString(dt.Rows[0]["Msg"]);
                         
                            lblmsg.Focus();
                           

                        }


                    }
                }
                else
                {
                    lblmsg.ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = Convert.ToString(ErrMsg);
                    lblmsg.Focus();
                    return;
                }
               
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                   ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public string xmlspecial(string s)
        {
            return s.Replace("<", "&#60;").Replace(">", "&#62;").Replace("&", "&#38;").Replace("'", "&#39;").Replace("\"", "&#34;");
        }

        public void Reset()
        {
            tblmapunmap.Visible = false;
            gvUnMappedBranch.DataSource = null;
            gvUnMappedBranch.DataBind();
            gvMappedBranch.DataSource = null;
            gvMappedBranch.DataBind();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
      

            ddlCaseDescription.Items.Clear();
            ddlCaseDescription.Items.Add(li);

            ddlCourtType.Items.Clear();
            ddlCourtType.Items.Add(li);

            ddlCourtName.Items.Clear();
            ddlCourtName.Items.Add(li);

            ddlState.Items.Clear();
            ddlState.Items.Add(li);


            ddlNatureProceeding.SelectedIndex = 0;
            //ddlCaseDescription.SelectedIndex = 0;
            //ddlCourtType.SelectedIndex = 0;
            //ddlCourtName.SelectedIndex = 0;
            //ddlState.SelectedIndex = 0;
        }

        protected void ddlCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCourtName.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please Select";
            ddlCourtName.Items.Add(li);
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            GetCourtName();
            
        }
    }
}