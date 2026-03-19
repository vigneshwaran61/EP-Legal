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
using System.IO;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json;
using System.Net;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class HearingUpdates : System.Web.UI.Page
    {
        string Status = string.Empty;
        string strFileName = string.Empty;
        string strFilePath = string.Empty;
        string FileToUpload;
        string filename;
        string Company = string.Empty;
        string Fpath = string.Empty;
        Sequence.WebService objsequence = new Sequence.WebService();
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        Common objCommon = null;
        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            fileupload.Attributes["onchange"] = "UploadFile(this)";
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022

                Response.Redirect("~/Error/ErrorPage.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {
                try
                {
                    pHeader.Visible = true;
                    setDateToReadOnly();

                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    SetMenuBarButtons(false, false, false, true, true, false, false);
                    //if (Request.QueryString["Code"] != null)
                    //{
                    //    lblFormName.Text = "Hearing Updates - Edit";
                    //    pHeader.Visible = false;
                    //    ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                    //    ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                    //    HearingDetails(Convert.ToString(Request.QueryString["Code"]));

                    //}
                    if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Hearing Updates - Add";
                    }
                    if (Request.QueryString["Code"] != null)
                    {
                        lblFormName.Text = "Hearing Updates - Edit";

                        pHeader.Visible = false;

                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                        HearingDetails(Convert.ToString(Request.QueryString["Code"]));

                    }
                    else if (Convert.ToString(Session["Event"]) == " : Edit")
                    {
                        Session["CaseNo"] = Request.QueryString["SeqCode"];
                        string Err = string.Empty;
                        lblFormName.Text = "Hearing Updates - Add";
                        //SetMenuBarButtons(false, false, false, true, true, false, false);

                        SetMenuBarButtons(false, false, true, true, false, false, false);
                        UserLogin objUserLogin = new UserLogin();
                        objUserLogin = (UserLogin)Session["objUserLogin"];
                        string RowId = Convert.ToString(Session["CaseNo"]);
                        string REPORTINGTO = GetHearingCaseNo(RowId, ref Err);


                        if (REPORTINGTO.Trim() == objUserLogin.EntityCode)
                        {
                            // Status = "REV";
                            fileHide.Visible = false;
                            Tr1.Visible = false;
                            ViewState["Status"] = "REV";
                            rem1.Visible = true;
                            rem.Visible = true;
                            rem2.Visible = true;
                            txthunexthdate.Enabled = false;
                            txtRequsitionRemark.Enabled = false;
                            txthuremark.Enabled = false;
                        }
                        else
                        {
                            //Status = "PEN";
                            ViewState["Status"] = "PEN";
                            rem1.Visible = false;
                            rem.Visible = false;
                            rem2.Visible = false;
                            fileHide.Visible = true;
                            Tr1.Visible = true;
                        }
                        CaseClosureBAL obj = new CaseClosureBAL();
                        DataSet dt = obj.GetCaseNo(RowId, ref Err);


                        //rem1.Visible = false;
                        //rem.Visible = false;
                        //rem2.Visible = false;
                        FillDocType();
                        Bind_casedtl(RowId);
                        pPrevHeader.Visible = true;
                        pHeader.Visible = false;

                        if (dt.Tables[1].Rows.Count > 0 && dt.Tables[1].Rows[0]["Status"].ToString().ToLower() == "close"
                                                   || dt.Tables[2].Rows[0]["JudgementID"].ToString() == "4")
                        {
                            SetMenuBarButtons(false, false, false, true, false, false, false);
                            pDetail.Enabled = false;
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Already has been Closed.";

                            //setToReadOnly();

                        }

                    }
                    else
                    {
                        Session["Event"] = "";
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //  Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }

                }
                catch (Exception ex)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ExceptionLog.LogException(ex, ex.Source);
                }
            }
        }

        public string GetHearingCaseNo(string CaseNo, ref string Err)
        {
            string strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            object result;
            //DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CaseNo", CaseNo);
            param[1] = new SqlParameter("@LoggedInUser", objUserLogin.EntityCode);
            //param[2] = new SqlParameter("@CaseDescription_Seq", HBO.CaseDescriptionCode);
            result = SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "usp_Get_Reporting_V4", param);
            try
            {
                return Convert.ToString(result);

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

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
                    Panel1.Visible = true;
                    dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("FileName");
                    dt.Columns.Add("FileExten");
                    dt.Columns.Add("DocTypeCod");
                    dt.Columns.Add("DocTypeName");
                    dt.Columns.Add("f_Doc_Filepath");
                }

                // generate the data you want to insert
                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["DocTypeCod"] = ddlDocType.SelectedValue;
                dr["DocTypeName"] = ddlDocType.SelectedItem.Text;
                dr["FileName"] = strFileName;
                dr["f_Doc_Filepath"] = strFilePath;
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


        //protected void button1_Click(object sender, EventArgs e)
        //{


        //    // Check File Prasent or not
        //    if (fileupload.HasFile)
        //    {
        //        int filecount = 0;
        //        int fileuploadcount = 0;
        //        //check No of Files Selected
        //        HttpFileCollection uploadedFiles = Request.Files;

        //        if (filecount <= 100)
        //        {
        //            var data = BinbFile(uploadedFiles);
        //            bindGrid(data);
        //        }
        //    }
        //}

        //private DataTable BinbFile(HttpFileCollection uploadedFiles)
        //{
        //    var dt = new DataTable();
        //    dt = (DataTable)ViewState["dt"];

        //    for (int i = 0; i < uploadedFiles.Count; i++)
        //    {
        //        HttpPostedFile hpf = uploadedFiles[i];

        //        if (dt == null)
        //        {
        //            Panel1.Visible = true;
        //            dt = new DataTable();
        //            dt.Clear();
        //            dt.Columns.Add("FileName");
        //            // dt.Columns.Add("FileExten");
        //        }

        //        // generate the data you want to insert
        //        DataRow dr = dt.NewRow();

        //        // insert in the new place
        //        dr["FileName"] = Path.GetFileName(hpf.FileName);
        //        //  dr["FileExten"] = Path.GetExtension(hpf.FileName);
        //        dt.Rows.Add(dr);
        //    }

        //    ViewState["dt"] = dt;
        //    return dt;

        //}
        //private void bindGrid(DataTable dt)
        //{
        //    GridView.DataSource = dt;
        //    GridView.DataBind();
        //}
        //protected void DeleteFile(object sender, EventArgs e)
        //{
        //    var fileName = Convert.ToString(((sender as LinkButton).CommandArgument));
        //    var dt = (DataTable)ViewState["dt"];

        //    for (int i = dt.Rows.Count - 1; i >= 0; i--)
        //    {
        //        DataRow dr = dt.Rows[i];
        //        if (dr["FileName"].Equals(fileName))
        //            dr.Delete();
        //    }
        //    dt.AcceptChanges();

        //    ViewState["dt"] = dt;
        //    bindGrid(dt);
        //}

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

        protected void btnhusearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validate_Search())
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void gvbtnSelect_click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                Label lblSysCaseNo = (Label)gvhuCaseData.Rows[RowId].FindControl("lblSysCaseNo");

                ViewState["CaseNo"] = lblSysCaseNo.Text;
                string Rowid = lblSysCaseNo.Text.Trim();
                Bind_casedtl(Rowid);
                pPrevHeader.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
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
        protected void lnkbtnShowPrevHearing_Click(object sender, EventArgs e)
        {
            try
            {
                GetAllPreviousHearingDetail();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        //protected void ddlhuCotcasstg_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string CaseStageCode = ddlhuCotcasstg.SelectedValue.Trim();
        //    string CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim(); ;
        //    FillSubCaseStage(CaseStageCode, CaseStageName);
        //}

        #endregion
        #region Function
        private void FillJuricBranch()
        {
            string Err = string.Empty;
            objsession = HttpContext.Current.Session;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            string strUserName = string.Empty;
            // strUserName = objUserLogin.UserName;
            strUserName = objUserLogin.EntityID;
            try
            {
                dTable = objHearingUpdateBal.GetJuricdictionBranch(strUserName, ref Err);
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlhuJuridic_Branch.DataTextField = "BRNDES";
                        ddlhuJuridic_Branch.DataValueField = "branch";
                        ddlhuJuridic_Branch.ToolTip = "Select Jurisdiction";
                        ddlhuJuridic_Branch.DataSource = dTable;
                        ddlhuJuridic_Branch.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objHearingUpdateBal = null;
            }

        }
        private void BindGrid()
        {
            try
            {
                DataTable dTable1 = new DataTable();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;

                if (ddlhuJuridic_Branch.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Branch!!";

                    ddlhuJuridic_Branch.Focus();
                }
                else
                {
                    dTable1 = SearchHearingUpdate();
                    if (dTable1.Rows.Count != 0)
                    {
                        gvhuCaseData.DataSource = dTable1;
                        gvhuCaseData.DataBind();
                        // this.gvhuCaseData.Visible = true;
                        pGrid.Visible = true;
                        pDetail.Visible = false;
                    }
                    else
                    {
                        pGrid.Visible = false;
                        pDetail.Visible = false;
                        pPrevHeader.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected DataTable SearchHearingUpdate()
        {
            HBO = new HearingUpdate();
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            string Err = string.Empty;
            try
            {
                if (ddlhuJuridic_Branch.SelectedValue != "0")
                {
                    if (ddlhuJuridic_Branch.SelectedValue != "")
                    {
                        HBO.JurisdictionID = ddlhuJuridic_Branch.SelectedValue.ToString().Trim();
                    }
                    if (ddlSearchBY.SelectedValue == "1")
                    {
                        HBO.ContractNo = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "2")
                    {
                        HBO.CourtCaseNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "3")
                    {
                        HBO.CaseNo = txtSearch.Text.Trim();
                    }

                    if ((txthufrom.Text == "DD/MM/YYYY") || (txthufrom.Text == ""))
                    {
                        HBO.StartDt = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_StartDt = convertTo_MMDDYYYY(txthufrom.Text);
                        HBO.StartDt = Convert.ToDateTime(s_StartDt);
                    }
                    if ((txthuto.Text == "DD/MM/YYYY") || (txthuto.Text == ""))
                    {

                        HBO.EndDt = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_EndDt = convertTo_MMDDYYYY(txthuto.Text);
                        HBO.EndDt = Convert.ToDateTime(s_EndDt);
                    }
                }
                else
                {
                    HBO.StartDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    HBO.EndDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                }
                dTable = objHearingUpdateBal.UpdateHearingSearch(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            finally
            {

            }
            return dTable;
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
        private void Bind_casedtl(string strId)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = "";

            HBO.CaseTransaction_seq = strId;
            dt = objHearingUpdateBal.HearingDetail(HBO, ref Err);
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            //ViewState["SequenceNo"] = objsequence.GetLegalSequenceForHearingNo();

            lblhuhrno.Text = "CSH";// + Convert.ToString(ViewState["SequenceNo"]);
            try
            {
                if (dt.Rows[0][0].ToString() != "")
                {
                    pGrid.Visible = false;
                    pDetail.Visible = true;
                    txthuLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    //string SysCase = dt.Rows[0]["SysCaseNo"].ToString();
                    txthuConDt.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txthuOutstnd.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txthuMarkExe.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txthuAssest.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txthuCustCell.Text = dt.Rows[0]["CustMobile"].ToString();
                    txthuCustLandline.Text = dt.Rows[0]["CustLandline"].ToString();
                    txthuConBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txthuNPAIndi.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    TxthuConNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txthuFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txthuCompany.Text = dt.Rows[0]["CompanyName"].ToString();
                    txthuprocname.Text = dt.Rows[0]["ProceedingName"].ToString();
                    txthuprehdate.Text = dt.Rows[0]["PDate"].ToString();
                    txthuCustName.Text = dt.Rows[0]["CustName"].ToString();
                    txtRequsitionRemark.Text = dt.Rows[0]["f_RequsitionRemark"].ToString();
                    txtReviewerRemark.Text = dt.Rows[0]["f_ReviewerRemark"].ToString();
                    txthuremark.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    txtReviewerRemark.Text = dt.Rows[0]["f_ReviewerRemark"].ToString();
                    // lblhuhrno.Text = SysCase + "/H/" + (Convert.ToInt32(GetHeraingCount(strId)) + 1).ToString(); 
                    // ViewState["CaseNo"] = dt.Rows[0]["SysCaseNo"].ToString();
                    txtSysCaseno.Text = dt.Rows[0]["SysCaseNo"].ToString();
                    txtCourtCaseno.Text = dt.Rows[0]["CourtCaseNo"].ToString();
                    txthunexthdate.Text = dt.Rows[0]["Next_Hearing_Date"].ToString();
                    ViewState["DateFiling"] = dt.Rows[0]["PDate"].ToString();
                    txtHeaderId.Value = dt.Rows[0]["HearingID"].ToString();
                    //ViewState["Prev_CourtCaseID"] = dt.Rows[0]["CourtCaseStageID"].ToString();
                    //ViewState["Prev_CourtCaseCode"] = dt.Rows[0]["CourtCaseStageCode"].ToString();
                    ViewState["Prev_CourtCaseName"] = dt.Rows[0]["CaseStageName"].ToString();
                    ViewState["Prev_CourtCaseSeq"] = dt.Rows[0]["CaseStageSeq"].ToString();
                    //FillCase();
                    //if (dt.Rows[0]["CaseStageSeq"].ToString() != "")
                    //{
                    //    //ddlhuCotcasstg.SelectedValue = dt.Rows[0]["CourtCaseStageID"].ToString().Trim() + "-" + dt.Rows[0]["CourtCaseStageCode"].ToString().Trim() + "-" + dt.Rows[0]["CaseStageSeq"].ToString().Trim();
                    //    ddlhuCotcasstg.SelectedValue = dt.Rows[0]["CaseStageSeq"].ToString().Trim();
                    //}
                    //if (!string.IsNullOrEmpty(dt.Rows[0]["SubCaseStageSeq"].ToString()))
                    //{
                    //    ddlSubCaseStage.SelectedValue = dt.Rows[0]["SubCaseStageSeq"].ToString().Trim();
                    //}
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    txthunexthdate.Enabled = true;
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";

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
                //FillCase();
            }
        }
        private string GetHeraingCount(string strcaseNo)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            string Err = "";
            string strhearingCount = string.Empty;
            try
            {
                HBO.CaseNo = strcaseNo;
                strhearingCount = objHearingUpdateBal.GetHearingCount(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return strhearingCount;
        }

        #region Commented.
        /*
        private void FillCase()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
            string Err = "";
            dTable = objHearingUpdateBal.GetCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlhuCotcasstg.Items.Clear();
                        ddlhuCotcasstg.Items.Add(new ListItem("Please select", "0"));
                        ddlhuCotcasstg.DataSource = dTable;
                        ddlhuCotcasstg.DataValueField = "Code1";
                        ddlhuCotcasstg.DataTextField = "NAme";
                        ddlhuCotcasstg.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
            finally
            {
                objHearingUpdateBal = null;
            }

        }
        private void FillSubCaseStage(string CaseStageCode, string CaseStageName)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseStageCode = CaseStageCode;// Convert.ToString(ViewState["CaseNo"]);
            HBO.CaseStageName = CaseStageName;
            string Err = "";
            dTable = objHearingUpdateBal.GetSubCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem("Please select", "0"));
                        ddlSubCaseStage.DataSource = dTable;
                        ddlSubCaseStage.DataValueField = "CODE";
                        ddlSubCaseStage.DataTextField = "NAME";
                        ddlSubCaseStage.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
            finally
            {
                objHearingUpdateBal = null;
            }
        }
        */
        #endregion

        public Object SetInsertValue(HearingUpdate HBO)
        {
            DataTable dt = new DataTable();
            DataTable dt_Prev_Hearingdtl = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objCommon = new Common();
            string Err = string.Empty;
            try
            {
                dt = GetHearingDetail();

                if (dt.Rows.Count > 0)
                {
                    // HBO.CaseTransactionID = Convert.ToString(dt.Rows[0]["CaseTransactionID"]);
                    HBO.CaseNo = txtSysCaseno.Text;
                    HBO.CaseTransaction_seq = Convert.ToString(Session["CaseNo"]);
                    //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    HBO.CourtCaseNumber = Convert.ToString(dt.Rows[0]["CourtCaseNo"]);
                    HBO.ContractNo = Convert.ToString(dt.Rows[0]["ContractNo"]);
                    HBO.AdvocateSeq = Convert.ToString(dt.Rows[0]["f_Advocate_Seq"]);
                    HBO.AdvocateName = Convert.ToString(dt.Rows[0]["AdvocateName"]);
                    HBO.CustName = Convert.ToString(dt.Rows[0]["custname"]);
                    dt_Prev_Hearingdtl = GetPreviousHearingDetail();
                    if (dt_Prev_Hearingdtl.Rows.Count > 0)
                    {
                        HBO.Previous_Hearing_Date = DateTime.ParseExact(dt_Prev_Hearingdtl.Rows[0]["Next_Hearing_Date"].ToString(), "dd/MM/yyyy", null);
                        //HBO.Previous_CaseStageID = Convert.ToInt32(dt_Prev_Hearingdtl.Rows[0]["Next_CaseStageID"]);
                        // HBO.Previous_CaseStageCode = Convert.ToString(dt_Prev_Hearingdtl.Rows[0]["Next_CaseStageCode"]);
                    }
                    else
                    {
                        string Pt_Date = convertTo_MMDDYYYY(txthuprehdate.Text);
                        HBO.Previous_Hearing_Date = DateTime.ParseExact(Pt_Date, "dd/MM/yyyy", null);
                    }
                    //HBO.Previous_CaseStageID = Convert.ToInt32(ViewState["Prev_CourtCaseID"]);
                    //HBO.Previous_CaseStageCode = Convert.ToString(ViewState["Prev_CourtCaseCode"]);
                    HBO.Previous_CaseStageName = Convert.ToString(ViewState["Prev_CourtCaseName"]);
                    HBO.PreCaseStage_seq = Convert.ToString(ViewState["Prev_CourtCaseSeq"]);
                    HBO.Hearing_ReferenceNo = lblhuhrno.Text;
                    //HBO.Next_CaseStageID = objCommon.GetID(ddlhuCotcasstg.SelectedValue, ref Err);
                    //HBO.Next_CaseStageCode = objCommon.GetCODE(ddlhuCotcasstg.SelectedValue, ref Err);

                    #region Commented.
                    //////HBO.Next_CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();
                    //////HBO.Next_SubCaseStageName = ddlSubCaseStage.SelectedItem.Text.Trim();
                    ////////HBO.NextCaseStage_seq = objCommon.GetSEQCode(ddlhuCotcasstg.SelectedValue, ref Err);
                    //////HBO.NextCaseStage_seq = ddlhuCotcasstg.SelectedValue;
                    //////HBO.Next_SubCaseStage_seq = ddlSubCaseStage.SelectedValue;
                    #endregion

                    HBO.Proceeding_Remark = txthuremark.Text;
                    HBO.f_RequsitionRemark = txtRequsitionRemark.Text;
                    HBO.f_ReviewerRemark = txtReviewerRemark.Text;
                    HBO.Status = Status;
                    HBO.Status = Convert.ToString(ViewState["Status"]);
                    HBO.CaseStage_Abr = "CSD";//Change after Discussion.
                    HBO.SubCaseStage_Abr = "SCSD";//Change after Discussion.

                    //ViewState["CaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                    //ViewState["SubCaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                    //HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                    //HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                    //HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq;
                    //HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq;
                    //HBO.CaseStage_Mst = ddlhuCotcasstg.SelectedValue.Trim();
                    //HBO.SubCaseStage_Mst = ddlSubCaseStage.SelectedValue.Trim();
                    HBO.CaseStage_Dtl = HBO.CaseStage_Sequence;

                    HBO.Abr = "CSH";
                    HBO.Seq = 0;// Convert.ToInt32(ViewState["SequenceNo"]);
                    HBO.Hearingupdate_seq = null; //"CSH" + Convert.ToString(ViewState["SequenceNo"]);
                    string t_Date = convertTo_MMDDYYYY(txthunexthdate.Text);
                    HBO.Next_Hearing_Date = DateTime.ParseExact(t_Date, "dd/MM/yyyy", null);
                    HBO.CreatedIP = objUserLogin.LoginIP;
                    HBO.CreatedBy = objUserLogin.UserName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    HBO.CreatedID = objUserLogin.EntityID;
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormID = 1;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedByUName = objUserLogin.EntityName;
                    //CBO.FormIDCode = "";
                    HBO.Tran_Type = 'F';
                    HBO.Tag = 'F';
                    HBO.Active = true;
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
        public Object SetUpdateValue(HearingUpdate HBO)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            objCommon = new Common();
            try
            {
                HBO.HearingCode = lblhuhrno.Text;
                HBO.Hearingupdate_seq = Request.QueryString["Code"];
                // HBO.Next_CaseStageID = objCommon.GetID(ddlhuCotcasstg.SelectedValue, ref Err);
                // HBO.Next_CaseStageCode = objCommon.GetCODE(ddlhuCotcasstg.SelectedValue, ref Err);
                //HBO.NextCaseStage_seq = objCommon.GetSEQCode(ddlhuCotcasstg.SelectedValue, ref Err);
                //HBO.NextCaseStage_seq = ddlhuCotcasstg.SelectedValue;
                //HBO.Next_CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();

                //HBO.Next_SubCaseStage_seq = ddlSubCaseStage.SelectedValue;
                //HBO.Next_SubCaseStageName = ddlSubCaseStage.SelectedItem.Text.Trim();
                HBO.f_RequsitionRemark = txtRequsitionRemark.Text;
                HBO.f_ReviewerRemark = txtReviewerRemark.Text;
                HBO.Proceeding_Remark = txthuremark.Text;
                HBO.Proceeding_Remark = txthuremark.Text;
                HBO.Previous_Hearing_Date = Convert.ToDateTime(txthuprehdate.Text);
                // string t_Date = convertTo_MMDDYYYY(txthunexthdate.Text);
                //   HBO.Next_Hearing_Date = DateTime.ParseExact(t_Date, "dd/MM/yyyy", null); 
                HBO.Next_Hearing_Date = Convert.ToDateTime(txthunexthdate.Text);
                HBO.UpdatedIp = objUserLogin.LoginIP;
                HBO.UpdatedBy = objUserLogin.UserName;
                HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                HBO.FormIDCode = objUserLogin.FormIDCode;
                HBO.UpdatedByUName = objUserLogin.EntityName;
                HBO.UpdatedID = objUserLogin.EntityID;
                HBO.UpdatedType = objUserLogin.EntityType;
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return HBO;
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
        public DataTable GetHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                HBO.CaseTransaction_seq = Convert.ToString(Session["CaseNo"]);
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
        public DataTable GetPreviousHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseTransaction_seq = Convert.ToString(Session["CaseNo"]);
                //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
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


        private string Insert_HearingdtlData(string strcaseNo, DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {

            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intHearingID = 0;
            int intRes = 0;
            string intHearingCode = string.Empty;
            string Err = "";
            string strhearingCount = string.Empty;
            string XmlCaseStage = "<root>";
            string XmlSubCaseStage = "<root>";
            string XmlDocType = "<root>";
            try
            {
                HBO = (HearingUpdate)SetInsertValue(HBO);

                if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                {

                    if (dt_CaseStage != null)
                    {
                        if (dt_CaseStage != null && dt_CaseStage.Rows.Count == 0)
                        {
                            foreach (DataRow dr2 in dt_CaseStage.Rows)
                            {

                                HBO.CaseStage_Sequence = Convert.ToString(dr2["SEQ"]);
                                HBO.CaseStage_seq = Convert.ToInt32(dr2["SEQCODE"]);
                                HBO.CaseStageName = Convert.ToString(dr2["NAME"]).ToString();

                                var count = 1;
                                XmlCaseStage += "<CaseStage>";
                                XmlCaseStage += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                                XmlCaseStage += "<CaseStage_Sequence>" + HBO.CaseStage_Sequence + "</CaseStage_Sequence>";
                                XmlCaseStage += "<CaseStage_seq>" + HBO.CaseStage_seq + "</CaseStage_seq>";
                                XmlCaseStage += "<CaseStageSeq>" + HBO.CaseStage_Mst + "</CaseStageSeq>";
                                XmlCaseStage += "<CaseStage>" + HBO.CaseStageName + "</CaseStage>";
                                //XmlCaseStage += "<Remark>" + dr2["Remark"] + "</Remark>";
                                XmlCaseStage += "<Hearingupdate_seq>" + HBO.Hearingupdate_seq + "</Hearingupdate_seq>";
                                XmlCaseStage += "<CaseTransaction_seq>" + HBO.CaseTransaction_seq + "</CaseTransaction_seq>";
                                XmlCaseStage += "</CaseStage>";

                            }
                            XmlCaseStage += "</root>";

                        }
                    }

                    if (dt_SubCaseStage != null)
                    {
                        if (dt_SubCaseStage != null && dt_SubCaseStage.Rows.Count == 0)
                        {
                            foreach (DataRow dr2 in dt_SubCaseStage.Rows)
                            {

                                HBO.SubCaseStage_Sequence = Convert.ToString(dr2["SEQCODE"]).ToString();
                                HBO.SubCaseStageName = Convert.ToString(dr2["NAME"]).ToString();

                                var count = 1;
                                XmlSubCaseStage += "<CaseSubStage>";
                                XmlSubCaseStage += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                                XmlSubCaseStage += "<SubCaseStage_seq>" + HBO.SubCaseStage_seq + "</SubCaseStage_seq>";
                                XmlSubCaseStage += "<SubCaseStage_Sequence>" + HBO.SubCaseStage_Sequence + "</SubCaseStage_Sequence>";
                                XmlSubCaseStage += "<SubCaseStageseq>" + HBO.SubCaseStage_Mst + "</SubCaseStageseq>";
                                XmlSubCaseStage += "<CaseStage_Sequence>" + HBO.CaseStage_Sequence + "</CaseStage_Sequence>";
                                XmlSubCaseStage += "<CaseTransaction_seq>" + HBO.CaseTransaction_seq + "</CaseTransaction_seq>";
                                XmlSubCaseStage += "<SubCaseStage>" + HBO.SubCaseStageName + "</SubCaseStage>";
                                //XmlCaseStage += "<CaseTransaction_seq>" + HBO.CaseTransaction_seq + "</CaseTransaction_seq>";
                                XmlSubCaseStage += "</CaseSubStage>";
                            }
                            XmlSubCaseStage += "</root>";
                        }
                    }
                    try
                    {

                        var dt = (DataTable)ViewState["dt"];
                        //  string Err = string.Empty;


                        if (ViewState["dt"] != null)
                        {


                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                HBO.DocFileName = filename;
                                HBO.DocFilePath = FileToUpload;

                                var count = 1;
                                XmlDocType += "<DocumentDtl>";
                                XmlDocType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";

                                XmlDocType += "<Doc_FileName>" + dt.Rows[i]["FileName"].ToString() + "</Doc_FileName>";
                                XmlDocType += "<Doc_Filepath>" + dt.Rows[i]["f_Doc_Filepath"].ToString() + "</Doc_Filepath>";
                                XmlDocType += "<Doc_DMS_Id>" + HBO.DocUploadId + "</Doc_DMS_Id>";
                                XmlDocType += "<Doc_DMS_URL>" + HBO.Doc_DMS_URL + "</Doc_DMS_URL>";
                                XmlDocType += "<DocTypeCode>" + dt.Rows[i]["DocTypeCod"].ToString() + "</DocTypeCode>";
                                XmlDocType += "<DocTypeName>" + dt.Rows[i]["DocTypeName"].ToString() + "</DocTypeName>";

                                XmlDocType += "</DocumentDtl>";
                                count++;
                                // objHearingUpdateBal.UpdateHearingDocument(HBO, ref Err);
                            }
                            XmlDocType += "</root>";
                        }
                        else
                        {
                            XmlDocType = string.Empty;
                        }


                        //for (int i = 0; i < dt.Rows.Count; i++)
                        //{


                        // }

                    }
                    catch (Exception)
                    {

                    }
                    finally
                    {
                        ViewState["dt"] = null;
                    }


                    //SaveFile();
                    string strHearingCode = string.Empty;
                    intHearingID = objHearingUpdateBal.InsertHearingdtlData(HBO, dt_CaseStage, dt_SubCaseStage, ref Err, XmlDocType, XmlCaseStage, XmlSubCaseStage, ref strHearingCode);
                    //intHearingID = objHearingUpdateBal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intHearingID > 0)
                    {
                        //intRes = objHearingUpdateBal.UpdateHearingCount(HBO, ref Err);
                        //objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);
                        /////need to add file code
                        //((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        //((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                        //if (intRes > 0)
                        //{


                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully with Hearing No :" + strHearingCode;
                        // Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //  Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        //}
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Filing Date and Previouse Hearing Date.";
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
        public void GetDataSetFromSql(string con, string sql, SqlParameter[] sqlParameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (sqlParameters != null)
                    {
                        for (int j = 0; j < sqlParameters.Length; j++)
                            cmd.Parameters.Add(sqlParameters[j]);
                    }
                    connection.Open();
                    Int32 rowsAffected = cmd.ExecuteNonQuery();
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
            }
        }

        private string Insert_Hearingdtl(string strcaseNo, DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {

            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intHearingID = 0;
            int intRes = 0;
            string intHearingCode = string.Empty;
            string Err = "";
            string strhearingCount = string.Empty;
            string Seq = string.Empty;
            try
            {
                HBO = (HearingUpdate)SetInsertValue(HBO);
                if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                {
                    intHearingID = objHearingUpdateBal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intHearingID > 0)
                    {
                        intRes = objHearingUpdateBal.UpdateHearingCount(HBO, ref Err);
                        objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);
                        ///need to add file code
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                        if (intRes > 0)
                        {
                            //SaveFile();

                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully with Hearing No :" + Seq;
                            // Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                            //ExceptionLog.DefaultRoutes();
                            //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                            Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                            //  Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        }
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Filing Date and Previouse Hearing Date.";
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
        private bool Update_Hearingdtl()
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            bool isValidFile = false;
            bool Res = false;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intRes = 0;
            string Err = "";
            try
            {
                HBO = (HearingUpdate)SetUpdateValue(HBO);

                if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                {
                    intRes = objHearingUpdateBal.UpdateHearingdtl(HBO, ref Err);
                    HBO.CaseTransaction_seq = Convert.ToString(Session["CaseNo"]);
                    //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);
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
                                        return false;
                                    }
                                }
                                else
                                {
                                    if ((hpf.ContentLength) / 1024 > sizeKB)
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeKB + " KB..!!";
                                        ((UpdatePanel)this.Master.FindControl("update")).Update();
                                        return false;
                                    }

                                }

                                string file = Path.GetFileName(hpf.FileName);
                                filename = "HearingUpdate" + "_" + DateTime.Now.ToString("MMddyyyyhhmmss") + ContentType;
                                //give path where to store file

                                Fpath = ConfigurationManager.AppSettings["HearingUpdate_Upload_Path"].ToString() + filename;


                                //if (Extension.ToLower() != ".pdf")
                                if (!isValidFile)
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid file!!!";
                                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                                    return false;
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
                                HBO.DocFileName = filename;
                                HBO.DocFilePath = FileToUpload;
                                objHearingUpdateBal.UpdateHearingDocument(HBO, ref Err);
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
                                HBO.DocFileName = "";
                                HBO.DocFilePath = "";
                            }





                        }
                    }


                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intRes > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Updated Successfully";
                        Res = true;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Previouse Hearing Date.";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
        }
        public void HearingDetails(string strHearingCode)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            //ddlhuCotcasstg.Visible = false;
            //ddlSubCaseStage.Visible = false;
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            HBO.Hearingupdate_seq = strHearingCode;
            lblhuhrno.Text = strHearingCode;
            string Err = string.Empty;
            dt = objHearingUpdateBal.GetHearingdetailsByCode(HBO, ref Err);

            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
            txthunexthdate.Enabled = false;
            //ddlhuCotcasstg.Visible = false;
            //ddlSubCaseStage.Visible = false;
            txthunexthdate.Enabled = false;
            Image3.Visible = false;
            txthuremark.Enabled = false;
            lblCaseStage.Visible = true;
            //lblSubCaseStage.Visible = true;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    pDetail.Visible = true;
                    txthunexthdate.Enabled = true;
                    txthuCustName.Text = dt.Rows[0]["CustName"].ToString();
                    txthuLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txthuConDt.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txthuOutstnd.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txthuMarkExe.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txthuAssest.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txthuCustCell.Text = dt.Rows[0]["CustMobile"].ToString();
                    txthuCustLandline.Text = dt.Rows[0]["CustLandline"].ToString();
                    txthuConBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txthuNPAIndi.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    TxthuConNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txthuFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txthuCompany.Text = dt.Rows[0]["CompanyName"].ToString();
                    txthuprehdate.Text = dt.Rows[0]["Previous_Hearing_Date"].ToString();
                    txthunexthdate.Text = dt.Rows[0]["Next_Hearing_Date"].ToString();
                    txtSysCaseno.Text = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    txthuprocname.Text = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    string ContractNo = dt.Rows[0]["ContractNo"].ToString();

                    #region Commented.
                    //HBO.ContractNo = ContractNo;
                    //objHearingUpdateBal = new HearingUpdateBal();
                    //DataTable dTable = objHearingUpdateBal.GetCaseStageByContractNo(ContractNo, ref Err);
                    //if (dTable.Rows.Count > 0 && dTable != null)
                    //{
                    //    gvEdit.DataSource = dTable;
                    //    gvEdit.DataBind();
                    //}
                    #endregion

                    lblCaseStage.Visible = true;
                    if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]) != "")
                    {
                        lblCaseStage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    }
                    else
                    {
                        lblCaseStage.Text = dt.Rows[0]["caseStageName"].ToString();
                    }
                    //lblSubCaseStage.Visible = true;
                    //if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]) != "")
                    //{
                    //    lblSubCaseStage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    //}
                    //else
                    //{
                    //    lblSubCaseStage.Text = dt.Rows[0]["caseStageName"].ToString();
                    //}

                    // ViewState["CaseNo"] = txtSysCaseno.Text;
                    txtCourtCaseno.Text = dt.Rows[0]["CourtCaseNo"].ToString();
                    Session["CaseNo"] = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    //ViewState["CaseNo"] = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    #region Commented.
                    /*
                    FillCase();
                    //ddlhuCotcasstg.SelectedValue = dt.Rows[0]["Next_CaseStageID"].ToString().Trim() + "-" + dt.Rows[0]["Next_CaseStageCode"].ToString().Trim() + "-" + dt.Rows[0]["f_nextcasestage_seq"].ToString().Trim();
                    if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]).Trim() != "")
                    {
                        ddlhuCotcasstg.SelectedValue = dt.Rows[0]["f_nextcasestage_seq"].ToString().Trim();
                    }
                    else
                    {
                        ddlhuCotcasstg.SelectedValue = dt.Rows[0]["f_CaseStage_Seq"].ToString().Trim();
                    }
                    if (Convert.ToString(dt.Rows[0]["f_next_Subcasestage_seq"]).Trim() != "")
                    {
                        ddlSubCaseStage.SelectedValue = dt.Rows[0]["f_next_Subcasestage_seq"].ToString().Trim();
                    }
                    else
                    {
                        ddlSubCaseStage.SelectedValue = dt.Rows[0]["f_SubCaseStage_Seq"].ToString().Trim();
                    }
                    */
                    #endregion
                    txthuremark.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    lblhuhrno.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    ViewState["HaeringID"] = dt.Rows[0]["HearingID"].ToString();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Updated";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {

            }
        }
        private void setDateToReadOnly()
        {
            try
            {
                txthufrom.Attributes.Add("ReadOnly", "true");
                txthufrom.Attributes.Add("ReadOnly", "true");
                txthuto.Attributes.Add("ReadOnly", "true");
                txthuto.Attributes.Add("ReadOnly", "true");
                txthunexthdate.Attributes.Add("ReadOnly", "true");
                txthunexthdate.Attributes.Add("ReadOnly", "true");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        private int GetHearingStatus()
        {
            int intCount = 0;
            string Err = string.Empty;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            try
            {
                HBO.CaseTransaction_seq = Convert.ToString(Session["CaseNo"]);
                HBO.ContractNo = TxthuConNo.Text;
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
        private int GetHearingOrderCheck(string strHearingCode)
        {
            int intCount = 0;
            string Err = string.Empty;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            try
            {
                HBO.CaseNo = Convert.ToString(Session["CaseNo"]);
                HBO.ContractNo = TxthuConNo.Text;
                HBO.Hearingupdate_seq = strHearingCode;
                intCount = objHearingUpdateBal.CheckHearingOrderExist(HBO, ref Err);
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
        public void GetAllPreviousHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseNo = Convert.ToString(Session["CaseNo"]);
                dt = objHearingUpdateBal.Get_AllPreviousHearingDetails(HBO, ref Err);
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
        public bool Validate_Search()
        {
            bool Res = true;
            try
            {
                if ((ddlhuJuridic_Branch.Visible == true) && (ddlhuJuridic_Branch.SelectedValue == "0"))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select Jurisdiction Branch.";
                    Res = false;
                }
                //else if ((chkSearch.Checked == false) && (chkDate.Checked == false))
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select atleast one search Criteria.";
                //    Res = false;
                //}
                else if ((ddlSearchBY.SelectedValue != "") && (txtSearch.Text == "") && (((txthufrom.Text == "DD/MM/YYYY") || (txthufrom.Text == "")) && ((txthuto.Text != "DD/MM/YYYY") && (txthuto.Text != ""))))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a serach Criteria.";
                    Res = false;
                }

                else if (((txthufrom.Text != "DD/MM/YYYY") && (txthufrom.Text != "")) && ((txthuto.Text == "DD/MM/YYYY") || (txthuto.Text == "")))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a both Date.";
                    Res = false;
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
        }
        #endregion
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
                lblFormName.Text = "Hearing Details - Add";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            var Status = Convert.ToString(ViewState["Status"]);
            int HearingCode = 0;
            string Errr = string.Empty;
            HBO = new HearingUpdate();
            HBO.f_ReviewerRemark = txtReviewerRemark.Text;
            HearingUpdateBal obj = new HearingUpdateBal();
            try
            {

                if (Status == "REV")
                {
                    HBO.HearingID = Convert.ToInt32(txtHeaderId.Value);
                    HearingCode = obj.UpdateRevierwerDetails(HBO, ref Errr);
                    if (HearingCode > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing updated Successfully";
                        Session["Event"] = " : Search";
                        //   Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }

                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                    if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                    {
                        if ((txthunexthdate.Text == "") || (txthunexthdate.Text == "DD/MM/YYYY"))
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Next Hearing Date";
                        }
                        else
                        {
                            string strHearingCode = string.Empty;
                            string strCaseNo = Convert.ToString(Session["CaseNo"]);
                            HBO = new HearingUpdate();
                            objHearingUpdateBal = new HearingUpdateBal();
                            DataTable dtable = new DataTable();
                            string Err = string.Empty;
                            string CaseStageList = string.Empty;
                            string SubCaseStageList = string.Empty;
                            DataTable dt_CaseStage = new DataTable();
                            DataTable dt_SubCaseStage = new DataTable();

                            int intHearingStatusCount = GetHearingStatus();

                            if (Page.IsValid)
                            {
                                HBO.ValidationDt = txthunexthdate.Text;
                                HBO.ValidationVal = Convert.ToInt32("2");
                                dtable = objHearingUpdateBal.Fn_GetDayValidity(HBO, ref Err);
                                if (dtable.Rows[0][0].ToString() == "True")
                                {
                                    HBO.ContractNo = TxthuConNo.Text;
                                    DataTable dtValidContractDt = new DataTable();
                                    if (intHearingStatusCount == 0)
                                    {

                                        strHearingCode = Insert_HearingdtlData(strCaseNo, dt_CaseStage, dt_SubCaseStage);
                                        // strHearingCode = Insert_Hearingdtl(strCaseNo, dt_CaseStage, dt_SubCaseStage);


                                    }
                                    else
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Final Order is already placed for this Hearing.";
                                    }
                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "The date selected In case of filling is less than the configuration settings. Contact application administrator.";
                                }
                                Session["Event"] = " : Search";
                            }
                        }
                    }
                    else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                    {
                        if (txthunexthdate.Text == "")
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Next Hearing Date";
                        }
                        //else if (ddlhuCotcasstg.SelectedValue == "")
                        //{
                        //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Cse Stage";
                        //}
                        //else if (ddlSubCaseStage.SelectedValue == "")
                        //{
                        //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Sub Cse Stage";
                        //}
                        else
                        {
                            bool result = false;
                            //HBO.f_RequsitionRemark = txtRequsitionRemark.Text;
                            //HBO.f_ReviewerRemark = txtReviewerRemark.Text;
                            //HBO.Proceeding_Remark = txthuremark.Text;
                            int intHearingStatusCount = GetHearingStatus();
                            int intHearingOrderCheck = GetHearingOrderCheck(Convert.ToString(Request.QueryString["Code"]));
                            if (Page.IsValid)
                            {
                                if (intHearingStatusCount == 0)
                                {
                                    if (intHearingOrderCheck == 0)
                                    {
                                        result = Update_Hearingdtl();

                                    }
                                    else
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order is already placed for this Case.You can't modify record";
                                    }
                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Final Order is already placed for this Hearing.You can't modify record";
                                }
                                if (result == true)
                                {
                                    HttpContext.Current.Session["SubModName"] = "Hearing Updates";
                                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing updated Successfully with Hearing No :" + ExceptionLog.Encrypt(lblhuhrno.Text, true);
                                    Session["Event"] = " : Search";
                                    //   Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                    //ExceptionLog.DefaultRoutes();
                                    //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                txthunexthdate.Enabled = true;
                //ddlhuCotcasstg.Visible = true;
                //ddlSubCaseStage.Visible = true;
                txthunexthdate.Enabled = true;
                Image3.Visible = true;
                txthuremark.Enabled = true;
                lblCaseStage.Visible = false;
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
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                // Response.RedirectToRoute("MasterSearch");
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
                // Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        private void FillDocType()
        {

            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HBO = new HearingUpdate();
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

        #endregion

        #region Commented.
        /*
        private void BindMasterTable(DataTable dtMaster)
        {
            DataRow dr = null;
            DataRow[] drAllExists = null;
            DataRow[] drSubAllExists = null;

            drAllExists = dtMaster.Select("CaseStage='" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "'");
            drSubAllExists = dtMaster.Select("SubCaseStage='" + ddlSubCaseStage.SelectedItem.Text.Trim() + "'");

            string lblCaseStage = Convert.ToString(drAllExists);
            string lblSubCaseStage = Convert.ToString(drSubAllExists);

            if (lblCaseStage == ddlhuCotcasstg.SelectedItem.Text.Trim() && lblSubCaseStage == ddlSubCaseStage.SelectedItem.Text.Trim())
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Sub Case Stage already exist";
            }
            else
            {
                dr = dtMaster.NewRow();
                dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                dr[3] = ddlSubCaseStage.SelectedItem.Text.Trim();
                dr[4] = ddlhuCotcasstg.SelectedValue.Trim();
                dr[5] = ddlSubCaseStage.SelectedValue.Trim();
                dtMaster.Rows.Add(dr);
                ViewState["MaserTable"] = dtMaster;

                gvAdd.DataSource = dtMaster;
                gvAdd.DataBind();
            }
        }
        protected DataTable RemoveMaster(DataTable dtMaster, string CaseStage, string SubCaseStage)
        {
            try
            {
                DataRow[] dr = null;

                dr = dtMaster.Select("CaseStage='" + CaseStage + "' AND SubCaseStage='" + SubCaseStage + "'");

                if (dr.Length > 0)
                {
                    dtMaster.Rows.Remove(dr[0]);
                    ViewState["MaserTable"] = dtMaster;
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dtMaster;
        }
        public DataTable Insert_CaseStage()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataTable dtable2 = new DataTable();
            DataTable dt_Dtl = new DataTable();
            objCommon = new Common();
            dtable2.Columns.Add("SEQCODE", typeof(String));
            dtable2.Columns.Add("NAME", typeof(String));
            DataRow dr = null;
            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        dr = dtable2.NewRow();
                        dr[0] = dr2["CaseStageSeq"];
                        dr[1] = dr2["CaseStage"];
                        dtable2.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dtable2;
        }
        public DataTable Insert_SubCaseStage()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataTable dtable2 = new DataTable();
            DataTable dt_Dtl = new DataTable();
            objCommon = new Common();
            dtable2.Columns.Add("SEQCODE", typeof(String));
            dtable2.Columns.Add("NAME", typeof(String));
            DataRow dr = null;
            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        dr = dtable2.NewRow();
                        dr[0] = dr2["SubCaseStageSeq"];
                        dr[1] = dr2["SubCaseStage"];
                        dtable2.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dtable2;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtMaster = new DataTable();
                if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Case Stage.";
                }
                else if (ddlSubCaseStage.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Sub Case Stage.";
                }
                else
                {
                    if (ViewState["MaserTable"] != null)
                    {
                        dtMaster = (DataTable)ViewState["MaserTable"];
                    }
                    else
                    {
                        dtMaster.Columns.Add("SelectType", typeof(string));
                        dtMaster.Columns.Add("SrNo", typeof(string));
                        dtMaster.Columns.Add("CaseStage", typeof(string));
                        dtMaster.Columns.Add("SubCaseStage", typeof(string));
                        dtMaster.Columns.Add("CaseStageSeq", typeof(string));
                        dtMaster.Columns.Add("SubCaseStageSeq", typeof(string));
                    }

                    BindMasterTable(dtMaster);
                }
            }
            catch (Exception ex)
            { }
        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            int RowId = row.RowIndex;
            string CaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblCaseStage")).Text;
            string SubCaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblSubCaseStage")).Text;
            int PRowId = 0;
            if (ViewState["RowIndex"] != null)
            {
                PRowId = Convert.ToInt32(ViewState["RowIndex"]);
            }
            DataTable dtMaster = new DataTable();
            if (ViewState["MaserTable"] != null)
            {
                dtMaster = (DataTable)ViewState["MaserTable"];
            }
            dtMaster = RemoveMaster(dtMaster, CaseStage, SubCaseStage);
            gvAdd.DataSource = dtMaster;
            gvAdd.DataBind();
            ViewState["RowIndex"] = null;
        }
        */
        #endregion

        protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField DocDMSID = (HiddenField)row.FindControl("DocDMSID");
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            string ideaid = Convert.ToString(DocDMSID.Value);

            if (DocDMSID.Value != "")
            {
                GetDMSfile(ideaid);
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


    }

    public class RootObject
    {
        public string createdByAppName { get; set; }
        public string docContent { get; set; }
        public string documentName { get; set; }
        public string documentSize { get; set; }
        public string documentType { get; set; }
        public string message { get; set; }
        public string statusCode { get; set; }
    }
}