using AkshPatal.Transfer;
using BusinessAnalysis;
using BusinessObject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class CaseClosure : System.Web.UI.Page
    {
        string strFileName = string.Empty;
        string strFilePath = string.Empty;
        string Status = string.Empty;
        string FileToUpload;
        string filename;
        string Company = string.Empty;
        string Fpath = string.Empty;
        Sequence.WebService objsequence = new Sequence.WebService();
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CaseClosureBO Case = new CaseClosureBO();
        Common objCommon = null;
        DataSet dt = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            CaseClosureBAL obj = new CaseClosureBAL();
            fileupload.Attributes["onchange"] = "UploadFile(this)";
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {

                Response.Redirect("~/Error/ErrorPage.aspx");
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                //return;
            }

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {
                try
                {
                    //pHeader.Visible = true;
                    //setDateToReadOnly();
                    //BindOrderpassed();
                    FillDocType();
                    BindModeofDisposal();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    SetMenuBarButtons(false, false, false, true, false, true, true);
                    if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Case Closure - Add";
                    }
                    if (Request.QueryString["Code"] != null)
                    {
                        lblFormName.Text = "Case Closure - Edit";

                        //  pHeader.Visible = false;

                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                        //HearingDetails(Convert.ToString(Request.QueryString["Code"]));

                    }
                    else if (Convert.ToString(Session["Event"]) == " : Edit")
                    {
                        pnlUploadedFile.Visible = false;
                        string Err = string.Empty;
                        lblFormName.Text = "Case Closure - Add";
                        SetMenuBarButtons(false, false, true, true, true, true, false);
                        UserLogin objUserLogin = new UserLogin();
                        objUserLogin = (UserLogin)Session["objUserLogin"];
                        Session["CaseNo"] = Request.QueryString["SeqCode"];
                        string RowId = Convert.ToString(Session["CaseNo"]);
                        DataTable data = obj.GetCaseRecordingDetail(RowId, ref Err);
                        DataSet dtClosurDtl = obj.GetCaseClosureDetail(RowId, ref Err);
                        if (data.Rows.Count > 0)
                        {
                            var NatureofProceding = data.Rows[0]["NatureType"].ToString();
                            if (NatureofProceding == "C")
                            {
                                PanelCriminal.Visible = true;
                                divNonCriminal.Visible = true;

                            }
                            else
                            {
                                divNonCriminal.Visible = true;
                                PanelCriminal.Visible = false;
                            }
                            txtAdvocatename.Text = data.Rows[0]["AdvocateName"].ToString();
                            txtcasenumber.Text = data.Rows[0]["SysCaseNo"].ToString();
                            // txtNatureofContract.Text = data.Rows[0]["NatureOfContract"].ToString();
                            txtCustomerName.Text = data.Rows[0]["CustName"].ToString();
                            txtBRANCH.Text = data.Rows[0]["BranchIRR"].ToString();
                            txtAGNO.Text = data.Rows[0]["ContractNo"].ToString();
                            txtCourtname.Text = data.Rows[0]["CourtName"].ToString();
                            txtCNRNumber.Text = data.Rows[0]["CNRNumber"].ToString();
                            txtClaimamount.Text = data.Rows[0]["CliamAmount"].ToString();
                            txtNatureofProceedigs.Text = data.Rows[0]["NatureofProceding"].ToString();
                            txtCaseDesription.Text = data.Rows[0]["CaseDescription"].ToString();
                            txtState.Text = data.Rows[0]["State"].ToString();
                            txtDateOfComplaint.Text = data.Rows[0]["Date_Of_Complaint_FIR"].ToString();
                            txtProvision.Text = data.Rows[0]["ProvisionOFActApplicable"].ToString();
                            LastDateofhearing.Text = data.Rows[0]["Last_Date_of_hearing"].ToString();
                            txtPoliceComplaint.Text = data.Rows[0]["Police_Complaint_FIR_No"].ToString();
                            txtPoliceStationName.Text = data.Rows[0]["Police_Station_Name"].ToString();
                            txtDateoffiling.Text = data.Rows[0]["DateFiling"].ToString();
                            txtAllegation.Text = data.Rows[0]["AllegationName"].ToString();
                            txtProduct.Text = data.Rows[0]["ProductVerticle"].ToString();
                            txtLegalVertical.Text = data.Rows[0]["LegalVerticle"].ToString();

                            txtEmail.Text = data.Rows[0]["AdvocateEmail"].ToString();
                            txtAdvocateContact.Text = data.Rows[0]["AdvocateConact"].ToString();
                            txtNatureofContract.Text = data.Rows[0]["NatureOfContract"].ToString();
                            //txtcas.Text = data.Rows[0]["f_CaseAgainst_Name"].ToString();
                            //txtDateoffiling.Text = data.Rows[0]["DateFiling"].ToString();
                            //txtAllegation.Text = data.Rows[0]["AllegationName"].ToString();
                            //txtProduct.Text = data.Rows[0]["ProductVerticle"].ToString();
                            //txtLegalVertical.Text = data.Rows[0]["LegalVerticle"].ToString();
                        }
                        dt = obj.GetCaseNo(RowId, ref Err);

                        if (dt.Tables[1].Rows.Count > 0 && dt.Tables[1].Rows[0]["Status"].ToString().ToLower() == "close" || dt.Tables[2].Rows[0]["JudgementID"].ToString() == "4")
                        {
                            SetMenuBarButtons(false, true, false, true, true, true, true);
                            setToReadOnly(dtClosurDtl);
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Already has been Closed.";

                        }
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //CHANGES - 28-11-2022    
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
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

        private void setToReadOnly(DataSet DS)
        {
            try
            {
                txtAlmName.Enabled = false;
                txtAlmRemark.Enabled = false;
                txtSlamRemark.Enabled = false;
                txtSlmName.Enabled = false;
                ddlModeofDisposal.Enabled = false;
                ddlOrderpassed.Enabled = false;
                txtouOrderDate.Enabled = false;
                fileupload.Enabled = false;
                if (DS.Tables.Count > 0)
                {
                    if (DS.Tables[0].Rows.Count > 0)
                    {
                        txtAlmName.Text = DS.Tables[0].Rows[0]["f_ALMName"].ToString();
                        txtAlmRemark.Text = DS.Tables[0].Rows[0]["f_ALMRemarks"].ToString();
                        txtSlamRemark.Text = DS.Tables[0].Rows[0]["f_SLMRemarks"].ToString();
                        txtSlmName.Text = DS.Tables[0].Rows[0]["f_SLMName"].ToString();
                        ddlModeofDisposal.SelectedValue = DS.Tables[0].Rows[0]["ModeofDisposalType_Code"].ToString();
                        ddlOrderpassed.SelectedValue = DS.Tables[0].Rows[0]["OrderPassedin_Code"].ToString();
                        if (DS.Tables[0].Rows[0]["f_DisposalDate"].ToString() != "")
                            txtouOrderDate.Text = Convert.ToDateTime(DS.Tables[0].Rows[0]["f_DisposalDate"].ToString()).ToString("dd/MM/yyyy");

                    }
                    if (DS.Tables[1].Rows.Count > 0)
                    {
                        pnlUploadedFile.Visible = true;
                        gvFiles.DataSource = DS.Tables[1];
                        gvFiles.DataBind();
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
                    dt.Columns.Add("f_Doc_Filepath");
                    dt.Columns.Add("FileExten");
                    dt.Columns.Add("DocTypeCod");
                    dt.Columns.Add("DocTypeName");
                }

                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileName"] = strFileName;
                dr["f_Doc_Filepath"] = strFilePath;
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["DocTypeCod"] = ddlDocType.SelectedValue;
                dr["DocTypeName"] = ddlDocType.SelectedItem.Text;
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
            string FileName = ddlDocType.SelectedItem.Text + DateTime.Now.Ticks.ToString();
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
            string ContentType = System.IO.Path.GetExtension(hpf.FileName.ToLower());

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

            CaseClosureBAL obj = new CaseClosureBAL();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HBO = new HearingUpdate();
            string Err = string.Empty;
            dt = obj.GetDocType(ref Err);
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

        private void BindOrderpassed()
        {
            CaseClosureBAL obj = new CaseClosureBAL();
            try
            {
                string Err = string.Empty;

                DataTable dt = obj.BindOrderpassed(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlOrderpassed.Items.Clear();
                        //ddlOrderpassed.Items.Add(new ListItem("Please Select", "0"));
                        ddlOrderpassed.DataTextField = "NAME";
                        ddlOrderpassed.DataValueField = "CODE";
                        // ddlOrderpassed.ToolTip = "Select  Order passed ";
                        ddlOrderpassed.DataSource = dt;
                        ddlOrderpassed.DataBind();
                        //ddlOrderpassed.Items.Clear();
                        ddlOrderpassed.Items.Insert(0, "-----Please Select-----");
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
                //objOrderUpdatesBal = null;
            }
        }
        private void BindModeofDisposal()
        {
            try
            {
                string Err = string.Empty;
                CaseClosureBAL obj = new CaseClosureBAL();
                DataTable dt = obj.BindModeofDisposal(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlModeofDisposal.Items.Clear();
                        // ddlModeofDisposal.Items.Add(new ListItem("Please Select", "0"));
                        ddlModeofDisposal.DataTextField = "NAME";
                        ddlModeofDisposal.DataValueField = "CODE";
                        // ddlModeofDisposal.ToolTip = "Select Mode of Disposal ";
                        ddlModeofDisposal.DataSource = dt;
                        ddlModeofDisposal.DataBind();
                        ddlModeofDisposal.Items.Insert(0, "-----Please Select-----");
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
                //objOrderUpdatesBal = null;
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
                lblFormName.Text = "Case Closure Details - Add";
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
                string err = string.Empty;
                int result = 0;
                string Err = string.Empty;
                CaseClosureBAL obj = new CaseClosureBAL();
                string XmlDocType = "<root>";
                bool isValidFile = false;
                if (FieldsValidate() == true)
                {
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    CaseClosureBO objCaseClosre = new CaseClosureBO();
                    objCaseClosre.ALMName = txtAlmName.Text;
                    objCaseClosre.ALMRemarks = txtAlmRemark.Text;
                    objCaseClosre.SLMName = txtSlmName.Text;
                    objCaseClosre.SLMRemarks = txtSlamRemark.Text;
                    objCaseClosre.DisposalDate = Convert.ToDateTime(txtouOrderDate.Text);
                    objCaseClosre.ModeofDisposalCode = ddlModeofDisposal.SelectedValue.ToString();
                    objCaseClosre.ModeofDisposalName = ddlModeofDisposal.SelectedItem.Text.Trim();
                    objCaseClosre.OrderPassedinCode = ddlOrderpassed.SelectedValue;
                    objCaseClosre.ContrctNo = txtAGNO.Text;
                    objCaseClosre.OrderPassedinName = ddlOrderpassed.SelectedItem.Text;
                    objCaseClosre.CreatedBy = objUserLogin.EntityID;
                    objCaseClosre.CreatedByUName = objUserLogin.EntityName;
                    objCaseClosre.CreatedID = objUserLogin.EntityID;
                    objCaseClosre.CreatedIP = objUserLogin.LoginIP;
                    objCaseClosre.CreatedType = objUserLogin.EntityType;
                    objCaseClosre.FormCode = objUserLogin.FormIDCode;
                    objCaseClosre.CaseNo = txtcasenumber.Text;// Convert.ToString(Session["CaseNo"]);
                    objCaseClosre.CaseTransaction_Seq = Convert.ToString(Session["CaseNo"]);
                    objCaseClosre.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCaseClosre.Status = "close";
                    string CaseNo = Convert.ToString(Session["CaseNo"]);

                    if (objCaseClosre.ModeofDisposalName == "Final Order" && (dt.Tables.Count > 0 && dt.Tables[0].Rows.Count < 1))
                    {

                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please submit order update first";

                    }
                    else
                    {

                        var dtt = (DataTable)ViewState["dt"];
                        //  string Err = string.Empty;

                        if (ViewState["dt"] != null)
                        {
                            for (int i = 0; i < dtt.Rows.Count; i++)
                            {
                                var count = 1;
                                XmlDocType += "<DocumentDtl>";
                                XmlDocType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";

                                XmlDocType += "<Doc_FileName>" + dtt.Rows[i]["FileName"].ToString() + "</Doc_FileName>";
                                XmlDocType += "<Doc_Filepath>" + dtt.Rows[i]["f_Doc_Filepath"].ToString() + "</Doc_Filepath>";
                                XmlDocType += "<Doc_DMS_Id>" + objCaseClosre.DocUploadId + "</Doc_DMS_Id>";
                                XmlDocType += "<Doc_DMS_URL>" + objCaseClosre.Doc_DMS_URL + "</Doc_DMS_URL>";
                                XmlDocType += "<DocTypeCode>" + dtt.Rows[i]["DocTypeCod"].ToString() + "</DocTypeCode>";
                                XmlDocType += "<DocTypeName>" + dtt.Rows[i]["DocTypeName"].ToString() + "</DocTypeName>";
                                XmlDocType += "</DocumentDtl>";
                                count++;
                            }
                            XmlDocType += "</root>";
                        }

                        result = obj.InsertCaseClosure(objCaseClosre, ref Err, XmlDocType);
                        if (result > 0)
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Case Close Save Successfully";
                            //CHANGES - 28-11-2022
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
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                // ViewState["dt"] = null;
            }

        }

        private bool FieldsValidate()
        {
            bool isValid = false;
            if (txtouOrderDate.Text == "DD/MM/YYYY" || string.IsNullOrEmpty(txtouOrderDate.Text))
            {
                isValid = false;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Disposal Date";
                txtouOrderDate.Focus();
            }
            else
            {
                isValid = true;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            }
            return isValid;
        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;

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
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx");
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
                lblFormName.Text = "Case Closure - Search";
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
                lblFormName.Text = "Case Closure Search";
                // Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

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

        #endregion


    }
}