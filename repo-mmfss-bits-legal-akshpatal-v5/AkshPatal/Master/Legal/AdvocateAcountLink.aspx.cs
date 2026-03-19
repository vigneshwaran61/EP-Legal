using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ErrorLogwithPage;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using System.Web.SessionState;
using System.Configuration;
using System.Drawing;

namespace AkshPatal.Master.Legal
{
    public partial class AdvocateAcountLink : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        AdvocateMasters objAdvocateMaster = null;
        AdvocateMasterBal objAdvocateMasterBal = null;

        protected void Page_Load(object sender, EventArgs e)
        {

            Fieldset1.Visible = false;
            Fieldset2.Visible = false;

            //ViewState["PreviousPage"] = Request.UrlReferrer;
            //if (ViewState["PreviousPage"] == null)
            //{
            //    ExceptionLog.DefaultRoutes();
            //    Response.RedirectToRoute("Error");
            //    return;

            Response.Redirect("~/Error/ErrorPage.aspx");
            //}


            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Advocate Acount Link";
            MaserEventDefination();

            if (Request.QueryString["SeqCode"] != null)
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                lblFormName.Text = "Advocate - Edit";
                if (!IsPostBack)
                    AdvocateDetails();
            }

            if (!IsPostBack && Request.QueryString["SeqCode"] == null)
            {
                try
                {
                    lblFormName.Text = "Advocate -Search";
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    //CHANGES - 28-11-2022
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("MasterSearch", new { ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                }
                catch (Exception ex)
                {
                    ExceptionLog.LogException(ex, ex.Source);
                }
            }

        }
        private void PopulatePager(int recordCount, int currentPage)
        {
            try
            {
                double dblPageCount = (double)((decimal)recordCount / decimal.Parse(ddpPageSize.SelectedValue.Trim()));
                int pageCount = (int)Math.Ceiling(dblPageCount);
                List<ListItem> pages = new List<ListItem>();
                if (pageCount > 0)
                {
                    PageNumber.InnerText = "1 of " + pageCount.ToString();
                    lblPageNo_1.InnerText = "1 of " + pageCount.ToString();

                    int cou = 0;
                    if (dblPageCount > 1)
                        cou = currentPage + 1;
                    else
                        cou = currentPage;

                    for (int i = currentPage; i <= cou; i++)
                    {

                        pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
                        if (i < pageCount)
                            pages.Add(new ListItem("|", "1", false));
                    }
                    pages.Add(new ListItem(pageCount.ToString(), pageCount.ToString(), true));

                    pages.Add(new ListItem("</br>", "1", false));

                    pages.Add(new ListItem("First", "1", currentPage != 1));
                    pages.Add(new ListItem("|", "1", false));


                    pages.Add(new ListItem("Next >>", (currentPage + 1).ToString(), currentPage < pageCount));
                    pages.Add(new ListItem("|", "1", false));



                    pages.Add(new ListItem("<< Previous", (currentPage - 1).ToString(), currentPage > 1));
                    pages.Add(new ListItem("|", "1", false));
                    pages.Add(new ListItem("Last", pageCount.ToString(), currentPage < pageCount));

                    PageNumber.InnerText = currentPage.ToString() + " of " + pageCount.ToString();
                    lblPageNo_1.InnerText = currentPage.ToString() + " of " + pageCount.ToString();




                }
                else
                {

                    PageNumber.InnerText = "0 of 0";
                    lblPageNo_1.InnerText = "0 of 0";
                    TotalCount.InnerText = "0";

                }
                rptPager.DataSource = pages;
                rptPager.DataBind();

                rptPager_1.DataSource = pages;
                rptPager_1.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                ShowMessage(ex.Message, Color.Red);
            }
        }

        protected void Page_Changed(object sender, EventArgs e)
        {
            Fieldset1.Visible = true;
            Fieldset2.Visible = true;

            int pageIndex = int.Parse((sender as LinkButton).CommandArgument);
            (sender as LinkButton).BackColor = System.Drawing.Color.Gray;
            // ViewState["CurrentPage"] = pageIndex;
            PageNumber.InnerText = pageIndex.ToString();

            LoadVendordetail(pageIndex);

        }

        private void LoadVendordetail(int pageIndex)
        {
            int TotalRecord = 0;
            int StartPageIndex = pageIndex;
            PageSize.InnerText = ddpPageSize.SelectedValue.Trim().ToString();
            int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
            string Msg = "";
            objAdvocateMaster = new AdvocateMasters();
            objAdvocateMasterBal = new AdvocateMasterBal();
            objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
            DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, "", ref TotalRecord, pageSize_, StartPageIndex, ref Msg);
            gdVendorDtl.DataSource = dtVndor;
            gdVendorDtl.DataBind();

            TotalCount.InnerText = TotalRecord.ToString();
            lblTotRec_1.InnerText = TotalRecord.ToString();
            PopulatePager(TotalRecord, StartPageIndex);
        }

        protected void AdvocateDetails()
        {
            try
            {
                tblAdvDtl.Visible = false;
                string Err = string.Empty;
                AdvocateMasters objAdvocateMaster = new AdvocateMasters();
                AdvocateMasterBal objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                int TotalRecord = 0;
                int StartPageIndex = 1;
                int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
                string Msg = "";


                PageSize.InnerText = pageSize_.ToString();

                objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
                dt = objAdvocateMasterBal.GetAdvocateDetails(objAdvocateMaster, ref Err);

                if (dt.Rows[0][0].ToString() != "")
                {
                    tblAdvDtl.Visible = true;
                    Fieldset1.Visible = true;
                    Fieldset2.Visible = true;


                    lblGlCode.Text = dt.Rows[0]["GLCode"].ToString();
                    lblSubGlCode.Text = dt.Rows[0]["SubGLCode"].ToString();
                    objAdvocateMaster.GLCode = lblGlCode.Text;
                    objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                    DataTable dtgl = objAdvocateMasterBal.GetGLAdvocateDetails(objAdvocateMaster, ref Err);

                    DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, "", ref TotalRecord, pageSize_, StartPageIndex, ref Msg);
                    if (dtVndor != null)
                    {
                        if (dtVndor.Rows.Count > 0)
                        {
                            gdVendorDtl.DataSource = dtVndor;
                            gdVendorDtl.DataBind();

                            PopulatePager(TotalRecord, 1);
                            TotalCount.InnerText = TotalRecord.ToString();
                            lblTotRec_1.InnerText = TotalRecord.ToString();



                        }
                        else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
                    }
                    else ShowMessage("Vendor Detail Not avaialable", Color.Blue);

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
                    else if (dt.Rows.Count > 0)
                    {

                        lblPartyCode.Text = lblSubGlCode.Text;//dtgl.Rows[0]["GL_CODE"].ToString();
                        lblName.Text = dt.Rows[0]["FullName"].ToString();
                        lblCertificateName.Text = "";// dt.Rows[0]["CERT_NAME"].ToString();
                        lblPhone.Text = dt.Rows[0]["Mobileno"].ToString();
                        lblPremises.Text = dt.Rows[0]["AD_Premise"].ToString();//gvGlData.Rows[RowId].Cells[6].Text;
                        lblPostBoxNo.Text = dt.Rows[0]["AD_PostOfficeName"].ToString(); //gvGlData.Rows[RowId].Cells[7].Text;
                        lblRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString(); //gvGlData.Rows[RowId].Cells[8].Text;
                        lblPlaceLandMark.Text = dt.Rows[0]["AD_LandMark"].ToString(); //gvGlData.Rows[RowId].Cells[9].Text;
                        lblCITY_VILLAGE.Text = dt.Rows[0]["City_Desc"].ToString(); //gvGlData.Rows[RowId].Cells[10].Text;
                        lblTALUK.Text = dt.Rows[0]["Taluka_Desc"].ToString(); //gvGlData.Rows[RowId].Cells[11].Text;
                        lblDISTRICT.Text = dt.Rows[0]["District_Desc"].ToString();  //gvGlData.Rows[RowId].Cells[12].Text;
                        lblSTATE.Text = dt.Rows[0]["State_Desc"].ToString();  //gvGlData.Rows[RowId].Cells[13].Text;
                        lblPINCODE.Text = dt.Rows[0]["Pincode"].ToString(); //gvGlData.Rows[RowId].Cells[14].Text;
                        lblCST.Text = dt.Rows[0]["AD_CstNo"].ToString(); //gvGlData.Rows[RowId].Cells[15].Text;
                        lblST.Text = dt.Rows[0]["AD_StNo"].ToString(); //gvGlData.Rows[RowId].Cells[16].Text;
                        lblCONTACT.Text = dt.Rows[0]["Mobileno"].ToString(); //gvGlData.Rows[RowId].Cells[17].Text;
                        lblITAX_PAN.Text = dt.Rows[0]["AD_PanNo"].ToString();
                    }
                    //--------------------------                   

                    string ImgPassport = dt.Rows[0]["f_FileName"].ToString() + dt.Rows[0]["f_FileExtnsion"].ToString();
                    ViewState["ImgPassport"] = ImgPassport;


                    ViewState["ADID"] = dt.Rows[0]["AD_ID"].ToString();
                    ViewState["StateID"] = dt.Rows[0]["State_Map_Code"].ToString();
                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();

                    objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();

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
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        private void ShowMessage(string Msg, Color color)
        {
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = color;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Msg;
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

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;

            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #region MasterEvent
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

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Advocate Acount Link";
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
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx", false);
                //CHANGES - 28-11-2022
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
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Advocate - Search";
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Advocate -Search";
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch", new { ((Label)Page.Master.FindControl("lblErrormsg")).Text });
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        #endregion

        protected void ddpPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            Fieldset1.Visible = true;
            Fieldset2.Visible = true;
            LoadVendordetail(1);
        }

        protected void gdVendorDtl_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int iRow = Convert.ToInt32(e.CommandArgument.ToString().Trim());
            if (e.CommandName == "lnk")
            {
                objAdvocateMaster = new AdvocateMasters();
                AdvocateMasterBal bal = new AdvocateMasterBal();
                string Msg = "";
                string gdlbl_PartyCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_PartyCode")).Text.Trim();
                string gdlbl_GlCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_GlCode")).Text.Trim();
                string gdlbl_SubGLCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_SubGLCode")).Text.Trim();

                objUserLogin = (UserLogin)Session["objUserLogin"];

                objAdvocateMaster.AdvocateCode = Request.QueryString["SeqCode"].ToString();
                objAdvocateMaster.GLCode = gdlbl_GlCode;
                objAdvocateMaster.SubGLCode = gdlbl_SubGLCode;
                objAdvocateMaster.Code = gdlbl_PartyCode;
                objAdvocateMaster.CreatedID = Convert.ToString(objUserLogin.EntityID);
                objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;

                bool ires = bal.UpdateAdvocateACountInfo(objAdvocateMaster, ref Msg);
                if (ires)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Vendor Has been updated successfully for Advocate Code : " + objAdvocateMaster.AdvocateCode.ToString();
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    //CHANGES - 28-11-2022
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                }
                else if (!string.IsNullOrEmpty(Msg))
                {
                    ShowMessage(Msg, Color.Red);
                }
                else
                    ShowMessage("Error Occured", Color.Red);

                Clear();

            }
        }

        protected void Clear()
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Fieldset1.Visible = true;
            Fieldset2.Visible = true;
            tblAdvDtl.Visible = true;

            if (string.IsNullOrEmpty(txtSearchVendor.Text))
            {
                ShowMessage("Please enter text for search Vendor Detail", Color.Blue);
                return;
            }
            LoadVendorSearch();
        }



        protected void LoadVendorSearch()
        {
            Fieldset1.Visible = true;
            Fieldset2.Visible = true;
            tblAdvDtl.Visible = true;


            try
            {

                string Err = string.Empty;
                AdvocateMasters objAdvocateMaster = new AdvocateMasters();
                AdvocateMasterBal objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                int TotalRecord = 0;
                int StartPageIndex = 1;
                int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
                string Msg = "";



                string SearchText = "";
                SearchText = txtSearchVendor.Text.Trim();
                SearchText = SearchText.Replace(",", "%");


                PageSize.InnerText = pageSize_.ToString();
                objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();

                DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, SearchText, ref TotalRecord, pageSize_, StartPageIndex, ref Msg);

                if (dtVndor != null)
                {
                    if (dtVndor.Rows.Count > 0)
                    {
                        gdVendorDtl.DataSource = dtVndor;
                        gdVendorDtl.DataBind();

                        PopulatePager(TotalRecord, 1);
                        TotalCount.InnerText = TotalRecord.ToString();
                        lblTotRec_1.InnerText = TotalRecord.ToString();



                    }
                    else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
                }
                else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchVendor.Text = "";
            LoadVendorSearch();
        }
    }
}