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
using System.Globalization;
using System.Data.SqlClient;
using DataAccessLayer;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class OrderUpdateBulkCreation : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        HearingUpdate HBO = new HearingUpdate();
        Sequence.WebService objsequence = new Sequence.WebService();
        LA_Sequence2.MMFSL_SEQUENCESoapClient objLASeq = new LA_Sequence2.MMFSL_SEQUENCESoapClient();
        LAAwardUpdateBulkCreationBAL objLAAwardUpdateBulkCreationBAL = new LAAwardUpdateBulkCreationBAL();
        LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
        CaseRecordings CRO = new CaseRecordings();
        OrderUpdates objOrderUpdatesBO = new OrderUpdates();
        OrderUpdatesBal objOrderUpdatesBal = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022
                Response.Redirect("~/Error/ErrorPage.aspx", false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }

            try
            {
                MaserEventDefination();
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.Text = "";
                txtAdvocate.Attributes.Add("readonly", "readonly");
                txtAdvocate_Creation.Attributes.Add("readonly", "readonly");
                if (!IsPostBack)
                {
                    //rbtnAwardUpload.SelectedValue = "S";
                    //TRAllocationnoCreation.Visible = true;
                    //TRHearingNoCreation.Visible = true;
                    //TRAwardDate.Visible = true;

                    //rbtnAwardDownLoad.SelectedValue = "S";
                    //TRAllocationnoDownload.Visible = true;
                    //TRHearingNoDownLoad.Visible = true;

                    //txtAwardDate.Attributes.Add("ReadOnly", "true");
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
                Clear();
                if (rdbAwardSelection.SelectedValue == "DL")
                {
                    PnlAwardDownload.Visible = true;
                    PnlAwardUpload.Visible = false;
                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                else
                {
                    PnlAwardDownload.Visible = false;
                    PnlAwardUpload.Visible = true;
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
            string FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dt = new DataTable();
            objOrderUpdatesBO = new OrderUpdates();
            objLAAwardUpdateBulkCreationBAL = new LAAwardUpdateBulkCreationBAL();
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            try
            {
                if (txtAdvocate.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Advocate.";
                }
                else
                {
                    objOrderUpdatesBO.AdvocateSeq = hdn_ArbSeq.Value;
                    dt = objLAAwardUpdateBulkCreationBAL.Download_Contracts_For_Order(objOrderUpdatesBO, ref Err);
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            DataTable dt_BulkData = new DataTable();
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);

                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });

                if (FUpOption.HasFile)
                {
                    string ContentType = System.IO.Path.GetExtension(FUpOption.FileName);
                    string filename = Path.GetFileNameWithoutExtension(FUpOption.FileName) + DateTime.Now.Ticks + ContentType;
                    Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                    if (ContentType.ToLower() == ".xls" || ContentType.ToLower() == ".xlsx")
                    {

                        byte[] header;

                        string fileExt;
                        fileExt = FUpOption.FileName.Substring(FUpOption.FileName.LastIndexOf('.') + 1).ToUpper();

                        byte[] tmp = imageHeader[fileExt];
                        header = new byte[tmp.Length];

                        FUpOption.FileContent.Read(header, 0, header.Length);

                        if (CompareArray(tmp, header))
                        {

                            string strPath = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString();
                            string path = Path.Combine(strPath, filename);
                            ViewState["Path"] = strPath;
                            ViewState["FileName"] = filename;

                            using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                            {
                                FUpOption.SaveAs(path);
                            }
                            //FUpOption.SaveAs(path);
                            dt_BulkData = ecl(path);
                            if (dt_BulkData != null)
                            {
                                //if (dt_BulkData.Columns.Count == 2)
                                //{
                                if (dt_BulkData.Columns[0].Caption == "contract" && dt_BulkData.Columns[1].Caption == "casetransactionno" && dt_BulkData.Columns[9].Caption == "awarddate")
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

                            //}
                        }

                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Invalid ." + fileExt + " file.";
                        }
                    }
                }

                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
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
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            OrderUpdates objOrderUpdates = new OrderUpdates();
            HearingUpdate HBO = new HearingUpdate();
            HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
            objOrderUpdatesBal = new OrderUpdatesBal();
            objUserLogin = (UserLogin)Session["objUserLogin"];

            SqlTransaction sqltrn = null;
            string strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            SqlConnection conn = new SqlConnection(strConn);

            try
            {
                if (txtAdvocate_Creation.Text == string.Empty)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Arbitrator.";
                }
                else
                {
                    conn.Open();
                    sqltrn = conn.BeginTransaction();
                    int valid = 1;

                    DataTable dtExists = new DataTable();
                    DataTable dtFail = new DataTable();
                    dtFail.Columns.Add("contract");
                    dtFail.Columns.Add("casetransactionno");
                    dtFail.Columns.Add("awarddate");
                    dtFail.Columns.Add("decretalamount");
                    dtFail.Columns.Add("Reason");

                    DataTable dtSuccess = (DataTable)ViewState["dtSuccess"];
                    if (dtSuccess != null && dtSuccess.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtSuccess.Rows)
                        {
                            string AwardDate = dr["awarddate"].ToString();
                            string ContractNo = dr["contract"].ToString();
                            string CaseTransactionSeq = dr["casetransactionno"].ToString();
                            ViewState["SeqNo"] = dr["casetransactionno"].ToString();
                            ViewState["SysCaseNO"] = dr["casetransactionno"].ToString();
                            int HearingID = Convert.ToInt32(dr["hearingid"]);
                            string HearingSeq = dr["hearingno"].ToString();
                            ViewState["HearingSequence"] = dr["hearingno"].ToString();
                            string PrevHearingDate = dr["pdate"].ToString();
                            string NextHearingDate = dr["ndate"].ToString();
                            string JudgementCategory = dr["judgementcategory"].ToString();
                            //string NatureOfProceeding = dr["natureofproceeding"].ToString();
                            //string CaseDescription = dr["casedescription"].ToString();
                            //string CourtType = dr["courttype"].ToString();
                            //string CourtName = dr["courtname"].ToString();
                            string OrderFavouredTo = dr["orderfavouredto"].ToString();
                            string DecrementalAmount = dr["decretalamount"].ToString();

                            if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                            {
                                if (AwardDate.ToUpper() == "DD/MM/YYYY")
                                {
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                                }
                                else
                                {
                                    //if (AwardDate.ToUpper() != "DD/MM/YYYY")
                                    //{
                                    objOrderUpdates.Case_TransactionID = 0;
                                    objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                                    objOrderUpdates.Next_Hearing_Date = DateTime.ParseExact(NextHearingDate, "dd/MM/yyyy", null);

                                    objOrderUpdates.Abr = "CSO";
                                    ViewState["SequenceNo"] = objsequence.GetLegalSequenceForOrderNo();
                                    objOrderUpdates.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                                    objOrderUpdates.OrderSeq = "CSO" + Convert.ToString(ViewState["SequenceNo"]);
                                    DataTable dt = new DataTable();
                                    dt = objOrderUpdatesBal.GetOrderHearingDetail_Order(objOrderUpdates, ref Err);
                                    if (dt.Rows.Count == 1)
                                    {
                                        objOrderUpdates.CaseNo = dt.Rows[0]["SysCaseNo"].ToString();
                                        objOrderUpdates.ContractNumber = dt.Rows[0]["ContractNo"].ToString();
                                        objOrderUpdates.CourtNumber = dt.Rows[0]["CourtCaseNo"].ToString();
                                        objOrderUpdates.CaseDate = DateTime.ParseExact(dt.Rows[0]["CaseTranDate1"].ToString(), "dd/MM/yyyy", null);
                                        objOrderUpdates.AdvocateName = dt.Rows[0]["AdvocateName"].ToString();
                                        objOrderUpdates.AdvocateSeq = dt.Rows[0]["f_Advocate_Seq"].ToString();
                                    }

                                    objOrderUpdates.HearingID = HearingID;
                                    objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                                    dt = objOrderUpdatesBal.GetOrderHearingCount(objOrderUpdates, ref Err);
                                    if (dt.Rows.Count == 1)
                                    {
                                        objOrderUpdates.HearingCount = Convert.ToInt32(dt.Rows[0][0].ToString());
                                    }
                                    //objOrderUpdates.NatureProceeding = NatureOfProceeding;
                                    //objOrderUpdates.CourtTypeSEQCode = CourtType;
                                    //objOrderUpdates.CourtTypeName = CourtType;
                                    //objOrderUpdates.CourtNameSEQCode = CourtName;
                                    //objOrderUpdates.CourtName = CourtName;
                                    objOrderUpdates.JudgementID = 4;
                                    objOrderUpdates.OrderFavorTO = OrderFavouredTo;
                                    objOrderUpdates.OrderDate = DateTime.ParseExact(AwardDate, "dd/MM/yyyy", null);
                                    if (DecrementalAmount != "")
                                    {
                                        objOrderUpdates.DecreadeAmount = Convert.ToInt64(DecrementalAmount);
                                    }
                                    else
                                    {
                                        objOrderUpdates.DecreadeAmount = 0;
                                    }
                                    objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                                    objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);
                                    objOrderUpdates.CustomerName = txtAdvocate.Text;
                                    objOrderUpdates.Description = txtAwardDescription.Text;
                                    objOrderUpdates.CreatedIP = objUserLogin.LoginIP;
                                    objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                                    objOrderUpdates.CreatedBY = objUserLogin.UserName;
                                    objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                                    objOrderUpdates.CreatedByUname = objUserLogin.EntityName;
                                    objOrderUpdates.CreatedID = objUserLogin.EntityID;
                                    objOrderUpdates.CreatedType = objUserLogin.EntityType;
                                    objOrderUpdates.Tran_Type = 'F';
                                    objOrderUpdates.Hearing_Ref_No = Convert.ToString(ViewState["HearingSequence"]);

                                    HBO.ContractNo = ContractNo;
                                    HBO.CaseTransaction_seq = CaseTransactionSeq;
                                    HBO.AdvocateSeq = hdn_ArbSeq_Creation.Value;

                                    dtExists = objHearingUpdateBal.CheckContractAssignToArb(HBO, ref Err);
                                    if (dtExists != null && dtExists.Rows.Count > 0)
                                    {
                                        if (dtExists.Rows[0]["Exists"].ToString() == "0")
                                        {
                                            valid = 0;
                                            dtFail.Rows.Add(Convert.ToString(dr["contract"]), Convert.ToString(dr["casetransactionno"]), Convert.ToString(dr["awarddate"]), Convert.ToString(dr["decretalamount"]), "Not assigned to selected Arbitrator.");
                                        }
                                    }

                                    if (valid == 1)
                                    {
                                        dt = objOrderUpdatesBal.OrderPassing_Bulk_Arb(objOrderUpdates, sqltrn, ref Err);
                                        if (dt.Rows.Count == 1)
                                        {
                                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                            objOrderUpdates.OredrRefNo = Convert.ToString(ViewState["Orderref"]);
                                            objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                                            objOrderUpdates.OrderID = Convert.ToInt32(dt.Rows[0]["OrderID"].ToString());
                                            objOrderUpdates.Hearing_Ref_No = Convert.ToString(ViewState["HearingSequence"]);
                                            objOrderUpdates.OrderCount = 1;//Convert.ToInt32(Convert.ToString(ViewState["Order"]));
                                            objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);

                                            int Horder = objOrderUpdatesBal.UpdateOrderCount_Bulk_Arb(objOrderUpdates, sqltrn);
                                            Horder = objOrderUpdatesBal.UpdateHearingOrderID_Bulk_Arb(objOrderUpdates, sqltrn);

                                            objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);

                                            objOrderUpdatesBal.UpdateHearingStage_Bulk_Arb(objOrderUpdates, sqltrn, ref Err);
                                            //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=Order Updated Successfully.");
                                            //((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                            //((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully.";
                                        }
                                        else
                                        {
                                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed";
                                        }
                                    }
                                    //}
                                    //else
                                    //{
                                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Date Not in Proper Format";
                                    //}
                                }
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
                            Clear();
                            rdbAwardSelection.ClearSelection();
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully.";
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

        #endregion

        #region Functions

        public bool IsValidData()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                bool result = true;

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
                txtAdvocate.Text = string.Empty;
                txtAwardDescription.Text = string.Empty;
                txtProceedingRemark.Text = string.Empty;
                hdn_ArbSeq.Value = string.Empty;
                hdn_ArbSeq_Creation.Value = string.Empty;
                PnlAwardUpload.Visible = false;
                PnlAwardDownload.Visible = false;
                gvException.DataSource = null;
                gvException.DataBind();
                gvSuccess.DataSource = null;
                gvSuccess.DataBind();
                ViewState["dtSuccess"] = null;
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
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdatesBO = new OrderUpdates();

                DataSet dsMem = new DataSet();
                DataTable dtException = dsMem.Tables.Add();
                DataTable dtSuccess = new DataTable();

                dtSuccess = dsMem.Tables.Add();
                dtException.Columns.Add("contract", typeof(string));
                dtException.Columns.Add("casetransactionno", typeof(string));
                dtException.Columns.Add("awarddate", typeof(string));
                dtException.Columns.Add("decretalamount", typeof(string));
                dtException.Columns.Add("hearingid", typeof(string));
                dtException.Columns.Add("hearingno", typeof(string));
                dtException.Columns.Add("pdate", typeof(string));
                dtException.Columns.Add("ndate", typeof(string));
                dtException.Columns.Add("judgementcategory", typeof(string));
                //dtException.Columns.Add("natureofproceeding", typeof(string));
                //dtException.Columns.Add("casedescription", typeof(string));
                //dtException.Columns.Add("courttype", typeof(string));
                //dtException.Columns.Add("courtname", typeof(string));
                dtException.Columns.Add("orderfavouredto", typeof(string));
                dtException.Columns.Add("Reason", typeof(string));

                dtSuccess.Columns.Add("contract", typeof(string));
                dtSuccess.Columns.Add("casetransactionno", typeof(string));
                dtSuccess.Columns.Add("awarddate", typeof(string));
                dtSuccess.Columns.Add("decretalamount", typeof(string));
                dtSuccess.Columns.Add("hearingid", typeof(string));
                dtSuccess.Columns.Add("hearingno", typeof(string));
                dtSuccess.Columns.Add("pdate", typeof(string));
                dtSuccess.Columns.Add("ndate", typeof(string));
                dtSuccess.Columns.Add("judgementcategory", typeof(string));
                //dtSuccess.Columns.Add("natureofproceeding", typeof(string));
                //dtSuccess.Columns.Add("casedescription", typeof(string));
                //dtSuccess.Columns.Add("courttype", typeof(string));
                //dtSuccess.Columns.Add("courtname", typeof(string));
                dtSuccess.Columns.Add("orderfavouredto", typeof(string));

                for (int i = 0; i < dtGrpMember.Rows.Count; i++)
                {
                    string ContractNo = Convert.ToString(dtGrpMember.Rows[i]["contract"]);
                    string CaseTransaction_Seq = Convert.ToString(dtGrpMember.Rows[i]["casetransactionno"]);
                    string AwardDate = Convert.ToString(dtGrpMember.Rows[i]["awarddate"]);
                    string DecrementalAmt = Convert.ToString(dtGrpMember.Rows[i]["decretalamount"]);
                    CommonBAL objCommonBAL = new CommonBAL();
                    if (AwardDate.ToUpper() != "MM/DD/YYYY")
                    {
                        AwardDate = objCommonBAL.GetDate(AwardDate, "dd/mm/yyyy", ref Err);
                    }
                    DataTable dt = objLAHearingUpdateBal.CheckContractType(ContractNo, ref Err);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string ErrorMsg = string.Empty;

                        if (AwardDate.ToUpper() == "MM/DD/YYYY")
                        {
                            ErrorMsg = "Award Date Not in Proper Format.";
                            dtException.Rows.Add(ContractNo, CaseTransaction_Seq
                                , AwardDate, DecrementalAmt
                                , Convert.ToString(dtGrpMember.Rows[i]["hearingid"])
                                , Convert.ToString(dtGrpMember.Rows[i]["hearingno"]), Convert.ToString(dtGrpMember.Rows[i]["pdate"])
                                , Convert.ToString(dtGrpMember.Rows[i]["ndate"]), Convert.ToString(dtGrpMember.Rows[i]["judgementcategory"])
                                //, Convert.ToString(dtGrpMember.Rows[i]["natureofproceeding"]), Convert.ToString(dtGrpMember.Rows[i]["casedescription"])
                                //, Convert.ToString(dtGrpMember.Rows[i]["courttype"]), Convert.ToString(dtGrpMember.Rows[i]["courtname"])
                                , Convert.ToString(dtGrpMember.Rows[i]["orderfavouredto"]), ErrorMsg);
                        }
                        else
                        {
                            if (dt.Rows[0]["Type"].ToString().Trim() == "N")
                            {
                                ErrorMsg = "Invalid Contract.";
                                dtException.Rows.Add(ContractNo, CaseTransaction_Seq
                                    , AwardDate, DecrementalAmt
                                    , Convert.ToString(dtGrpMember.Rows[i]["hearingid"])
                                    , Convert.ToString(dtGrpMember.Rows[i]["hearingno"]), Convert.ToString(dtGrpMember.Rows[i]["pdate"])
                                    , Convert.ToString(dtGrpMember.Rows[i]["ndate"]), Convert.ToString(dtGrpMember.Rows[i]["judgementcategory"])
                                    //, Convert.ToString(dtGrpMember.Rows[i]["natureofproceeding"]), Convert.ToString(dtGrpMember.Rows[i]["casedescription"])
                                    //, Convert.ToString(dtGrpMember.Rows[i]["courttype"]), Convert.ToString(dtGrpMember.Rows[i]["courtname"])
                                    , Convert.ToString(dtGrpMember.Rows[i]["orderfavouredto"]), ErrorMsg);
                            }
                            else
                            {
                                //AwardDate = Convert.ToString(DateTime.ParseExact(AwardDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                                objOrderUpdatesBO.ValidationDT = AwardDate;
                                objOrderUpdatesBO.ValidationVAL = 3;
                                DataTable dtTable = objOrderUpdatesBal.GetDayValidity(objOrderUpdatesBO, ref Err);
                                if (dtTable.Rows[0][0].ToString() != "True")
                                {
                                    ErrorMsg = "The date selected In Award Date is less than the configuration settings. Contact application administrator.";
                                    dtException.Rows.Add(ContractNo, CaseTransaction_Seq
                                        , AwardDate, DecrementalAmt
                                        , Convert.ToString(dtGrpMember.Rows[i]["hearingid"])
                                        , Convert.ToString(dtGrpMember.Rows[i]["hearingno"]), Convert.ToString(dtGrpMember.Rows[i]["pdate"])
                                        , Convert.ToString(dtGrpMember.Rows[i]["ndate"]), Convert.ToString(dtGrpMember.Rows[i]["judgementcategory"])
                                        //, Convert.ToString(dtGrpMember.Rows[i]["natureofproceeding"]), Convert.ToString(dtGrpMember.Rows[i]["casedescription"])
                                        //, Convert.ToString(dtGrpMember.Rows[i]["courttype"]), Convert.ToString(dtGrpMember.Rows[i]["courtname"])
                                        , Convert.ToString(dtGrpMember.Rows[i]["orderfavouredto"]), ErrorMsg);
                                }
                                else
                                {
                                    DateTime AwdDate = DateTime.ParseExact(AwardDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    if (AwdDate >= DateTime.Now)
                                    {
                                        ErrorMsg = "Award Date Can't be greater than Todays date.";
                                        dtException.Rows.Add(ContractNo, CaseTransaction_Seq
                                            , AwardDate, DecrementalAmt
                                            , Convert.ToString(dtGrpMember.Rows[i]["hearingid"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["hearingno"]), Convert.ToString(dtGrpMember.Rows[i]["pdate"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["ndate"]), Convert.ToString(dtGrpMember.Rows[i]["judgementcategory"])
                                            //, Convert.ToString(dtGrpMember.Rows[i]["natureofproceeding"]), Convert.ToString(dtGrpMember.Rows[i]["casedescription"])
                                            //, Convert.ToString(dtGrpMember.Rows[i]["courttype"]), Convert.ToString(dtGrpMember.Rows[i]["courtname"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["orderfavouredto"]), ErrorMsg);
                                    }
                                    else
                                    {
                                        dtSuccess.Rows.Add(ContractNo, CaseTransaction_Seq
                                            , AwardDate, DecrementalAmt
                                            , Convert.ToString(dtGrpMember.Rows[i]["hearingid"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["hearingno"]), Convert.ToString(dtGrpMember.Rows[i]["pdate"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["ndate"]), Convert.ToString(dtGrpMember.Rows[i]["judgementcategory"])
                                            //, Convert.ToString(dtGrpMember.Rows[i]["natureofproceeding"]), Convert.ToString(dtGrpMember.Rows[i]["casedescription"])
                                            //, Convert.ToString(dtGrpMember.Rows[i]["courttype"]), Convert.ToString(dtGrpMember.Rows[i]["courtname"])
                                            , Convert.ToString(dtGrpMember.Rows[i]["orderfavouredto"]));
                                    }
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

        #endregion
    }
}