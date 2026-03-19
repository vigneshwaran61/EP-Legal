using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BusinessObject;
using BusinessAnalysis;
using System.Web.SessionState;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Collections;
using System.Net;
using Newtonsoft.Json;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{

    public partial class NewCaseStageEntry : System.Web.UI.Page
    {
        string FileToUpload;
        string strFileName = string.Empty;
        string strFilePath = string.Empty;
        string filename;
        string Company = string.Empty;
        string Fpath = string.Empty;
        //MFEKA_Sequence.MFEKA_SEQ_Service objMFEKA_Seq = new MFEKA_Sequence.MFEKA_SEQ_Service();
        //Sequence.WebService objsequence = new Sequence.WebService();
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        Common objCommon = null;
        string strContractNo = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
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

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();

            if (!IsPostBack)
            {
                try
                {
                    tdDetails.Visible = true;
                    tdAddNewEntry.Visible = false;
                    setDateToReadOnly();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    SetMenuBarButtons(false, false, false, true, false, true, true);
                    if (Convert.ToString(Session["Event"]) == " : Edit")
                    {
                        txtSearch.Text = Request.QueryString["Contract"];
                        txtCaseNo.Text = Request.QueryString["SeqCode"];
                        fnGetDetails();
                        SetMenuBarButtons(false, false, true, true, false, false, false);
                        lblFormName.Text = "New Case Stage Entry - Add";
                        tdDateSelection.Visible = true;
                        rdbDateSelection.SelectedValue = "1";
                        tdDetails.Visible = true;
                        tdAddNewEntry.Visible = true;
                        fnGetSearchDtl(txtSearch.Text, txtCaseNo.Text);
                        FillDocType();
                    }
                    else
                    {
                        Session["Event"] = "";
                        //CHANGES - 28-11-2022
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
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


        protected void button1_Click(object sender, EventArgs e)
        {


        }
        private DataTable BindFile(HttpFileCollection uploadedFiles)
        {
            var dt = new DataTable();
            dt = (DataTable)ViewState["dt"];

            for (int i = 0; i < uploadedFiles.Count; i++)
            {
                HttpPostedFile hpf = uploadedFiles[i];

                if (dt == null)
                {
                    //Panel1.Visible = true;
                    dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("CaseStage");
                    dt.Columns.Add("CaseStageSeq");
                    dt.Columns.Add("FileName");
                    dt.Columns.Add("FileExten");
                }

                // generate the data you want to insert
                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileName"] = Path.GetFileName(hpf.FileName);
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["CaseStage"] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                dr["CaseStageSeq"] = ddlhuCotcasstg.SelectedValue.Trim();
                dt.Rows.Add(dr);
            }

            ViewState["dt"] = dt;
            return dt;

        }
        private void bindGrid(DataTable dt)
        {
            //gvFiles.DataSource = dt;
            //gvFiles.DataBind();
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
                //  ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;
            }
            catch (Exception es)
            {
                ExceptionLog.LogException(es, es.Source);
            }

        }
        private void setDateToReadOnly()
        {
            try
            {
                txtPreHearing.Attributes.Add("ReadOnly", "true");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private void fnGetDetails()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            string Err = string.Empty;
            DataTable dTable = objHearingUpdateBal.Get_CaseStageDtl_CSTSeq(txtSearch.Text, txtCaseNo.Text, ref Err);
            if (dTable.Rows.Count > 0 && dTable != null)
            {
                tdDetails.Visible = true;
                gvCaseStage.DataSource = dTable;
                gvCaseStage.DataBind();
            }
            else
            {
                gvCaseStage.DataSource = null;
                tdDetails.Visible = true;
            }

            FillCase();
        }

        private void FillCase()
        {

            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HBO = new HearingUpdate();
            string Err = string.Empty;
            //dTable = objHearingUpdateBal.Get_Ddl_CaseStages(ref Err);

            HBO.ContractNo = txtSearch.Text;
            HBO.CaseTransaction_seq = txtCaseNo.Text;
            dt = objHearingUpdateBal.GetCaseStageDetailsBO(HBO, ref Err);
            //if (dt.Rows.Count != 0)
            //{
            //HBO.CaseTransaction_seq = Convert.ToString(dt.Rows[0]["SysCaseNo"]);
            HBO.CaseTransaction_seq = txtCaseNo.Text;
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
                    else
                    {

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
            //}
            //else
            //{
            //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "No Hearing has been done for the contarct";

            //}
        }
        private void FillSubCaseStage(string CaseStageCode, string CaseStageName)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseStageCode = CaseStageCode;
            HBO.CaseStageName = CaseStageName;
            string Err = "";
            dTable = objHearingUpdateBal.GetSubCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        trSubCaseStageDDl.Visible = true;
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem("Please select", "0"));
                        ddlSubCaseStage.DataSource = dTable;
                        ddlSubCaseStage.DataValueField = "CODE";
                        ddlSubCaseStage.DataTextField = "NAME";
                        ddlSubCaseStage.DataBind();
                    }
                    else
                    {
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem(null, null));
                        trSubCaseStageDDl.Visible = false;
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
                //objHearingUpdateBal = null;
            }
        }
        private void BindCase(string ContractNo)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dt = new DataTable();
            string Err = "";
            dt = objHearingUpdateBal.GetCaseTranSeq(ContractNo, ref Err);
            try
            {
                if (Err == "")
                {
                    //if (dt.Rows.Count > 0)
                    //{
                    //    //trSubCaseStageDDl.Visible = true;
                    //ddlCaseTranSeq.Items.Clear();
                    //ddlCaseTranSeq.Items.Add(new ListItem("Please select", "0"));
                    //ddlCaseTranSeq.DataSource = dt;
                    //ddlCaseTranSeq.DataValueField = "CaseTransaction_Seq";
                    //ddlCaseTranSeq.DataTextField = "CaseTransaction_Seq";
                    //ddlCaseTranSeq.DataBind();
                    //}
                    //else
                    //{
                    //    ddlCaseTranSeq.Items.Clear();
                    //    ddlCaseTranSeq.Items.Add(new ListItem(null, null));
                    //    ddlCaseTranSeq.Visible = false;
                    //}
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
            }
        }
        private void BindMasterTable(DataTable dtMaster)
        {
            try
            {
                DataRow dr = null;

                DataRow[] drExists = null;
                DataRow[] drSubExists = null;
                drExists = dtMaster.Select("CaseStage LIKE '%" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "%'");
                drSubExists = dtMaster.Select("SubCaseStage LIKE '%" + ddlSubCaseStage.SelectedItem.Text.Trim() + "%'");
                if (drExists.Length > 0 && drSubExists.Length > 0)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Entry Already Exist.";
                }
                else
                {
                    if (ddlSubCaseStage.SelectedItem.Text.Trim() == "Please select")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Sub Case Stage.";
                    }
                    else
                    {
                        dr = dtMaster.NewRow();
                        dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                        dr[3] = ddlhuCotcasstg.SelectedValue.Trim();

                        if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedItem.Text.Trim()))
                            dr[4] = "N/A";
                        else
                            dr[4] = ddlSubCaseStage.SelectedItem.Text.Trim();

                        if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedValue.Trim()))
                            dr[5] = "N/A";
                        else
                            dr[5] = ddlSubCaseStage.SelectedValue.Trim();

                        if (string.IsNullOrEmpty(txtRemark.Text.Trim()))
                            dr[6] = "N/A";
                        else
                            dr[6] = txtRemark.Text.Trim();

                        dr[7] = "N/A";
                        dr[8] = "N/A";

                        dtMaster.Rows.Add(dr);
                        ViewState["MaserTable"] = dtMaster;

                        gvAdd.Visible = true;
                        gvAdd.DataSource = dtMaster;
                        gvAdd.DataBind();
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private void BindMasterTable(DataTable dtMaster, HttpFileCollection uploadedFiles)
        {
            try
            {
                for (int i = 0; i < uploadedFiles.Count; i++)
                {
                    HttpPostedFile hpf = uploadedFiles[i];
                    DataRow dr = null;
                    DataRow[] drExists = null;
                    DataRow[] drSubExists = null;
                    DataRow[] drFileExists = null;
                    drExists = dtMaster.Select("CaseStage LIKE '%" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "%'");
                    drSubExists = dtMaster.Select("SubCaseStage LIKE '%" + ddlSubCaseStage.SelectedItem.Text.Trim() + "%'");
                    drFileExists = dtMaster.Select("FileName LIKE '" + hpf.FileName + "'");
                    if (drExists.Length > 0 && drFileExists.Length > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage With same File Name Already Exist.";
                    }
                    else if (drExists.Length > 0 && drSubExists.Length > 0 && drFileExists.Length > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Entry Already Exist.";
                    }
                    else
                    {
                        if (ddlSubCaseStage.SelectedItem.Text.Trim() == "Please select")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Sub Case Stage.";
                        }
                        else
                        {
                            dr = dtMaster.NewRow();
                            dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                            dr[3] = ddlhuCotcasstg.SelectedValue.Trim();

                            if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedItem.Text.Trim()))
                                dr[4] = "N/A";
                            else
                                dr[4] = ddlSubCaseStage.SelectedItem.Text.Trim();

                            if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedValue.Trim()))
                                dr[5] = "N/A";
                            else
                                dr[5] = ddlSubCaseStage.SelectedValue.Trim();

                            if (string.IsNullOrEmpty(txtRemark.Text.Trim()))
                                dr[6] = "N/A";
                            else
                                dr[6] = txtRemark.Text.Trim();

                            dr[7] = strFileName;
                            dr[8] = Path.GetExtension(strFileName);

                            dr[9] = ddlDocType.SelectedValue;
                            dr[10] = ddlDocType.SelectedItem.Text;
                            dr[11] = strFilePath;
                            dtMaster.Rows.Add(dr);
                            ViewState["MaserTable"] = dtMaster;

                            gvAdd.Visible = true;
                            gvAdd.DataSource = dtMaster;
                            gvAdd.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected DataTable RemoveMaster(DataTable dtMaster, string CaseStage, string SubCaseStage, string Remark)
        {
            try
            {
                DataRow[] dr = null;

                dr = dtMaster.Select("CaseStage='" + CaseStage + "' AND SubCaseStage='" + SubCaseStage + "' AND Remark='" + Remark + "'");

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
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtMaster;
        }
        public Object SetInsertValue(HearingUpdate HBO, string Flag)
        {
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objCommon = new Common();
            objHearingUpdateBal = new HearingUpdateBal();
            string Err = string.Empty;
            try
            {
                if (Flag == "1")
                {
                    dt = objHearingUpdateBal.Get_CaseStage_BODetail_WithoutDate(HBO, ref Err);
                    HBO.Hearingupdate_seq = string.Empty;
                }
                if (Flag == "2")
                {
                    dt = objHearingUpdateBal.GetCaseStageDetailsBO(HBO, ref Err);
                    HBO.Hearingupdate_seq = Convert.ToString(dt.Rows[0]["f_Hearing_Seq"]);
                }
                if (dt.Rows.Count > 0)
                {
                    //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    HBO.CourtCaseNumber = Convert.ToString(dt.Rows[0]["CourtCaseNo"]);
                    HBO.ContractNo = Convert.ToString(dt.Rows[0]["ContractNo"]);
                    //HBO.CaseTransactionID = Convert.ToString(dt.Rows[0]["CaseTransactionID"]);
                    //HBO.CaseNo = Convert.ToString(dt.Rows[0]["SysCaseNo"]);
                    //HBO.CaseTransaction_seq = Convert.ToString(dt.Rows[0]["f_SysCase_Seq"]);

                    HBO.CaseStage_Abr = "CSD";
                    HBO.SubCaseStage_Abr = "SCSD";

                    //**HBO.CaseStage_Mst = ddlhuCotcasstg.SelectedValue.Trim();
                    //** HBO.SubCaseStage_Mst = ddlSubCaseStage.SelectedValue.Trim();

                    HBO.CreatedIP = objUserLogin.LoginIP;
                    HBO.CreatedBy = objUserLogin.UserName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    HBO.CreatedID = objUserLogin.EntityID;
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormID = 2;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedByUName = objUserLogin.EntityName;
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
        private int Insert_CaseStagedtl(string ContractNo, string Flag)// DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            string case_seq = string.Empty;
            DataSet dsCaseStageDtl = new DataSet();
            DataTable dt_CaseStage = new DataTable();
            DataTable dtExists = new DataTable();
            DataTable dt_Dtl = new DataTable();
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            string XmlDocType = "<root>";
            string XmlCaseStage = "<root>";
            string XmlSubCaseStage = "<root>";
            int intRes = 0;
            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    HBO.ContractNo = txtSearch.Text;
                    HBO.CaseNo = txtCaseNo.Text;
                    HBO.CaseTransaction_seq = txtCaseNo.Text;// ddlCaseTranSeq.SelectedValue.ToString();
                    HBO = (HearingUpdate)SetInsertValue(HBO, Flag);
                    HBO.ContractNo = ContractNo;
                    dt_Dtl = (DataTable)ViewState["MaserTable"];

                    DataTable dt = (DataTable)ViewState["MaserTable"];
                    dt = dt.DefaultView.ToTable(true, "CaseStageSeq");

                    foreach (DataRow dr in dt.Rows)
                    {
                        var counts = 0;
                        foreach (DataRow dr2 in dt_Dtl.Rows)
                        {
                            string CaseStageSeq = dr2["CaseStageSeq"].ToString();
                            if (dr2["CaseStageSeq"].ToString() == dr["CaseStageSeq"].ToString())
                            {
                                if (counts == 0)
                                {
                                    counts = 1;
                                    //string CaseStageSeq = dr2["CaseStageSeq"].ToString();
                                    string CaseStageName = dr2["CaseStage"].ToString();
                                    dtExists = objHearingUpdateBal.CheckCaseStg_Exists(HBO, CaseStageSeq, ref Err);
                                    if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                                    {
                                        ViewState["CaseStageSequenceNo"] = "0";
                                        HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                        HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq; //Abbrevation Required.
                                    }
                                    else
                                    {
                                        case_seq = Convert.ToString(dtExists.Rows[0]["f_CaseStage_Dtl_Sequence"]);
                                        ViewState["CaseStageSequenceNo"] = case_seq.Substring(3);
                                        HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                        HBO.CaseStage_Sequence = case_seq;
                                    }
                                    var count = 1;
                                    XmlCaseStage += "<CaseStage>";
                                    XmlCaseStage += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                                    XmlCaseStage += "<CaseStage_Dtl_Sequence>" + HBO.CaseStage_Sequence + "</CaseStage_Dtl_Sequence>";
                                    XmlCaseStage += "<CaseStage_seq>" + dr2["CaseStageSeq"] + "</CaseStage_seq>";
                                    XmlCaseStage += "<CaseStage_Dtl_Seq>" + HBO.CaseStage_seq + "</CaseStage_Dtl_Seq>";
                                    XmlCaseStage += "<CaseStage_Seq>" + CaseStageSeq + "</CaseStage_Seq>";
                                    XmlCaseStage += "<Remark>" + dr2["Remark"] + "</Remark>";
                                    XmlCaseStage += "<CaseStageName>" + dr2["CaseStage"] + "</CaseStageName>";
                                    XmlCaseStage += "<Hearing_Seq>" + HBO.Hearingupdate_seq + "</Hearing_Seq>";
                                    XmlCaseStage += "<CaseTransaction_seq>" + txtCaseNo.Text + "</CaseTransaction_seq>";
                                    XmlCaseStage += "</CaseStage>";

                                    XmlSubCaseStage += "<CaseSubStage>";
                                    if (dr2["SubCaseStage"].ToString() != "N/A")
                                    {
                                        ViewState["SubCaseStageSequenceNo"] = "0";
                                        HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                                        HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq;
                                        XmlSubCaseStage += "<SubCaseStage_Sequence>" + HBO.SubCaseStage_Sequence + "</SubCaseStage_Sequence>";
                                        XmlSubCaseStage += "<SubCaseStage_seq>" + dr2["SubCaseStageSeq"] + "</SubCaseStage_seq>";
                                        XmlSubCaseStage += "<CaseTransaction_seq>" + txtCaseNo.Text + "</CaseTransaction_seq>";
                                        XmlSubCaseStage += "<SubCaseStage>" + dr2["SubCaseStage"] + "</SubCaseStage>";
                                        XmlSubCaseStage += "<SubCaseStage_Dtl_Seq>" + HBO.SubCaseStage_seq + "</SubCaseStage_Dtl_Seq>";
                                        XmlSubCaseStage += "<CaseStageName>" + dr2["CaseStage"] + "</CaseStageName>";
                                        if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                                        {
                                            XmlSubCaseStage += "<CaseStage_Sequence>" + HBO.CaseStage_Sequence + "</CaseStage_Sequence>";
                                        }
                                        else
                                        {
                                            XmlSubCaseStage += "<CaseStage_Sequence>" + Convert.ToString(dtExists.Rows[0]["f_CaseStage_Dtl_Sequence"]) + "</CaseStage_Sequence>";
                                        }

                                        XmlSubCaseStage += "<CaseStageSeq>" + CaseStageSeq + "</CaseStageSeq>";
                                        XmlSubCaseStage += "<SubCaseStageSeq>" + dr2["SubCaseStageSeq"].ToString() + "</SubCaseStageSeq>";
                                    }
                                    XmlSubCaseStage += "</CaseSubStage>";
                                    count++;
                                }
                                XmlDocType += "<DocumentDtl>";
                                if (dr2["FileName"].ToString() != "N/A")
                                {
                                    HBO.DocFileName = filename;
                                    HBO.DocFilePath = FileToUpload;

                                    XmlDocType += "<CaseStageSeq>" + CaseStageSeq + "</CaseStageSeq>";
                                    XmlDocType += "<CaseStage_Dtl_Sequence>" + txtCaseNo.Text + "</CaseStage_Dtl_Sequence>";
                                    XmlDocType += "<Doc_FileName>" + dr2["FileName"].ToString() + "</Doc_FileName>";
                                    XmlDocType += "<CaseStage_Dtl_Seq>" + HBO.CaseStage_seq + "</CaseStage_Dtl_Seq>";
                                    XmlDocType += "<Doc_Filepath>" + dr2["f_Doc_Filepath"].ToString() + "</Doc_Filepath>";
                                    XmlDocType += "<Doc_DMS_Id>" + HBO.DocUploadId + "</Doc_DMS_Id>";
                                    XmlDocType += "<Doc_DMS_URL>" + HBO.Doc_DMS_URL + "</Doc_DMS_URL>";
                                    XmlDocType += "<DocTypeCode>" + dr2["DocTypeCod"].ToString() + "</DocTypeCode>";
                                    XmlDocType += "<DocTypeName>" + dr2["DocTypeName"].ToString() + "</DocTypeName>";
                                }
                                XmlDocType += "</DocumentDtl>";
                            }
                        }
                    }
                    if (XmlDocType.IndexOf("<CaseStageSeq>") > 0)
                        XmlDocType += "</root>";
                    else
                        XmlDocType = string.Empty;

                    XmlCaseStage += "</root>";
                    XmlSubCaseStage += "</root>";
                }
                intRes = objHearingUpdateBal.InsertCaseStageDetails(HBO, XmlCaseStage, XmlSubCaseStage, XmlDocType, ref Err);
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return intRes;
        }
        private void ClearData()
        {
            try
            {
                txtSearch.Text = string.Empty;
                ddlhuCotcasstg.SelectedValue = "0";
                txtPreHearing.Text = string.Empty;
                ViewState["MaserTable"] = null;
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
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                //if (string.IsNullOrEmpty(txtSearch.Text))
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract No.";
                //    SetMenuBarButtons(false, false, true, true, false, true, false);
                //}
                //else
                //{
                SetMenuBarButtons(false, false, true, true, false, false, false);
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "New Case Stage Entry - Add";
                tdDateSelection.Visible = true;
                rdbDateSelection.SelectedValue = "1";
                //ddlCaseTranSeq.Items.Clear();
                //ddlCaseTranSeq.Items.Add(new ListItem("Please select", "0"));
                // pDetail.Visible = true;
                tdDetails.Visible = true;
                tdAddNewEntry.Visible = true;
                //FillCase();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


            //}
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            try
            {
                string Flag = string.Empty;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                if (rdbDateSelection.SelectedValue == "1")
                {
                    Flag = "1";
                }
                else if (rdbDateSelection.SelectedValue == "2")
                {
                    Flag = "2";
                }
                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract No.";
                }
                else if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Case Stage";
                }
                else if (txtRemark.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Remarks";
                }
                else
                {
                    HBO = new HearingUpdate();
                    objHearingUpdateBal = new HearingUpdateBal();
                    DataTable dtable = new DataTable();
                    string Err = string.Empty;
                    string CaseStageList = string.Empty;
                    string SubCaseStageList = string.Empty;
                    string Remarks = string.Empty;
                    DataSet ds = new DataSet();
                    DataTable dt_CaseStage = new DataTable();
                    DataTable dt_SubCaseStage = new DataTable();
                    int Res = 0;

                    HBO.ContractNo = txtSearch.Text;

                    DataTable dt_Dtl = null;
                    if (ViewState["MaserTable"] != null)
                    {
                        dt_Dtl = (DataTable)ViewState["MaserTable"];
                    }
                    foreach (DataRow dr in dt_Dtl.Rows)
                    {
                        CaseStageList = CaseStageList + dr["CaseStage"].ToString() + ",";
                        SubCaseStageList = SubCaseStageList + dr["SubCaseStage"].ToString() + ",";
                        Remarks = SubCaseStageList + dr["Remark"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(CaseStageList))
                    {
                        CaseStageList = CaseStageList.Substring(0, CaseStageList.Length - 1);
                    }
                    if (!string.IsNullOrEmpty(SubCaseStageList))
                    {
                        SubCaseStageList = SubCaseStageList.Substring(0, SubCaseStageList.Length - 1);
                    }
                    if (!string.IsNullOrEmpty(Remarks))
                    {
                        Remarks = Remarks.Substring(0, Remarks.Length - 1);
                    }

                    Res = Insert_CaseStagedtl(HBO.ContractNo, Flag);//, dt_CaseStage, dt_SubCaseStage);

                    if (Res > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Saved Successfully for Contract No - " + HBO.ContractNo + ".";
                        // pHeader.Visible = true;
                        tdDetails.Visible = true;
                        tdAddNewEntry.Visible = false;
                        txtSearch.Text = "";
                        gvAdd.Visible = false;
                        gvAdd.DataSource = null;
                        gvAdd.DataBind();
                        ddlhuCotcasstg.ClearSelection();
                        ddlSubCaseStage.ClearSelection();
                        ViewState["MaserTable"] = null;
                        Session["Event"] = "";
                        //CHANGES - 28-11-2022
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Unable to Save Case Stage.";
                        //pHeader.Visible = true;
                        tdDetails.Visible = true;
                        tdAddNewEntry.Visible = false;
                        setDateToReadOnly();
                        //FillJuricBranch();
                        // SetMenuBarButtons(false, false, false, true, false, true, false);
                        SetMenuBarButtons(true, true, true, true, true, true, true);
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
                //txthunexthdate.Enabled = true;
                //ddlhuCotcasstg.Visible = true;
                //ddlSubCaseStage.Visible = true;
                //txthunexthdate.Enabled = true;
                //Image3.Visible = true;
                //txthuremark.Enabled = true;
                //lblCaseStage.Visible = false;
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

                Session["Event"] = "";
                //CHANGES - 28-11-2022
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                ClearData();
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
                lblFormName.Text = "New Case Stage Entry - Search";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        public void fnGetSearchDtl(string strContractNo, string strCaseTransaction_Seq)
        {
            string Err = string.Empty;
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = objHearingUpdateBal.GetCaseStageByContractNo(strContractNo, strCaseTransaction_Seq, ref Err);
            if (dTable != null)
            {
                tdDetails.Visible = true;
                gvAdd.Visible = false;
                tdDateSelection.Visible = true;
                trDate.Visible = false;
                gvCaseStage.DataSource = dTable;
                gvCaseStage.DataBind();
            }
            else
            {
                //ClearData();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data Not Found.";
            }

        }

        #endregion
        protected void ddlhuCotcasstg_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;
                string CaseStageCode = ddlhuCotcasstg.SelectedValue.Trim();
                string CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();
                FillSubCaseStage(CaseStageCode, CaseStageName);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = string.Empty;
                DataTable dtMaster = new DataTable();
                if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Case Stage.";
                }
                else if (txtRemark.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Enter Remark.";
                }
                else if (ddlDocType.SelectedValue == "0" && fileupload.HasFile)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Document Type.";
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
                        dtMaster.Columns.Add("CaseStageSeq", typeof(string));
                        dtMaster.Columns.Add("SubCaseStage", typeof(string));
                        dtMaster.Columns.Add("SubCaseStageSeq", typeof(string));
                        dtMaster.Columns.Add("Remark", typeof(string));
                        dtMaster.Columns.Add("FileName", typeof(string));
                        dtMaster.Columns.Add("FileExten", typeof(string));
                        dtMaster.Columns.Add("DocTypeCod", typeof(string));
                        dtMaster.Columns.Add("DocTypeName", typeof(string));
                        dtMaster.Columns.Add("f_Doc_Filepath", typeof(string));
                    }
                    var validFile = false;
                    // Check File Prasent or not
                    if (fileupload.HasFile)
                    {
                        //check No of Files Selected
                        HttpFileCollection uploadedFiles = Request.Files;

                        for (int i = 0; i < uploadedFiles.Count; i++)
                        {
                            HttpPostedFile hpf = uploadedFiles[i];
                            validFile = GetValidatedFile(hpf);
                        }
                        if (validFile)
                            BindMasterTable(dtMaster, uploadedFiles);
                    }
                    else
                    {
                        BindMasterTable(dtMaster);
                    }
                }
            }
            catch (Exception ex)
            { ExceptionLog.LogException(ex, ex.Source); }
        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                string CaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblCaseStage")).Text;
                string SubCaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblSubCaseStage")).Text;
                string Remark = ((Label)gvAdd.Rows[RowId].FindControl("lblRemark")).Text;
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
                dtMaster = RemoveMaster(dtMaster, CaseStage, SubCaseStage, Remark);
                //dtMaster = RemoveMaster(dtMaster, CaseStage, SubCaseStage);
                gvAdd.DataSource = dtMaster;
                gvAdd.DataBind();
                ViewState["RowIndex"] = null;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void rdbDateSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;
                if (rdbDateSelection.SelectedValue == "1")
                {
                    gvAdd.Visible = false;
                    gvAdd = null;
                    ViewState["MaserTable"] = null;
                    tdDetails.Visible = true;
                    tdAddNewEntry.Visible = true;
                    trDate.Visible = false;

                    btnAdd.Visible = true;
                    SetMenuBarButtons(false, false, true, true, false, false, true);
                    trCaseStage.Visible = true;
                    FillCase();
                    //GetNatureProceedingID();
                    FillSubCaseStage(string.Empty, string.Empty);
                }
                else if (rdbDateSelection.SelectedValue == "2")
                {
                    gvAdd.Visible = false;
                    gvAdd = null;
                    ViewState["MaserTable"] = null;
                    string Err = string.Empty;
                    tdDetails.Visible = true;
                    tdAddNewEntry.Visible = true;
                    //trDate.Visible = true;
                    FillCase();
                    //GetNatureProceedingID();
                    FillSubCaseStage(string.Empty, string.Empty);
                    HearingUpdate HBO = new HearingUpdate();
                    HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
                    DataTable dt = new DataTable();

                    HBO.ContractNo = txtSearch.Text;
                    dt = objHearingUpdateBal.GetHearingDetails(HBO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        trDate.Visible = true;
                        btnAdd.Visible = true;
                        SetMenuBarButtons(false, false, true, true, false, false, true);
                        trCaseStage.Visible = true;
                        txtPreHearing.Text = Convert.ToString(dt.Rows[0]["Previous_Hearing_Date"]);
                    }
                    else
                    {
                        trDate.Visible = false;
                        btnAdd.Visible = false;
                        trCaseStage.Visible = false;
                        SetMenuBarButtons(false, false, false, true, false, false, true);
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Previous Hearing";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void gvCaseStage_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            HiddenField DocDMSID = (HiddenField)row.FindControl("DocDMSID");
            string ideaid = Convert.ToString(DocDMSID.Value);
            if (ideaid != "")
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
}