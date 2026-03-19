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
using System.Data.SqlClient;
using DataAccessLayer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class HearingUpdateBulkCreation : System.Web.UI.Page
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
                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                if (rdbHearingSelection.SelectedValue == "UP")
                {
                    PnlHearingDownload.Visible = false;
                    PnlHearingUpload.Visible = true;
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
                    lblmsg.Text = "Please select Arbitrator.";
                }
                else
                {
                    HBO.CaseType = "M";
                    FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");

                    HBO.AdvocateSeq = hdn_ArbSeq.Value;

                    dt = objLAHearingUpdateBulkCreationBAL.DownloadContractsForHearing(HBO, ref Err);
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
            string Err = string.Empty;
            DataTable dt_BulkData = new DataTable();
            try
            {
                string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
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

                        string ContentType = System.IO.Path.GetExtension(FUpOption.FileName);
                        string filename = Path.GetFileNameWithoutExtension(FUpOption.FileName) + DateTime.Now.Ticks + ContentType;

                        if (ContentType.ToLower() == ".xls" || ContentType.ToLower() == ".xlsx")
                        {
                            string strPath = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString();
                            string path = Path.Combine(strPath, filename);
                            ViewState["Path"] = strPath;
                            ViewState["FileName"] = filename;

                            FUpOption.SaveAs(path);
                            dt_BulkData = ecl(path);
                            if (dt_BulkData != null)
                            {
                                //if (dt_BulkData.Columns.Count == 2)
                                //{
                                if (dt_BulkData.Columns[0].Caption == "contract" && dt_BulkData.Columns[1].Caption == "casetransactionno" && dt_BulkData.Columns[2].Caption == "previoushearingdate" && dt_BulkData.Columns[3].Caption == "nexthearingdate")
                                {
                                    if (dt_BulkData.Rows.Count > 0)
                                    {
                                        RemoveBlankRow(ref dt_BulkData);
                                        DataTable dtContracts = dt_BulkData;
                                        string[] Contracts = new string[dt_BulkData.Rows.Count];
                                        int AllContracts = dt_BulkData.Rows.Count;
                                        for (int i = 0; i < dt_BulkData.Rows.Count; i++)
                                        {
                                            Contracts[i] = Convert.ToString(dt_BulkData.Rows[i]["contract"]);
                                        }
                                        BindContractsOnUpload(dt_BulkData, ref Err);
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

                }
                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        #endregion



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

        #region Master events

        public void MaserEventDefination()
        {
            try
            {
                AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
                //((AkshPatal.MasterPage.AkshPatal)this.Master).AddBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_AddBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
                //((AkshPatal.MasterPage.AkshPatal)this.Master).EditBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_EditBtnClicked);
                //((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
                //((AkshPatal.MasterPage.AkshPatal)this.Master).QueryBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_QueryBtnClicked);
                //((AkshPatal.MasterPage.AkshPatal)this.Master).ReportBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_ReportBtnClicked);
                //((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);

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
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            SqlTransaction sqltrn = null;
            string strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            SqlConnection conn = new SqlConnection(strConn);
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();
                int valid = 1;

                string strHearingCode = string.Empty;
                HBO = new HearingUpdate();
                HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
                string Err = string.Empty;
                DataTable dt_CaseStage = new DataTable();
                DataTable dt_SubCaseStage = new DataTable();

                DataTable dtExists = new DataTable();
                DataTable dtFail = new DataTable();
                dtFail.Columns.Add("contract");
                dtFail.Columns.Add("casetransactionno");
                dtFail.Columns.Add("nexthearingdate");
                dtFail.Columns.Add("Reason");

                DataTable dtSuccess = (DataTable)ViewState["dtSuccess"];
                if (dtSuccess != null && dtSuccess.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtSuccess.Rows)
                    {
                        string PreviousHearingDate = dr["previoushearingdate"].ToString();
                        string NextHearingDate = dr["nexthearingdate"].ToString();
                        string CaseTransactionSeq = dr["casetransactionno"].ToString();
                        string ContractNo = dr["contract"].ToString();

                        if (Page.IsValid)
                        {
                            HBO.ContractNo = ContractNo;
                            HBO.CaseTransaction_seq = CaseTransactionSeq;
                            HBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;

                            dtExists = objHearingUpdateBal.CheckContractAssignToArb(HBO, ref Err);
                            if (dtExists != null && dtExists.Rows.Count > 0)
                            {
                                if (dtExists.Rows[0]["Exists"].ToString() == "0")
                                {
                                    valid = 0;
                                    dtFail.Rows.Add(Convert.ToString(dr["contract"]), Convert.ToString(dr["casetransactionno"]), Convert.ToString(dr["nexthearingdate"]), "Not assigned to selected Arbitrator.");
                                }
                            }
                            if (valid == 1)
                                strHearingCode = Insert_Hearingdtl_Bulk_Arb(HBO.ContractNo, HBO.CaseTransaction_seq, NextHearingDate, PreviousHearingDate, dt_CaseStage, dt_SubCaseStage, sqltrn);

                            Session["Event"] = " : Search";
                        }
                    }
                    if (dtFail.Rows.Count > 0)
                    {
                        sqltrn.Rollback();
                        conn.Close();
                        pnlException.Visible = true;
                        pnlSuccess.Visible = false;
                        gvException.DataSource = dtFail;
                        gvException.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Upload Legal Contracts.";
                    }
                    else
                    {
                        sqltrn.Commit();
                        conn.Close();
                        Clear_ALL();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully.";
                    }
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please upload contracts for hearing.";
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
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

        public void Clear()
        {
            try
            {
                txtHearingCode.Text = string.Empty; ;
                txtProceedingRemark.Text = string.Empty;
                txtAdvocate_Creation.Text = string.Empty;
                txtAdvocate.Text = string.Empty;
                hdn_ArbSeq_Creation.Value = string.Empty;
                hdn_ArbSeq.Value = string.Empty;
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
                txtHearingCode.Text = string.Empty;
                txtProceedingRemark.Text = string.Empty;
                PnlHearingDownload.Visible = false;
                PnlHearingUpload.Visible = false;
                ViewState["dtSuccess"] = null;
                gvSuccess.DataSource = null;
                gvSuccess.DataBind();
                gvException.DataSource = null;
                gvException.DataBind();
                txtAdvocate.Text = string.Empty;
                txtAdvocate_Creation.Text = string.Empty;
                hdn_ArbSeq.Value = string.Empty;
                hdn_ArbSeq_Creation.Value = string.Empty;
                rdbHearingSelection.ClearSelection();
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

        public DataTable ecl(string path)
        {
            // Create new OleDbDataAdapter that is used to build a DataSet
            DataSet objDataset1 = new DataSet();
            try
            {
                String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";";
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
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString(); //"File you are trying to upload is not in correct format or corrupted.Save as your file as .xls Format then try to upload.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public void RemoveBlankRow(ref DataTable dt)
        {
            try
            {
                bool isRowEmpty = false;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    isRowEmpty = false;
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[i][j])))
                        {
                            isRowEmpty = true;
                        }
                        else
                        {
                            isRowEmpty = false;
                            break;
                        }
                    }
                    if (isRowEmpty)
                    {
                        dt.Rows[i].Delete();
                        dt.AcceptChanges();
                        i--;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        void BindContractsOnUpload(DataTable dtGrpMember, ref string Err)
        {
            try
            {
                gvSuccess.DataSource = null;
                gvSuccess.DataBind();

                gvException.DataSource = null;
                gvException.DataBind();

                LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
                HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
                //bool AllContractsAdded = true;

                DataSet dsMem = new DataSet();
                DataTable dtException = dsMem.Tables.Add();
                DataTable dtSuccess = new DataTable();
                dtSuccess = dsMem.Tables.Add();
                dtException.Columns.Add("contract", typeof(string));
                dtException.Columns.Add("casetransactionno", typeof(string));
                dtException.Columns.Add("previoushearingdate", typeof(string));
                dtException.Columns.Add("nexthearingdate", typeof(string));
                dtException.Columns.Add("Reason", typeof(string));

                dtSuccess.Columns.Add("contract", typeof(string));
                dtSuccess.Columns.Add("casetransactionno", typeof(string));
                dtSuccess.Columns.Add("previoushearingdate", typeof(string));
                dtSuccess.Columns.Add("nexthearingdate", typeof(string));

                for (int i = 0; i < dtGrpMember.Rows.Count; i++)
                {
                    string ContractNo = Convert.ToString(dtGrpMember.Rows[i]["contract"]);
                    string CaseTransaction_Seq = Convert.ToString(dtGrpMember.Rows[i]["casetransactionno"]);
                    string NextHearingDate = Convert.ToString(dtGrpMember.Rows[i]["nexthearingdate"]);
                    if (NextHearingDate.ToUpper() != "MM/DD/YYYY")
                    {
                        CommonBAL objCommonBAL = new CommonBAL();
                        NextHearingDate = objCommonBAL.GetDate(NextHearingDate, "dd/mm/yyyy", ref Err);
                        DateTime Previous_Hearing_Date;

                        DataTable dtPrevious_Hearing_Date = GetHearingDetail(CaseTransaction_Seq);
                        DataTable dt_Prev_Hearingdtl = GetPreviousHearingDetail(CaseTransaction_Seq);
                        if (dt_Prev_Hearingdtl.Rows.Count > 0)
                        {
                            Previous_Hearing_Date = DateTime.ParseExact(dt_Prev_Hearingdtl.Rows[0]["Next_Hearing_Date"].ToString(), "dd/MM/yyyy", null);
                        }
                        else
                        {
                            string Pt_Date = convertTo_MMDDYYYY(dtPrevious_Hearing_Date.Rows[0]["DateFiling"].ToString());
                            Previous_Hearing_Date = DateTime.ParseExact(Pt_Date, "dd/MM/yyyy", null);
                        }

                        DataTable dt = objLAHearingUpdateBal.CheckContractType(ContractNo, ref Err);

                        int intHearingStatusCount = GetHearingStatus(ContractNo, CaseTransaction_Seq);

                        if (dt != null && dt.Rows.Count > 0)
                        {
                            string ErrorMsg = string.Empty;

                            if (Previous_Hearing_Date >= DateTime.ParseExact(NextHearingDate, "dd/MM/yyyy", null))
                            {
                                ErrorMsg = "Hearing Date Should be greater than Filing Date and Previouse Hearing Date.";
                                dtException.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Previous_Hearing_Date, Convert.ToString(dtGrpMember.Rows[i][3]), ErrorMsg);
                            }
                            else
                            {
                                if (dt.Rows[0]["Type"].ToString().Trim() == "N")
                                {
                                    ErrorMsg = "Invalid Contract.";
                                    dtException.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Previous_Hearing_Date, Convert.ToString(dtGrpMember.Rows[i][3]), ErrorMsg);
                                }
                                else
                                {
                                    HBO.ValidationDt = NextHearingDate;
                                    HBO.ValidationVal = 2;
                                    DataTable dtable = objHearingUpdateBal.Fn_GetDayValidity(HBO, ref Err);
                                    if (dtable.Rows[0][0].ToString() != "True")
                                    {
                                        ErrorMsg = "The date selected In case of filling is less than the configuration settings. Contact application administrator.";
                                        dtException.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Previous_Hearing_Date, Convert.ToString(dtGrpMember.Rows[i][3]), ErrorMsg);
                                    }
                                    else
                                    {
                                        if (intHearingStatusCount != 0)
                                        {
                                            ErrorMsg = "Final Order is already placed for this Hearing.";
                                            dtException.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Previous_Hearing_Date, Convert.ToString(dtGrpMember.Rows[i][3]), ErrorMsg);
                                        }
                                        else
                                        {
                                            dtSuccess.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Previous_Hearing_Date, Convert.ToString(dtGrpMember.Rows[i][3]));
                                        }
                                        //dtSuccess.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Convert.ToString(dtGrpMember.Rows[i][3]));
                                    }
                                    //dtSuccess.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), Convert.ToString(dtGrpMember.Rows[i][3]));
                                }
                            }
                        }
                    }
                }
                gvException.DataSource = dtException;
                gvException.DataBind();

                gvSuccess.DataSource = dtSuccess;
                gvSuccess.DataBind();

                pnlException.GroupingText = "Exception Contracts";
                pnlSuccess.GroupingText = "Legal Contracts";

                if (dtSuccess != null && dtSuccess.Rows.Count > 0)
                {
                    ViewState["dtSuccess"] = dtSuccess;
                }
                else
                    ViewState["dtSuccess"] = null;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        private int GetHearingStatus(string ContractNo, string CaseTransactionNo)
        {
            int intCount = 0;
            string Err = string.Empty;
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            try
            {
                HBO.CaseTransaction_seq = CaseTransactionNo;
                HBO.ContractNo = ContractNo;
                intCount = objHearingUpdateBal.GetHearingStatus(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return intCount;
        }

        private string Insert_Hearingdtl_Bulk_Arb(string ContractNo, string CaseTransactionNo, string Next_Hearing_Date, string Previous_Hearing_Date, DataTable dt_CaseStage, DataTable dt_SubCaseStage, SqlTransaction SqlTran)
        {
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
            HBO = new HearingUpdate();
            int intHearingID = 0;
            int intRes = 0;
            string intHearingCode = string.Empty;
            string Err = "";
            string strhearingCount = string.Empty;
            try
            {
                HBO.ContractNo = ContractNo;
                HBO.CaseTransaction_seq = CaseTransactionNo;
                CommonBAL objcommonbal = new CommonBAL();
                Next_Hearing_Date = objcommonbal.GetDate(Next_Hearing_Date, "dd/mm/yyyy", ref Err);
                HBO.Next_Hearing_Date = DateTime.ParseExact(Next_Hearing_Date, "dd/MM/yyyy", null);
                HBO = (HearingUpdate)SetInsertValue(HBO);
                HBO.Previous_Hearing_Date = Convert.ToDateTime(Previous_Hearing_Date);
                intHearingID = objHearingUpdateBal.InsertHearingdtl_Bulk_Arb(HBO, dt_CaseStage, dt_SubCaseStage, SqlTran, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (intHearingID > 0)
                {
                    intRes = objHearingUpdateBal.UpdateHearingCount_Bulk_Arb(HBO, SqlTran, ref Err);
                    objHearingUpdateBal.UpdateHearingStage_Bulk_Arb(HBO, SqlTran, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    //if (intRes > 0)
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully";
                    //}
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return strhearingCount;
        }

        // Not in Use Old Code.
        private string Insert_Hearingdtl(string ContractNo, string CaseTransactionNo, string Next_Hearing_Date, string Previous_Hearing_Date, DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
            HBO = new HearingUpdate();
            int intHearingID = 0;
            int intRes = 0;
            string intHearingCode = string.Empty;
            string Err = "";
            string strhearingCount = string.Empty;
            string seq = string.Empty;
            try
            {
                HBO.ContractNo = ContractNo;
                HBO.CaseTransaction_seq = CaseTransactionNo;
                CommonBAL objcommonbal = new CommonBAL();
                Next_Hearing_Date = objcommonbal.GetDate(Next_Hearing_Date, "dd/mm/yyyy", ref Err);
                HBO.Next_Hearing_Date = DateTime.ParseExact(Next_Hearing_Date, "dd/MM/yyyy", null);
                HBO = (HearingUpdate)SetInsertValue(HBO);
                HBO.Previous_Hearing_Date = Convert.ToDateTime(Previous_Hearing_Date);
                //if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                //{
                intHearingID = objHearingUpdateBal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (intHearingID > 0)
                {
                    intRes = objHearingUpdateBal.UpdateHearingCount(HBO, ref Err);
                    objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intRes > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully";
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                    }
                }
                //}
                //else
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Filing Date and Previouse Hearing Date.";
                //}
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return strhearingCount;
        }

        public Object SetInsertValue(HearingUpdate HBO)
        {
            DataTable dt = new DataTable();
            DataTable dt_Prev_Hearingdtl = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            Common objCommon = new Common();
            string Err = string.Empty;
            try
            {
                dt = GetHearingDetail(HBO.CaseTransaction_seq);

                if (dt.Rows.Count > 0)
                {
                    ViewState["SequenceNo"] = objsequence.GetLegalSequenceForHearingNo();
                    HBO.Abr = "CSH";
                    HBO.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                    HBO.Hearingupdate_seq = "CSH" + Convert.ToString(ViewState["SequenceNo"]);

                    HBO.CaseNo = HBO.CaseTransaction_seq;
                    HBO.Hearing_ReferenceNo = HBO.CaseTransaction_seq;
                    HBO.CourtCaseNumber = Convert.ToString(dt.Rows[0]["CourtCaseNo"]);
                    HBO.AdvocateSeq = Convert.ToString(dt.Rows[0]["f_Advocate_Seq"]);
                    HBO.AdvocateName = Convert.ToString(dt.Rows[0]["AdvocateName"]);
                    HBO.CustName = Convert.ToString(dt.Rows[0]["custname"]);
                    //dt_Prev_Hearingdtl = GetPreviousHearingDetail(HBO.CaseTransaction_seq);
                    //if (dt_Prev_Hearingdtl.Rows.Count > 0)
                    //{
                    //    HBO.Previous_Hearing_Date = DateTime.ParseExact(dt_Prev_Hearingdtl.Rows[0]["Next_Hearing_Date"].ToString(), "dd/MM/yyyy", null);
                    //}
                    //else
                    //{
                    //    string Pt_Date = convertTo_MMDDYYYY(dt.Rows[0]["DateFiling"].ToString());
                    //    HBO.Previous_Hearing_Date = DateTime.ParseExact(Pt_Date, "dd/MM/yyyy", null);
                    //}
                    HBO.Previous_CaseStageName = Convert.ToString(ViewState["Prev_CourtCaseName"]);
                    HBO.PreCaseStage_seq = Convert.ToString(ViewState["Prev_CourtCaseSeq"]);

                    HBO.Proceeding_Remark = txtProceedingRemark.Text;

                    HBO.CaseStage_Abr = "CSD";
                    HBO.SubCaseStage_Abr = "SCSD";

                    HBO.CaseStage_Dtl = HBO.CaseStage_Sequence;

                    HBO.CreatedIP = objUserLogin.LoginIP;
                    HBO.CreatedBy = objUserLogin.UserName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    HBO.CreatedID = objUserLogin.EntityID;
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormID = 1;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedByUName = objUserLogin.EntityName;

                    HBO.Tran_Type = 'F';
                    HBO.Tag = 'F';
                    HBO.Active = true;
                    HBO.CaseType = "A";
                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return HBO;
        }

        public DataTable GetPreviousHearingDetail(string CaseTransactionSeq)
        {
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseTransaction_seq = CaseTransactionSeq;
                dt = objHearingUpdateBal.PreviousHearingDetail(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return dt;
        }

        public DataTable GetHearingDetail(string CaseTransactionSeq)
        {
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseTransaction_seq = CaseTransactionSeq;
                dt = objHearingUpdateBal.GetHearingDetail(HBO, ref Err);
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return dt;
        }

        private string convertTo_MMDDYYYY(string sDate)
        {
            try
            {
                string sMMDDYYYY = sDate;
                return sMMDDYYYY;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        #endregion
    }
}