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
using OfficeOpenXml;
using System.IO.Compression;
using System.Data.OleDb;
using Ionic.Zip;
using DataAccessLayer;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LANewCaseStageBulkCreation : System.Web.UI.Page
    {

        LANewCaseStageBulkCreationBAL objBAL = new LANewCaseStageBulkCreationBAL();
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        HearingUpdate HBO = new HearingUpdate();
        Sequence.WebService objsequence = new Sequence.WebService();
        LA_Sequence2.MMFSL_SEQUENCESoapClient objLASeq = new LA_Sequence2.MMFSL_SEQUENCESoapClient();
        LAHearingUpdateBulkCreationBAL objLAHearingUpdateBulkCreationBAL = new LAHearingUpdateBulkCreationBAL();
        ExportToExcel objExportToExcel = new ExportToExcel();
        DMS_Upload.WebServiceSoapClient objUpload = new DMS_Upload.WebServiceSoapClient();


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

                Label13.Visible = false;
                MaserEventDefination();
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.Text = "";
                if (!IsPostBack)
                {
                    //rdbAllocation_Upld.SelectedValue = "S";
                    //trSingle_Upld.Visible = true;
                    //trCaseStage.Visible = true;
                    //trSubCaseStageDDl.Visible = true;

                    //rdbAllocation.SelectedValue = "S";
                    //trSingle.Visible = true;

                    txtCaseStage.Attributes.Add("ReadOnly", "ReadOnly");
                    SetMenuBarButtons(false, false, true, true, false, false, false);
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #region Events

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dt = new DataTable();
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            try
            {
                if (string.IsNullOrEmpty(txtArbitratorCode.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Arbitrator.";
                    rdbAllocation.ClearSelection();
                }
            }
            catch (Exception ex)
            { ExceptionLog.LogException(ex, ex.Source); }
            try
            {
                if (string.IsNullOrEmpty(txtArbitratorCode.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Arbitrator.";
                }
                else
                {
                    if (rdbAllocation.SelectedValue == "S")
                    {
                        if (ddlAllocHdrSeq.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Allocation No.";
                        }
                        else
                        {
                            string FileName = ddlAllocHdrSeq.SelectedItem.Value.Trim() + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                            HBO.AllocationHdrSeq = ddlAllocHdrSeq.SelectedItem.Value;
                            dt = objBAL.GetContracts(HBO, ref Err);
                            if (dt.Rows.Count > 0)
                            {
                                HBO.CreatedID = objUserLogin.EntityID;
                                HBO.CreatedIP = objUserLogin.LoginIP;
                                HBO.CreatedMac = GetMacAddress(Request.UserHostAddress);
                                HBO.MenuCode = Convert.ToString(Session["ParentMenuID"]);
                                HBO.FormIDCode = objUserLogin.FormIDCode;
                                HBO.Note = "CaseStage download";
                                HBO.RowCount = dt.Rows.Count.ToString();

                                objLAHearingUpdateBulkCreationBAL.InsertExcelUpDownloadLog(HBO, ref Err);
                                ExportToExcel.DataTableToExcel(dt, FileName, "Sheet1", Page.Response);
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                lblmsg.Text = "Records not found.";
                            }
                        }
                    }
                    else if (rdbAllocation.SelectedValue == "M")
                    {
                        string FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                        HBO.AdvocateSeq = hdn_ArbSeq.Value;
                        dt = objBAL.GetContractsAllocated(HBO, ref Err);
                        if (dt.Rows.Count > 0)
                        {
                            HBO.CreatedID = objUserLogin.EntityID;
                            HBO.CreatedIP = objUserLogin.LoginIP;
                            HBO.CreatedMac = GetMacAddress(Request.UserHostAddress);
                            HBO.MenuCode = Convert.ToString(Session["ParentMenuID"]);
                            HBO.FormIDCode = objUserLogin.FormIDCode;
                            HBO.Note = "CaseStage download";
                            HBO.RowCount = dt.Rows.Count.ToString();

                            objLAHearingUpdateBulkCreationBAL.InsertExcelUpDownloadLog(HBO, ref Err);
                            ExportToExcel.DataTableToExcel(dt, FileName, "Sheet1", Page.Response);
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Records not found.";
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Please select Arbitration Type." + txtCaseStageCode.Text.ToString().Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                lblmsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void rdbCaseStageSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdbCaseStageSelection.SelectedValue == "DL")
                {
                    PnlCaseStageDownload.Visible = true;
                    PnlCaseStageUpload.Visible = false;
                    //BindAllocHdrSeq();

                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                else
                {
                    PnlCaseStageDownload.Visible = false;
                    PnlCaseStageUpload.Visible = true;
                    //BindAllocHdrSeqUpload();
                    Clear();
                    SetMenuBarButtons(false, false, true, false, false, false, false);
                    Multiple();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        //protected void ddlAllocHdrSeq_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindCaseNo(ddlAllocHdrSeq.SelectedValue);
        //}

        //protected void ddlAllocHdrSeqUpload_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindCaseNoUpload(ddlAllocHdrSeqUpload.SelectedValue);
        //}

        protected void ddlCaseTranSeqUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BindCaseStage(ddlCaseTranSeqUpload.SelectedValue);
        }

        //protected void ddlCaseStage_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindSubCaseStage(ddlCaseStage.SelectedValue);
        //}

        protected void txtCaseStage_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BindSubCaseStage(hdn_Code.Value);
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
            try
            {

                if (string.IsNullOrEmpty(txtArbitratorCode_Upld.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Arbitrator.";
                    rdbAllocation_Upld.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                /*
                string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);
                */
                Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });


                bool isvalid = true;
                isvalid = IsValidData();
                if (isvalid)
                {
                    foreach (GridViewRow gvr in gvControl.Rows)
                    {
                        if (((Label)gvr.FindControl("lblMan")).Visible == true)
                        {
                            if (!((FileUpload)gvr.FindControl("gvFUpOption")).HasFile)
                            {
                                isvalid = false;
                                string name = ((Label)gvr.FindControl("lblDocument")).Text;
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                lblmsg.Text = "Please select " + name + " file.";
                                break;
                            }
                        }
                    }
                    if (isvalid)
                    {
                        byte[] header;

                        string fileExt;
                        fileExt = FUpOption.FileName.Substring(FUpOption.FileName.LastIndexOf('.') + 1).ToUpper();

                        byte[] tmp = imageHeader[fileExt];
                        header = new byte[tmp.Length];

                        FUpOption.FileContent.Read(header, 0, header.Length);

                        if (CompareArray(tmp, header))
                        {


                            if (FUpOption.HasFile)
                            {
                                int valid = 0;
                                String FileExtension = String.Empty;
                                FileExtension = Path.GetExtension(FUpOption.FileName).ToLower();

                                if (FileExtension.ToLower() == ".xlsx")
                                {

                                    HBO.FileType = "xlsx";
                                    foreach (GridViewRow gvr in gvControl.Rows)
                                    {
                                        string FileExtension_1 = string.Empty;

                                        if (((Label)gvr.FindControl("lblType")).Text == "B")
                                        {
                                            if (((FileUpload)gvr.FindControl("gvFUpOption")).HasFile)
                                            {
                                                FileExtension_1 = Path.GetExtension(((FileUpload)gvr.FindControl("gvFUpOption")).FileName).ToLower();
                                                string name = ((Label)gvr.FindControl("lblDocument")).Text;
                                                if (FileExtension_1.ToLower() == ".zip")
                                                {
                                                    FileUpload fileup = (FileUpload)gvr.FindControl("gvFUpOption");
                                                    string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + name + FileExtension_1;
                                                    //Session["CaseStageExcelName"] = fileName + fileExtension;

                                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                                    {
                                                        fileup.SaveAs(fileLocation);
                                                    }
                                                    //fileup.SaveAs(fileLocation);
                                                    string names = fileLocation;
                                                    ZipFile fileToExtract = ZipFile.Read(names);

                                                    foreach (var entry in fileToExtract)
                                                    {
                                                        if (entry.IsDirectory)
                                                        {
                                                            valid = 0;
                                                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                            lblmsg.Text = "Please Upload Valid Zip File.";
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            valid = 1;
                                                            break;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    valid = 0;
                                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                    lblmsg.Text = "Please select .zip file";
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (((FileUpload)gvr.FindControl("gvFUpOption")).HasFile)
                                            {
                                                FileExtension_1 = Path.GetExtension(((FileUpload)gvr.FindControl("gvFUpOption")).FileName).ToLower();
                                                if (FileExtension_1.ToLower() == ".xlsx")
                                                {
                                                    valid = 1;
                                                }
                                                else
                                                {
                                                    valid = 0;
                                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                    lblmsg.Text = "Please select .xlsx file.";
                                                }
                                            }
                                        }
                                    }

                                }

                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    lblmsg.Text = "Invalid ." + fileExt + " file.";
                                }

                                if (valid == 1)
                                {
                                    Process();
                                }

                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                lblmsg.Text = "Please select Case stage .xlsx file.";
                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select file.";
                        }


                    }
                }
                //Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }



        private bool CompareArray(byte[] a1, byte[] a2)
        {
            if (a1.Length != a2.Length)
                return false;

            for (int i = 0; i < a1.Length; i++)
            {
                if (a1[i] != a2[i])
                    return false;
            }

            return true;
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

        protected void Process()
        {
            try
            {
                //string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                //string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                //string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                //Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                objUserLogin = (UserLogin)Session["objUserLogin"];
                DataTable dt = new DataTable();
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                string Err = string.Empty;

                string fileName = "CaseStage_" + DateTime.Now.ToString("ddMMyyyyhhss");
                string fileExtension = Path.GetExtension(FUpOption.PostedFile.FileName);
                string FileNametodisplay = FUpOption.PostedFile.FileName;
                string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + fileName + fileExtension;
                Session["CaseStageExcelName"] = fileName + fileExtension;

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    FUpOption.SaveAs(fileLocation);
                }
                //FUpOption.SaveAs(fileLocation);

                string[] CaseStage_Multiple_columnNames = null;

                if (rdbAllocation_Upld.SelectedValue == "S")
                {
                    CaseStage_Multiple_columnNames = new string[] { "contract" };
                }
                else if (rdbAllocation_Upld.SelectedValue == "M")
                {
                    //CaseStage_Multiple_columnNames = new string[] { "contract", "allocation", "casestage", "subcasestage" };
                    CaseStage_Multiple_columnNames = new string[] { "contract", "allocation", "usercode" };
                }
                bool doUpload = false;
                int count = 0;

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
                        if (rdbAllocation_Upld.SelectedValue == "M")
                        {
                            if (count > 3 || count == 0 || count < 3)
                                break;
                            if (dc.ColumnName.Contains("4"))
                                break;
                        }
                        else if (rdbAllocation_Upld.SelectedValue == "S")
                        {
                            if (count > 1 || count == 0)
                                break;
                            if (dc.ColumnName.Contains("2"))
                                break;
                        }
                        string str1 = CaseStage_Multiple_columnNames[i];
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
               // if (1==1)
                {
                    DataTable dtFileupload = new DataTable();
                    HBO.AdvocateSeq = hdn_ArbSeq_Upld.Value;
                    HBO.AdvocateName = txtArbitratorCode_Upld.Text.Trim();
                    HBO.CaseStageQueue_Dtl_Abr = "CSBCR";
                    HBO.CaseStageQueue_Dtl_Seq = objLASeq.GET_LGL_CASESTAGE_QUEUE_SEQ();
                    HBO.CaseStageQueue_DtlSeq = HBO.CaseStageQueue_Dtl_Abr + HBO.CaseStageQueue_Dtl_Seq;
                    HBO.Transaction_Id = objLASeq.GET_LGL_CASESTAGE_TRAN_ID_SEQ();
                    string date = DateTime.Now.ToString("dd/MM/yyyy");
                    date = date.Replace("/", "");
                    HBO.CaseStage_UserCd = date + "_" + txtCaseStageCode.Text.ToString().Trim();
                    HBO.CaseStage_Desc = txtProceedingRemark.Text.ToString().Trim();
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedBy = objUserLogin.EntityID;
                    HBO.CreatedByUName = objUserLogin.EntityName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);

                    HBO.CaseStageFileName = fileName + fileExtension;
                    HBO.CaseStageFileFullPath = fileLocation;

                    DataTable dt_Adv = objBAL.Get_Adv_Dtl(HBO, ref Err);
                    if (dt_Adv != null && dt_Adv.Rows.Count > 0)
                    {
                        HBO.GL_Code = Convert.ToString(dt_Adv.Rows[0]["GLCode"]);
                        HBO.Sub_GL_Code = Convert.ToString(dt_Adv.Rows[0]["SubGLCode"]);
                    }

                    dtFileupload = Insert_Document(HBO);
                    HBO.Pk_Stage_Doc_ID = 0;
                    if (rdbAllocation_Upld.SelectedValue == "S")
                    {
                        HBO.CaseStageName = txtCaseStage.Text.Trim();
                        HBO.AllocationHdrSeq = ddlAllocHdrSeqUpload.SelectedValue;

                        dt = objBAL.Get_CaseTran_Dtl(HBO, ref Err);
                        if (dt != null)
                            if (dt.Rows.Count > 0)
                            {
                                HBO.CaseTransaction_seq = Convert.ToString(dt.Rows[0]["f_Casetran_HdrSeq"]);
                                HBO.BatchHdr_Seq = Convert.ToString(dt.Rows[0]["f_Batch_HdrSeq"]);
                            }
                        HBO.CaseStage_Sequence = hdn_Code.Value;
                        HBO.SubCaseStage_Sequence = ddlSubCaseStage.SelectedValue;

                        int res = objBAL.InsertCaseStageQueue_Dtl(HBO, dtFileupload, ref Err);
                        if (res != 0)
                        {
                            Insert_CommHdr_Log(HBO.Transaction_Id, "3");
                            //btnUpload.Enabled = false;
                            //lblUploadMessage.Text = fileName + " File uploaded successfully.";
                            //lblUploadMessage.Visible = true;
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "File uploaded successfully with CaseStage code " + txtCaseStageCode.Text.ToString().Trim();
                            Clear();
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Error while saving case stage";
                        }
                    }
                    else if (rdbAllocation_Upld.SelectedValue == "M")
                    {
                        HBO.Transaction_Id = objLASeq.GET_LGL_CASESTAGE_TRAN_ID_SEQ();
                        HBO.CaseStage_UserCd = date + "_" + txtCaseStageCode.Text.ToString().Trim();
                        HBO.CaseStage_Desc = txtProceedingRemark.Text.ToString().Trim();

                        HBO.CaseStageFileName = fileName + fileExtension;
                        HBO.CaseStageFileFullPath = fileLocation;

                        string[] DMS_Result = new string[2];
                        string UserName = ConfigurationManager.AppSettings["DMS_USERNAME"].ToString();
                        string DocumentType = "CASE_STAGE_UPLOAD";
                        DMS_Result = objUpload.CASE_STAGE_UPLOAD(UserName, DocumentType, HBO.AdvocateSeq, HBO.Sub_GL_Code, HBO.CaseStage_UserCd, fileExtension, HBO.CaseStageFileFullPath);
                        if (DMS_Result.Count() == 2)
                        {
                            string DMS_Res = DMS_Result[0].ToString();
                            string DMS_Rem = DMS_Result[1].ToString();
                            HBO.DMS_Status = DMS_Res;
                            HBO.DMS_UNQ_ID = DMS_Rem;
                            HBO.DMS_Remarks = DMS_Rem;
                        }
                        else
                        {
                            HBO.DMS_Status = string.Empty;
                            HBO.DMS_UNQ_ID = string.Empty;
                            HBO.DMS_Remarks = string.Empty;
                        }
                        int res = objBAL.InsertCaseStageQueue_Dtl_Multi_Allocation(HBO, dtFileupload, ref Err);
                        if (res != 0)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "File uploaded successfully with CaseStage code " + txtCaseStageCode.Text.ToString().Trim();
                            Clear();
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Please select Arbitration Type." + txtCaseStageCode.Text.ToString().Trim();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Case Stage SFile format not valid.";
                }

                //Impersonate.UndoImpersonation();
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
                txtCaseStageCode.Text = "";
                ddlAllocHdrSeqUpload.ClearSelection();
                txtCaseStage.Text = string.Empty;
                hdn_Code.Value = string.Empty;
                ddlSubCaseStage.ClearSelection();
                txtProceedingRemark.Text = string.Empty;
                ddlSubCaseStage.Items.Clear();
                ddlSubCaseStage.Items.Insert(0, new ListItem("Please Select", "0"));
                rdbAllocation_Upld.ClearSelection();
                txtArbitratorCode_Upld.Text = string.Empty;
                hdn_ArbSeq_Upld.Value = string.Empty;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public bool IsValidData()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                bool result = true;
                string res = string.Empty;
                DataTable dt = new DataTable();
                string date = DateTime.Now.ToString("dd/MM/yyyy");
                date = date.Replace("/", "");
                string UserCode = date + "_" + txtCaseStageCode.Text.Trim();
                dt = objBAL.CaseStageCodeExist(UserCode, ref Err);
                if (dt != null)
                    if (dt.Rows.Count > 0)
                    {
                        res = dt.Rows[0]["Exist"].ToString();
                        if (res == "1")
                        {
                            lblmsg.Text = "CaseStage code already exist.";
                            return false;
                        }
                    }

                if (string.IsNullOrEmpty(txtCaseStageCode.Text))
                {
                    lblmsg.Text = "Please enter Case Stage code";
                    return false;
                }
                //if (string.IsNullOrEmpty(rdbAllocation_Upld.SelectedValue))
                //{
                //    lblmsg.Text = "Please select Type";
                //    return false;
                //}
                if (rdbAllocation_Upld.SelectedValue == "S")
                {
                    if (ddlAllocHdrSeqUpload.SelectedValue == "0")
                    {
                        lblmsg.Text = "Please select Allocation No";
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtCaseStage.Text))
                    {
                        lblmsg.Text = "Please select Case Stage";
                        return false;
                    }
                    if (ddlSubCaseStage.SelectedValue == "0")
                    {
                        lblmsg.Text = "Please select Sub Case Stage ";
                        return false;
                    }
                }
                if (txtProceedingRemark.Text == "")
                {
                    lblmsg.Text = "Please enter Remark";
                    return false;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtCaseStageCode.Text.Trim(), @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                {
                    lblmsg.Text = "Special characters are not allowed for code.";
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

        public void BindAllocHdrSeq(HearingUpdate HBO)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                ddlAllocHdrSeq.Items.Clear();
                dTable = objBAL.GetAllocHdrSeq(HBO, ref Err);
                ddlAllocHdrSeq.DataTextField = "Alloc_HdrSeq";
                ddlAllocHdrSeq.DataValueField = "Alloc_HdrSeq";
                ddlAllocHdrSeq.DataSource = dTable;
                ddlAllocHdrSeq.DataBind();
                ddlAllocHdrSeq.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindAllocHdrSeqUpload(HearingUpdate HBO)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                ddlAllocHdrSeqUpload.Items.Clear();
                dTable = objBAL.GetAllocHdrSeq(HBO, ref Err);

                ddlAllocHdrSeqUpload.DataTextField = "Alloc_HdrSeq";
                ddlAllocHdrSeqUpload.DataValueField = "Alloc_HdrSeq";

                ddlAllocHdrSeqUpload.DataSource = dTable;
                ddlAllocHdrSeqUpload.DataBind();
                ddlAllocHdrSeqUpload.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        //public void BindCaseNo(string AllocHdrSeq)
        //{
        //    string Err = string.Empty;
        //    DataTable dTable = new DataTable();

        //    try
        //    {
        //        ddlCaseTranSeq.Items.Clear();

        //        HBO.AllocationHdrSeq = AllocHdrSeq;
        //        dTable = objBAL.GetCaseSeq_DL_Hearing_LA(HBO, ref  Err);

        //        ddlCaseTranSeq.DataTextField = "f_SysCase_Seq";
        //        ddlCaseTranSeq.DataValueField = "f_SysCase_Seq";

        //        ddlCaseTranSeq.DataSource = dTable;
        //        ddlCaseTranSeq.DataBind();
        //        ddlCaseTranSeq.Items.Insert(0, new ListItem("Please Select", "0"));
        //    }
        //    catch (Exception ee)
        //    {
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //}

        //public void BindCaseNoUpload(string AllocHdrSeq)
        //{
        //    string Err = string.Empty;
        //    DataTable dTable = new DataTable();

        //    try
        //    {
        //        ddlCaseTranSeqUpload.Items.Clear();

        //        HBO.AllocationHdrSeq = AllocHdrSeq;
        //        dTable = objBAL.GetCaseSeq_DL_Hearing_LA(HBO, ref  Err);

        //        ddlCaseTranSeqUpload.DataTextField = "f_SysCase_Seq";
        //        ddlCaseTranSeqUpload.DataValueField = "f_SysCase_Seq";

        //        ddlCaseTranSeqUpload.DataSource = dTable;
        //        ddlCaseTranSeqUpload.DataBind();
        //        ddlCaseTranSeqUpload.Items.Insert(0, new ListItem("Please Select", "0"));

        //    }
        //    catch (Exception ee)
        //    {
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //}

        //private void BindCaseStage(string CaseTransaction_seq)
        //{
        //    string Err = string.Empty;
        //    DataTable dTable = new DataTable();
        //    ddlCaseStage.ClearSelection();
        //    try
        //    {
        //        ddlCaseStage.Items.Clear();

        //        HBO.CaseTransaction_seq = CaseTransaction_seq;
        //        dTable = objBAL.GetCaseStage_LA(HBO, ref  Err);

        //        ddlCaseStage.DataTextField = "NAme";
        //        ddlCaseStage.DataValueField = "Code1";

        //        ddlCaseStage.DataSource = dTable;
        //        ddlCaseStage.DataBind();
        //        ddlCaseStage.Items.Insert(0, new ListItem("Please Select", "0"));

        //    }
        //    catch (Exception ee)
        //    {
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }

        //}

        private void BindSubCaseStage(string CaseStage_seq)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            ddlSubCaseStage.ClearSelection();
            try
            {
                ddlSubCaseStage.Items.Clear();
                ddlSubCaseStage.Items.Insert(0, new ListItem("Please Select", "0"));
                HBO.CaseStage_Sequence = CaseStage_seq;
                dTable = objBAL.Get_SubCaseStage_LA(HBO, ref Err);

                ddlSubCaseStage.DataTextField = "NAME";
                ddlSubCaseStage.DataValueField = "CODE";

                ddlSubCaseStage.DataSource = dTable;
                ddlSubCaseStage.DataBind();
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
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

        #endregion

        protected void rdbAllocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtArbitratorCode.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Arbitrator.";
                    rdbAllocation.ClearSelection();
                }
                else
                {
                    if (rdbAllocation.SelectedValue == "S")
                    {
                        HearingUpdate HBO = new HearingUpdate();
                        HBO.AdvocateSeq = hdn_ArbSeq.Value;
                        BindAllocHdrSeq(HBO);
                        trSingle.Visible = true;

                    }
                    if (rdbAllocation.SelectedValue == "M")
                    {
                        trSingle.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void rdbAllocation_Upld_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objBAL = new LANewCaseStageBulkCreationBAL();
                DataTable dt = new DataTable();
                if (string.IsNullOrEmpty(txtArbitratorCode_Upld.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Arbitrator.";
                    rdbAllocation_Upld.ClearSelection();
                }
                else
                {
                    if (rdbAllocation_Upld.SelectedValue == "S")
                    {
                        HearingUpdate HBO = new HearingUpdate();
                        HBO.AdvocateSeq = hdn_ArbSeq_Upld.Value;
                        BindAllocHdrSeqUpload(HBO);
                        trSingle_Upld.Visible = true;
                        trCaseStage.Visible = true;
                        trSubCaseStageDDl.Visible = true;

                        dt = objBAL.GetDocument_Config("S", ref Err);
                    }
                    if (rdbAllocation_Upld.SelectedValue == "M")
                    {
                        trSingle_Upld.Visible = false;
                        trCaseStage.Visible = false;
                        trSubCaseStageDDl.Visible = false;

                        dt = objBAL.GetDocument_Config("M", ref Err);
                    }
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            gvControl.DataSource = dt;
                            gvControl.DataBind();
                            gvControl.GridLines = GridLines.None;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public void Multiple()
        {
            try
            {
                objBAL = new LANewCaseStageBulkCreationBAL();
                DataTable dt = new DataTable();
                rdbAllocation_Upld.SelectedValue = "M";
                if (rdbAllocation_Upld.SelectedValue == "M")
                {
                    trSingle_Upld.Visible = false;
                    trCaseStage.Visible = false;
                    trSubCaseStageDDl.Visible = false;

                    dt = objBAL.GetDocument_Config("M", ref Err);
                }
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        gvControl.DataSource = dt;
                        gvControl.DataBind();
                        gvControl.GridLines = GridLines.None;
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
                String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 12.0 XML;HDR=No;IMEX=1\";";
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        bool ValidateControls(GridViewRow gvr)
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                lblmsg.Text = string.Empty;

                bool isValidate = true;

                if (((Label)gvr.FindControl("lblMan")).Visible == true)
                {
                    isValidate = false;
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = string.Empty;
                }
                return isValidate;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

        }

        protected void gvControl_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblMandatory = (Label)e.Row.FindControl("lblMandatory");
                    Label lblMan = (Label)e.Row.FindControl("lblMan");
                    Label lblType = (Label)e.Row.FindControl("lblType");
                    Label lblTypeofFile = (Label)e.Row.FindControl("lblTypeofFile");

                    if (lblMandatory.Text == "Y")
                    {
                        lblMan.Visible = true;
                    }
                    else
                    {
                        lblMan.Visible = false;
                    }
                    if (lblType.Text == "B")
                    {
                        lblTypeofFile.Visible = true;
                        lblTypeofFile.Text = ".zip";
                    }
                    else
                    {
                        lblTypeofFile.Visible = true;
                        lblTypeofFile.Text = ".xlxs";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public DataTable Insert_Document(HearingUpdate HBO)
        {

            //string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            //string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            //string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            //Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataSet dsfileupload = new DataSet();
            DataTable dt_fileupload = new DataTable();


            dt_fileupload.Columns.Add("Stage_Doc_Abr", typeof(String));
            dt_fileupload.Columns.Add("Stage_Doc_Seq", typeof(String));
            dt_fileupload.Columns.Add("Stage_DocSeq", typeof(String));
            dt_fileupload.Columns.Add("Doc_Config_ID", typeof(String));
            dt_fileupload.Columns.Add("DocumentName", typeof(String));
            dt_fileupload.Columns.Add("TypeOfDoc", typeof(String));
            dt_fileupload.Columns.Add("FileName", typeof(String));
            dt_fileupload.Columns.Add("FilePathName", typeof(String));
            dt_fileupload.Columns.Add("DMS_Status", typeof(String));
            dt_fileupload.Columns.Add("DMS_UNQ_ID", typeof(String));
            dt_fileupload.Columns.Add("DMS_Remarks", typeof(String));

            DataRow dr = null;

            try
            {
                foreach (GridViewRow gvr in gvControl.Rows)
                {

                    if (((FileUpload)gvr.FindControl("gvFUpOption")).HasFile)
                    {
                        string Doc_Seq = objLASeq.GET_LA_SOURCE_MST_SEQ();
                        string DocSeq = "LGLSDQ" + Doc_Seq;

                        Label lblDoc_Config_ID = (Label)gvr.FindControl("lblDoc_Config_ID");
                        Label lbldocumentname = (Label)gvr.FindControl("lblDocument");
                        Label lblType = (Label)gvr.FindControl("lblType");

                        FileUpload FUpOption = (FileUpload)gvr.FindControl("gvFUpOption");
                        string fileName = lbldocumentname.Text + "_" + DateTime.Now.ToString("ddMMyyyyhhss");
                        string fileExtension = Path.GetExtension(FUpOption.PostedFile.FileName);
                        string FileNametodisplay = FUpOption.PostedFile.FileName;
                        string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + fileName + fileExtension;
                        //Session["CaseStageExcelName"] = fileName + fileExtension;

                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            FUpOption.SaveAs(fileLocation);
                        }
                        //FUpOption.SaveAs(fileLocation);

                        dr = dt_fileupload.NewRow();
                        dr[0] = "LGLSDQ";
                        dr[1] = Doc_Seq;
                        dr[2] = DocSeq;
                        dr[3] = lblDoc_Config_ID.Text.ToString().Trim();
                        dr[4] = lbldocumentname.Text.ToString().Trim();
                        dr[5] = lblType.Text.ToString().Trim();
                        dr[6] = fileName + fileExtension;
                        dr[7] = fileLocation;

                        string[] DMS_Result = new string[2];
                        string UserName = ConfigurationManager.AppSettings["DMS_USERNAME"].ToString();
                        string DocumentType = "CASE_STAGE_UPLOAD";
                        DMS_Result = objUpload.CASE_STAGE_UPLOAD(UserName, DocumentType, HBO.AdvocateSeq, HBO.Sub_GL_Code, HBO.CaseStage_UserCd, fileExtension, fileLocation);
                        if (DMS_Result.Count() == 2)
                        {
                            string DMS_Res = DMS_Result[0].ToString();
                            string DMS_Rem = DMS_Result[1].ToString();
                            string DMS_Status = DMS_Res;
                            string DMS_UNQ_ID = DMS_Rem;
                            string DMS_Remarks = DMS_Rem;
                            dr[8] = DMS_Status;
                            dr[9] = DMS_UNQ_ID;
                            dr[10] = DMS_Remarks;
                        }
                        else
                        {
                            dr[8] = string.Empty;
                            dr[9] = string.Empty;
                            dr[10] = string.Empty;
                        }

                        dt_fileupload.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

            // Impersonate.UndoImpersonation();
            return dt_fileupload;
        }

        public void Insert_CommHdr_Log(string TransactionId, string Type)
        {
            try
            {
                objBAL.InsertComm_HdrLog(TransactionId, Type);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void txtArbitratorCode_Upld_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DisplayInfoInHTML_DAL DH = new DisplayInfoInHTML_DAL();

                string Table = DH.DisplayInfoInHTML("101_LAMP_STAGE_CODES", "class=CSSTableGenerator", " class=RowHeader", hdn_ArbSeq_Upld.Value);

                lbldetailTable.Text = Table;
                Label13.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}