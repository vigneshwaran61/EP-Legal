using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.SessionState;
using System.Data.SqlClient;
using System.Configuration;
using BusinessAnalysis;
using BusinessObject;
using System.Web.Services;
//using ErrorLogwithPage;
using System.Web.UI;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using Newtonsoft.Json;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class OrderUpdate : System.Web.UI.Page
    {
        string strFileName = string.Empty;
        string strFilePath = string.Empty;
        string FileToUpload;
        string filename;
        string Company = string.Empty;
        string Fpath = string.Empty;
        HearingUpdateBal objHearingUpdateBal = null;
        Sequence.WebService objSequence = new Sequence.WebService();
        OrderUpdatesBal objOrderUpdatesBal = null;
        UserLogin objUserLogin = null;
        BusinessObject.OrderUpdates objOrderUpdates = null;
        Common objCommon = null;
        string Err = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                fileupload.Attributes["onchange"] = "UploadFile(this)";
                ViewState["PreviousPage"] = Request.UrlReferrer;
                if (ViewState["PreviousPage"] == null)
                {
                    //CHANGES - 28-11-2022
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("Error");
                    Response.Redirect("~/Error/ErrorPage.aspx");
                    return;
                }

                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
                MaserEventDefination();
                txtouFromDate.Attributes.Add("ReadOnly", "True");
                txtouToDate.Attributes.Add("ReadOnly", "True");
                txtouOrderDate.Attributes.Add("ReadOnly", "True");
                txtouHearingNo.Attributes.Add("Readonly", "true");
                if (!IsPostBack)
                {
                    BindDropDown();
                    BindCaseStatus();
                    SearchData.Visible = false;
                    GetJudgmentCategory();
                    GetBranchDetails();
                    fnEnableControls();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    if (Request.QueryString["Code"] != null)
                    {
                        lblFormName.Text = "Order Update - Edit";
                        // tblSearch.Visible = false; 

                        pHeader.Visible = false;
                        divHearingDetail.Visible = true;
                        divOrderDetail.Visible = true;
                        ViewState["Code"] = Request.QueryString["Code"].ToString();
                        //OrderHearingUpdate();
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                        //Panel1.Visible = true;
                        divOrderDetail.Visible = false;


                    }
                    else if (Convert.ToString(Session["Event"]) == " : Edit")
                    {
                        ViewState["Action"] = "Add";
                        Session["CaseNo"] = Request.QueryString["SeqCode"];
                        pHeader.Visible = false;
                        lblFormName.Text = "Hearing Updates - Add";
                        SetMenuBarButtons(false, true, true, true, true, true, true);
                        gvhyperbtnSelect_Click();
                        FillDocType();
                        BindCaseStatus();
                        // pPrevHeader.Visible = true;
                        CaseClosureBAL obj = new CaseClosureBAL();
                        string RowId = Convert.ToString(Session["CaseNo"]);
                        DataSet dt = obj.GetCaseNo(RowId, ref Err);
                        GetCaseDetails(RowId);
                        GetAllPreviousHearingDetail();

                        if (dt.Tables[1].Rows.Count > 0 && dt.Tables[1].Rows[0]["Status"].ToString().ToLower() == "close"
                            || dt.Tables[2].Rows[0]["JudgementID"].ToString() == "4")
                        {
                            SetMenuBarButtons(false, true, false, true, true, true, true);
                            divOrderDetail.Enabled = false;
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Already has been Closed.";
                            //setToReadOnly();

                        }
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Order Update - Add";
                        //tblSearch.Visible = true;


                        divHearingDetail.Visible = false;
                        divOrderDetail.Visible = false;
                    }
                    else
                    {
                        Session["Event"] = "";
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        //CHANGES - 28-11-2022
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        // Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void button1_Click(object sender, EventArgs e)
        {

            var validFile = false;
            // Check File Prasent or not
            if (fileupload.HasFile)
            {
                int filecount = 0;
                int fileuploadcount = 0;
                //check No of Files Selected
                HttpFileCollection uploadedFiles = Request.Files;

                for (int i = 0; i < uploadedFiles.Count; i++)
                {
                    HttpPostedFile hpf = uploadedFiles[i];
                    validFile = GetValidatedFile(hpf);
                }
                if (validFile)
                {
                    var data = BinbFile(uploadedFiles);
                    bindGrid(data);
                }
            }
        }
        private DataTable BinbFile(HttpFileCollection uploadedFiles)
        {
            var dt = new DataTable();
            dt = (DataTable)ViewState["dt"];

            for (int i = 0; i < uploadedFiles.Count; i++)
            {
                HttpPostedFile hpf = uploadedFiles[i];

                if (dt == null)
                {
                    PanelFile.Visible = true;
                    dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("FileName");
                    dt.Columns.Add("FileExten");
                    dt.Columns.Add("DocTypeCod");
                    dt.Columns.Add("DocTypeName");
                    dt.Columns.Add("f_Doc_Filepath");
                    dt.Columns.Add("f_Pk_Document_ID");
                    dt.Columns.Add("f_Doc_DMS_Id");
                }

                // generate the data you want to insert
                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["DocTypeCod"] = ddlDocType.SelectedValue;
                dr["DocTypeName"] = ddlDocType.SelectedItem.Text;
                dr["f_Pk_Document_ID"] = "0";
                dr["FileName"] = strFileName;
                dr["f_Doc_Filepath"] = strFilePath;
                dr["f_Doc_DMS_Id"] = string.Empty;
                dt.Rows.Add(dr);
                strFileName = string.Empty;
                strFilePath = string.Empty;
            }

            ViewState["dt"] = dt;
            return dt;

        }
        private void bindGrid(DataTable dt)
        {
            GridView.DataSource = dt;
            GridView.DataBind();
        }
        protected void DeleteFile(object sender, EventArgs e)
        {
            var fileName = Convert.ToString(((sender as LinkButton).CommandArgument));
            var dt = (DataTable)ViewState["dt"];

            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dt.Rows[i];
                if (dr["FileName"].Equals(fileName))
                    dr.Delete();
            }
            dt.AcceptChanges();

            ViewState["dt"] = dt;
            bindGrid(dt);
        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            var fileName = Convert.ToString(((sender as LinkButton).CommandArgument));
            string ideaid = Convert.ToString(fileName);
            string filename = ideaid;
            string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
            string ContentType = System.IO.Path.GetExtension(filename);
            Response.ContentType = Extinction;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filename));
            Response.WriteFile(filename);
            Response.End();
        }

        public bool GetValidatedFile(HttpPostedFile hpf)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            string Err = "";
            bool isValidFile = false;
            int sizeKB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeKB"]);
            int sizeMB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeMB"]);
            string OrderNo = DateTime.Now.Ticks.ToString();
            //string FileName = Path.GetFileName(hpf.FileName);
            //FileName = OrderNo + FileName;
            string FilePath = string.Empty;
            FilePath = ConfigurationManager.AppSettings["HearingUpdate_Upload_Path"].ToString();
            string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
            string ContentType = System.IO.Path.GetExtension(hpf.FileName.ToLower());
            string FileName = ddlDocType.SelectedItem.Text + DateTime.Now.Ticks.ToString() + ContentType;
            string[] st = Extinction.ToLower().Split(',');
            // FilePath = ConfigurationManager.AppSettings["POATerminationFilePath"].ToString();
            //string Extinction = ConfigurationManager.AppSettings["POATermination_ext"].ToString();
            //string FileNm = "Lgl_POA_Term_" + DateTime.Now.Ticks.ToString();
            //string[] st = Extinction.Split(',');
            Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
            imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
            imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
            imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });
            imageHeader.Add("GIF", new byte[] { 0x47, 0x49, 0x46, 0x38 });
            imageHeader.Add("BMP", new byte[] { 0x42, 0x4D });
            imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
            imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });
            imageHeader.Add("PDF", new byte[] { 0x25, 0x50, 0x44, 0x46 });
            imageHeader.Add("DOCX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
            imageHeader.Add("DOC", new byte[] { 0X50, 0X4B, 0X03, 0X04 });


            for (int i = 0; i <= st.Length - 1; i++)
            {
                if (st[i] == ContentType)
                {
                    isValidFile = true;
                    break;
                }
            }

            if (hpf.ContentLength > 0)
            {
                //hpf.SaveAs(Server.MapPath("MyFiles") + "\\" +
                //  Path.GetFileName(hpf.FileName));
                //  string FilePath = string.Empty;


                // int filesize = fileupload.PostedFile.ContentLength;
                int filesize = hpf.ContentLength;
                if (sizeMB != 0)
                {
                    if ((hpf.ContentLength) / 1048576 * sizeMB > sizeMB)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeMB + " MB..!!";

                        return false;
                    }
                }
                else
                {
                    if ((hpf.ContentLength) / 1024 > sizeKB)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeKB + " KB..!!";

                        return false;
                    }

                }
                if (isValidFile)
                {
                    byte[] header;

                    string fileExt;
                    fileExt = hpf.FileName.Substring(hpf.FileName.LastIndexOf('.') + 1).ToUpper();

                    byte[] tmp = imageHeader[fileExt];
                    header = new byte[tmp.Length];

                    fileupload.FileContent.Read(header, 0, header.Length);

                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                    {
                        hpf.SaveAs(FilePath + FileName);
                    }
                    //hpf.SaveAs(FilePath + FileName);
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Invalid File..!! Please select only" + Extinction + " file..";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                    return false;
                    //((Label)Page.Master.FindControl("lblErrormsg")).Text = "Invalid File..!! Please select only " + Extinction + " file..";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                }

                strFileName = FileName;
                strFilePath = FilePath + FileName;

            }
            return isValidFile;

        }


        private void FillDocType()
        {

            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HearingUpdate HBO = new HearingUpdate();
            string Err = string.Empty;
            dt = objHearingUpdateBal.GetDocType(ref Err);
            try
            {
                if (Err == "")
                {
                    ddlDocType.Items.Clear();
                    ddlDocType.Items.Add(new ListItem("Please select", "0"));
                    ddlDocType.DataSource = dt;
                    ddlDocType.DataValueField = "code";
                    ddlDocType.DataTextField = "Name";
                    ddlDocType.DataBind();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objHearingUpdateBal = null;
            }
        }

        protected void ddlSearchBY_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (ddlSearchBY.SelectedValue != "0")
                {
                    txtSearch.Enabled = true;
                    txtSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private void GetBranchDetails()
        {
            try
            {
                objUserLogin = new UserLogin();
                objUserLogin = (UserLogin)Session["objUserLogin"];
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
                ddlouJuriBranch.Items.Insert(0, "Please Select");

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        private void GetCaseDetails(string CaseNo)
        {
            try
            {
                objUserLogin = new UserLogin();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objOrderUpdatesBal = new OrderUpdatesBal();
                DataTable dt = objOrderUpdatesBal.GetCaseDetails(CaseNo, ref Err);
                BindNatureProceeding();
                ddldNP.ClearSelection();
                ddldNP.SelectedValue = Convert.ToString(dt.Rows[0]["f_NatureProceeding_Seq"]);
                BindCaseDesc();
                ddldCD.ClearSelection();
                ddldCD.SelectedValue = Convert.ToString(dt.Rows[0]["f_CaseDescription_Seq"]);
                string NP_Code = ddldNP.SelectedValue.ToString();
                string CD_Code = ddldCD.SelectedValue.ToString();
                BindCourtType(NP_Code, CD_Code);
                ddldCourtType.ClearSelection();
                ddldCourtType.SelectedValue = Convert.ToString(dt.Rows[0]["f_CourtType_Seq"]);
                BindCourtName();
                ddlCourtName.ClearSelection();
                ddlCourtName.SelectedValue = Convert.ToString(dt.Rows[0]["f_CourtName_Seq"]);
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void BingGrid()
        {
            try
            {
                DataTable dt = new DataTable();
                Label lblmsg = (Label)Master.FindControl("lblErrormsg");
                if (ddlouJuriBranch.SelectedIndex == 0)
                {
                    lblmsg.Text = "Please Select Branch!!";
                    gvouCaseData.DataSource = dt;
                    gvouCaseData.DataBind();
                    //gvouCaseData.Visible = false;
                }
                else
                {
                    dt = OrderSearch();
                    if (dt.Rows.Count != 0)
                    {
                        gvouCaseData.DataSource = dt;
                        gvouCaseData.DataBind();
                        this.gvouCaseData.Visible = true;
                        gvouCaseData.Visible = true;
                        SearchData.Visible = true;
                        lblmsg.ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Case Found!";
                    }
                    else
                    {
                        gvouCaseData.Visible = false;
                        SearchData.Visible = false;
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        lblmsg.Text = "Case Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected DataTable OrderSearch()
        {
            DataTable dt = new DataTable();
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();

                if (ddlouJuriBranch.SelectedValue != "0")
                {
                    if (ddlouJuriBranch.SelectedValue != "")
                    {
                        objOrderUpdates.JuridictionID = ddlouJuriBranch.SelectedValue.ToString().Trim();
                    }
                    if (ddlSearchBY.SelectedValue == "1")
                    {
                        objOrderUpdates.ContractNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "2")
                    {
                        objOrderUpdates.CourtNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "3")
                    {
                        objOrderUpdates.CaseNo = txtSearch.Text.Trim();
                    }

                    if ((txtouFromDate.Text == "DD/MM/YYYY") || (txtouFromDate.Text == ""))
                    {
                        objOrderUpdates.StartDate = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_StartDt = convertTo_MMDDYYYY(txtouFromDate.Text);
                        objOrderUpdates.StartDate = Convert.ToDateTime(s_StartDt);
                    }
                    if ((txtouToDate.Text == "DD/MM/YYYY") || (txtouToDate.Text == ""))
                    {

                        objOrderUpdates.EndDate = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_EndDt = convertTo_MMDDYYYY(txtouToDate.Text);
                        objOrderUpdates.EndDate = Convert.ToDateTime(s_EndDt);
                    }
                }
                else
                {
                    objOrderUpdates.StartDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    objOrderUpdates.EndDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                }
                dt = objOrderUpdatesBal.OrderHearingSearch(objOrderUpdates, ref Err);

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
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

        protected void btnouSearch_Click(object sender, EventArgs e)
        {
            try
            {
                BingGrid();
                txtouHearingNo.Text = "";
                txtouOrderDate.Text = "DD/MM/YYYY";
                divOrderDetail.Visible = false;
                divHearingDetail.Visible = false;

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void gvhyperbtnSelect_Click()
        {
            try
            {
                SearchData.Visible = false;
                Cleartext();
                txtouOrderDate.Text = "DD/MM/YYYY";
                //GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                //int RowId = row.RowIndex;
                //Label lnk = (Label)gvouCaseData.Rows[RowId].FindControl("lblouCaseNO");
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                DataTable dt = new DataTable();
                //Label CasetranID = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionID");
                // Label lblCaseTranCode = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionCODE");
                //ViewState["CaseTransactionID"] = CasetranID.Text;
                ViewState["SeqNo"] = Session["CaseNo"];
                //ViewState["SysCaseNO"] = lnk.Text;
                objOrderUpdates.SequenceNo = Session["CaseNo"].ToString();
                dt = objOrderUpdatesBal.GetOrderHearingDetail(objOrderUpdates, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {
                    divOrderDetail.Visible = true;
                    divHearingDetail.Visible = true;
                    txtouCustomerName.Text = dt.Rows[0]["CustName"].ToString();
                    txtouLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txtouContractDate.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txtouOutstanding.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txtouMarketingExc.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txtouAssetDesc.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txtouCustCellNo.Text = dt.Rows[0]["CustMobile"].ToString();
                    txtouCustLandLine.Text = dt.Rows[0]["CustLandline"].ToString();
                    txtouContractBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txtouNPAIndicator.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    txtouContraNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    hdouJurisdictionCode.Value = dt.Rows[0]["JurisdictionCode"].ToString();
                    ViewState["SysCaseNo"] = dt.Rows[0]["SysCaseNo"].ToString();
                }
                else
                {
                    tblrec.Visible = false;
                    tblorder.Visible = false;
                }

                objOrderUpdates.CaseNo = Convert.ToString(ViewState["SeqNo"]);
                DataTable dtOrder = objOrderUpdatesBal.GetOrderCount(objOrderUpdates, ref Err);
                if (dtOrder.Rows.Count > 0)
                {
                    if (dtOrder.Rows[0]["OrderCount"].ToString() != "")
                    {


                        int num = Convert.ToInt32(dtOrder.Rows[0]["OrderCount"].ToString());
                        int newnum = num + 1;
                        ViewState["Order"] = Convert.ToString(newnum);
                        //ViewState["SequenceNo"] = objSequence.GetLegalSequenceForOrderNo();
                        lblouOrderRefNo.Text = "CSO";// + Convert.ToString(ViewState["SequenceNo"]);
                                                     // lblouOrderRefNo.Text = Convert.ToString(ViewState["SysCaseNo"]) + "/O/" + newnum;
                        ViewState["Orderref"] = lblouOrderRefNo.Text;
                    }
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
        protected void gvhyperbtnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                SearchData.Visible = false;
                Cleartext();
                txtouOrderDate.Text = "DD/MM/YYYY";
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                Label lnk = (Label)gvouCaseData.Rows[RowId].FindControl("lblouCaseNO");
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                DataTable dt = new DataTable();
                Label CasetranID = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionID");
                // Label lblCaseTranCode = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionCODE");
                ViewState["CaseTransactionID"] = CasetranID.Text;
                ViewState["SeqNo"] = lnk.Text;
                //ViewState["SysCaseNO"] = lnk.Text;
                objOrderUpdates.SequenceNo = lnk.Text;
                dt = objOrderUpdatesBal.GetOrderHearingDetail(objOrderUpdates, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {
                    divOrderDetail.Visible = true;
                    divHearingDetail.Visible = true;
                    txtouCustomerName.Text = dt.Rows[0]["CustName"].ToString();
                    txtouLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txtouContractDate.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txtouOutstanding.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txtouMarketingExc.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txtouAssetDesc.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txtouCustCellNo.Text = dt.Rows[0]["CustMobile"].ToString();
                    txtouCustLandLine.Text = dt.Rows[0]["CustLandline"].ToString();
                    txtouContractBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txtouNPAIndicator.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    txtouContraNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txtouForComp.Text = dt.Rows[0]["CompanyName"].ToString();
                    ViewState["SysCaseNo"] = dt.Rows[0]["SysCaseNo"].ToString();
                }
                else
                {
                    tblrec.Visible = false;
                    tblorder.Visible = false;
                }

                objOrderUpdates.CaseNo = Convert.ToString(ViewState["SeqNo"]);
                DataTable dtOrder = objOrderUpdatesBal.GetOrderCount(objOrderUpdates, ref Err);
                if (dtOrder.Rows.Count > 0)
                {
                    int num = Convert.ToInt32(dtOrder.Rows[0]["OrderCount"].ToString());
                    int newnum = num + 1;
                    ViewState["Order"] = Convert.ToString(newnum);
                    //ViewState["SequenceNo"] = objSequence.GetLegalSequenceForOrderNo();
                    lblouOrderRefNo.Text = "CSO";// + Convert.ToString(ViewState["SequenceNo"]);
                    // lblouOrderRefNo.Text = Convert.ToString(ViewState["SysCaseNo"]) + "/O/" + newnum;
                    ViewState["Orderref"] = lblouOrderRefNo.Text;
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

        protected void GetJudgmentCategory()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                DataTable dt = objOrderUpdatesBal.GetJudgementCategory(ref Err);
                ViewState["Judge"] = dt;
                ddlouJudgCatagory.DataSource = dt;
                ddlouJudgCatagory.DataValueField = "JudgementCode";
                ddlouJudgCatagory.DataTextField = "JugementName";
                ddlouJudgCatagory.DataBind();
                ddlouJudgCatagory.Items.Insert(0, "-----Please Select-----");
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void lnkouProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtouOrderDate.Text == "DD/MM/YYYY")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                }
                else
                {
                    objOrderUpdatesBal = new OrderUpdatesBal();
                    objOrderUpdates = new BusinessObject.OrderUpdates();
                    objOrderUpdates.ValidationDT = txtouOrderDate.Text;
                    objOrderUpdates.ValidationVAL = Convert.ToInt32("3");
                    DataTable dt = objOrderUpdatesBal.GetDayValidity(objOrderUpdates, ref Err);
                    if (dt.Rows[0][0].ToString() == "True")
                    {
                        objOrderUpdates.Next_Hearing_Date = DateTime.ParseExact(txtouOrderDate.Text, "dd/MM/yyyy", null);
                        objOrderUpdates.CaseTransactionCode = Convert.ToString(ViewState["CaseTransactionCODE"]);
                        objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                        if (objOrderUpdates.Next_Hearing_Date < DateTime.Now)
                        {
                            DataTable dtchech = objOrderUpdatesBal.CheckOrderHearing(objOrderUpdates, ref Err);
                            if (dtchech.Rows.Count != 0)
                            {
                                if (dtchech.Rows[0]["orderrefrenceno"].ToString() == "")//OrderID
                                {
                                    // tblHearingOrder.Visible = true;

                                    txtouHearingNo.Text = dtchech.Rows[0]["Hearing_ReferenceNo"].ToString();
                                    ViewState["Hearing_ReferenceNo"] = txtouHearingNo.Text;
                                    ViewState["HearingSequence"] = dtchech.Rows[0]["f_hearing_seq"].ToString();
                                    txtouProceedingRemark.Text = dtchech.Rows[0]["Proceeding_Remark"].ToString();//
                                    ViewState["HearingID"] = dtchech.Rows[0]["HearingID"].ToString();//HearingID
                                    lblouHearingId.Text = dtchech.Rows[0]["hearing_referenceno"].ToString();//hearing_referenceno
                                    //lblmsg.Text = "Hearing Found on this Date!!";
                                    objOrderUpdates.CaseTransactionCode = Convert.ToString(ViewState["CaseTransactionCODE"]);
                                    objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                                    dt = objOrderUpdatesBal.GetCaseTransactionCode(objOrderUpdates, ref Err);
                                    if (dt.Rows.Count == 1)
                                    {
                                        // ViewState["NPCODE"] = dt.Rows[0]["ProceedingCode"].ToString();
                                        // ViewState["CDCODE"] = dt.Rows[0]["CaseDescriptionCode"].ToString();
                                        ViewState["NPCODE"] = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                                        ViewState["CDCODE"] = dt.Rows[0]["f_CaseDescription_Seq"].ToString();


                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Found!";
                                    }
                                    else
                                    {
                                        ViewState["CDCODE"] = "";
                                        ViewState["NPCODE"] = "";
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Not Found!";
                                    }
                                }
                                else
                                {

                                    Cleartext();
                                    //lblmsg.Text = "Order already exits for this Particular Hearing Date: " + txthearingdate.Text;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order already exits for this Particular Hearing Date: " + txtouOrderDate.Text;

                                }
                            }
                            else
                            {

                                Cleartext();
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "No Hearing found on particular date: " + txtouOrderDate.Text;

                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order Date Cann't be Greater than Todays date.. ";
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "The date selected In Order Date is less than the configuration settings. Contact application administrator.";

                    }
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

        protected void ddlCaseStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

            //try
            //{
            //    BindCaseStatus();
            //}
            //catch (Exception ex)
            //{

            //    ExceptionLog.LogException(ex, ex.Source);
            //}

        }

        private void BindCaseStatus()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                DataTable dt = objOrderUpdatesBal.GetCaseStatus(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCaseStatus.Items.Clear();
                        ddlCaseStatus.Items.Add(new ListItem("Please Select", "0"));
                        ddlCaseStatus.DataTextField = "name";
                        ddlCaseStatus.DataValueField = "code";
                        ddlCaseStatus.ToolTip = "Select case status";
                        ddlCaseStatus.DataSource = dt;
                        ddlCaseStatus.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        protected void ddlouJudgCatagory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objOrderUpdates = new OrderUpdates();
                if (Convert.ToString(ViewState["CDCODE"]) != "" && Convert.ToString(ViewState["NPCODE"]) != "")
                {
                    objCommon = new Common();
                    objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString().Trim()); //objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString().Trim(), ref Err);
                    //####GetCaseStage(objOrderUpdates.JudgementID);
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

        #region ####
        //protected void GetCaseStage(int JudgeID)
        //{
        //    try
        //    {
        //        objOrderUpdatesBal = new OrderUpdatesBal();
        //        objOrderUpdates = new BusinessObject.OrderUpdates();
        //        objOrderUpdates.CD_CODE = Convert.ToString(ViewState["CDCODE"]);
        //        objOrderUpdates.NP_CODE = Convert.ToString(ViewState["NPCODE"]);
        //        objOrderUpdates.JudgementID = JudgeID;
        //        #region ####
        //        //DataTable dt = objOrderUpdatesBal.GetAllCaseStage(objOrderUpdates, ref Err);
        //        //if (dt.Rows.Count > 0)
        //        //{
        //        //    ddlouCaseStage.DataSource = dt;
        //        //    ddlouCaseStage.DataValueField = "CODE";
        //        //    ddlouCaseStage.DataTextField = "CSTG_Name";
        //        //    ddlouCaseStage.DataBind();
        //        //    ddlouCaseStage.Items.Insert(0, "--Select--");
        //        //}
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }
        //}
        #endregion

        public void OrderHearingUpdate(string OrderSeq)
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                objCommon = new Common();
                // Panel1.Visible = true;

                DataSet ds = new DataSet();
                objOrderUpdates.OrderSeq = OrderSeq;/////./order reference number
                ds = objOrderUpdatesBal.GetOrderSelectID1(objOrderUpdates, ref Err);
                if (ds.Tables[1] != null)
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        bindGrid(ds.Tables[1]);
                        PanelFile.Visible = true;
                        ViewState["dt"] = ds.Tables[1];
                    }
                }
                else
                {
                    PanelFile.Visible = false;
                }
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows[0][0].ToString() != "")
                {

                    string Code = dt.Rows[0]["JudgementID"].ToString();//+ "-" + dt.Rows[0]["JudgementCode"].ToString();
                    //ddlouJudgCatagory.SelectedValue = dt.Rows[0]["JudgementID"].ToString() + "-" + dt.Rows[0]["JudgementCode"].ToString();
                    ddlouJudgCatagory.SelectedValue = dt.Rows[0]["JudgementID"].ToString();
                    ViewState["CaseTranSeq"] = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    DataTable ju = (DataTable)ViewState["Judge"];
                    DataRow[] dr = null;
                    dr = ju.Select("JudgementCode='" + Code + "'");
                    if (dr.Length > 0)
                    {
                        lbljudge.Text = dr[0][1].ToString();
                    }


                    ddlouOrderFavor.SelectedValue = dt.Rows[0]["OrderFavorTo"].ToString();

                    ddlCaseStatus.ClearSelection();
                    ddlCaseStatus.SelectedValue = Convert.ToString(dt.Rows[0]["f_Case_Status_Code"]).Trim();
                    lblFav.Text = dt.Rows[0]["OrderFavorTo"].ToString();

                    txtouDecreedAmt.Text = dt.Rows[0]["DecreadeAmount"].ToString();
                    lblDecr.Text = dt.Rows[0]["DecreadeAmount"].ToString();
                    txtouDescription.Text = dt.Rows[0]["Description"].ToString();
                    lbldescription.Text = dt.Rows[0]["Description"].ToString();
                    ViewState["NPCODE"] = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                    ViewState["CDCODE"] = dt.Rows[0]["f_CaseDescription_Seq"].ToString();
                    //ddlouJudgCatagory.SelectedValue = dt.Rows[0]["CaseDescriptionCode"].ToString();
                    //####GetCaseStage(Convert.ToInt32(dt.Rows[0]["JudgementID"].ToString()));
                    //ddlouCaseStage.SelectedValue = dt.Rows[0]["CaseStageId"].ToString() + "-" + dt.Rows[0]["CaseStageCode"].ToString() + "-" + dt.Rows[0]["f_casestage_seq"].ToString();
                    //####ddlouCaseStage.SelectedValue = dt.Rows[0]["f_casestage_seq"].ToString();
                    lblcasestage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    txtouCustomerName.Text = dt.Rows[0]["CustName"].ToString();
                    txtouLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txtouContractDate.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txtouOutstanding.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txtouMarketingExc.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txtouAssetDesc.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txtouCustCellNo.Text = dt.Rows[0]["CustMobile"].ToString();
                    txtouCustLandLine.Text = dt.Rows[0]["CustLandline"].ToString();
                    txtouContractBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txtouNPAIndicator.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    txtouContraNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txtouForComp.Text = dt.Rows[0]["CompanyName"].ToString();
                    lblouOrderRefNo.Text = dt.Rows[0]["OrderRefNo"].ToString();
                    lblref.Text = dt.Rows[0]["OrderRefNo"].ToString();
                    txtouOrderDate.Text = Convert.ToDateTime(dt.Rows[0]["DateOfOrder"].ToString()).ToString("dd/MM/yyyy");
                    lblOrder.Text = Convert.ToDateTime(dt.Rows[0]["DateOfOrder"].ToString()).ToString("dd/MM/yyyy");
                    //lblNaturePro.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    txtouProceedingRemark.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    lblProRema.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    // UpNPDetails.Update();
                    txtouHearingNo.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    lblHearing.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    // Uphrefrence.Update();
                    lnkouProcess.Visible = false;
                    //Image1.Visible = false;
                    txtouOrderDate.Enabled = false;
                    ddlouJudgCatagory.Enabled = true;
                    //####ddlouCaseStage.Enabled = true;
                    ddlouOrderFavor.Enabled = true;
                    txtouDecreedAmt.Enabled = true;
                    txtouDescription.Enabled = true;
                }
                else
                {

                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found";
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
                lblFormName.Text = "User Group - Add";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }



        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            string XmlDocType = "<root>";
            bool isValidFile = false;
            objUserLogin = new UserLogin();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new BusinessObject.OrderUpdates();
            objCommon = new Common();
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if (txtouOrderDate.Text == "DD/MM/YYYY")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                    }
                    //else if (lblouHearingId.Text == "")
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing ID Is Null";
                    //}
                    else if (ddlouJudgCatagory.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Judgement Catagory";
                    }
                    else if (ddldNP.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Nature of Proceeding.";
                    }
                    else if (ddldCD.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Case Description.";
                    }
                    else if (ddldCourtType.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Type.";
                    }
                    //else if (ddlCourtName.SelectedIndex == 0)
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Name.";
                    //}
                    else if (ddlCaseStatus.SelectedIndex == 0 && ddlouJudgCatagory.SelectedValue == "4")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Case Status.";
                    }
                    else
                    {
                        if (txtouOrderDate.Text != "DD/MM/YYYY")
                        {
                            // objOrderUpdates.Case_TransactionID = Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.Case_TransactionID = 0;
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.Next_Hearing_Date = Convert.ToDateTime(txtouOrderDate.Text);

                            objOrderUpdates.Abr = "CSO";
                            objOrderUpdates.Seq = 0;//Convert.ToInt32(ViewState["SequenceNo"]);
                            objOrderUpdates.OrderSeq = null;// "CSO" + Convert.ToString(ViewState["SequenceNo"]);
                            DataTable dt = new DataTable();
                            dt = objOrderUpdatesBal.GetOrderHearingDetail_Order(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.CaseNo = dt.Rows[0]["SysCaseNo"].ToString();
                                objOrderUpdates.ContractNumber = dt.Rows[0]["ContractNo"].ToString();
                                objOrderUpdates.CourtNumber = dt.Rows[0]["CourtCaseNo"].ToString();
                                objOrderUpdates.CaseDate = Convert.ToDateTime(dt.Rows[0]["CaseTranDate1"].ToString());
                                objOrderUpdates.AdvocateName = dt.Rows[0]["AdvocateName"].ToString();
                                objOrderUpdates.AdvocateSeq = dt.Rows[0]["f_Advocate_Seq"].ToString();

                            }

                            //objOrderUpdates.Case_TransactionID=Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.HearingID = 0; //Convert.ToInt32(lblouHearingId.Text);
                            //objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            dt = objOrderUpdatesBal.GetOrderHearingCount(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.HearingCount = Convert.ToInt32(dt.Rows[0][0].ToString());
                            }
                            objOrderUpdates.OredrRefNo = lblouOrderRefNo.Text;
                            // objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                            // objOrderUpdates.CaseStageCode =objCommon.GetCODE( ddlouCaseStage.SelectedValue.ToString().Trim(),ref Err);
                            //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                            //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();
                            objOrderUpdates.NatureProceeding = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.CourtNameSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString().Trim());//objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            //objOrderUpdates.JudgementCode =objCommon.GetCODE( ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                            objOrderUpdates.OrderDate = DateTime.ParseExact(txtouOrderDate.Text, "dd/MM/yyyy", null);
                            if (txtouDecreedAmt.Text != "")
                            {
                                objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                            }
                            else
                            {
                                objOrderUpdates.DecreadeAmount = 0;
                            }
                            objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                            objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.CustomerName = txtouCustomerName.Text;
                            objOrderUpdates.Description = txtouDescription.Text;
                            objOrderUpdates.CreatedIP = objUserLogin.LoginIP;
                            objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                            objOrderUpdates.CreatedBY = objUserLogin.UserName;
                            objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                            // objOrderUpdates.CaseStageCode = ddlouCaseStage.SelectedValue.ToString();
                            objOrderUpdates.CreatedByUname = objUserLogin.EntityName;
                            objOrderUpdates.CreatedID = objUserLogin.EntityID;
                            objOrderUpdates.CreatedType = objUserLogin.EntityType;
                            objOrderUpdates.Tran_Type = 'F';
                            objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                            objOrderUpdates.CaseStatusCode = ddlCaseStatus.SelectedValue.ToString().Trim();
                            objOrderUpdates.CaseStatusName = ddlCaseStatus.SelectedItem.ToString().Trim();
                            objOrderUpdates.OrderFavorName = ddlouOrderFavor.SelectedItem.ToString().Trim();
                            objOrderUpdates.OredrRefNo = Convert.ToString(ViewState["Orderref"]);//Convert.ToString(ViewState["Order"]);
                            //objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                            //objOrderUpdates.OrderID = Convert.ToInt32(dt.Rows[0]["OrderID"].ToString());
                            //objOrderUpdates.HearingID = Convert.ToInt32(dt.Rows[0]["HearingID"].ToString());
                            objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                            objOrderUpdates.OrderCount = Convert.ToInt32(Convert.ToString(ViewState["Order"]));
                            objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);
                            try
                            {

                                var dtt = (DataTable)ViewState["dt"];
                                //  string Err = string.Empty;


                                if (ViewState["dt"] != null)
                                {


                                    for (int i = 0; i < dtt.Rows.Count; i++)
                                    {
                                        objOrderUpdates.DocFileName = filename;
                                        objOrderUpdates.DocFilePath = FileToUpload;

                                        var count = 1;
                                        XmlDocType += "<DocumentDtl>";
                                        XmlDocType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                                        XmlDocType += "<Doc_FileName>" + dtt.Rows[i]["FileName"].ToString() + "</Doc_FileName>";
                                        XmlDocType += "<Doc_Filepath>" + dtt.Rows[i]["f_Doc_Filepath"].ToString() + "</Doc_Filepath>";
                                        XmlDocType += "<Doc_DMS_Id>" + objOrderUpdates.DocUploadId + "</Doc_DMS_Id>";
                                        XmlDocType += "<Doc_DMS_URL>" + objOrderUpdates.Doc_DMS_URL + "</Doc_DMS_URL>";
                                        XmlDocType += "<DocTypeCode>" + dtt.Rows[i]["DocTypeCod"].ToString() + "</DocTypeCode>";
                                        XmlDocType += "<DocTypeName>" + dtt.Rows[i]["DocTypeName"].ToString() + "</DocTypeName>";
                                        XmlDocType += "<DocId>" + dtt.Rows[i]["f_Pk_Document_ID"].ToString() + "</DocId>";
                                        XmlDocType += "</DocumentDtl>";
                                        count++;
                                        // objHearingUpdateBal.UpdateHearingDocument(HBO, ref Err);
                                    }
                                }
                                XmlDocType += "</root>";
                                //else
                                //{
                                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Upload File";
                                //}
                            }
                            catch (Exception)
                            {

                            }
                            finally
                            {
                                //ViewState["dt"] = null;
                            }

                            DataSet ds = new DataSet();
                            if (ViewState["Action"].ToString() != "Edit")
                            {
                                ds = objOrderUpdatesBal.OrderPassingData(objOrderUpdates, XmlDocType, ref Err);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Save Successfully with Order Ref No. " + ds.Tables[0].Rows[0]["OrderRefNo"].ToString();
                                    //ExceptionLog.DefaultRoutes();
                                    //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                    Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                                }
                                else
                                {
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed";
                                }
                            }
                            else
                            {
                                objOrderUpdates.OredrRefNo = lblouOrderRefNo.Text;
                                ds = objOrderUpdatesBal.UpdateOrderPassingData(objOrderUpdates, XmlDocType, ref Err);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully with Order Ref No. " + ds.Tables[0].Rows[0]["OrderRefNo"].ToString();
                                    Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                    //CHANGES - 28-11-2022
                                    //ExceptionLog.DefaultRoutes();
                                    //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                }
                                else
                                {
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed";
                                }
                            }



                        }
                        else
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Date Not in Proper Format";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    DataTable dt = new DataTable();
                    objOrderUpdates.OrderSeq = Convert.ToString(ViewState["Code"]);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(ddlouCaseStage.SelectedValue.ToString());
                    // objOrderUpdates.CaseStageCode =objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err));

                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString(); //objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString());// Convert.ToInt32(objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString(), ref Err));
                    //objOrderUpdates.JudgementCode = objCommon.GetCODE(ddlouJudgCatagory.SelectedValue.ToString(), ref Err); ;
                    if (txtouDecreedAmt.Text != "")
                    {
                        objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                    }
                    else
                    {
                        objOrderUpdates.DecreadeAmount = 0;
                    }
                    objOrderUpdates.Description = txtouDescription.Text;
                    objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                    objOrderUpdates.OrderFavorName = ddlouOrderFavor.SelectedItem.Text.ToString();
                    objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objOrderUpdates.UpdatedBy = objUserLogin.UserName;
                    objOrderUpdates.UpdatedIP = objUserLogin.LoginIP;
                    objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                    objOrderUpdates.UpdatedByUname = objUserLogin.EntityName;
                    objOrderUpdates.UpdatedID = objUserLogin.EntityID;
                    objOrderUpdates.UpdatedType = objUserLogin.EntityType;
                    objOrderUpdates.CaseStatusCode = ddlCaseStatus.SelectedValue.ToString().Trim();
                    objOrderUpdates.CaseStatusName = ddlCaseStatus.SelectedItem.ToString().Trim();
                    int result = objOrderUpdatesBal.HearingOrderUpdate(objOrderUpdates);

                    //objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    //objOrderUpdates.CaseStageCode = objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();// objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                    objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["CaseTranSeq"]);

                    objOrderUpdatesBal.UpdateHearingStage(objOrderUpdates, ref Err);
                    if (result == 1)
                    {
                        FileCode();
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully with Order Ref No." + ExceptionLog.Encrypt(lblouOrderRefNo.Text, true);
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //CHANGES - 28-11-2022    
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }


        protected void Master_SaveBtnClicked2(object sender, EventArgs e)
        {
            bool isValidFile = false;
            objUserLogin = new UserLogin();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new BusinessObject.OrderUpdates();
            objCommon = new Common();
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if (txtouOrderDate.Text == "DD/MM/YYYY")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                    }
                    else if (lblouHearingId.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing ID Is Null";
                    }
                    else if (ddlouJudgCatagory.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Judgement Catagory";
                    }
                    //####else if (ddlouCaseStage.SelectedIndex == 0)
                    //####{
                    //####    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //####    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "select Case Stage";
                    //####}
                    else if (ddldNP.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Nature of Proceeding.";
                    }
                    else if (ddldCD.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Case Description.";
                    }
                    else if (ddldCourtType.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Type.";
                    }
                    else if (ddlCourtName.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Name.";
                    }
                    else
                    {
                        if (txtouOrderDate.Text != "DD/MM/YYYY")
                        {
                            // objOrderUpdates.Case_TransactionID = Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.Case_TransactionID = 0;
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.Next_Hearing_Date = Convert.ToDateTime(txtouOrderDate.Text);

                            objOrderUpdates.Abr = "CSO";
                            objOrderUpdates.Seq = 0;//Convert.ToInt32(ViewState["SequenceNo"]);
                            objOrderUpdates.OrderSeq = null;// "CSO" + Convert.ToString(ViewState["SequenceNo"]);
                            DataTable dt = new DataTable();
                            dt = objOrderUpdatesBal.GetOrderHearingDetail_Order(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.CaseNo = dt.Rows[0]["SysCaseNo"].ToString();
                                objOrderUpdates.ContractNumber = dt.Rows[0]["ContractNo"].ToString();
                                objOrderUpdates.CourtNumber = dt.Rows[0]["CourtCaseNo"].ToString();
                                objOrderUpdates.CaseDate = Convert.ToDateTime(dt.Rows[0]["CaseTranDate1"].ToString());
                                objOrderUpdates.AdvocateName = dt.Rows[0]["AdvocateName"].ToString();
                                objOrderUpdates.AdvocateSeq = dt.Rows[0]["f_Advocate_Seq"].ToString();

                            }

                            //objOrderUpdates.Case_TransactionID=Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.HearingID = 0; //Convert.ToInt32(lblouHearingId.Text);
                            //objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            dt = objOrderUpdatesBal.GetOrderHearingCount(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.HearingCount = Convert.ToInt32(dt.Rows[0][0].ToString());
                            }
                            objOrderUpdates.OredrRefNo = lblouOrderRefNo.Text;
                            // objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                            // objOrderUpdates.CaseStageCode =objCommon.GetCODE( ddlouCaseStage.SelectedValue.ToString().Trim(),ref Err);
                            //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                            //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();
                            objOrderUpdates.NatureProceeding = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.CourtNameSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString().Trim());//objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            //objOrderUpdates.JudgementCode =objCommon.GetCODE( ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                            objOrderUpdates.OrderDate = DateTime.ParseExact(txtouOrderDate.Text, "dd/MM/yyyy", null);
                            if (txtouDecreedAmt.Text != "")
                            {
                                objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                            }
                            else
                            {
                                objOrderUpdates.DecreadeAmount = 0;
                            }
                            objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                            objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.CustomerName = txtouCustomerName.Text;
                            objOrderUpdates.Description = txtouDescription.Text;
                            objOrderUpdates.CreatedIP = objUserLogin.LoginIP;
                            objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                            objOrderUpdates.CreatedBY = objUserLogin.UserName;
                            objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                            // objOrderUpdates.CaseStageCode = ddlouCaseStage.SelectedValue.ToString();
                            objOrderUpdates.CreatedByUname = objUserLogin.EntityName;
                            objOrderUpdates.CreatedID = objUserLogin.EntityID;
                            objOrderUpdates.CreatedType = objUserLogin.EntityType;
                            objOrderUpdates.Tran_Type = 'F';
                            objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                            objOrderUpdates.CaseStatusCode = ddlCaseStatus.SelectedValue.ToString().Trim();
                            objOrderUpdates.CaseStatusName = ddlCaseStatus.SelectedItem.ToString().Trim();
                            //SaveFile();
                            dt = objOrderUpdatesBal.OrderPassing(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {

                                /// FileCode();

                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Save Successfully with Order Ref No. " + lblouOrderRefNo.Text;
                                objOrderUpdates.OredrRefNo = Convert.ToString(ViewState["Orderref"]);//Convert.ToString(ViewState["Order"]);
                                objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                                objOrderUpdates.OrderID = Convert.ToInt32(dt.Rows[0]["OrderID"].ToString());
                                //objOrderUpdates.HearingID = Convert.ToInt32(dt.Rows[0]["HearingID"].ToString());
                                objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                                objOrderUpdates.OrderCount = Convert.ToInt32(Convert.ToString(ViewState["Order"]));
                                objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                                objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);

                                int Horder = objOrderUpdatesBal.UpdateOrderCount(objOrderUpdates);
                                Horder = objOrderUpdatesBal.UpdateHearingOrderID(objOrderUpdates);

                                // objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                                // objOrderUpdates.CaseStageCode = objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                                //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();
                                //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                                objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);

                                objOrderUpdatesBal.UpdateHearingStage(objOrderUpdates, ref Err);
                                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                //CHANGES - 28-11-2022
                                //ExceptionLog.DefaultRoutes();
                                //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                            }
                            else
                            {
                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed";
                            }
                        }
                        else
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Date Not in Proper Format";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    DataTable dt = new DataTable();
                    objOrderUpdates.OrderSeq = Convert.ToString(ViewState["Code"]);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(ddlouCaseStage.SelectedValue.ToString());
                    // objOrderUpdates.CaseStageCode =objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err));

                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString(); //objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString());// Convert.ToInt32(objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString(), ref Err));
                    //objOrderUpdates.JudgementCode = objCommon.GetCODE(ddlouJudgCatagory.SelectedValue.ToString(), ref Err); ;
                    if (txtouDecreedAmt.Text != "")
                    {
                        objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                    }
                    else
                    {
                        objOrderUpdates.DecreadeAmount = 0;
                    }
                    objOrderUpdates.Description = txtouDescription.Text;
                    objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                    objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objOrderUpdates.UpdatedBy = objUserLogin.UserName;
                    objOrderUpdates.UpdatedIP = objUserLogin.LoginIP;
                    objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                    objOrderUpdates.UpdatedByUname = objUserLogin.EntityName;
                    objOrderUpdates.UpdatedID = objUserLogin.EntityID;
                    objOrderUpdates.UpdatedType = objUserLogin.EntityType;
                    objOrderUpdates.CaseStatusCode = ddlCaseStatus.SelectedValue.ToString().Trim();
                    objOrderUpdates.CaseStatusName = ddlCaseStatus.SelectedItem.ToString().Trim();
                    int result = objOrderUpdatesBal.HearingOrderUpdate(objOrderUpdates);

                    //objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    //objOrderUpdates.CaseStageCode = objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();// objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                    objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["CaseTranSeq"]);

                    objOrderUpdatesBal.UpdateHearingStage(objOrderUpdates, ref Err);
                    if (result == 1)
                    {
                        FileCode();
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully with Order Ref No." + ExceptionLog.Encrypt(lblouOrderRefNo.Text, true);
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //CHANGES - 28-11-2022    
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }




        public void FileCode()
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            bool isValidFile = false;
            int sizeKB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeKB"]);
            int sizeMB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeMB"]);
            string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
            string[] st = Extinction.Split(',');

            string ContentType = System.IO.Path.GetExtension(fileupload.FileName);
            for (int i = 0; i <= st.Length - 1; i++)
            {
                if (st[i] == ContentType)
                {
                    isValidFile = true;
                    break;
                }
            }
            if (fileupload.HasFile)
            {
                HttpFileCollection uploadedFile = Request.Files;
                for (int i = 0; i < uploadedFile.Count; i++)
                {
                    HttpPostedFile hpf = uploadedFile[i];
                    if (hpf.ContentLength > 0)
                    {
                        //hpf.SaveAs(Server.MapPath("MyFiles") + "\\" +
                        //  Path.GetFileName(hpf.FileName));
                        string FilePath = string.Empty;


                        // int filesize = fileupload.PostedFile.ContentLength;
                        int filesize = hpf.ContentLength;
                        if (sizeMB != 0)
                        {
                            if ((hpf.ContentLength) / 1048576 * sizeMB > sizeMB)
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeMB + " MB..!!";
                                ((UpdatePanel)this.Master.FindControl("update")).Update();
                                // return ;
                            }
                        }
                        else
                        {
                            if ((hpf.ContentLength) / 1024 > sizeKB)
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeKB + " KB..!!";
                                ((UpdatePanel)this.Master.FindControl("update")).Update();
                                //return ;
                            }

                        }

                        string file = Path.GetFileName(hpf.FileName);
                        filename = "OrderUpdate" + "_" + DateTime.Now.ToString("MMddyyyyhhmmss") + ContentType;
                        //give path where to store file

                        Fpath = ConfigurationManager.AppSettings["HearingUpdate_Upload_Path"].ToString() + filename;


                        //if (Extension.ToLower() != ".pdf")
                        if (!isValidFile)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid file!!!";
                            ((UpdatePanel)this.Master.FindControl("update")).Update();
                            // return false;
                        }
                        else
                        {

                            FileToUpload = Fpath;  //Save as location is FileToUpload
                        }

                        //added for nc 02.07.2016 start
                        //Validate Uploaded Content
                        //added for nc 02.07.2016 start
                        Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                        imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });
                        imageHeader.Add("BMP", new byte[] { 0x42, 0x4D });
                        imageHeader.Add("GIF", new byte[] { 0x47, 0x49, 0x46, 0x38 });
                        imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });
                        imageHeader.Add("TXT", new byte[] { 0x73, 0x74, 0x72, 0x69 });
                        imageHeader.Add("PDF", new byte[] { 0x25, 0x50, 0x44, 0x46 });
                        imageHeader.Add("DOCX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        imageHeader.Add("DOC", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        imageHeader.Add("CSV", new byte[] { 0X53, 0X52, 0X4D, 0X5F });
                        //added for nc 02.07.2016 end
                        byte[] header;
                        string fileExt;

                        fileExt = hpf.FileName.Substring(hpf.FileName.LastIndexOf('.') + 1).ToUpper();
                        byte[] tmp = imageHeader[fileExt];
                        header = new byte[tmp.Length];
                        fileupload.FileContent.Read(header, 0, header.Length);

                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            fileupload.PostedFile.SaveAs(FileToUpload);
                        }
                        //fileupload.PostedFile.SaveAs(FileToUpload);
                        objOrderUpdates.DocFileName = filename;
                        objOrderUpdates.DocFilePath = FileToUpload;
                        objOrderUpdatesBal.UpdateHearingDocument(objOrderUpdates, ref Err);
                        //if (CompareArray(tmp, header) == true)
                        //{
                        //    // fileupload.PostedFile.SaveAs(Server.MapPath("~/Test/") + file);  // Test in local folder
                        //    fileupload.PostedFile.SaveAs(FileToUpload);
                        //    objKaizen.DocumentName = file;
                        //    objKaizen.DocumentPath = FileToUpload;
                        //}
                        //else
                        //{
                        //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please check File Format";
                        //    ((UpdatePanel)this.Master.FindControl("update")).Update();
                        //    fileupload.Focus();
                        //}
                    }
                    else
                    {
                        objOrderUpdates.DocFileName = "";
                        objOrderUpdates.DocFilePath = "";
                    }





                }
            }
        }
        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                //Panel1.Visible = false;
                divOrderDetail.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            try
            {
                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx");
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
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
                lblFormName.Text = "Hearing Updates - Search";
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
                lblFormName.Text = "Hearing Updates Search";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void Cleartext()
        {
            try
            {
                //tblHearingOrder.Visible = false;
                txtouHearingNo.Text = "";
                txtouProceedingRemark.Text = "";
                txtouDecreedAmt.Text = "";
                txtouDescription.Text = "";
                lblouHearingId.Text = "";
                //####ddlouCaseStage.Items.Clear();
                //####ddlouCaseStage.Items.Insert(0, "--Please select--");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void chkSearch_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkSearch.Checked)
            //{
            //    ddlSearchBY.Enabled = true;
            //}
            //else
            //{
            //    ddlSearchBY.SelectedValue = "0";
            //    ddlSearchBY.Enabled = false;
            //    txtSearch.Text = "";
            //    txtSearch.Enabled = false;
            //}
        }

        protected void chkDate_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkDate.Checked)
            //{
            //    Image1.Enabled = true;
            //    Image2.Enabled = true;
            //}
            //else
            //{
            //    Image1.Enabled = true;
            //    Image2.Enabled = true;
            //    txtouToDate.Text = "DD/MM/YYYY";
            //    txtouFromDate.Text = "DD/MM/YYYY";
            //}
        }

        #region Modified On 17/12/2013.

        private void BindNatureProceeding()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                DataTable dt = objOrderUpdatesBal.GetNatureProceeding(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldNP.Items.Clear();
                        ddldNP.Items.Add(new ListItem("Please Select", "0"));
                        ddldNP.DataTextField = "NP_NAME";
                        ddldNP.DataValueField = "NP_Code";
                        ddldNP.ToolTip = "Select Proceeding";
                        ddldNP.DataSource = dt;
                        ddldNP.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        private void BindCourtType(string NP_Code, string CD_Code)
        {
            string Err = string.Empty;
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new OrderUpdates();
            DataTable dt = new DataTable();
            try
            {
                objOrderUpdates.NP_CODE = NP_Code;
                objOrderUpdates.CD_CODE = CD_Code;
                dt = objOrderUpdatesBal.GetCourtType(objOrderUpdates, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldCourtType.DataTextField = "NAME";
                        ddldCourtType.DataValueField = "CODE";
                        ddldCourtType.Items.Clear();
                        ddldCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddldCourtType.DataSource = dt;
                        ddldCourtType.ToolTip = "Select Court Type";
                        ddldCourtType.DataBind();
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                    else
                    {
                        ddldCourtType.Items.Clear();
                        ddldCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        private void BindCourtName()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new OrderUpdates();
            DataTable dt = new DataTable();
            try
            {
                objOrderUpdates.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                objOrderUpdates.JuridictionSEQCode = hdouJurisdictionCode.Value;
                dt = objOrderUpdatesBal.GetCourtName(objOrderUpdates, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.DataTextField = "NAME";
                        ddlCourtName.DataValueField = "CODE";
                        ddlCourtName.ToolTip = "Select Court Name";
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.DataSource = dt;
                        ddlCourtName.DataBind();
                    }
                    else
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {

            }
        }

        public void BindDropDown()
        {
            try
            {
                BindNatureProceeding();
                //BindCourtType();
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        protected void ddldNP_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCaseDesc();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void ddldCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                BindCourtName();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void ddlCourtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
        }

        protected void ddldCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //ddldCourtType.Items.Clear();
                string NP_Code = ddldNP.SelectedValue.ToString();
                string CD_Code = ddldCD.SelectedValue.ToString();
                BindCourtType(NP_Code, CD_Code);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private void BindCaseDesc()
        {
            objCommon = new Common();
            try
            {
                if (ddldNP.SelectedValue != "")
                {
                    string Err = string.Empty;
                    objOrderUpdatesBal = new OrderUpdatesBal();
                    objOrderUpdates = new OrderUpdates();
                    // CRO.NatureProceedingSEQCode = Convert.ToString(objCommon.GetSEQCode(ddldNP.SelectedValue.ToString(),ref Err));
                    objOrderUpdates.NP_CODE = ddldNP.SelectedValue.ToString();
                    DataTable dTable = objOrderUpdatesBal.GetCaseDescriptionByNPCode(objOrderUpdates, ref Err);
                    if (Err == "")
                    {
                        if (dTable.Rows.Count > 0)
                        {
                            ddldCD.DataTextField = "CD_NAME";
                            ddldCD.DataValueField = "CD_CODE";
                            ddldCD.Items.Clear();
                            ddldCD.Items.Add(new ListItem("Please Select", "0"));
                            ddldCD.DataSource = dTable;
                            ddldCD.ToolTip = "Select Case Description";
                            ddldCD.DataBind();
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return;
                    }
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        public void GetAllPreviousHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HearingUpdate HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseNo = Convert.ToString(Session["CaseNo"]);
                dt = objHearingUpdateBal.PreviousOrderDetail(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (dt != null)
                {
                    gvData.DataSource = dt;
                    gvData.DataBind();
                    pPrevHearing.Visible = true;
                }
                else
                {
                    pPrevHearing.Visible = false;
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

        }
        protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            string ideaid = Convert.ToString(FilePath.Value);
            string filename = ideaid;
            string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
            string ContentType = System.IO.Path.GetExtension(filename);
            Response.ContentType = Extinction;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filename));
            Response.WriteFile(filename);
            Response.End();
        }

        protected void EditFile(object sender, EventArgs e)
        {
            GridView.DataSource = null;
            GridView.DataBind();
            string OrderRefNo = Convert.ToString(((sender as LinkButton).CommandArgument));
            OrderHearingUpdate(OrderRefNo);
            ViewState["Action"] = "Edit";
        }

        private void fnEnableControls()
        {
            txtouHearingNo.Enabled = false;
            txtouProceedingRemark.Enabled = false;
            ddldNP.Enabled = false;
            ddldCD.Enabled = false;
            ddldCourtType.Enabled = false;
            ddlCourtName.Enabled = false;
        }

        public void GetDMSfile(string DocID)
        {
            try
            {

                //DocID = "4352342";
                WebClient client = new WebClient();
                client.Headers.Add("Content-Type:application/json"); //Content-Type  
                client.Headers.Add("Accept:application/json");
                string result = client.DownloadString("http://172.30.21.230:5004/WA_EP_CORE_LEGAL_DMS_API/api/LegalDocDMS/GenerateLegalDoc?DocID=" + DocID);


                //string result = client.DownloadString("http://localhost:60954/api/LegalDocDMS/GenerateLegalDoc?DocID=4352342");


                var result1 = JsonConvert.DeserializeObject<string>(result);

                RootObject obj = JsonConvert.DeserializeObject<RootObject>(result1);
                if (obj.message.Contains("File downloaded"))
                {
                    string fileName = obj.documentName;
                    var bytes = Convert.FromBase64String(obj.docContent);
                    string[] stringParts = obj.documentName.Split(new char[] { '.' });
                    string strType = stringParts[1];
                    Response.Clear();
                    Response.ClearContent();
                    Response.ClearHeaders();
                    Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                    //Set the content type as file extension type  
                    Response.ContentType = strType;
                    //Write the file content  
                    this.Response.BinaryWrite(bytes);
                    this.Response.End();


                }



            }
            catch (WebException ex)
            {
                throw ex;
            }
        }
        #endregion

        protected void GridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            HiddenField DocDMSID = (HiddenField)row.FindControl("DocDMSID");
            //string ideaid = Convert.ToString(DocDMSID.Value);
            if (DocDMSID.Value != "")
            {
                GetDMSfile(Convert.ToString(DocDMSID.Value));
            }
            else
            {
                string filename = Convert.ToString(FilePath.Value);
                string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
                string ContentType = System.IO.Path.GetExtension(filename);
                Response.ContentType = Extinction;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filename));
                Response.WriteFile(filename);
                Response.End();
            }
        }
    }
}