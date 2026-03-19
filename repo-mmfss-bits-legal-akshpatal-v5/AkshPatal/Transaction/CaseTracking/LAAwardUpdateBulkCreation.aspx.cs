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

    public partial class LAAwardUpdateBulkCreation : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        HearingUpdate HBO = new HearingUpdate();
        // Sequence.WebService objsequence = new Sequence.WebService();
        // LA_Sequence2.MMFSL_SEQUENCE objLASeq = new LA_Sequence2.MMFSL_SEQUENCE();
        LAAwardUpdateBulkCreationBAL objLAAwardUpdateBulkCreationBAL = new LAAwardUpdateBulkCreationBAL();
        LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
        CaseRecordings CRO = new CaseRecordings();
        OrderUpdates objOrderUpdatesBO = new OrderUpdates();
        OrderUpdatesBal objOrderUpdatesBal = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ViewState["PreviousPage"] = Request.UrlReferrer;
                if (ViewState["PreviousPage"] == null)
                {
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("Error");
                    //CHANGES - 28-11-2022

                    Response.Redirect("~/Error/ErrorPage.aspx");
                    return;
                }

                MaserEventDefination();
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.Text = "";
                if (!IsPostBack)
                {
                    //rbtnAwardUpload.SelectedValue = "S";
                    //TRAllocationnoCreation.Visible = true;
                    //TRHearingNoCreation.Visible = true;
                    //TRAwardDate.Visible = true;

                    //rbtnAwardDownLoad.SelectedValue = "S";
                    //TRAllocationnoDownload.Visible = true;
                    //TRHearingNoDownLoad.Visible = true;

                    txtAwardDate.Attributes.Add("ReadOnly", "true");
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

        protected void rdbAwardSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdbAwardSelection.SelectedValue == "DL")
                {
                    PnlAwardDownload.Visible = true;
                    PnlHearingUpload.Visible = false;
                    txtAdvocate.Text = string.Empty;
                    rbtnAwardDownLoad.ClearSelection();
                    TRAllocationnoDownload.Visible = false;
                    TRHearingNoDownLoad.Visible = false;
                    ddlAllocationnoDownload.Items.Clear();
                    ddlHearingHdrSeq.Items.Clear();
                    //BindAllocHdrSeqforDownload();
                    //BindHearingHdrSeq();
                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                else
                {
                    PnlAwardDownload.Visible = false;
                    PnlHearingUpload.Visible = true;
                    // BindAllocHdrSeqforCreation();
                    BindHearingHdrSeq_Creation();
                    BindJudgementCategory_LA();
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
            string FileName = string.Empty;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dt = new DataTable();
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            try
            {
                if (txtAdvocate.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Advocate.";

                }
                else if (rbtnAwardDownLoad.SelectedValue == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Single/Multiple.";

                }

                else
                {
                    if (rbtnAwardDownLoad.SelectedValue == "S")
                    {
                        if (ddlAllocationnoDownload.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Allocation No.";
                            return;

                        }
                        else if (ddlHearingHdrSeq.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Hearing No.";
                            return;

                        }
                        else
                        {
                            objOrderUpdatesBO.Type = "S";
                            FileName = ddlHearingHdrSeq.SelectedItem.Text.Trim() + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                        }
                    }
                    else
                    {
                        objOrderUpdatesBO.Type = "M";
                        FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                    }


                    objOrderUpdatesBO.AdvocateSeq = hdn_ArbSeq.Value;
                    objOrderUpdatesBO.AllocationHdrSeq = ddlAllocationnoDownload.SelectedValue;
                    objOrderUpdatesBO.Hearing_Seq = ddlHearingHdrSeq.SelectedValue;

                    dt = objLAAwardUpdateBulkCreationBAL.GetContracts_DownLoad_LA(objOrderUpdatesBO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        HBO.CreatedID = objUserLogin.EntityID;
                        HBO.CreatedIP = objUserLogin.LoginIP;
                        HBO.CreatedMac = GetMacAddress(Request.UserHostAddress);
                        HBO.MenuCode = Convert.ToString(Session["ParentMenuID"]);
                        HBO.FormIDCode = objUserLogin.FormIDCode;
                        HBO.Note = "Award download";
                        HBO.RowCount = dt.Rows.Count.ToString();

                        objLAAwardUpdateBulkCreationBAL.InsertExcelUpDownloadLog(HBO, ref Err);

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

        protected void ddlAllocationnoCreation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindHearingHdrSeq_Creation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void ddlAllocationnoDownload_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindHearingHdrSeq();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void ddlHearingHdrSeqCreation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindAwardDate();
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
                BindAllocHdrSeqforDownload(hdn_ArbSeq.Value);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void rbtnAwardDownLoad_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnAwardDownLoad.SelectedValue == "S")
                {
                    TRAllocationnoDownload.Visible = true;
                    TRHearingNoDownLoad.Visible = true;
                }
                else
                {
                    TRAllocationnoDownload.Visible = false;
                    TRHearingNoDownLoad.Visible = false;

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

        protected void rbtnAwardUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnAwardUpload.SelectedValue == "S")
                {
                    TRAllocationnoCreation.Visible = true;
                    TRHearingNoCreation.Visible = true;
                    TRAwardDate.Visible = true;
                    Clear_SM();

                }
                else
                {
                    TRAllocationnoCreation.Visible = false;
                    TRHearingNoCreation.Visible = false;
                    TRAwardDate.Visible = false;
                    Clear_SM();
                }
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
                if (txtAdvocate_Creation.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Advocate.";

                }
                else if (rbtnAwardUpload.SelectedValue == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Single/Multiple.";

                }
                else
                {
                    if (rbtnAwardUpload.SelectedValue == "S")
                    {
                        if (ddlAllocationnoCreation.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Allocation No.";
                            return;

                        }
                        else if (ddlHearingHdrSeqCreation.SelectedValue == "0")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Please select Hearing No.";
                            return;
                        }

                        else
                        {
                            bool isvalid = true;
                            isvalid = IsValidData();
                            if (isvalid)
                            {
                                Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                                imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });

                                if (FUpOption.HasFile)
                                {

                                    byte[] header;

                                    string fileExt;
                                    fileExt = FUpOption.FileName.Substring(FUpOption.FileName.LastIndexOf('.') + 1).ToUpper();

                                    byte[] tmp = imageHeader[fileExt];
                                    header = new byte[tmp.Length];

                                    FUpOption.FileContent.Read(header, 0, header.Length);

                                    if (CompareArray(tmp, header))
                                    {

                                        String FileExtension = String.Empty;
                                        FileExtension = Path.GetExtension(FUpOption.FileName).ToLower();
                                        if (FileExtension.ToLower() == ".xlsx")
                                        {
                                            objOrderUpdatesBal = new OrderUpdatesBal();
                                            objOrderUpdatesBO.ValidationDT = txtAwardDate.Text;
                                            objOrderUpdatesBO.ValidationVAL = Convert.ToInt32("3");
                                            DataTable dt = objOrderUpdatesBal.GetDayValidity(objOrderUpdatesBO, ref Err);
                                            if (dt.Rows[0][0].ToString() == "True")
                                            {
                                                //DateTime AwardDate = DateTime.ParseExact(txtAwardDate.Text.ToString(), "dd/MM/yyyy", null);// Convert.ToDateTime(txtAwardDate.Text.ToString().Trim());
                                                //if (AwardDate < DateTime.Now)
                                                //{
                                                ProcessExcel(FileExtension);
                                                //}
                                                //else
                                                //{
                                                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                //    lblmsg.Text = "Award Date Cann't be Greater than Todays date..";
                                                //}

                                            }
                                            else
                                            {
                                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                lblmsg.Text = "The date selected In Award Date is less than the configuration settings. Contact application administrator.";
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
                                        lblmsg.Text = "Invalid ." + fileExt + " file.";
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
                        bool isvalid = true;
                        isvalid = IsValidData();
                        if (isvalid)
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
                    }
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = ex.ToString();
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

        public bool IsValidData()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                bool result = true;

                if (txtAwardCode.Text == "")
                {
                    lblmsg.Text = "Please enter Award code";
                    return false;

                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtAwardCode.Text.Trim(), @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                {
                    lblmsg.Text = "Special characters are not allowed for code.";
                    return false;
                }

                if (ddlJudgementCategory.SelectedValue == "0")
                {
                    lblmsg.Text = "Please select Judgement Category.";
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
                string[] Award_ColumnNames = null;
                bool doUpload = false;
                int count = 0;
                string fileName = "LAMP_AWBCR_" + DateTime.Now.ToString("ddMMyyyyhhss");
                string fileExtension = Path.GetExtension(FUpOption.PostedFile.FileName);
                string FileNametodisplay = FUpOption.PostedFile.FileName;
                string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + fileName + fileExtension;
                Session["AwardExcelName"] = fileName + fileExtension;

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    FUpOption.SaveAs(fileLocation);
                }
                //FUpOption.SaveAs(fileLocation);

                if (rbtnAwardUpload.SelectedValue == "S")
                {
                    Award_ColumnNames = new string[] { "contract", "decreadeamount" };
                }
                else
                {
                    Award_ColumnNames = new string[] { "contract", "decreadeamount", "allocation", "hearing", "awarddate" };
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
                        if (rbtnAwardUpload.SelectedValue == "M")
                        {
                            if (count > 5 || count == 0 || count < 5)
                                break;
                            if (dc.ColumnName.Contains("6"))
                                break;
                        }
                        else if (rbtnAwardUpload.SelectedValue == "S")
                        {
                            if (count > 2 || count == 0 || count < 2)
                                break;
                            if (dc.ColumnName.Contains("3"))
                                break;
                        }
                        string str1 = Award_ColumnNames[i];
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
                    objOrderUpdatesBO.AwardQueue_Dtl_Abr = "AWDCR";
                    objOrderUpdatesBO.AwardQueue_Dtl_Seq = "0";
                    objOrderUpdatesBO.AwardQueue_DtlSeq = objOrderUpdatesBO.AwardQueue_Dtl_Abr + objOrderUpdatesBO.AwardQueue_Dtl_Seq;
                    objOrderUpdatesBO.Transaction_Id = "0";
                    objOrderUpdatesBO.Award_UserCd = txtAwardCode.Text.ToString().Trim();
                    objOrderUpdatesBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;
                    objOrderUpdatesBO.AdvocateName = txtAdvocate_Creation.Text.Trim();
                    objOrderUpdatesBO.CreatedType = objUserLogin.EntityType;
                    objOrderUpdatesBO.FormIDCode = objUserLogin.FormIDCode;
                    objOrderUpdatesBO.CreatedBY = objUserLogin.EntityID;
                    objOrderUpdatesBO.CreatedByUname = objUserLogin.EntityName;
                    objOrderUpdatesBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    if (rbtnAwardUpload.SelectedValue == "S")
                    {
                        objOrderUpdatesBO.AllocationHdrSeq = ddlAllocationnoCreation.SelectedValue;
                        objOrderUpdatesBO.Hearing_Seq = ddlHearingHdrSeqCreation.SelectedValue;
                        objOrderUpdatesBO.OrderDate = DateTime.ParseExact(txtAwardDate.Text.ToString(), "dd/MM/yyyy", null);
                        objOrderUpdatesBO.Type = "S";
                    }
                    else
                    {
                        objOrderUpdatesBO.AllocationHdrSeq = "";
                        objOrderUpdatesBO.Hearing_Seq = "";
                        objOrderUpdatesBO.OrderDate = Convert.ToDateTime("01/01/1900");
                        objOrderUpdatesBO.Type = "M";
                    }

                    objOrderUpdatesBO.JudgementCode = ddlJudgementCategory.SelectedValue;
                    objOrderUpdatesBO.JudgementName = ddlJudgementCategory.SelectedItem.Text.ToString();
                    objOrderUpdatesBO.OrderFavorTO = ddlOrderFavouredTo.SelectedValue;
                    objOrderUpdatesBO.ProceedingRemark = txtProceedingRemark.Text.ToString().Trim();
                    objOrderUpdatesBO.Description = txtAwardDescription.Text.Trim();

                    objOrderUpdatesBO.AwardFileName = fileName + fileExtension;
                    objOrderUpdatesBO.AwardFileFullPath = fileLocation;

                    objOrderUpdatesBO.FileType = filetype;
                    objOrderUpdatesBO.Pk_AwardQueue_Dtl_Id = 0;

                    int res = objLAAwardUpdateBulkCreationBAL.InsertAwardQueue_Dtl(objOrderUpdatesBO, ref Err);
                    if (res != 0)
                    {
                        objLAAwardUpdateBulkCreationBAL.InsertComm_HdrLog(objOrderUpdatesBO.Transaction_Id, "5");
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "File uploaded successfully with Hearing code " + txtAwardCode.Text.ToString().Trim(); ;
                    }

                    Clear();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "The file you want to upload is in incorrect format.";
                }
                Impersonate.UndoImpersonation();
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

        public void Clear()
        {
            try
            {
                txtAdvocate_Creation.Text = string.Empty;
                rbtnAwardUpload.ClearSelection();
                ddlAllocationnoCreation.Items.Clear();
                ddlHearingHdrSeqCreation.Items.Clear();
                txtAwardCode.Text = string.Empty; ;
                txtAwardDate.Text = "DD/MM/YYYY";
                ddlJudgementCategory.ClearSelection();
                ddlOrderFavouredTo.ClearSelection();
                txtAwardDescription.Text = string.Empty;
                txtProceedingRemark.Text = string.Empty;
                TRAllocationnoCreation.Visible = false;
                TRHearingNoCreation.Visible = false;
                TRAwardDate.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        public void Clear_SM()
        {
            try
            {
                txtAwardCode.Text = string.Empty; ;
                txtAwardDate.Text = "DD/MM/YYYY";
                ddlJudgementCategory.ClearSelection();
                ddlOrderFavouredTo.ClearSelection();
                txtAwardDescription.Text = string.Empty;
                txtProceedingRemark.Text = string.Empty;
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

        public void BindHearingHdrSeq()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                objOrderUpdatesBO.AllocationHdrSeq = ddlAllocationnoDownload.SelectedValue;
                dTable = objLAAwardUpdateBulkCreationBAL.GetHearingHdrSeq_LA(objOrderUpdatesBO, ref Err);

                ddlHearingHdrSeq.DataTextField = "Hearing_HdrSeq";
                ddlHearingHdrSeq.DataValueField = "Hearing_HdrSeq";
                ddlHearingHdrSeq.DataSource = dTable;
                ddlHearingHdrSeq.DataBind();
                ddlHearingHdrSeq.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindHearingHdrSeq_Creation()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            objOrderUpdatesBO.AllocationHdrSeq = ddlAllocationnoCreation.SelectedValue;
            try
            {
                dTable = objLAAwardUpdateBulkCreationBAL.GetHearingHdrSeq_LA(objOrderUpdatesBO, ref Err);

                ddlHearingHdrSeqCreation.DataTextField = "Hearing_HdrSeq";
                ddlHearingHdrSeqCreation.DataValueField = "Hearing_HdrSeq";
                ddlHearingHdrSeqCreation.DataSource = dTable;
                ddlHearingHdrSeqCreation.DataBind();
                ddlHearingHdrSeqCreation.Items.Insert(0, new ListItem("--Select--", "0"));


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
            //string Err = string.Empty;
            //DataTable dTable = new DataTable();
            //try
            //{
            //    HBO.AllocationHdrSeq = ddlallocationnoCreation.SelectedValue;
            //    dTable = objLAHearingUpdateBulkCreationBAL.Get_CaseStageDetails(HBO, ref  Err);

            //    if (dTable.Rows.Count > 0)
            //    {
            //        gvCaseStageDtl.DataSource = dTable;
            //        gvCaseStageDtl.DataBind();
            //        pGridcasestagedetails.Visible = true;

            //    }
            //    else
            //    {
            //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            //        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Details Not Found.";
            //    }



            //}
            //catch (Exception ee)
            //{
            //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            //    ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            //}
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

        public void BindAllocHdrSeqforCreation(string Advocate_seq)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                objOrderUpdatesBO.AdvocateSeq = Advocate_seq;
                dTable = objLAAwardUpdateBulkCreationBAL.GetAllocHdrSeq_Award_LA(objOrderUpdatesBO, ref Err);

                ddlAllocationnoCreation.DataTextField = "Alloc_HdrSeq";
                ddlAllocationnoCreation.DataValueField = "Alloc_HdrSeq";
                ddlAllocationnoCreation.DataSource = dTable;
                ddlAllocationnoCreation.DataBind();
                ddlAllocationnoCreation.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindJudgementCategory_LA()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                dTable = objLAAwardUpdateBulkCreationBAL.GetJudgementCategory_LA(ref Err);

                ddlJudgementCategory.DataTextField = "JugementName";
                ddlJudgementCategory.DataValueField = "JudgementCode";
                ddlJudgementCategory.DataSource = dTable;
                ddlJudgementCategory.DataBind();
                ddlJudgementCategory.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindAllocHdrSeqforDownload(string Advocate_Seq)
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                objOrderUpdatesBO.AdvocateSeq = Advocate_Seq;
                dTable = objLAAwardUpdateBulkCreationBAL.GetAllocHdrSeq_Award_LA(objOrderUpdatesBO, ref Err);

                ddlAllocationnoDownload.DataTextField = "Alloc_HdrSeq";
                ddlAllocationnoDownload.DataValueField = "Alloc_HdrSeq";
                ddlAllocationnoDownload.DataSource = dTable;
                ddlAllocationnoDownload.DataBind();
                ddlAllocationnoDownload.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindAwardDate()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            try
            {
                objOrderUpdatesBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;
                objOrderUpdatesBO.AllocationHdrSeq = ddlAllocationnoCreation.SelectedValue;
                objOrderUpdatesBO.Hearing_Seq = ddlHearingHdrSeqCreation.SelectedItem.Value;
                dTable = objLAAwardUpdateBulkCreationBAL.GetAwardDate_LA(objOrderUpdatesBO, ref Err);
                if (dTable != null)
                {
                    if (dTable.Rows.Count != 0)
                    {
                        txtAwardDate.Text = Convert.ToString(dTable.Rows[0]["Hearing_Date"]);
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