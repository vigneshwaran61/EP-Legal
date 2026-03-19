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
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;
using System.Net.NetworkInformation;
using System.IO;
using AkshPatal.ExcelExport;
using System.Data.OleDb;
using DataAccessLayer;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LAHearingUpdateBulkCreation : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        HearingUpdate HBO = new HearingUpdate();
        Sequence.WebService objsequence = new Sequence.WebService();
        LAHearingUpdateBulkCreationBAL objLAHearingUpdateBulkCreationBAL = new LAHearingUpdateBulkCreationBAL();
        LA_Sequence2.MMFSL_SEQUENCESoapClient objLASeq = new LA_Sequence2.MMFSL_SEQUENCESoapClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                ViewState["PreviousPage"] = Request.UrlReferrer;
                if (ViewState["PreviousPage"] == null)
                {
                    //CHANGES - 28-11-2022

                    Response.Redirect("~/Error/ErrorPage.aspx");
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("Error");
                    return;
                }

                MaserEventDefination();

                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.Text = "";
                txtAdvocate.Attributes.Add("ReadOnly", "true");
                txtAdvocate_Creation.Attributes.Add("ReadOnly", "true");
                if (!IsPostBack)
                {
                    //rbtnHearingUpload.SelectedValue = "S";
                    //TRAllocationNo_CR.Visible = true;
                    //TRCaseStageGrid.Visible = true;
                    //TRPreviousHearingDate.Visible = true;
                    //TRNextHearingDate.Visible = true;
                    //mainpanel.Visible = true;

                    //rbtnHearingDownLoad.SelectedValue = "S";
                    //TRAllocationNoDL.Visible = true;

                    txtHearingDate.Attributes.Add("ReadOnly", "true");
                    SetMenuBarButtons(false, false, false, false, false, false, false);
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #region Events

        protected void rdbHearingSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdbHearingSelection.SelectedValue == "DL")
                {
                    PnlHearingDownload.Visible = true;
                    PnlHearingUpload.Visible = false;
                    txtAdvocate.Text = string.Empty;
                    rbtnHearingDownLoad.ClearSelection();
                    TRAllocationNoDL.Visible = false;
                    ddlAllocHdrSeq.Items.Clear();
                    // BindAllocHdrSeq();
                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                if (rdbHearingSelection.SelectedValue == "UP")
                {
                    PnlHearingDownload.Visible = false;
                    PnlHearingUpload.Visible = true;
                    // BindAllocHdrSeqforCreation();
                    mainpanel.Visible = true;
                    TRAllocationNo_CR.Visible = false;
                    Clear();
                    SetMenuBarButtons(false, false, true, false, false, false, false);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {

            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dt = new DataTable();
            string FileName = string.Empty;
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            try
            {
                if (txtAdvocate.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Advocate.";

                }
                else if (rbtnHearingDownLoad.SelectedValue == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Single/Multiple.";

                }

                else
                {
                    if (rbtnHearingDownLoad.SelectedValue == "S")
                    {
                        if (ddlAllocHdrSeq.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Allocation No.";
                            return;

                        }
                        else
                        {
                            HBO.CaseType = "S";
                            FileName = ddlAllocHdrSeq.SelectedItem.Text.Trim() + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                        }
                    }
                    else
                    {
                        HBO.CaseType = "M";
                        FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                    }


                    HBO.AdvocateSeq = hdn_ArbSeq.Value;
                    HBO.AllocationHdrSeq = ddlAllocHdrSeq.SelectedValue;
                    dt = objLAHearingUpdateBulkCreationBAL.GetContracts_DownLoad_LA(HBO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        HBO.CreatedID = objUserLogin.EntityID;
                        HBO.CreatedIP = objUserLogin.LoginIP;
                        HBO.CreatedMac = GetMacAddress(Request.UserHostAddress);
                        HBO.MenuCode = Convert.ToString(Session["ParentMenuID"]);
                        HBO.FormIDCode = objUserLogin.FormIDCode;
                        HBO.Note = "Hearing download";
                        HBO.RowCount = dt.Rows.Count.ToString();

                        objLAHearingUpdateBulkCreationBAL.InsertExcelUpDownloadLog(HBO, ref Err);

                        ExportToExcel.DataTableToExcel(dt, FileName, "Sheet1", Page.Response);
                        //  ExportDataTableToExcel(dt, FileName);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Records not found.";
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));

            try
            {
                if (FUpOption.HasFile)
                {
                    String FileExtension = String.Empty;
                    FileExtension = Path.GetExtension(FUpOption.FileName).ToLower();
                    if (FileExtension.ToLower() == ".xlsx")
                    {
                        ProcessExcel(FileExtension);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Please select only .xlsx file.";
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select file.";

                }

            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = ex.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void ddlallocationnoCreation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlallocationnoCreation.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Allocation No.";

                }
                else
                {
                    mainpanel.Visible = true;
                    Get_CaseStageDetails();
                    BindtHearingDate_LA();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void gvCaseStageDtl_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    int index = Convert.ToInt32(e.CommandArgument.ToString());
                    Label lblstagesubcode = (Label)gvCaseStageDtl.Rows[index].FindControl("lblsubcasecode");
                    Label lblcaseName = (Label)gvCaseStageDtl.Rows[index].FindControl("lblcasestage");
                    LinkButton lnkstageseq = (LinkButton)gvCaseStageDtl.Rows[index].FindControl("lnkcasestage");
                    HiddenField hdncasehdrseq = (HiddenField)gvCaseStageDtl.Rows[index].FindControl("hdnhdrseq");

                    string casehdrseq = hdncasehdrseq.Value;
                    string casestagename = lblcaseName.Text;
                    string caseseq = lnkstageseq.Text;
                    string subcaseseq = lblstagesubcode.Text;
                    BindpanelData(casestagename, caseseq, subcaseseq, casehdrseq);

                }
                if (e.CommandName == "Dwonload")
                {
                    DownLoad(e.CommandArgument.ToString());
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void txtAdvocate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BindAllocHdrSeq(hdn_ArbSeq.Value);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void rbtnHearingDownLoad_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnHearingDownLoad.SelectedValue == "S")
                {
                    TRAllocationNoDL.Visible = true;
                }
                else
                {
                    TRAllocationNoDL.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void rbtnHearingUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnHearingUpload.SelectedValue == "S")
                {
                    TRAllocationNo_CR.Visible = true;
                    TRCaseStageGrid.Visible = true;
                    TRPreviousHearingDate.Visible = true;
                    TRNextHearingDate.Visible = true;
                    mainpanel.Visible = true;
                    Clear_ALL();

                }
                else
                {
                    TRAllocationNo_CR.Visible = false;
                    TRCaseStageGrid.Visible = false;
                    TRPreviousHearingDate.Visible = false;
                    TRNextHearingDate.Visible = false;
                    mainpanel.Visible = true;
                    Clear_ALL();

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void txtAdvocate_Creation_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BindAllocHdrSeqforCreation(hdn_ArbSeq_Creation.Value);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #endregion

        #region Master events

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

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            String FileExtension = String.Empty;
            try
            {
                //bool isvalid = true;
                //isvalid = IsValidData();
                //if (isvalid)
                //{

                if (txtAdvocate_Creation.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Advocate.";
                }
                else if (rbtnHearingUpload.SelectedValue == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Single/Multiple.";
                }
                else
                {
                    if (rbtnHearingUpload.SelectedValue == "S")
                    {
                        if (ddlallocationnoCreation.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Allocation No.";
                            return;
                        }
                        else if ((txtHearingDate.Text == "") || (txtHearingDate.Text == "DD/MM/YYYY"))
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please enter Hearing Date";
                            return;
                        }
                        else
                        {
                            bool isvalidSingle = true;
                            isvalidSingle = IsValidData();
                            if (isvalidSingle)
                            {
                                if (FUpOption.HasFile)
                                {
                                    FileExtension = Path.GetExtension(FUpOption.FileName).ToLower();
                                    if (FileExtension.ToLower() == ".xlsx")
                                    {
                                        DateTime HearingDate = DateTime.ParseExact(txtHearingDate.Text.ToString(), "dd/MM/yyyy", null);
                                        if (txtPreviousHearingDate.Text.ToString() == string.Empty || txtPreviousHearingDate.Text == "")
                                        {
                                            ProcessExcel(FileExtension);
                                        }
                                        if (txtPreviousHearingDate.Text.ToString() != string.Empty || txtPreviousHearingDate.Text != "")
                                        {
                                            DateTime PreviousHearingDate = DateTime.ParseExact(txtPreviousHearingDate.Text.ToString(), "dd/MM/yyyy", null);
                                            if (PreviousHearingDate < HearingDate)
                                            {
                                                ProcessExcel(FileExtension);
                                            }
                                            else
                                            {
                                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                lblmsg.Text = "Hearing date should be greater than previous hearing date.";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                        lblmsg.Text = "Please select only .xlsx file.";

                                    }
                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    lblmsg.Text = "Please select file.";

                                }

                            }
                        }
                    }
                    else
                    {
                        bool isvalidMultiple = true;
                        isvalidMultiple = IsValidData();
                        if (isvalidMultiple)
                        {
                            if (FUpOption.HasFile)
                            {
                                FileExtension = Path.GetExtension(FUpOption.FileName).ToLower();
                                if (FileExtension.ToLower() == ".xlsx")
                                {

                                    ProcessExcel(FileExtension);


                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    lblmsg.Text = "Please select only .xlsx file.";

                                }
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                lblmsg.Text = "Please select file.";

                            }
                        }
                    }
                }


                // }

            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = ex.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {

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

        #endregion

        #region Functions

        public bool IsValidData()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                bool result = true;
                if (txtHearingCode.Text == "")
                {
                    lblmsg.Text = "Please enter Hearing code";
                    return false;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtHearingCode.Text.Trim(), @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                {
                    lblmsg.Text = "Special characters are not allowed for Hearing code.";
                    return false;
                }
                if (txtProceedingRemark.Text == "")
                {
                    lblmsg.Text = "Please enter Proceeding Remark";
                    return false;
                }
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }



        }

        protected void ProcessExcel(string filetype)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                objUserLogin = (UserLogin)Session["objUserLogin"];
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                string Err = string.Empty;
                string[] Hearing_ColumnNames = null;
                bool doUpload = false;
                int count = 0;
                string fileName = "LAMP_HRBCR_" + DateTime.Now.ToString("ddMMyyyyhhss");
                string fileExtension = Path.GetExtension(FUpOption.PostedFile.FileName);
                string FileNametodisplay = FUpOption.PostedFile.FileName;
                string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + fileName + fileExtension;
                Session["HearingExcelName"] = fileName + fileExtension;

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    FUpOption.SaveAs(fileLocation);
                }
                //FUpOption.SaveAs(fileLocation);

                if (rbtnHearingUpload.SelectedValue == "S")
                {
                    Hearing_ColumnNames = new string[] { "contract" };
                    HBO.CaseType = "S";
                }
                else
                {
                    Hearing_ColumnNames = new string[] { "contract", "allocation", "nexthearingdate" };
                    HBO.CaseType = "M";
                }

                DataTable dt1 = getColumns(fileLocation);
                if (dt1 != null)
                {
                    foreach (DataColumn dc in dt1.Columns)
                    {
                        if (dt1.Rows[0][dc] == null || Convert.ToString(dt1.Rows[0][dc]) == "")
                            break;
                        dc.ColumnName = Convert.ToString(dt1.Rows[0][dc]);
                        count++;

                    }
                    dt1.Rows[0].Delete();
                    dt1.AcceptChanges();
                    int i = 0;
                    foreach (DataColumn dc in dt1.Columns)
                    {
                        if (rbtnHearingUpload.SelectedValue == "M")
                        {
                            if (count > 3 || count == 0 || count < 3)
                                break;
                            if (dc.ColumnName.Contains("4"))
                                break;

                        }
                        else if (rbtnHearingUpload.SelectedValue == "S")
                        {
                            if (count > 1 || count == 0)
                                break;
                            if (dc.ColumnName.Contains("2"))
                                break;
                        }
                        string str1 = Hearing_ColumnNames[i];
                        if (dc.ColumnName.Trim() != str1.Trim())
                        {
                            doUpload = false;
                            break;
                        }
                        else
                        {
                            doUpload = true;
                        }
                        i++;
                    }

                }

                if (doUpload)
                {
                    try
                    {
                        HBO.HearingQueue_Dtl_Abr = "HRBCR";
                        HBO.HearingQueue_Dtl_Seq = "0";// objLASeq.GET_LGL_HEARING_QUEUE_SEQ();
                        HBO.HearingQueue_DtlSeq = HBO.HearingQueue_Dtl_Abr + HBO.HearingQueue_Dtl_Seq;
                        HBO.Transaction_Id = "0";// objLASeq.GET_LGL_HEARING_TRAN_ID_SEQ();
                        HBO.Hearing_UserCd = txtHearingCode.Text.ToString().Trim();
                        HBO.Hearing_Desc = txtProceedingRemark.Text.ToString().Trim();
                        HBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;
                        HBO.AdvocateName = txtAdvocate_Creation.Text.Trim();
                        HBO.HearingFileName = fileName + fileExtension;
                        HBO.HearingFileFullPath = fileLocation;
                        HBO.CreatedType = objUserLogin.EntityType;
                        HBO.FormIDCode = objUserLogin.FormIDCode;
                        HBO.CreatedBy = objUserLogin.EntityID;
                        HBO.CreatedByUName = objUserLogin.EntityName;
                        HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                        if (rbtnHearingUpload.SelectedValue == "S")
                        {
                            HBO.AllocationHdrSeq = ddlallocationnoCreation.SelectedValue;
                            HBO.Casestageseq = hdncasestage.Value;
                            HBO.CaseStageHdrSeq = hdncasehdrseq.Value;
                            HBO.Subcasestageseq = hdnsubcasestage.Value;
                        }
                        else
                        {
                            HBO.AllocationHdrSeq = "";
                            HBO.Casestageseq = "";
                            HBO.CaseStageHdrSeq = "";
                            HBO.Subcasestageseq = "";
                        }


                        HBO.FileType = filetype;

                        if (txtHearingDate.Text.ToString() != string.Empty || txtHearingDate.Text != "")
                        {
                            HBO.HearingDate = DateTime.ParseExact(txtHearingDate.Text.ToString(), "dd/MM/yyyy", null);
                        }
                        else
                        {
                            HBO.HearingDate = Convert.ToDateTime("01/01/1900");
                        }
                        if (txtPreviousHearingDate.Text.ToString() != string.Empty || txtPreviousHearingDate.Text != "")
                        {
                            HBO.Previous_Hearing_Date = DateTime.ParseExact(txtPreviousHearingDate.Text.ToString(), "dd/MM/yyyy", null);
                        }
                        else
                        {
                            HBO.Previous_Hearing_Date = Convert.ToDateTime("01/01/1900");
                        }

                        int res = objLAHearingUpdateBulkCreationBAL.InserthearingQueue_Dtl(HBO, ref Err);
                        if (res != 0)
                        {
                            objLAHearingUpdateBulkCreationBAL.InsertComm_HdrLog(HBO.Transaction_Id, "4");
                            btnUpload.Enabled = false;
                            lblUploadMessage.Text = fileName + " File uploaded successfully.";
                            lblUploadMessage.Visible = true;
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "File uploaded successfully with Hearing code " + txtHearingCode.Text.ToString().Trim();
                        }

                        Impersonate.UndoImpersonation();
                        Clear();
                    }
                    catch (Exception ex)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        lblmsg.Text = ex.ToString();
                    }

                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "The file you want to upload is in incorrect format.";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        public void Clear()
        {
            try
            {
                txtHearingCode.Text = string.Empty; ;
                //  txtHearingDate.Text = "DD/MM/YYYY";
                txtProceedingRemark.Text = string.Empty;
                hdncasehdrseq.Value = string.Empty;
                hdncasestage.Value = string.Empty;
                hdnsubcasestage.Value = string.Empty;
                pGridcasestagedetails.Visible = false;
                mainpanel.Visible = false;
                gvCaseStageDtl.DataSource = null;
                gvCaseStageDtl.DataBind();
                txtAdvocate_Creation.Text = string.Empty;
                rbtnHearingUpload.ClearSelection();
                ddlallocationnoCreation.ClearSelection();
                TRAllocationNo_CR.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public void Clear_ALL()
        {
            try
            {
                txtHearingCode.Text = string.Empty; ;

                txtProceedingRemark.Text = string.Empty;
                hdncasehdrseq.Value = string.Empty;
                hdncasestage.Value = string.Empty;
                hdnsubcasestage.Value = string.Empty;
                pGridcasestagedetails.Visible = false;

                gvCaseStageDtl.DataSource = null;
                gvCaseStageDtl.DataBind();
                ddlallocationnoCreation.ClearSelection();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }


        public void ExportDataTableToExcel(DataTable dt, string filename)
        {
            try
            {
                HttpResponse response = HttpContext.Current.Response;
                // first let's clean up the response.object
                response.Clear();
                response.Charset = "";

                int index = filename.IndexOf('.');
                string ext = filename.Substring(index, filename.Length - index);

                if (ext == ".xls")
                {
                    Page.Response.ContentType = "application/vnd.ms-excel";

                }
                else if (ext == ".xlsx")
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                }

                // set the response mime type for excel
                //response.ContentType = "application/vnd.ms-excel";
                response.AddHeader("Content-Disposition", "attachment;filename=\"" + filename + "\"");

                // create a string writer
                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {

                        DataGrid dg = new DataGrid();
                        dg.DataSource = dt;
                        dg.DataBind();
                        htw.WriteBreak();
                        dg.RenderControl(htw);
                        response.Write(sw.ToString());
                        response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public DataTable getColumns(string path)
        {
            // Create new OleDbDataAdapter that is used to build a DataSet
            DataSet objDataset1 = new DataSet();
            try
            {
                String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\";";
                //String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";";

                // Create connection object by using the preceding connection string.
                OleDbConnection objConn = new OleDbConnection(sConnectionString);

                // Open connection with the database.
                objConn.Open();

                // The code to follow uses a SQL SELECT command to display the data from the worksheet.
                DataTable dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                string excelSheetname = dt.Rows[0][2].ToString();
                // Create new OleDbCommand to return data from worksheet.
                OleDbCommand objCmdSelect = new OleDbCommand("SELECT * FROM [" + excelSheetname + "]", objConn);

                // based on the preceding SQL SELECT statement.
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();

                // Pass the Select command to the adapter.
                objAdapter1.SelectCommand = objCmdSelect;

                // Create new DataSet to hold information from the worksheet.
                //DataSet objDataset1 = new DataSet();

                // Fill the DataSet with the information from the worksheet.
                objAdapter1.Fill(objDataset1, "XLData");

                // Clean up objects.
                objConn.Close();
                return objDataset1.Tables[0];
            }
            catch (Exception ex)
            {
                // throw ex;

                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString(); //"File you are trying to upload is not in correct format or corrupted.Save as your file as .xls Format then try to upload.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }

        }

        [System.Runtime.InteropServices.DllImport("iphlpapi.dll", ExactSpelling = true)]
        static extern int SendARP(int DestIP, int SrcIP, byte[] pMacAddr, ref int PhyAddrLen);
        public string GetMacAddress(string IP)
        {
            try
            {
                System.Net.IPAddress ipn = System.Net.IPAddress.Parse(IP);
                const int MacAddressLength = 6;
                int length = MacAddressLength;
                var macBytes = new byte[MacAddressLength];
                SendARP(BitConverter.ToInt32(ipn.GetAddressBytes(), 0), 0, macBytes, ref length);
                PhysicalAddress actual = new PhysicalAddress(macBytes);
                string s = actual.ToString();
                return s.Insert(2, "-").Insert(5, "-").Insert(8, "-").Insert(11, "-").Insert(14, "-");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public void BindAllocHdrSeq(string Advocate_seq)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                dTable = objLAHearingUpdateBulkCreationBAL.GetAllocHdrSeq_DownLoad_LA(Advocate_seq, ref Err);

                ddlAllocHdrSeq.DataTextField = "Alloc_HdrSeq";
                ddlAllocHdrSeq.DataValueField = "Alloc_HdrSeq";
                ddlAllocHdrSeq.DataSource = dTable;
                ddlAllocHdrSeq.DataBind();
                // ddlAllocHdrSeq.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        protected void Get_CaseStageDetails()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                HBO.AllocationHdrSeq = ddlallocationnoCreation.SelectedValue;
                dTable = objLAHearingUpdateBulkCreationBAL.Get_CaseStageDetails(HBO, ref Err);

                if (dTable.Rows.Count > 0)
                {
                    gvCaseStageDtl.DataSource = dTable;
                    gvCaseStageDtl.DataBind();
                    pGridcasestagedetails.Visible = true;

                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Details Not Found.";
                }



            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        protected void DownLoad(string strURL)
        {
            try
            {

                FileInfo fi = new FileInfo(strURL);
                long sz = fi.Length;

                Response.ClearContent();
                Response.ContentType = MimeType(Path.GetExtension(strURL));
                Response.AddHeader("Content-Disposition", string.Format("attachment; filename = {0}", System.IO.Path.GetFileName(strURL)));
                Response.AddHeader("Content-Length", sz.ToString("F0"));
                Response.TransmitFile(strURL);
                Response.End();

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public static string MimeType(string Extension)
        {
            try
            {
                string mime = "application/octetstream";
                if (string.IsNullOrEmpty(Extension))
                    return mime;

                string ext = Extension.ToLower();
                Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
                if (rk != null && rk.GetValue("Content Type") != null)
                    mime = rk.GetValue("Content Type").ToString();
                return mime;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        protected void BindpanelData(string casestagename, string casestageseq, string subcasestageseq, string casestagehdrseq)
        {
            try
            {
                lblcastagename.Text = casestagename;
                hdncasestage.Value = casestageseq;
                hdnsubcasestage.Value = subcasestageseq;
                hdncasehdrseq.Value = casestagehdrseq;
                mainpanel.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public void BindAllocHdrSeqforCreation(string Advocate_seq)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                dTable = objLAHearingUpdateBulkCreationBAL.GetAllocHdrSeq_DownLoad_LA(Advocate_seq, ref Err);

                ddlallocationnoCreation.DataTextField = "Alloc_HdrSeq";
                ddlallocationnoCreation.DataValueField = "Alloc_HdrSeq";
                ddlallocationnoCreation.DataSource = dTable;
                ddlallocationnoCreation.DataBind();
                ddlallocationnoCreation.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindtHearingDate_LA()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                HBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;
                HBO.AllocationHdrSeq = ddlallocationnoCreation.SelectedValue;
                dTable = objLAHearingUpdateBulkCreationBAL.GetHearingDate_LA(HBO, ref Err);
                if (dTable != null)
                {
                    if (dTable.Rows.Count != 0)
                    {
                        txtPreviousHearingDate.Text = Convert.ToString(dTable.Rows[0]["Hearing_Date"]);
                    }

                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }


        #endregion
    }
}