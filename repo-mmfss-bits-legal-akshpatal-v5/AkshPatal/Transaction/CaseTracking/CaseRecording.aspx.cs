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
using System.Globalization;
using System.Web.Services;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;
using System.Web.Script.Services;
using System.IO;
using System.Net;
using Newtonsoft.Json;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class CaseRecording : System.Web.UI.Page
    {
        string ContractSeqNum = string.Empty;
        CaseRecordings CRO = null;
        CaseRecordingBal objCaseRecordingBal = null;
        Common objCommon = null;
        string FileToUpload;
        string Fpath = string.Empty;
        string filename = string.Empty;
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        CaseRecordingBal objCaseRerdingChkBal = new CaseRecordingBal();
        string click = string.Empty;
        string strFileName = string.Empty;
        string strFilePath = string.Empty;
        string IsRefContractNo = string.Empty;
        bool blnAdd = false;

        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            docUpload.Attributes["onchange"] = "UploadFile(this)";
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
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                MaserEventDefination();
                if (!IsPostBack)
                {
                    FileGridView.Visible = false;
                    BindDropDown();

                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    // txtCaseTransactionDate.Attributes.Add("ReadOnly", "true"); 
                    txtdDateOfFiling.Attributes.Add("ReadOnly", "true");
                    PanelCriminal.Visible = false;
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        CaseClosureBAL obj = new CaseClosureBAL();
                        ddlCaseFiledBy.Enabled = false;
                        ddlForCompany.Enabled = false;
                        fnEnableControls(false);
                        Panel1.Visible = false;
                        PnlAllegationDetails.Visible = true;
                        lblFormName.Text = "Case Recording - Edit";
                        ViewState["click"] = "Edit";
                        hdnAction.Value = "Edit";
                        ViewState["CaseTransactionSEQ"] = Convert.ToString(Request.QueryString["SeqCode"]);
                        CaseFiligdtl(Convert.ToString(Request.QueryString["SeqCode"]));
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
                        DataSet dt = obj.GetCaseNo(ViewState["CaseTransactionSEQ"].ToString(), ref Err);
                        if (dt.Tables[1].Rows.Count > 0 && dt.Tables[1].Rows[0]["Status"].ToString().ToLower() == "close"
                            || dt.Tables[2].Rows[0]["JudgementID"].ToString() == "4")
                        {
                            SetMenuBarButtons(false, false, false, true, false, false, false);
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Already has been Closed.";
                        }

                        if (ddlCaseFiledBy.SelectedValue == "CM" || ddlCaseFiledBy.SelectedValue == "DM" || ddlCaseFiledBy.SelectedValue == "C")
                            pnlDefenceDtl.Visible = true;
                        else
                            pnlDefenceDtl.Visible = false;
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        if (Request.QueryString["Contract"] != "")
                        {
                            ContractSeqNum = Request.QueryString["Contract"];
                            txtContractNo.Text = ContractSeqNum;
                            fnEnableControls(true);
                            GetContract();

                        }
                        else
                        {
                            ddlCaseFiledBy.Enabled = true;
                            ddlForCompany.Enabled = true;
                        }
                        ViewState["click"] = "Add";
                        hdnAction.Value = "Add";

                        Panel1.Visible = false;
                        PnlAllegationDetails.Visible = false;
                        lblFormName.Text = "Case Recording- Add";
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //CHANGES - 28-11-2022    
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                    //SetDropDownDefaults();

                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        private void HideCriminalFields(bool hide)
        {
            if (hide == false)
            {
                lblFIRNo.Visible = false;
                txt_FIRNo.Visible = false;
                lblPSName.Visible = false;
                txt_PSName.Visible = false;
                lblDtOfCmplnt.Visible = false;
                txtDtOfCmplnt.Visible = false;
                lblAgainst.Visible = false;
                txtAgainst.Visible = false;
                lblProvisionOfAct.Visible = false;
                txtProvisionOfAct.Visible = false;
            }
            else
            {
                lblFIRNo.Visible = true;
                txt_FIRNo.Visible = true;
                lblPSName.Visible = true;
                txt_PSName.Visible = true;
                lblDtOfCmplnt.Visible = true;
                txtDtOfCmplnt.Visible = true;
                lblAgainst.Visible = true;
                txtAgainst.Visible = true;
                lblProvisionOfAct.Visible = true;
                txtProvisionOfAct.Visible = true;
            }

        }

        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
        public static List<string> GetAutoCompleteCaseOwner(string perfixText)
        {
            string Err = "";
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            List<string> autoFillCaseOwnersLst, CaseOunerList = new List<string>();
            autoFillCaseOwnersLst = objCaseRecordingBal.GetAutoCompleteCaseOwnerList(ref Err, perfixText);

            return autoFillCaseOwnersLst;
        }
        private void SetDropDownDefaults()
        {
            List<DropDownList> dropDownLists = new List<DropDownList>();
            GetAllDropDownControls<DropDownList>(Page.Controls, dropDownLists);
            foreach (DropDownList dropDown in dropDownLists)
            {
                if (dropDown.Items.Count == 2)
                {
                    dropDown.SelectedIndex = 1;
                }
            }
        }

        private void GetAllDropDownControls<T>(ControlCollection controlsList, List<T> dropDownList)
        where T : Control
        {
            foreach (Control control in controlsList)
            {
                if (control is T)
                {
                    dropDownList.Add((T)control);
                }

                if (control.HasControls())
                {
                    GetAllDropDownControls<T>(control.Controls, dropDownList);
                }
            }

        }

        protected void txtdCourtCaseNo_OnTextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtdCourtCaseNo.Text))
                {

                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";

                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Enter Court Case Number";
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        //protected void txtContractNo_TextChanged(object sender, EventArgs e)
        //{
        //    //GetContract();

        //}

        protected void txtWinningProb_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtWinningProb.Text))
                {
                    if (Convert.ToInt32(txtWinningProb.Text) > 100)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Winning Probability Cannot be greater than 100%";
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Enter Winning Probability.";
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                GetContract();
                if (ddlCaseFiledBy.SelectedValue == "CM" || ddlCaseFiledBy.SelectedValue == "DM" || ddlCaseFiledBy.SelectedValue == "C")
                    pnlDefenceDtl.Visible = true;
                else
                    pnlDefenceDtl.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void ddldAssignAdvocate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddldAssignAdvocate.SelectedItem.ToString() != "" && ViewState["AdvocateDtls"] != null)
                {
                    DataTable dtAdv = (DataTable)ViewState["AdvocateDtls"];
                    foreach (DataRow dr in dtAdv.Rows)
                    {
                        if (dr["FullName"].ToString().Trim() == ddldAssignAdvocate.SelectedItem.ToString().Trim())
                        {
                            txtAdvEmail.Text = dr["EMAIL"].ToString();
                            txtAdvMobNo.Text = dr["CONTACT"].ToString();
                            break;
                        }
                    }
                }
                else
                {
                    txtAdvEmail.Text = "";
                    txtAdvMobNo.Text = "";
                }
                txtAdvEmail.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddldNP_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                txtAwardDate.Text = "";
                txtAwardStatus.Text = "";
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                ddldCD.Items.Clear();
                ddldCD.Items.Add(new ListItem("Please Select", "0"));

                ddlAllegation.Items.Clear();
                ddlAllegation.Items.Add(new ListItem("Please Select", "0"));

                ddlSubAllegation.Items.Clear();
                ddlSubAllegation.Items.Add(new ListItem("Please Select", "0"));

                ddldCourtType.Items.Clear();
                ddldCourtType.Items.Add(new ListItem("Please Select", "0"));

                ddlCourtName.Items.Clear();
                ddlCourtName.Items.Add(new ListItem("Please Select", "0"));

                txtdAddress.Text = string.Empty;

                PanelCriminal.Visible = false;
                pnlAwardStatus.Visible = false;
                if (ddldNP.SelectedValue != "0")
                {
                    BindCaseDesc();
                    if (ddldNP.SelectedItem.ToString().ToLower().Trim().Contains("criminal"))
                    {
                        PanelCriminal.Visible = true;
                    }
                    else if (ddldNP.SelectedValue == "NTP7")
                    {
                        pnlAwardStatus.Visible = true;
                        DataTable dt = new DataTable();
                        dt = GetAwardDetails();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (string.Empty != dt.Rows[0]["f_AwardPassedStatus"].ToString())
                            {
                                txtAwardStatus.Text = Convert.ToString(dt.Rows[0]["f_AwardPassedStatus"]);
                                txtAwardDate.Text = Convert.ToString(dt.Rows[0]["f_Date"]);
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Kindly Update Award Status and Award date from arbitation MIS Upload";
                            }
                        }
                    }
                    ddldCD.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddldCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtdAddress.Text = "";
                //####cbldAllegation.Items.Clear();
                ddlAllegation.Items.Clear();
                BindAllegation();
                //####BindCaseStage();
                //ddldCourtType.Items.Clear();
                string NatureProceeding_Seq = ddldNP.SelectedValue.ToString();
                string CaseDescription_Seq = ddldCD.SelectedValue.ToString();
                BindCourtType(NatureProceeding_Seq, CaseDescription_Seq);
                //SetDropDownDefaults();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        public void ChkLstSelectCaseAgainst(object sender, EventArgs e)
        {
            try
            {
                CheckBoxList target = (CheckBoxList)sender;
                HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
                cookie.Expires = DateTime.Now.AddYears(100);
                txtAgainst.Text = "";
                foreach (ListItem item in target.Items)
                {
                    if (item.Selected)
                    {
                        if (string.IsNullOrEmpty(txtAgainst.Text.Trim()))
                        {
                            txtAgainst.Text = item.Text;
                        }
                        else
                        {
                            txtAgainst.Text = txtAgainst.Text + " , " + item.Text;
                        }
                    }
                }//
                Response.Cookies.Add(cookie);
                txtAgainst.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void ChkLstSelectCaseParties(object sender, EventArgs e)
        {
            try
            {
                CheckBoxList target = (CheckBoxList)sender;
                HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
                cookie.Expires = DateTime.Now.AddYears(100);
                txtCaseParties.Text = "";
                foreach (ListItem item in target.Items)
                {
                    if (item.Selected)
                    {
                        if (string.IsNullOrEmpty(txtCaseParties.Text.Trim()))
                        {
                            txtCaseParties.Text = item.Text;
                        }
                        else
                        {
                            txtCaseParties.Text = txtCaseParties.Text + " , " + item.Text;
                        }
                    }
                }//
                Response.Cookies.Add(cookie);
                txtCaseParties.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public void ChkLstSelectCaseSubType(object sender, EventArgs e)
        {
            try
            {
                CheckBoxList target = (CheckBoxList)sender;
                HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
                cookie.Expires = DateTime.Now.AddYears(100);
                txtCaseSubType.Text = "";
                foreach (ListItem item in target.Items)
                {
                    if (item.Selected)
                    {
                        if (string.IsNullOrEmpty(txtCaseSubType.Text.Trim()))
                        {
                            txtCaseSubType.Text = item.Text;
                        }
                        else
                        {
                            txtCaseSubType.Text = txtCaseSubType.Text + " , " + item.Text;
                        }
                    }
                }//
                Response.Cookies.Add(cookie);
                txtCaseSubType.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void rbldCaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbldCaseType.SelectedValue == "1")
                {
                    txtdOutstanding.Text = txtOutstanding.Text;
                    txtdClaimAmount.Focus();
                }
                else if (rbldCaseType.SelectedValue == "2")
                {
                    txtdOutstanding.Text = txtOutstanding.Text;
                    txtdOutstanding.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void ddldJurisdictionBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCourtName();
                BindAdvocate();
                ddldAssignAdvocate.Focus();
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
                // BindCourtRelatedDetails();
                // SetDropDownDefaults();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void ddlForCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtContractNo.Enabled = true;
                txtContractNo.Focus();
                // SetDropDownDefaults();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void ddlCourtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtdAddress.Enabled = true;
                GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
                //SetDropDownDefaults();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void button1_Click(object sender, EventArgs e)
        {
            var validFile = false;
            //if (docUpload.HasFile)
            //{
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
                FileGridView.Visible = true;
            }
            //}
        }
        private void bindGrid(DataTable dt)
        {
            FileGridView.DataSource = dt;
            FileGridView.DataBind();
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
                    FileGridView.Visible = true;
                    dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("FileName");
                    dt.Columns.Add("f_Doc_Filepath");
                    dt.Columns.Add("FileExten");
                    dt.Columns.Add("DocTypeCod");
                    dt.Columns.Add("DocTypeName");
                    dt.Columns.Add("f_Pk_Document_ID");
                    dt.Columns.Add("f_Doc_DMS_Id");
                }

                // generate the data you want to insert
                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileName"] = strFileName;
                dr["f_Doc_Filepath"] = strFilePath;
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["DocTypeCod"] = ddlDocType.SelectedValue;
                dr["DocTypeName"] = ddlDocType.SelectedItem.Text;
                dr["f_Pk_Document_ID"] = "0";
                dr["f_Doc_DMS_Id"] = string.Empty;
                dt.Rows.Add(dr);
            }

            ViewState["dt"] = dt;
            return dt;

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
            FilePath = ConfigurationManager.AppSettings["CaseRecording_Upload_Path"].ToString();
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
            // string ContentType = System.IO.Path.GetExtension(hpf.FileName.ToLower());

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

                    docUpload.FileContent.Read(header, 0, header.Length);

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

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            try
            {
                blnAdd = true;
                lblmsg.ForeColor = System.Drawing.Color.Blue;
                lblmsg.Text = String.Empty;

                bool Res = false;
                lblAllegationExists.Visible = false;
                DataTable dtMaster = new DataTable();
                DataTable dTable = new DataTable();
                if (ddlAllegation.SelectedValue == "0")
                {
                    lblmsg.Text = "Please select Allegation.";
                }
                else
                {
                    Res = true;
                }
                if (Res)
                {

                    //!@#$%
                    CaseRecordings CRO = new CaseRecordings();
                    CRO.ContractNo = txtContractNo.Text.ToString().Trim();
                    //CRO.CaseTransactionSEQ = CRO.CaseTransactionSEQ;
                    if (ViewState["click"].ToString() == "Edit")
                    {
                        CRO.CaseTransactionSEQ = ViewState["CaseTransactionSEQ"].ToString();
                    }
                    else
                    {
                        CRO.CaseTransactionSEQ = "";
                    }
                    objCaseRecordingBal = new CaseRecordingBal();
                    dTable = objCaseRecordingBal.GetAllegationByContractNo(CRO, ref Err);
                    if (dTable.Rows.Count > 0 && dTable != null)
                    {
                        gvEdit.DataSource = dTable;
                        gvEdit.DataBind();
                    }
                    if (ViewState["MaserTable"] != null)
                    {
                        dtMaster = (DataTable)ViewState["MaserTable"];
                    }
                    else
                    {
                        dtMaster.Columns.Add("SelectType", typeof(string));
                        dtMaster.Columns.Add("SrNo", typeof(string));
                        dtMaster.Columns.Add("Allegation", typeof(string));
                        dtMaster.Columns.Add("SubAllegation", typeof(string));
                        dtMaster.Columns.Add("AllegationSeq", typeof(string));
                        dtMaster.Columns.Add("SubAllegationSeq", typeof(string));
                    }

                    BindMasterTable(dtMaster, dTable);
                }
            }
            catch (Exception ex)
            {

                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void ddlAllegation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlSubAllegation.ClearSelection();
                BindSubAllegation();
                // SetDropDownDefaults();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                string Allegation = ((Label)gvAdd.Rows[RowId].FindControl("lblAllegation")).Text;
                string SubAllegation = ((Label)gvAdd.Rows[RowId].FindControl("lblSubAllegation")).Text;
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
                dtMaster = RemoveMaster(dtMaster, Allegation, SubAllegation);
                gvAdd.DataSource = dtMaster;
                gvAdd.DataBind();
                ViewState["RowIndex"] = null;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        #endregion

        #region Function
        private void BindFiledBy()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                dt = objCaseRecordingBal.GetCaseFiledDetails(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCaseFiledBy.Items.Clear();
                        ddlCaseFiledBy.Items.Add(new ListItem("Please select", "0"));
                        ddlCaseFiledBy.DataSource = dt;
                        ddlCaseFiledBy.DataTextField = "Name";
                        ddlCaseFiledBy.DataValueField = "Code";
                        ddlCaseFiledBy.ToolTip = "Select Filed By";
                        ddlCaseFiledBy.DataBind();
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
        }
        private void BindCompany()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                dt = objCaseRecordingBal.GetCompanyDetails(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlForCompany.Items.Clear();
                        ddlForCompany.Items.Add(new ListItem("Please select", "0"));
                        ddlForCompany.DataTextField = "Name";
                        ddlForCompany.DataValueField = "Code";
                        ddlForCompany.ToolTip = "Select Company";
                        ddlForCompany.DataSource = dt;
                        ddlForCompany.DataBind();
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
                objCaseRecordingBal = null;
            }

        }
        private void BindProceeding()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetNatureProceeding(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldNP.Items.Clear();
                        if (dt.Rows.Count != 1)
                            ddldNP.Items.Add(new ListItem("Please Select", "0"));
                        ddldNP.DataTextField = "NP_NAME";
                        ddldNP.DataValueField = "NP_Code";
                        ddldNP.ToolTip = "Select Proceeding";
                        ddldNP.DataSource = dt;
                        ddldNP.DataBind();
                        ddldNP.SelectedIndex = 0;
                        if (dt.Rows.Count == 1)
                        {

                            BindCaseDesc();
                            if (ddldNP.SelectedItem.ToString().ToLower().Trim().Contains("criminal"))
                            {
                                PanelCriminal.Visible = true;
                            }
                            else
                            {
                                PanelCriminal.Visible = false;
                            }
                            ddldCD.Focus();
                            ddlAllegation.Items.Clear();
                            BindAllegation();
                            string NatureProceeding_Seq = ddldNP.SelectedValue.ToString();
                            string CaseDescription_Seq = ddldCD.SelectedValue.ToString();
                            BindCourtType(NatureProceeding_Seq, CaseDescription_Seq);
                        }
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
                objCaseRecordingBal = null;
            }
        }
        private void BindJurisdiction()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.EntityID = objUserLogin.EntityID;
                CRO.UserName = objUserLogin.UserName;
                // CRO.UserName = objUserLogin.EntityID;
                dt = objCaseRecordingBal.GetJurisdictionByUser(CRO, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldJurisdictionBranch.Items.Clear();
                        if (dt.Rows.Count != 1)
                        {
                            ddldJurisdictionBranch.Items.Add(new ListItem("Please Select", "0"));
                            ddldJurisdictionBranch.DataTextField = "BRNDES";
                            ddldJurisdictionBranch.DataValueField = "branch";
                            ddldJurisdictionBranch.ToolTip = "Select Jurisdiction";
                            ddldJurisdictionBranch.DataSource = dt;
                            ddldJurisdictionBranch.DataBind();
                        }
                        else
                        {
                            ddldJurisdictionBranch.DataTextField = "BRNDES";
                            ddldJurisdictionBranch.DataValueField = "branch";
                            ddldJurisdictionBranch.ToolTip = "Select Jurisdiction";
                            ddldJurisdictionBranch.DataSource = dt;
                            ddldJurisdictionBranch.DataBind();
                            ddldJurisdictionBranch.SelectedIndex = 0;
                            BindCourtName();
                            BindAdvocate();
                        }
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
                objCaseRecordingBal = null;
            }

        }
        private void BindCourtType(string NatureProceeding_Seq, string CaseDescription_Seq)
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                CRO.NatureProceedingSEQCode = NatureProceeding_Seq;
                CRO.CaseDescriptionSEQCODE = CaseDescription_Seq;
                dt = objCaseRecordingBal.GetCourtType(CRO, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldCourtType.Items.Clear();
                        ddldCourtType.DataTextField = "NAME";
                        ddldCourtType.DataValueField = "CODE";
                        if (dt.Rows.Count != 1)
                            ddldCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddldCourtType.DataSource = dt;
                        ddldCourtType.ToolTip = "Select Court Type";
                        ddldCourtType.DataBind();
                        ddldCourtType.SelectedIndex = 0;

                        if (dt.Rows.Count == 1)
                            BindCourtName();
                        else
                        {
                            ddlCourtName.Items.Clear();
                            ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        }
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
                objCaseRecordingBal = null;
            }
        }
        public void BindDropDown()
        {
            try
            {
                BindFiledBy();
                BindCompany();
                BindJurisdiction();
                BindProceeding();
                BindCaseSubType();
                BindCaseParties();
                BindCaseAgainst();
                BindCaseRisks();
                BindBenifitTypes();
                BindClassification();
                BindCaseLegalVerticles();
                FillDocType();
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

        private void FillDocType()
        {
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            CRO = new CaseRecordings();
            string Err = string.Empty;
            dt = objCaseRecordingBal.GetDocType(ref Err);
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
                objCaseRecordingBal = null;
            }
        }

        private void BindNatureOfContract()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataSet ds = new DataSet();
                ds = objCaseRecordingBal.GetNatureOfContract(ref Err, txtContractNo.Text);
                DataTable dt = ds.Tables[0];
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlNatureofContract.DataTextField = "CODE";
                        ddlNatureofContract.DataValueField = "CODE";
                        ddlNatureofContract.Items.Clear();
                        ddlNatureofContract.Items.Add(new ListItem("Please Select", "0"));
                        ddlNatureofContract.DataSource = dt;
                        ddlNatureofContract.ToolTip = "Select Product Verticle";
                        ddlNatureofContract.DataBind();
                        ddlNatureofContract.SelectedIndex = 0;
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            if (ddlNatureofContract.Items.FindByValue(ds.Tables[1].Rows[0][0].ToString()) != null)
                            {
                                ddlNatureofContract.SelectedValue = ds.Tables[1].Rows[0][0].ToString();
                            }
                        }
                    }
                    else
                    {

                        ddlNatureofContract.Items.Clear();
                        ddlNatureofContract.Items.Add(new ListItem("", "0"));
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
                objCaseRecordingBal = null;
            }
        }

        private void BindCaseProductVerticles()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataSet ds = new DataSet();
                ds = objCaseRecordingBal.GetCaseProductVerticles(ref Err, txtContractNo.Text);
                DataTable dt = ds.Tables[0];
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlProductVrtcl.DataTextField = "NAME";
                        ddlProductVrtcl.DataValueField = "CODE";
                        ddlProductVrtcl.Items.Clear();
                        if (dt.Rows.Count != 1)
                            ddlProductVrtcl.Items.Add(new ListItem("Please Select", "0"));
                        ddlProductVrtcl.DataSource = dt;
                        ddlProductVrtcl.ToolTip = "Select Product Verticle";
                        ddlProductVrtcl.DataBind();
                        ddlProductVrtcl.SelectedIndex = 0;
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            if (ddlProductVrtcl.Items.FindByValue(ds.Tables[1].Rows[0][0].ToString()) != null)
                            {
                                ddlProductVrtcl.SelectedValue = ds.Tables[1].Rows[0][0].ToString();
                            }
                        }
                    }
                    else
                    {
                        ddlProductVrtcl.Items.Clear();
                        ddlProductVrtcl.Items.Add(new ListItem("Please Select", "0"));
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
                objCaseRecordingBal = null;
            }
        }

        private void BindCaseLegalVerticles()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseLegalVerticles(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlLegalVrtcl.DataTextField = "DEPARTMENT_NAME";
                        ddlLegalVrtcl.DataValueField = "DEPARTMENT";
                        ddlLegalVrtcl.Items.Clear();
                        if (dt.Rows.Count != 1)
                            ddlLegalVrtcl.Items.Add(new ListItem("Please Select", "0"));
                        ddlLegalVrtcl.DataSource = dt;
                        ddlLegalVrtcl.ToolTip = "Select Legal Verticle";
                        ddlLegalVrtcl.DataBind();
                        ddlLegalVrtcl.SelectedIndex = 0;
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
                objCaseRecordingBal = null;
            }
        }

        private void BindCaseAgainst()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseAgainst(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ChkLstAgainst.DataTextField = "Name";
                        ChkLstAgainst.DataValueField = "CODE";
                        ChkLstAgainst.Items.Clear();
                        ChkLstAgainst.Items.Add(new ListItem("Please Select", "0"));
                        ChkLstAgainst.DataSource = dt;
                        ChkLstAgainst.ToolTip = "Select CaseAgainst";
                        ChkLstAgainst.DataBind();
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
                objCaseRecordingBal = null;
            }
        }

        private void BindClassification()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseClassification(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCaseClassification.DataTextField = "Name";
                        ddlCaseClassification.DataValueField = "CODE";
                        ddlCaseClassification.Items.Clear();

                        if (dt.Rows.Count != 1)
                            ddlCaseClassification.Items.Add(new ListItem("Please Select", "0"));

                        ddlCaseClassification.DataSource = dt;
                        ddlCaseClassification.ToolTip = "Select Benefit Type";
                        ddlCaseClassification.DataBind();
                        ddlCaseClassification.SelectedIndex = 0;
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
                objCaseRecordingBal = null;
            }
        }

        private void BindBenifitTypes()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetBenifitTypes(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlBenftType.DataTextField = "Name";
                        ddlBenftType.DataValueField = "CODE";
                        ddlBenftType.Items.Clear();
                        if (dt.Rows.Count != 1)
                            ddlBenftType.Items.Add(new ListItem("Please Select", "0"));
                        ddlBenftType.DataSource = dt;
                        ddlBenftType.ToolTip = "Select Benefit Type";
                        ddlBenftType.DataBind();
                        ddlBenftType.SelectedIndex = 0;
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
                objCaseRecordingBal = null;
            }
        }

        private void BindCaseRisks()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseRisks(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlRisk.DataTextField = "Name";
                        ddlRisk.DataValueField = "CODE";
                        ddlRisk.Items.Clear();
                        if (dt.Rows.Count != 1)
                            ddlRisk.Items.Add(new ListItem("Please Select", "0"));
                        ddlRisk.DataSource = dt;
                        ddlRisk.ToolTip = "Select Risk";
                        ddlRisk.DataBind();
                        ddlRisk.SelectedIndex = 0;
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
                objCaseRecordingBal = null;
            }
        }
        private void BindCaseParties()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseParties(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        chkCaseParies.DataTextField = "Name";
                        chkCaseParies.DataValueField = "CODE";
                        chkCaseParies.Items.Clear();
                        chkCaseParies.Items.Add(new ListItem("Please Select", "0"));
                        chkCaseParies.DataSource = dt;
                        chkCaseParies.ToolTip = "Select SubType";
                        chkCaseParies.DataBind();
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
                objCaseRecordingBal = null;
            }
        }

        private void BindCaseSubType()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objCaseRecordingBal.GetCaseSubTypes(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ckbCaseSubType.Items.Clear();
                        ckbCaseSubType.Items.Add(new ListItem("Please Select", "0"));
                        ckbCaseSubType.DataSource = dt;
                        ckbCaseSubType.DataTextField = "Name";
                        ckbCaseSubType.DataValueField = "CODE";
                        ckbCaseSubType.ToolTip = "Select SubType";
                        ckbCaseSubType.DataBind();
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
                objCaseRecordingBal = null;
            }
        }

        public void GetContract()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.ForeColor = System.Drawing.Color.Red;
                DataTable dContractDtls = new DataTable();


                if (ContractSeqNum == "" && txtContractNo.Text == "")
                {
                    btnSearch.Visible = true;
                    if (ddlCaseFiledBy.SelectedValue == "0")
                    {
                        lblmsg.Text = "Select Filed By";
                        ddlCaseFiledBy.Focus();
                        txtCustomerName.Text = "";
                        txtContractBranch.Text = "";
                        txtNPIndicator.Text = "";
                    }
                    else if (ddlForCompany.SelectedValue == "0")
                    {
                        lblmsg.Text = "Select Company";
                        ddlForCompany.Focus();
                        txtCustomerName.Text = "";
                        txtContractBranch.Text = "";
                        txtNPIndicator.Text = "";
                    }
                    else if (txtContractNo.Text == "")
                    {
                        lblmsg.Text = "Required Contract No.";
                        txtContractNo.Focus();
                        txtCustomerName.Text = "";
                        txtContractBranch.Text = "";
                        txtNPIndicator.Text = "";
                    }
                }
                else if (ContractSeqNum != "" && ContractSeqNum != null)
                {
                    btnSearch.Visible = false;
                    dContractDtls = GetCaseFiledDetails(ContractSeqNum);
                    ddlCaseFiledBy.SelectedIndex = ddlCaseFiledBy.Items.IndexOf(ddlCaseFiledBy.Items.FindByValue(dContractDtls.Rows[0]["FBy_Code"].ToString()));
                    ddlForCompany.SelectedIndex = ddlForCompany.Items.IndexOf(ddlForCompany.Items.FindByText(dContractDtls.Rows[0]["CompanyName"].ToString()));
                    ddlCaseFiledBy.Enabled = false;
                    ddlForCompany.Enabled = false;
                }
                //else
                //{
                if (txtContractNo.Text != "")
                {
                    DataTable dTable = new DataTable();
                    dTable = GetContractDetail();
                    if (IsRefContractNo == "0")
                    {
                        if (dTable.Rows.Count == 1)
                        {
                            pCustomerdtl.Visible = true;
                            pDetails.Visible = true;
                            pnlUpload.Visible = true;
                            pnlUpload.Visible = true;
                            txtCustomerName.Text = dTable.Rows[0]["NAME"].ToString();
                            ViewState["EntityType"] = dTable.Rows[0]["PRDCTY"].ToString();
                            ViewState["gu_name"] = dTable.Rows[0]["gu_name"].ToString();
                            txtContractBranch.Text = dTable.Rows[0]["BRNDES"].ToString();
                            if (txtContractBranch.Text != string.Empty)
                            {
                                ddldJurisdictionBranch.SelectedIndex = ddldJurisdictionBranch.Items.IndexOf(ddldJurisdictionBranch.Items.FindByText(txtContractBranch.Text));
                                BindAdvocate();
                            }
                            ViewState["STATUS"] = dTable.Rows[0]["STATUS"].ToString();
                            ViewState["AGE"] = dTable.Rows[0]["AGE"].ToString();
                            txtNPIndicator.Text = dTable.Rows[0]["NPA_IND"].ToString();
                            ViewState["NPA_IND"] = dTable.Rows[0]["NPA_IND"].ToString();
                            txtLoanAmount.Text = dTable.Rows[0]["FIN_AMOUNT"].ToString();
                            txtContractDate.Text = dTable.Rows[0]["HPA_DATE1"].ToString();
                            txtOutstanding.Text = dTable.Rows[0]["OUTSTAND"].ToString();
                            txtdOutstanding.Text = dTable.Rows[0]["OUTSTAND"].ToString();//Description Outstanding
                            txtMarketingExecutive.Text = dTable.Rows[0]["EMP_NAME"].ToString();
                            txtAssetDescription.Text = dTable.Rows[0]["ASSDES"].ToString();
                            txtCustomerCellNo.Text = dTable.Rows[0]["MOBILE_NO"].ToString();
                            txtCustLandLine.Text = dTable.Rows[0]["RESI_TELEPHONE"].ToString();
                            ViewState["DealerCode"] = dTable.Rows[0]["FA_Dealer"].ToString();
                            lblmsg.Text = "";
                            ddlForCompany.Enabled = false;
                            ddlCaseFiledBy.Enabled = false;
                            if (blnAdd)
                                txtContractNo.Enabled = true;
                            else
                                txtContractNo.Enabled = false;
                            rbldCaseType.Focus();
                            txtdDateOfFiling.Text = "DD/MM/YYYY";
                            BindCaseProductVerticles();
                            BindNatureOfContract();
                        }
                        else
                        {
                            lblmsg.Text = "Invalid Contract Number";
                            txtContractNo.Focus();
                            txtCustomerName.Text = "";
                            ViewState["EntityType"] = null;
                            ViewState["gu_name"] = null;
                            txtContractBranch.Text = "";
                            ViewState["STATUS"] = null;
                            ViewState["AGE"] = null;
                            txtNPIndicator.Text = "";
                            ViewState["NPA_IND"] = "";
                            txtLoanAmount.Text = "";
                            txtContractDate.Text = "";
                            txtOutstanding.Text = "";
                            txtMarketingExecutive.Text = "";
                            txtAssetDescription.Text = "";
                            txtCustomerCellNo.Text = "";
                            txtCustLandLine.Text = "";
                        }
                    }
                    else
                    {
                        if (dTable.Rows.Count == 1)
                        {
                            pCustomerdtl.Visible = true;
                            pDetails.Visible = true;
                            pnlUpload.Visible = true;
                            txtdDateOfFiling.Text = dTable.Rows[0]["f_DateOfFilling"].ToString().Split(' ')[0];
                            txtCustomerName.Text = dTable.Rows[0]["f_PartyName"].ToString();
                            ddldNP.SelectedIndex = ddldNP.Items.IndexOf(ddldNP.Items.FindByValue(dTable.Rows[0]["f_NatureOfCode"].ToString()));
                            BindCaseDesc();
                            BindCaseProductVerticles();
                            BindNatureOfContract();
                            //ddlCaseFiledBy.SelectedIndex = ddlCaseFiledBy.Items.IndexOf(ddlCaseFiledBy.Items.FindByValue(dTable.Rows[0]["FBy_Code"].ToString()));
                        }
                        else
                        {
                            lblmsg.Text = "Invalid Contract Number";
                            txtContractNo.Focus();
                            txtCustomerName.Text = "";
                            ViewState["EntityType"] = null;
                            ViewState["gu_name"] = null;
                            txtContractBranch.Text = "";
                            ViewState["STATUS"] = null;
                            ViewState["AGE"] = null;
                            txtNPIndicator.Text = "";
                            ViewState["NPA_IND"] = "";
                            txtLoanAmount.Text = "";
                            txtContractDate.Text = "";
                            txtOutstanding.Text = "";
                            txtMarketingExecutive.Text = "";
                            txtAssetDescription.Text = "";
                            txtCustomerCellNo.Text = "";
                            txtCustLandLine.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private DataTable GetCaseFiledDetails(string ContractSeqNum)
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            CRO.ContractNo = ContractSeqNum;
            DataTable dTable = new DataTable();
            try
            {
                dTable = objCaseRecordingBal.GetCaseContractFiledDTLS(CRO, ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return null;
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
                objCaseRecordingBal = null;
            }

            return dTable;
        }

        private DataTable GetCaseSubType()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objCaseRecordingBal.GetCaseSubTypes(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return null;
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
                objCaseRecordingBal = null;
            }

            return dTable;
        }
        protected void chkSelectAllAgainst_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtAgainst.Text = "";
                if (ChkbxAgainst.Checked == true)
                {
                    for (int i = 0; i < ChkLstAgainst.Items.Count; i++)
                    {
                        if (ChkLstAgainst.Items[i].Selected == false)
                        {
                            ChkLstAgainst.Items[i].Selected = true;
                        }
                        if (string.IsNullOrEmpty(txtAgainst.Text.Trim()))
                        {
                            txtAgainst.Text = ChkLstAgainst.Items[i].Text;
                        }
                        else
                        {
                            txtAgainst.Text = txtAgainst.Text + " , " + ChkLstAgainst.Items[i].Text;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < ChkLstAgainst.Items.Count; i++)
                    {
                        if (ChkLstAgainst.Items[i].Selected == true)
                        {
                            ChkLstAgainst.Items[i].Selected = false;
                        }
                    }
                }
                txtAgainst.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void chkSelectAllParties_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtCaseParties.Text = "";
                if (chkbCasePartiesAll.Checked == true)
                {
                    for (int i = 0; i < chkCaseParies.Items.Count; i++)
                    {
                        if (chkCaseParies.Items[i].Selected == false)
                        {
                            chkCaseParies.Items[i].Selected = true;
                        }
                        if (string.IsNullOrEmpty(txtCaseParties.Text.Trim()))
                        {
                            txtCaseParties.Text = chkCaseParies.Items[i].Text;
                        }
                        else
                        {
                            txtCaseParties.Text = txtCaseParties.Text + " , " + chkCaseParies.Items[i].Text;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < chkCaseParies.Items.Count; i++)
                    {
                        if (chkCaseParies.Items[i].Selected == true)
                        {
                            chkCaseParies.Items[i].Selected = false;
                        }
                    }
                }
                txtCaseParties.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtCaseSubType.Text = "";
                if (chkSelectAll.Checked == true)
                {
                    for (int i = 0; i < ckbCaseSubType.Items.Count; i++)
                    {
                        if (ckbCaseSubType.Items[i].Selected == false)
                        {
                            ckbCaseSubType.Items[i].Selected = true;
                        }
                        if (string.IsNullOrEmpty(txtCaseSubType.Text.Trim()))
                        {
                            txtCaseSubType.Text = ckbCaseSubType.Items[i].Text;
                        }
                        else
                        {
                            txtCaseSubType.Text = txtCaseSubType.Text + " , " + ckbCaseSubType.Items[i].Text;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < ckbCaseSubType.Items.Count; i++)
                    {
                        if (ckbCaseSubType.Items[i].Selected == true)
                        {
                            ckbCaseSubType.Items[i].Selected = false;
                        }
                    }
                }
                txtCaseSubType.Focus();
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        private DataTable GetContractDetail()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            CRO.ContractNo = txtContractNo.Text;
            DataTable dTable = new DataTable();
            try
            {

                dTable = objCaseRecordingBal.GetCaseDetailsByContractNo(CRO, ref Err);
                IsRefContractNo = CRO.IsRefContractNo;
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return null;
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
                objCaseRecordingBal = null;
            }

            return dTable;
        }
        private void BindCaseDesc()
        {
            objCommon = new Common();
            try
            {
                if (ddldNP.SelectedValue != "0")
                {
                    string Err = string.Empty;
                    objCaseRecordingBal = new CaseRecordingBal();
                    CRO = new CaseRecordings();
                    // CRO.NatureProceedingSEQCode = Convert.ToString(objCommon.GetSEQCode(ddldNP.SelectedValue.ToString(),ref Err));
                    CRO.NatureProceedingSEQCode = ddldNP.SelectedValue.ToString();
                    DataTable dTable = objCaseRecordingBal.GetCaseDescriptionByNPCode(CRO, ref Err);
                    if (Err == "")
                    {
                        if (dTable.Rows.Count > 0)
                        {
                            ddldCD.DataTextField = "CD_NAME";
                            ddldCD.DataValueField = "CD_CODE";
                            ddldCD.Items.Clear();

                            if (dTable.Rows.Count != 1)
                                ddldCD.Items.Add(new ListItem("Please Select", "0"));
                            ddldCD.DataSource = dTable;
                            ddldCD.ToolTip = "Select Case Description";
                            ddldCD.DataBind();
                            ddldCD.SelectedIndex = 0;

                            if (dTable.Rows.Count == 1)
                            {
                                ddlAllegation.Items.Clear();
                                BindAllegation();
                                string NatureProceeding_Seq = ddldNP.SelectedValue.ToString();
                                string CaseDescription_Seq = ddldCD.SelectedValue.ToString();
                                BindCourtType(NatureProceeding_Seq, CaseDescription_Seq);
                            }
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return;
                    }
                }
                else
                {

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
                objCaseRecordingBal = null;
            }
        }
        #region Commented ####
        //private void BindCaseStage()
        //{
        //    string Err = string.Empty;
        //    objCommon = new Common();
        //    objCaseRecordingBal = new CaseRecordingBal();
        //    CRO = new CaseRecordings();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //       // CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
        //        CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
        //        if (ddldCD.SelectedValue != "")
        //        {
        //            //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
        //            CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
        //            dt = objCaseRecordingBal.GetCaseStagedByCode(CRO, ref Err);
        //            if (Err == "")
        //            {
        //                if (dt.Rows.Count > 0)
        //                {
        //                    ddldCaseStage.DataTextField = "NAME";
        //                    ddldCaseStage.DataValueField = "CODE";
        //                    ddldCaseStage.ToolTip = "Select Case Stages";
        //                    ddldCaseStage.Items.Clear();
        //                    ddldCaseStage.Items.Add(new ListItem("Please select", "0"));
        //                    ddldCaseStage.DataSource = dt;
        //                    ddldCaseStage.DataBind();
        //                }

        //            }
        //            else
        //            {
        //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //       // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //    finally
        //    {
        //        objCaseRecordingBal = null;
        //    }
        //}

        //private void BindAllegation()
        //{
        //    string Err = string.Empty;
        //    objCommon = new Common();
        //    objCaseRecordingBal = new CaseRecordingBal();
        //    CRO = new CaseRecordings();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        //CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
        //        CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
        //        if (ddldCD.SelectedValue != "")
        //        {
        //            //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
        //            CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
        //            dt = objCaseRecordingBal.GetAllegationByCode(CRO, ref Err);

        //            if (Err == "")
        //            {
        //                cbldAllegation.DataTextField = "NAME";
        //                cbldAllegation.DataValueField = "CODE";
        //                cbldAllegation.DataSource = dt;

        //                cbldAllegation.ToolTip = "Select Alligation";
        //                cbldAllegation.DataBind();


        //                cbAll.DataTextField = "NAME";
        //                cbAll.DataValueField = "CODE";
        //                cbAll.DataSource = dt;
        //                cbAll.DataBind();
        //            }
        //            else
        //            {
        //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //    finally
        //    {
        //        objCaseRecordingBal = null;
        //    }

        //}
        #endregion

        private void BindAllegation()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            try
            {
                //CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
                CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
                if (ddldCD.SelectedValue != "")
                {
                    //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
                    CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                    dt = objCaseRecordingBal.GetAllegationByCode(CRO, ref Err);

                    if (Err == "")
                    {
                        if (dt.Rows.Count > 0)
                        {
                            ddlAllegation.DataTextField = "NAME";
                            ddlAllegation.DataValueField = "CODE";
                            ddlAllegation.Items.Clear();
                            if (dt.Rows.Count != 1)
                                ddlAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegation.DataSource = dt;
                            ddlAllegation.ToolTip = "Select Allegation";
                            ddlAllegation.DataBind();
                            ddlAllegation.SelectedIndex = 0;

                            ddlAllegationEdit.DataTextField = "NAME";
                            ddlAllegationEdit.DataValueField = "CODE";
                            ddlAllegationEdit.Items.Clear();
                            if (dt.Rows.Count != 1)
                                ddlAllegationEdit.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegationEdit.DataSource = dt;
                            ddlAllegationEdit.ToolTip = "Select Allegation";
                            ddlAllegationEdit.DataBind();
                            ddlAllegationEdit.SelectedIndex = 0;

                            if (dt.Rows.Count == 1)
                            {
                                ddlSubAllegation.ClearSelection();
                                BindSubAllegation();
                            }
                        }
                        else
                        {
                            ddlAllegation.Items.Clear();
                            ddlAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegationEdit.Items.Clear();
                            ddlAllegationEdit.Items.Add(new ListItem("Please Select", "0"));
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    }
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
                objCaseRecordingBal = null;
            }
        }
        private void BindSubAllegation()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            DataTable dtIsMandate = new DataTable();

            try
            {
                //CRO.AllegationSeq = ddlAllegation.SelectedValue;
                if (ddlAllegation.SelectedValue != "")
                {
                    CRO.AllegationSeq = ddlAllegation.SelectedValue;
                    dt = objCaseRecordingBal.GetSubAllegation(CRO, ref Err);
                    dtIsMandate = objCaseRecordingBal.CheckSubAllegation_Mandate(CRO.AllegationSeq, ref Err);

                    if (string.IsNullOrEmpty(Err))
                    {
                        //if (dtIsMandate.Rows.Count > 0) //making sub alligation non mandatory
                        //{
                        //    if (Convert.ToBoolean(dtIsMandate.Rows[0]["IsMandate"]))  
                        //        mandateSubAllegation.Visible = true;
                        //    else
                        //        mandateSubAllegation.Visible = false;
                        //}
                        if (dt.Rows.Count > 0)
                        {
                            //trSubAllegation.Visible = true;
                            ddlSubAllegation.DataTextField = "NAME";
                            ddlSubAllegation.DataValueField = "CODE";
                            ddlSubAllegation.Items.Clear();
                            if (dt.Rows.Count != 1)
                                ddlSubAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlSubAllegation.DataSource = dt;
                            ddlSubAllegation.ToolTip = "Select Sub Allegation";
                            ddlSubAllegation.DataBind();
                            ddlSubAllegation.SelectedIndex = 0;

                            //cbAll.DataTextField = "NAME";
                            //cbAll.DataValueField = "CODE";
                            //cbAll.DataSource = dt;
                            //cbAll.DataBind();
                        }
                        else
                        {
                            //trSubAllegation.Visible = false;
                            ddlSubAllegation.Items.Clear();
                            ddlSubAllegation.Items.Add(new ListItem("Please Select", "0"));
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    }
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
                objCaseRecordingBal = null;
            }
        }
        private void BindCourtName()
        {
            txtdAddress.Text = "";
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            try
            {
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err);
                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.JurisdicationCode = ddldJurisdictionBranch.SelectedValue.ToString();
                dt = objCaseRecordingBal.GetCourtName(CRO, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.DataTextField = "NAME";
                        ddlCourtName.DataValueField = "CODE";
                        ddlCourtName.ToolTip = "Select Court Name";
                        if (dt.Rows.Count != 1)
                            ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.DataSource = dt;
                        ddlCourtName.DataBind();
                        ddlCourtName.SelectedIndex = 0;

                        if (dt.Rows.Count == 1)
                        {
                            txtdAddress.Enabled = true;
                            GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
                        }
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
        private void BindMasterTable(DataTable dtMaster, DataTable dTable)
        {
            try
            {
                DataRow dr = null;
                DataRow[] drAllExists = null;
                DataRow[] drSubAllExists = null;
                DataRow[] drAllExists_Added = null;
                DataRow[] drSubAllExists_Added = null;

                if (string.IsNullOrEmpty(ddlSubAllegation.SelectedItem.Text.Trim()))
                { }
                else
                {
                    drAllExists = dtMaster.Select("Allegation LIKE '%" + ddlAllegation.SelectedItem.Text.Trim() + "%'");
                    drSubAllExists = dtMaster.Select("SubAllegation LIKE '%" + ddlSubAllegation.SelectedItem.Text.Trim() + "%'");
                }

                if (string.IsNullOrEmpty(ddlSubAllegation.SelectedItem.Text.Trim()))
                { }
                else
                {
                    drAllExists_Added = dTable.Select("Allegation LIKE '%" + ddlAllegation.SelectedItem.Text.Trim() + "%'");
                    drSubAllExists_Added = dTable.Select("SubAllegation LIKE '%" + ddlSubAllegation.SelectedItem.Text.Trim() + "%'");
                }

                //string lblAllegation = Convert.ToString(drAllExists);
                //string lblSubAllegation = Convert.ToString(drSubAllExists);

                //if ((DataTable)ViewState["MaserTable"] != null)
                //{
                //    //GridViewRow row = (GridViewRow)((Label)).NamingContainer;
                //    //int RowId = row.RowIndex;
                //    lblAllegation = ((Label)gvAdd.FindControl("lblAllegation")).Text;
                //    lblSubAllegation = ((Label)gvAdd.FindControl("lblSubAllegation")).Text;
                //}

                if (drAllExists.Length > 0 && drSubAllExists.Length > 0)
                {
                    lblAllegationExists.Text = "Allegation entry already added";
                    lblAllegationExists.Visible = true;
                    // lblmsg.Text = "Allegation Entry already added";

                }
                else if (drAllExists_Added.Length > 0 && drSubAllExists_Added.Length > 0)
                {
                    lblAllegationExists.Text = "Allegation entry already exist";
                    lblAllegationExists.Visible = true;
                    //  lblmsg.Text = "Allegation Entry already exist";

                }
                else
                {
                    dr = dtMaster.NewRow();
                    dr[2] = ddlAllegation.SelectedItem.Text.Trim();
                    //dr[3] = ddlSubAllegation.SelectedItem.Text.Trim();
                    dr[4] = ddlAllegation.SelectedValue.Trim();
                    //dr[5] = ddlSubAllegation.SelectedValue.Trim();
                    //if (mandateSubAllegation.Visible == true) //making suballigation non mandatory
                    //{
                    //    if (ddlSubAllegation.SelectedValue == "0")
                    //    {
                    //        dtMaster = null;
                    //    }
                    //    else
                    //    {
                    //        dr[3] = ddlSubAllegation.SelectedItem.Text.Trim();
                    //        dr[5] = ddlSubAllegation.SelectedValue.Trim();
                    //    }
                    //}
                    //else
                    //{
                    if (ddlSubAllegation.SelectedValue == "0")
                    {
                        dr[3] = "N/A";
                        dr[5] = "N/A";
                    }
                    else
                    {
                        dr[3] = ddlSubAllegation.SelectedItem.Text.Trim();
                        dr[5] = ddlSubAllegation.SelectedValue.Trim();
                    }
                    //}
                    dtMaster.Rows.Add(dr);
                    ViewState["MaserTable"] = dtMaster;

                    gvAdd.DataSource = dtMaster;
                    gvAdd.DataBind();
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected DataTable RemoveMaster(DataTable dtMaster, string Allegation, string SubAllegation)
        {
            try
            {
                DataRow[] dr = null;

                dr = dtMaster.Select("Allegation='" + Allegation + "' AND SubAllegation='" + SubAllegation + "'");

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
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Attributes.Add("onClick", "return Confirm();");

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
        public bool Valid()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.ForeColor = System.Drawing.Color.Red;
                bool Res = true;

                DateTime filingDate = DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(txtWinningProb.Text))
                {
                    if (Convert.ToInt32(txtWinningProb.Text) > 100)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Winning Probability Cannot be greater than 100%";
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    }
                }
                //if (Convert.ToDecimal(txtdOutstanding.Text) < 0) making outstanding amount non mandatory
                //{
                //    Res = false;
                //    lblmsg.Text = "Outstanding Amount Should be positive.";
                //}

                // else if ((txtCaseTransactionDate.Text == "") || (txtCaseTransactionDate.Text == "DD/MM/YYYY"))
                //{
                //    Res = false;
                //    lblmsg.Text = "Please enter transaction Date.";
                //}
                //else if (ddlCaseFiledBy.SelectedValue == "0")
                if (ddlLegalVrtcl.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please Select Legal Vertical.";
                    return false;
                }
                else
                if (string.IsNullOrEmpty(txtdCourtCaseNo.Text))
                {
                    Res = false;
                    lblmsg.Text = "Please Enter Court Case Number";
                    return false;
                }
                else
                if (string.IsNullOrEmpty(txtCaseDesc.Text))
                {
                    Res = false;
                    lblmsg.Text = "Please Enter Case Story Description.";
                    return false;
                }
                else
                if (ddlCaseFiledBy.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Filed By.";
                    return false;
                }
                else if (ddlForCompany.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select company.";
                    return false;
                }
                else if (txtContractNo.Text == "")
                {
                    Res = false;
                    lblmsg.Text = "Please enter Contract No..";
                    return false;
                }
                else if (txtCaseDesc.Text.Trim() == string.Empty)
                {
                    Res = false;
                    lblmsg.Text = "Please enter Case Story Description..";
                    return false;
                }
                else if (ddldJurisdictionBranch.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Jurisdiction Branch.";
                }
                else if (ddldAssignAdvocate.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select assign Advocate.";
                    return false;
                }
                else if (ddldCourtType.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select court type.";
                    return false;
                }
                else if ((txtdDateOfFiling.Text == "") || (txtdDateOfFiling.Text == "DD/MM/YYYY"))
                {
                    Res = false;
                    lblmsg.Text = "Please enter Date of Filling.";
                    return false;
                }
                else if (filingDate > DateTime.Today)
                {
                    Res = false;
                    lblmsg.Text = "Date of Filing cannot be a future date.";
                    return false;
                }
                else if (ddldNP.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Nature of Proceeding.";
                    return false;
                }
                else if (ddldNP.SelectedValue == "NTP7" && txtAwardStatus.Text == string.Empty)
                {
                    Res = false;
                    lblmsg.Text = "Kindly Update Award Status and Award date from arbitation MIS Upload";
                    return false;
                }
                else if (ddldNP.SelectedValue == "NTP7" && (DateTime.ParseExact(txtAwardDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture) > DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                {
                    Res = false;
                    lblmsg.Text = "Date of filing should be grater than award date";
                    return false;
                }
                else if (ddldCD.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Description.";
                    return false;
                }
                else if (ddlCourtName.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Court Name.";
                    return false;
                }
                else if (txtEntityID.Text == "")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Owner.";
                }

                if (!string.IsNullOrEmpty(txtEntityID.Text))
                {
                    if ((txtEntityID.Text).IndexOf("(") == -1 || (txtEntityID.Text).IndexOf(")") == -1)
                    {
                        Res = false;
                        lblmsg.Text = "Please Enter Valid Case Owner.";
                    }
                }
                if (ddldNP.SelectedValue == "NTP7" && txtAwardDate.Text.Trim() != string.Empty)
                {
                    DateTime dtDateOfFiling = DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime dtAwardDate = DateTime.ParseExact(txtAwardDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (dtDateOfFiling < dtAwardDate)
                    {
                        Res = false;
                        lblmsg.Text = "Date of filing should be greater than Award date.";
                    }
                }

                if (gvAdd.Rows.Count == 0 && hdnAction.Value == "Add")
                {
                    Res = false;
                    lblmsg.Text = "Please Add Allegation.";
                }
                return Res;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }
        public bool isNumeric(string val, System.Globalization.NumberStyles NumberStyle)
        {
            try
            {
                Double result;
                return Double.TryParse(val, NumberStyle,
                    System.Globalization.CultureInfo.CurrentCulture, out result);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

        }
        public int Insert(DataSet dsAllegationDtl, DataTable dt_Trans, DataTable dt_Amt)//DataTable dt_Allegation, DataTable dt_SubAllegation
        {
            int intRes = 0;
            string[] strRes = new string[2];
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable2 = new DataTable();
            try
            {
                string f_date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                CRO.DateFiling = Convert.ToDateTime(txtdDateOfFiling.Text.Trim());

                CRO.ID = Convert.ToInt32("1");
                CRO.strAction = ViewState["click"].ToString();

                dtable2 = objCaseRecordingBal.GetDayValidity(CRO, ref Err);
                if (Err == "")
                {
                    if (dtable2.Rows[0][0].ToString() == "True")
                    {
                        CRO.ContractNo = txtContractNo.Text.Trim();
                        DataTable dtable1 = new DataTable();
                        dtable1 = objCaseRecordingBal.GetCaseDetailsByContractNo(CRO, ref Err);
                        if (Err == "")
                        {
                            if (dtable1.Rows.Count == 1)
                            {
                                if (CRO.IsRefContractNo == "0")
                                {
                                    CRO.ContractDt = Convert.ToDateTime(dtable1.Rows[0]["HPA_DATE"].ToString());
                                }


                                string Cd_Date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());

                                if (CRO.ContractDt <= Convert.ToDateTime(Cd_Date))
                                {
                                    CRO = (CaseRecordings)SetInsertValue(CRO, dtable1);
                                    if (CRO.strAction == "Edit")
                                        CRO.CaseTransactionSEQ = ViewState["CaseTransactionSEQ"].ToString();

                                    if (dsAllegationDtl != null && dsAllegationDtl.Tables.Count > 0)
                                        strRes = objCaseRecordingBal.SaveCaseRecording(CRO, dsAllegationDtl.Tables[0], dsAllegationDtl.Tables[1], dt_Trans, dt_Amt, ref Err);//dt_Allegation, dt_SubAllegation
                                    //else
                                    //    strRes = objCaseRecordingBal.SaveCaseRecording(CRO, dsAllegationDtl.Tables[0], null, dt_Trans, dt_Amt, ref Err);
                                    if (Err == "")
                                    {
                                        intRes = Convert.ToInt32(strRes[0]);
                                        ViewState["CaseTransactionSEQ"] = strRes[0].ToString();
                                    }
                                    else
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Date of Filing Should be greater than Contract Date";
                                }
                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                            return 0;
                        }
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return 0;
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return intRes;
        }
        public Object SetInsertValue(CaseRecordings CRO, DataTable dtable1)
        {
            string XmlDocType = "<root>";
            DataTable dt = new DataTable();
            objCommon = new Common();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.ABR = "CST";
                CRO.SEQ = Convert.ToInt32("0");
                CRO.CaseTransactionSEQ = "CST" + Convert.ToString(CRO.SEQ);
                if (CRO.IsRefContractNo == "0")
                {
                    CRO.CustLandLine = dtable1.Rows[0]["RESI_TELEPHONE"].ToString().Trim();
                    CRO.CustMobile = dtable1.Rows[0]["MOBILE_NO"].ToString().Trim();
                    CRO.CustAddress = dtable1.Rows[0]["PLACE"].ToString() + "," + dtable1.Rows[0]["ROAD_NAME"].ToString() + "," + dtable1.Rows[0]["LANDMARK"].ToString() + "," + dtable1.Rows[0]["POSTOFFICE"].ToString();
                    CRO.CustCityCode = "";//dtable1.Rows[0]["CustTalukCode"].ToString();
                    CRO.CustTalukaCode = dtable1.Rows[0]["TALUK"].ToString().Trim();
                    CRO.CustTalukaDesc = dtable1.Rows[0]["CITY_VILLAGE"].ToString().Trim();
                    CRO.CustCityDesc = dtable1.Rows[0]["CITY_VILLAGE"].ToString().Trim();
                    CRO.CustBranchCode = dtable1.Rows[0]["BRANCH"].ToString().Trim();
                    CRO.CustBranchDesc = dtable1.Rows[0]["BRNDES"].ToString().Trim();
                    CRO.CustRegionCode = dtable1.Rows[0]["REGION"].ToString().Trim();
                    CRO.CustRegionDesc = dtable1.Rows[0]["RGNDES"].ToString().Trim();
                    CRO.CustStateCode = dtable1.Rows[0]["STATE"].ToString().Trim();
                    CRO.CustStateDesc = dtable1.Rows[0]["STATE_DES"].ToString().Trim();
                    CRO.CustZoneCode = dtable1.Rows[0]["ZONE"].ToString().Trim();
                    CRO.CustZoneDesc = dtable1.Rows[0]["ZONE_DES"].ToString().Trim();
                    CRO.MarketingExecutiveCode = dtable1.Rows[0]["MKTG_EXEC"].ToString().Trim();
                    CRO.MarketingExecutiveDesc = dtable1.Rows[0]["EMP_NAME"].ToString().Trim();
                    CRO.ManufacturerCode = dtable1.Rows[0]["MANUFACTUR"].ToString().Trim();
                    CRO.ManufacturerDesc = dtable1.Rows[0]["MANUDES"].ToString().Trim();
                    CRO.SectorOfLoan = dtable1.Rows[0]["SECTOR"].ToString().Trim();
                    CRO.BranchIRR = Convert.ToSingle(dtable1.Rows[0]["BRAN_IRR"].ToString());
                    CRO.CompanyIRR = Convert.ToSingle(dtable1.Rows[0]["COMP_IRR"].ToString());
                    CRO.MovingLoanOutstandingAmt = Convert.ToSingle("0.0");
                    CRO.InstallmentsNo = Convert.ToSingle(dtable1.Rows[0]["NOOFINSTL"].ToString());
                    CRO.FirstAging = Convert.ToInt32(dtable1.Rows[0]["AGE"].ToString());
                    CRO.MovingAging = Convert.ToInt32("0");
                    CRO.FirstNPA = Convert.ToChar(dtable1.Rows[0]["NPA_IND"].ToString());
                    CRO.LoanInvoiceValue = Convert.ToSingle(dtable1.Rows[0]["INV_VALUE"].ToString().Trim());
                    CRO.LoanFinanceAmt = Convert.ToSingle(dtable1.Rows[0]["FIN_AMOUNT"].ToString().Trim());
                    CRO.LoanFinanceCharge = Convert.ToSingle(dtable1.Rows[0]["FIN_CHARGE"].ToString().Trim());
                    CRO.ReFinanceIndecator = Convert.ToChar(dtable1.Rows[0]["REFINANCE"].ToString().Trim());
                    CRO.Asset_Sector_Desc = dtable1.Rows[0]["ASSDES"].ToString().Trim();
                    CRO.LoanTenure = Convert.ToSingle(dtable1.Rows[0]["TENURE"].ToString().Trim());
                    CRO.Asset_Sector_Code = dtable1.Rows[0]["ASSET_CD"].ToString().Trim();
                    CRO.AssetCode = dtable1.Rows[0]["ASSET_CD"].ToString().Trim();
                    CRO.AssetDesc = dtable1.Rows[0]["ASSDES"].ToString().Trim();
                }
                else
                {
                    CRO.CustLandLine = "";
                    CRO.CustMobile = "";
                    CRO.CustAddress = "";
                    CRO.CustCityCode = "";//dtable1.Rows[0]["CustTalukCode"].ToString();
                    CRO.CustTalukaCode = "";
                    CRO.CustTalukaDesc = "";
                    CRO.CustCityDesc = "";
                    CRO.CustBranchCode = "";
                    CRO.CustBranchDesc = "";
                    CRO.CustRegionCode = "";
                    CRO.CustRegionDesc = "";
                    CRO.CustStateCode = "";
                    CRO.CustStateDesc = "";
                    CRO.CustZoneCode = "";
                    CRO.CustZoneDesc = "";
                    CRO.MarketingExecutiveCode = "";
                    CRO.MarketingExecutiveDesc = "";
                    CRO.ManufacturerCode = "";
                    CRO.ManufacturerDesc = "";
                    CRO.SectorOfLoan = "";
                    CRO.BranchIRR = 0;
                    CRO.CompanyIRR = 0;
                    CRO.MovingLoanOutstandingAmt = Convert.ToSingle("0.0");
                    CRO.InstallmentsNo = 0;
                    CRO.FirstAging = 0;
                    CRO.MovingAging = Convert.ToInt32("0");
                    CRO.FirstNPA = '0';
                    CRO.LoanInvoiceValue = 0;
                    CRO.LoanFinanceAmt = Convert.ToSingle(0);
                    CRO.LoanFinanceCharge = Convert.ToSingle(0);
                    CRO.ReFinanceIndecator = Convert.ToChar("0");
                    CRO.Asset_Sector_Desc = "";
                    CRO.LoanTenure = Convert.ToSingle(0);
                    CRO.Asset_Sector_Code = "";
                    CRO.AssetCode = "";
                    CRO.AssetDesc = "";
                }
                CRO.DealerCode = "";// dtable1.Rows[0]["DealerCode"].ToString();
                CRO.DealerName = "";// dtable1.Rows[0]["DealerName"].ToString(); 
                CRO.Address = txtdAddress.Text.Trim();
                //CRO.AdvocateID =Convert.ToInt32(objCommon.GetID(ddldAssignAdvocate.SelectedValue.Trim(),ref Err));
                //CRO.AdvocateSEQCode = objCommon.GetSEQCode(ddldAssignAdvocate.SelectedValue.Trim(), ref Err);
                CRO.AdvocateSEQCode = ddldAssignAdvocate.SelectedValue;
                //CRO.AdvocateCode = objCommon.GetCODE(ddldAssignAdvocate.SelectedValue.Trim(), ref Err);
                CRO.AdvocateName = Convert.ToString(ddldAssignAdvocate.SelectedItem.Text.Trim());
                CRO.Aging = Convert.ToString(ViewState["AGE"]).Trim();
                //CRO.CaseDescriptionID = Convert.ToInt32(objCommon.GetID(ddldCD.SelectedValue.Trim(), ref Err));
                //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode((ddldCD.SelectedValue).Trim(), ref Err);
                CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                //  CRO.CaseDescriptionCode = objCommon.GetCODE((ddldCD.SelectedValue).Trim(),ref Err);
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                //CRO.CaseStageID = Convert.ToInt32(objCommon.GetID(ddldCaseStage.SelectedValue.Trim(), ref Err));
                //CRO.CaseStageCode = objCommon.GetCODE(ddldCaseStage.SelectedValue.Trim(), ref Err);
                //CRO.CaseStageSEQCode = objCommon.GetSEQCode(ddldCaseStage.SelectedValue.Trim(), ref Err);
                //####CRO.CaseStageSEQCode = ddldCaseStage.SelectedValue;
                //####CRO.CaseStageName = Convert.ToString(ddldCaseStage.SelectedItem.Text.Trim());
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                CRO.CoApplicantName = "";
                CRO.CollectAmtPostNotice = "";
                CRO.CollectAmtPreNotice = "";
                CRO.CaseSysType = Convert.ToChar(rbldCaseType.SelectedItem.Value);
                //CRO.FirstLoanOutstandingAmt = Convert.ToSingle(txtOutstanding.Text.Trim());
                CRO.FirstLoanOutstandingAmt = Convert.ToSingle(txtdOutstanding.Text.Trim());
                // CRO.CompanyID = Convert.ToInt32(objCommon.GetID(ddlForCompany.SelectedValue.Trim(), ref Err));
                //CRO.CompanyCode = objCommon.GetCODE(ddlForCompany.SelectedValue.Trim(), ref Err);
                CRO.CompanyCode = ddlForCompany.SelectedValue;
                CRO.CompanyName = Convert.ToString(ddlForCompany.SelectedItem.Text.Trim());
                CRO.ContractBranch = txtContractBranch.Text;
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.ContractStatus = Convert.ToString(ViewState["STATUS"]).Trim();
                //CRO.CourtTypeID = objCommon.GetID(ddldCourtType.SelectedValue.Trim(), ref Err);
                //CRO.CourtTypeCode = objCommon.GetCODE(ddldCourtType.SelectedValue.Trim(), ref Err);
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue.Trim(), ref Err);
                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.CourtTypeName = Convert.ToString(ddldCourtType.SelectedItem.Text.Trim());
                CRO.CustName = txtCustomerName.Text.Trim();
                string s_Date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());

                CRO.DateFiling = DateTime.ParseExact(s_Date, "dd/MM/yyyy", null);

                CRO.EntityType = objUserLogin.EntityType;
                //CRO.FiledByID = Convert.ToInt32(objCommon.GetID(ddlCaseFiledBy.SelectedValue.Trim(), ref Err));
                //CRO.FBy_Code = objCommon.GetCODE(ddlCaseFiledBy.SelectedValue.Trim(), ref Err);
                CRO.FBy_Code = ddlCaseFiledBy.SelectedValue;
                CRO.FiledByName = Convert.ToString(ddlCaseFiledBy.SelectedItem.Text.Trim());
                CRO.GurantorName = Convert.ToString(ViewState["gu_name"]).Trim();
                //CRO.JurisdictionID = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationName = Convert.ToString(ddldJurisdictionBranch.SelectedItem.Text.Trim());
                CRO.LegalAmount = Convert.ToDecimal(txtdClaimAmount.Text.Trim());
                CRO.Location = "";//((TextBox)ContentPlaceHolder1.FindControl("txtLocation")).Text;
                CRO.NatureOfContract = Convert.ToString(ViewState["NPA_IND"]);
                CRO.NPAIndicator = txtNPIndicator.Text.Trim();
                //CRO.ProceedingID = objCommon.GetID(ddldNP.SelectedValue ,ref Err);
                //CRO.ProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingSEQCode = ddldNP.SelectedValue;
                //CRO.ProceedingCode = objCommon.GetCODE(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingName = Convert.ToString(ddldNP.SelectedItem.Text.Trim());
                // CRO.CourtID = objCommon.GetID(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtCode = objCommon.GetCODE(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtSEQCODE = objCommon.GetSEQCode(ddlCourtName.SelectedValue, ref Err);
                if (ddlCourtName.SelectedValue == "0")
                {
                    CRO.CourtSEQCODE = string.Empty;
                    CRO.CourtName = string.Empty;
                }
                else
                {
                    CRO.CourtSEQCODE = ddlCourtName.SelectedValue;
                    CRO.CourtName = Convert.ToString(ddlCourtName.SelectedItem.Text.Trim());
                }
                // string c_Date = convertTo_MMDDYYYY(DateTime.Now.ToString());
                CRO.CaseTranDate = DateTime.Now; // DateTime.ParseExact(c_Date, "dd/MM/yyyy", null);
                CRO.ContractNo = txtContractNo.Text;
                // GetCaseNo();
                CRO.CaseNo = Convert.ToString(ViewState["CaseNo"]);
                CRO.SessionID = Convert.ToInt64(objUserLogin.SessionID);
                CRO.FormCode = objUserLogin.FormIDCode;
                CRO.CreatedBy = objUserLogin.UserName;
                CRO.CreatedByUName = objUserLogin.EntityName;
                CRO.CreatedIP = objUserLogin.LoginIP;
                CRO.CourtCaseNo = txtdCourtCaseNo.Text.Trim();
                CRO.CreatedID = objUserLogin.EntityID;
                CRO.CreatedType = objUserLogin.EntityType;
                CRO.DealerCode = Convert.ToString(ViewState["DealerCode"]);
                objCaseRecordingBal = new CaseRecordingBal();

                CRO.CaseTitle = txtCaseTitle.Text.Trim();
                if (ddlBenftType.SelectedValue == "0")
                {
                    CRO.BenefitTypeCode = string.Empty;
                    CRO.BenefitTypeName = string.Empty;
                }
                else
                {
                    CRO.BenefitTypeCode = ddlBenftType.SelectedValue;
                    CRO.BenefitTypeName = Convert.ToString(ddlBenftType.SelectedItem.Text.Trim());
                }
                CRO.BenefitRemarks = txtBenftRemarks.Text.Trim();
                CRO.ImpactAnalysis = txtImpctAnlys.Text.Trim();
                CRO.ImpactValue = Convert.ToDecimal(txtImpctVal.Text != string.Empty ? Convert.ToSingle(txtImpctVal.Text) : 0);

                CRO.CaseDescription = txtCaseDesc.Text.Trim();
                CRO.ProvisioningAmount = Convert.ToDecimal(txtPrvsnAmount.Text.Trim() != string.Empty ? Convert.ToSingle(txtPrvsnAmount.Text.Trim()) : 0);
                CRO.ProvisioningReasoning = txtPrvsnReasn.Text.Trim();
                CRO.PlaceofFiling = txtPlceOfFiling.Text.Trim();
                CRO.CNRNumber = txtCNRNo.Text.Trim();

                if (ddlRisk.SelectedValue == "0")
                {
                    CRO.RiskType_Code = string.Empty;
                    CRO.RiskType_Name = string.Empty;
                }
                else
                {
                    CRO.RiskType_Code = ddlRisk.SelectedValue;
                    CRO.RiskType_Name = Convert.ToString(ddlRisk.SelectedItem.Text.Trim());
                }
                if (ddlCaseClassification.SelectedValue == "0")
                {
                    CRO.ClassificationCode = string.Empty;
                    CRO.ClassificationName = string.Empty;
                }
                else
                {
                    CRO.ClassificationCode = ddlCaseClassification.SelectedValue;
                    CRO.ClassificationName = Convert.ToString(ddlCaseClassification.SelectedItem.Text.Trim());
                }
                CRO.WinningProbability = txtWinningProb.Text.Trim();
                if (txtDtOfCmplnt.Text != "DD/MM/YYYY")
                {
                    string DateOfFIR = convertTo_MMDDYYYY(txtDtOfCmplnt.Text);

                    CRO.DateOfFIR = DateTime.ParseExact(DateOfFIR, "dd/MM/yyyy", null);
                }
                if (txtLDtHring.Text != "DD/MM/YYYY")
                {
                    string LstDateOfHearing = convertTo_MMDDYYYY(txtLDtHring.Text.Trim());
                    CRO.LstDateOfHearing = DateTime.ParseExact(LstDateOfHearing, "dd/MM/yyyy", null);
                }
                if (txtNtceRcptDt.Text != "DD/MM/YYYY")
                {
                    string filing_Date = convertTo_MMDDYYYY(txtNtceRcptDt.Text.Trim());
                    CRO.NoticeReceipt = DateTime.ParseExact(filing_Date, "dd/MM/yyyy", null);
                }
                if (ddlProductVrtcl.SelectedValue == "0")
                {
                    CRO.ProdVerticle = string.Empty;
                }
                else
                {
                    CRO.ProdVerticle = ddlProductVrtcl.SelectedItem.Text.Trim();
                }
                CRO.ProductVerticle_cd = ddlProductVrtcl.SelectedValue;
                if (ddlLegalVrtcl.SelectedValue == "0")
                {
                    CRO.LegalVerticle = string.Empty;
                }
                else
                {
                    CRO.LegalVerticle = ddlLegalVrtcl.SelectedItem.Text.Trim();
                }
                CRO.LegalVerticle_cd = ddlLegalVrtcl.SelectedValue;

                if (ddlNatureofContract.SelectedValue == "0")
                {
                    CRO.NONCNatureOfContract = string.Empty;
                }
                else
                {
                    CRO.NONCNatureOfContract = ddlNatureofContract.SelectedItem.Text;
                }
                CRO.f_Case_NatureOfContract_cd = ddlNatureofContract.SelectedValue;
                CRO.FIRNumber = txt_FIRNo.Text.ToString();
                CRO.StationName = txt_PSName.Text.ToString();
                CRO.POAApplicable = txtProvisionOfAct.Text.ToString();
                CRO.AdvocateContact = txtAdvMobNo.Text.ToString();
                CRO.AdvocateEmail = txtAdvEmail.Text.ToString();
                var dtFiles = (DataTable)ViewState["dt"];
                //  string Err = string.Empty;
                if (ViewState["dt"] != null)
                {
                    for (int i = 0; i < dtFiles.Rows.Count; i++)
                    {
                        //string ContentType = dtFiles.Rows[i]["FileExten"].ToString();
                        //var file = dtFiles.Rows[i]["FileName"].ToString();
                        //filename = "CaseRecording" + "_" + DateTime.Now.ToString("MMddyyyyhhmmss") + ContentType;
                        //FileToUpload = ConfigurationManager.AppSettings["CaseRecording_Upload_Path"].ToString() + file;

                        //Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                        //imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        //imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        //imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });
                        //imageHeader.Add("BMP", new byte[] { 0x42, 0x4D });
                        //imageHeader.Add("GIF", new byte[] { 0x47, 0x49, 0x46, 0x38 });
                        //imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        //imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });
                        //imageHeader.Add("TXT", new byte[] { 0x73, 0x74, 0x72, 0x69 });
                        //imageHeader.Add("PDF", new byte[] { 0x25, 0x50, 0x44, 0x46 });
                        //imageHeader.Add("DOCX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        //imageHeader.Add("DOC", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                        //imageHeader.Add("CSV", new byte[] { 0X53, 0X52, 0X4D, 0X5F });
                        ////added for nc 02.07.2016 end
                        //byte[] header;
                        //string fileExt;

                        //fileExt = file.Substring(file.LastIndexOf('.') + 1).ToUpper();
                        //byte[] tmp = imageHeader[fileExt];
                        //header = new byte[tmp.Length];
                        //docUpload.FileContent.Read(header, 0, header.Length);
                        //docUpload.PostedFile.SaveAs(FileToUpload);
                        //CRO.DocFileName = filename;
                        //CRO.DocFilePath = FileToUpload;

                        var count = 1;
                        XmlDocType += "<DocumentDtl>";
                        XmlDocType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";

                        XmlDocType += "<Doc_FileName>" + dtFiles.Rows[i]["FileName"].ToString() + "</Doc_FileName>";
                        XmlDocType += "<Doc_Filepath>" + dtFiles.Rows[i]["f_Doc_Filepath"].ToString() + "</Doc_Filepath>";
                        XmlDocType += "<Doc_DMS_Id>" + CRO.DocUploadId + "</Doc_DMS_Id>";
                        XmlDocType += "<Doc_DMS_URL>" + CRO.Doc_DMS_URL + "</Doc_DMS_URL>";
                        XmlDocType += "<DocTypeCode>" + dtFiles.Rows[i]["DocTypeCod"].ToString() + "</DocTypeCode>";
                        XmlDocType += "<DocTypeName>" + dtFiles.Rows[i]["DocTypeName"].ToString() + "</DocTypeName>";
                        XmlDocType += "<DocId>" + dtFiles.Rows[i]["f_Pk_Document_ID"].ToString() + "</DocId>";
                        XmlDocType += "</DocumentDtl>";
                        count++;
                        // objHearingUpdateBal.UpdateHearingDocument(HBO, ref Err);
                    }
                    XmlDocType += "</root>";
                    CRO.XmlDocType = XmlDocType;
                }
                SetCaseSubTypes();
                SetCaseParties();
                SetCaseAgainst();

                // DataTable dtOwner = objCaseRecordingBal.GetCaseOwneinfo(txtEntityID.Text.ToString().Trim(), hdn_Type.Value.Trim(), ref Err);
                CRO.CaseOwnerName = txtEntityID.Text.ToString().Trim();

                CRO.CaseOwnerID = GetEmpCode("(", ")", txtEntityID.Text.ToString().Trim()).Trim();
                CRO.CaseOwnerType = "EMP";
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return CRO;
        }

        private void SetCaseSubTypes()
        {
            List<CaseSubType> subTypesList = new List<CaseSubType>();
            if (txtCaseSubType.Text != string.Empty)
            {
                string[] subTypes = txtCaseSubType.Text.ToString().Split(',').ToArray();
                foreach (string type in subTypes)
                {
                    for (int i = 0; i < ckbCaseSubType.Items.Count; i++)
                    {
                        if (ckbCaseSubType.Items[i].Selected == true && ckbCaseSubType.Items[i].Text.Trim().ToString().ToLower() == type.Trim().ToLower())
                        {
                            CaseSubType caseSubType = new CaseSubType();
                            caseSubType.Code = ckbCaseSubType.Items[i].Value;
                            caseSubType.Name = ckbCaseSubType.Items[i].Text;
                            subTypesList.Add(caseSubType);
                            break;
                        }
                    }
                }
            }
            CRO.CaseSubType = subTypesList;
        }

        private void SetCaseParties()
        {
            List<CaseParties> casePartiesList = new List<CaseParties>();
            if (txtCaseParties.Text != string.Empty)
            {
                string[] subTypes = txtCaseParties.Text.ToString().Split(',').ToArray();
                foreach (string type in subTypes)
                {
                    for (int i = 0; i < chkCaseParies.Items.Count; i++)
                    {
                        if (chkCaseParies.Items[i].Selected == true && chkCaseParies.Items[i].Text.Trim().ToString().ToLower() == type.Trim().ToLower())
                        {
                            CaseParties caseParties = new CaseParties();
                            caseParties.Code = chkCaseParies.Items[i].Value;
                            caseParties.Name = chkCaseParies.Items[i].Text;
                            casePartiesList.Add(caseParties);
                            break;
                        }
                    }
                }
            }
            CRO.CaseParties = casePartiesList;
        }
        private void SetCaseAgainst()
        {
            List<CaseAgainst> caseAgainstList = new List<CaseAgainst>();
            if (txtAgainst.Text != string.Empty)
            {
                string[] subTypes = txtAgainst.Text.ToString().Split(',').ToArray();
                foreach (string type in subTypes)
                {
                    for (int i = 0; i < ChkLstAgainst.Items.Count; i++)
                    {
                        if (ChkLstAgainst.Items[i].Selected == true && ChkLstAgainst.Items[i].Text.Trim().ToString().ToLower() == type.Trim().ToLower())
                        {
                            CaseAgainst caseAgainst = new CaseAgainst();
                            caseAgainst.Code = ChkLstAgainst.Items[i].Value;
                            caseAgainst.Name = ChkLstAgainst.Items[i].Text;
                            caseAgainstList.Add(caseAgainst);
                            break;
                        }
                    }
                }
            }
            CRO.CaseAgainstLst = caseAgainstList;
        }

        private void UploadDocFileToDMS()
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            DMSFileUploadBO objBO = new DMSFileUploadBO();
            objBO.ma = ConfigurationManager.AppSettings["DMSMahindraAction"].ToString();
            objBO.docType = docUpload.FileName.Replace(Path.GetExtension(docUpload.FileName).ToLower(), "");
            objBO.username = ConfigurationManager.AppSettings["DMSUsername"].ToString();//txtContractNo
            objBO.contractNo = txtContractNo.Text.Trim();
            objBO.courtSequence = Convert.ToString(ViewState["CourtSEQ"]);
            objBO.courtCaseNo = txtdCourtCaseNo.Text.Trim();
            objBO.fileExtension = Path.GetExtension(docUpload.FileName).ToLower().Replace(".", "");
            objBO.filePath = ConfigurationManager.AppSettings["DMSFileUploadLocation"].ToString() + objBO.docType
                + "_" + DateTime.Now.Ticks + "."
                + objBO.fileExtension;

            using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
            {
                docUpload.SaveAs(objBO.filePath);
            }
            //docUpload.SaveAs(objBO.filePath);
            object[] returnValue = postDMSUpload(objBO.username, objBO.ma, objBO.docType, objBO.contractNo, objBO.courtSequence,
                objBO.courtCaseNo, objBO.fileExtension, objBO.filePath, ref Err);
            if (Convert.ToString(returnValue[0]).Trim().ToLower() == "success")
            {
                UploadFileBAL objBAL = new UploadFileBAL();
                objBO.dmsDocId = Convert.ToString(returnValue[1]).Trim();
                objBAL.InsertDMSFileLog(objBO.contractNo, "SUCCESS", objBO.courtCaseNo, objBO.courtSequence, objBO.dmsDocId, objBO.docType, objUserLogin.EntityID, objUserLogin.EntityID, objUserLogin.EntityName,
                    objBO.filePath, objBO.fileExtension, "DMS FileUpload DevTest", ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "File uploaded successfully.";
            }
            else
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "File upload Fail.";
            }
        }
        public object[] postDMSUpload(string username, string mahindraAction, string documentType, string contractNo, string courtSeq, string caseNo, string fileExtension, string filePath, ref string Err)
        {
            try
            {
                string[] propsLabelValueArray = new string[2];
                //propsLabelValueArray[0] = "COURT@" + courtSeq;
                propsLabelValueArray[0] = "CONTRACT_NO@" + contractNo;
                propsLabelValueArray[1] = "CASE_NO@" + caseNo;

                byte[] docArray = System.IO.File.ReadAllBytes(filePath);

                DMSFileUploadService.AddDocumentClient adddoc = new DMSFileUploadService.AddDocumentClient();
                object[] returnValue = adddoc.addDocument(mahindraAction, documentType, username, propsLabelValueArray, fileExtension, docArray);
                return returnValue;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public Object SetUpdateValue(CaseRecordings CRO)
        {
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.CaseTransactionSEQ = Convert.ToString(ViewState["CaseTransactionSEQ"]);
                CRO.CaseNo = Convert.ToString(ViewState["CASENO"]);
                string f_date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                CRO.DateFiling = Convert.ToDateTime(txtdDateOfFiling.Text.Trim());

                //CRO.AdvocateID = objCommon.GetID(ddldAssignAdvocate.SelectedValue,ref Err);
                //CRO.AdvocateCode = objCommon.GetCODE(ddldAssignAdvocate.SelectedValue, ref Err);
                //CRO.AdvocateSEQCode = objCommon.GetSEQCode(ddldAssignAdvocate.SelectedValue, ref Err);
                CRO.AdvocateSEQCode = ddldAssignAdvocate.SelectedValue;
                CRO.AdvocateName = Convert.ToString(ddldAssignAdvocate.SelectedItem.Text.Trim());
                CRO.Aging = Convert.ToString(ViewState["AGE"]).Trim();
                //CRO.CaseDescriptionID = objCommon.GetID(ddldCD.SelectedValue, ref Err);
                //CRO.CaseDescriptionCode = objCommon.GetCODE(ddldCD.SelectedValue, ref Err);
                //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue, ref Err);
                CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                //CRO.CaseStageID = objCommon.GetID(ddldCaseStage.SelectedValue, ref Err);
                //CRO.CaseStageCode = objCommon.GetCODE(ddldCaseStage.SelectedValue, ref Err);
                //CRO.CaseStageSEQCode = objCommon.GetSEQCode(ddldCaseStage.SelectedValue, ref Err);
                //####CRO.CaseStageSEQCode = ddldCaseStage.SelectedValue;
                //####CRO.CaseStageName = Convert.ToString(ddldCaseStage.SelectedItem.Text.Trim());
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                CRO.CoApplicantName = "";
                CRO.CollectAmtPostNotice = "";
                CRO.CollectAmtPreNotice = "";
                CRO.CaseSysType = Convert.ToChar(rbldCaseType.SelectedItem.Value);
                CRO.FirstLoanOutstandingAmt = Convert.ToSingle(txtOutstanding.Text.Trim());
                //CRO.CompanyID = objCommon.GetID(ddlForCompany.SelectedValue, ref Err);
                //CRO.CompanyCode = objCommon.GetCODE(ddlForCompany.SelectedValue, ref Err);
                CRO.CompanyCode = ddlForCompany.SelectedValue;
                CRO.CompanyName = Convert.ToString(ddlForCompany.SelectedItem.Text.Trim());
                CRO.ContractBranch = txtContractBranch.Text.Trim();
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.ContractStatus = Convert.ToString(ViewState["STATUS"]).Trim();
                //CRO.CourtTypeID = objCommon.GetID(ddldCourtType.SelectedValue, ref Err);
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err).Trim();
                //CRO.CourtTypeCode = objCommon.GetCODE(ddldCourtType.SelectedValue,ref Err).Trim();

                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.CourtTypeName = Convert.ToString(ddldCourtType.SelectedItem.Text.Trim());
                CRO.CustName = txtCustomerName.Text.Trim();
                string s_Date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                CRO.DateFiling = DateTime.ParseExact(s_Date, "dd/MM/yyyy", null);
                CRO.EntityType = objUserLogin.EntityType;
                // CRO.FiledByID = objCommon.GetID(ddlCaseFiledBy.SelectedValue, ref Err);
                //CRO.FBy_Code = objCommon.GetCODE(ddlCaseFiledBy.SelectedValue, ref Err);
                CRO.FBy_Code = ddlCaseFiledBy.SelectedValue;
                CRO.FiledByName = Convert.ToString(ddlCaseFiledBy.SelectedItem.Text.Trim());
                CRO.GurantorName = Convert.ToString(ViewState["gu_name"]).Trim();
                //CRO.JurisdictionID = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationName = Convert.ToString(ddldJurisdictionBranch.SelectedItem.Text.Trim());
                CRO.LegalAmount = Convert.ToDecimal(txtdClaimAmount.Text.Trim());
                CRO.Location = "";
                CRO.NatureOfContract = Convert.ToString(ViewState["NPA_IND"]).Trim();
                CRO.NPAIndicator = txtNPIndicator.Text.Trim();
                //CRO.ProceedingID = objCommon.GetID(ddldNP.SelectedValue, ref Err);
                //CRO.ProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingSEQCode = ddldNP.SelectedValue;
                //CRO.ProceedingCode = objCommon.GetCODE(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingName = Convert.ToString(ddldNP.SelectedItem.Text.Trim());
                //CRO.CourtID = objCommon.GetID(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtCode = objCommon.GetCODE(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtSEQCode = objCommon.GetSEQCode(ddlCourtName.SelectedValue, ref Err);
                if (ddlCourtName.SelectedValue == "0")
                {
                    CRO.CourtSEQCode = string.Empty;
                    CRO.CourtName = string.Empty;
                }
                else
                {
                    CRO.CourtSEQCode = ddlCourtName.SelectedValue;
                    CRO.CourtName = Convert.ToString(ddlCourtName.SelectedItem.Text).Trim();
                }
                CRO.CaseTranDate = DateTime.Now; //Convert.ToDateTime(txtCaseTransactionDate.Text.Trim());
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.Address = txtdAddress.Text.Trim();
                //  CRO.CaseNo = Convert.ToString(ViewState["CaseNo"]).Trim();
                CRO.CourtCaseNo = txtdCourtCaseNo.Text.Trim();
                CRO.SessionID = Convert.ToInt64(objUserLogin.SessionID);
                CRO.FormCode = objUserLogin.FormIDCode;
                CRO.UpdatedBy = objUserLogin.UserName.Trim();
                CRO.UpdatedByUName = objUserLogin.EntityName.Trim();
                CRO.UpdatedIP = objUserLogin.LoginIP;
                CRO.UpdatedID = objUserLogin.EntityID;
                CRO.UpdatedType = objUserLogin.EntityType;
                CRO.DealerCode = Convert.ToString(ViewState["DealerCode"]);
                CRO.CaseOwnerID = hdn_Code.Value.Trim();
                CRO.CaseOwnerType = hdn_Type.Value.Trim();
                CRO.CaseOwnerName = txtEntityID.Text.ToString().Trim();
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return CRO;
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
        private void BindAdvocate()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dTable = new DataTable();
            CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue);
            try
            {
                dTable = objCaseRecordingBal.GetAdvocateByJurisdiction(CRO, ref Err);
                if (Err == "")
                {
                    ddldAssignAdvocate.Items.Clear();
                    ddldAssignAdvocate.Items.Add(new ListItem("Please select", "0"));

                    if (dTable.Rows.Count != 0)
                    {
                        ddldAssignAdvocate.Items.Clear();
                        if (dTable.Rows.Count != 1)
                            ddldAssignAdvocate.Items.Add(new ListItem("Please select", "0"));
                        ddldAssignAdvocate.DataSource = dTable;
                        ddldAssignAdvocate.DataTextField = "FullName";
                        ddldAssignAdvocate.DataValueField = "CODE1";
                        ddldAssignAdvocate.ToolTip = "Select Advocate";
                        ddldAssignAdvocate.DataBind();
                        ddldAssignAdvocate.SelectedIndex = 0;

                        if (dTable.Rows.Count == 1)
                        {
                            if (ddldAssignAdvocate.SelectedItem.ToString() != "" && ViewState["AdvocateDtls"] != null)
                            {
                                DataTable dtAdv = (DataTable)ViewState["AdvocateDtls"];
                                foreach (DataRow dr in dtAdv.Rows)
                                {
                                    if (dr["FullName"].ToString().Trim() == ddldAssignAdvocate.SelectedItem.ToString().Trim())
                                    {
                                        txtAdvEmail.Text = dr["EMAIL"].ToString();
                                        txtAdvMobNo.Text = dr["CONTACT"].ToString();
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                txtAdvEmail.Text = "";
                                txtAdvMobNo.Text = "";
                            }
                            txtAdvEmail.Focus();
                        }

                        ViewState["AdvocateDtls"] = dTable;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }


        }
        public DataSet Insert_CaseAlligation()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataSet dsAllegationDtl = new DataSet();
            DataTable dt_Allegation = new DataTable();
            DataTable dt_SubAllegation = new DataTable();
            DataTable dt_Dtl = new DataTable();
            CRO = new CaseRecordings();
            objCommon = new Common();

            dt_Allegation.Columns.Add("SEQ", typeof(String));
            dt_Allegation.Columns.Add("SEQCODE", typeof(String));
            dt_Allegation.Columns.Add("NAME", typeof(String));
            dt_Allegation.Columns.Add("AllegationSEQCode", typeof(String));

            dt_SubAllegation.Columns.Add("SEQ", typeof(String));
            dt_SubAllegation.Columns.Add("SEQCODE", typeof(String));
            dt_SubAllegation.Columns.Add("NAME", typeof(String));
            dt_SubAllegation.Columns.Add("AllegationSEQCode", typeof(String));
            dt_SubAllegation.Columns.Add("AllGID", typeof(int));
            dt_SubAllegation.Columns.Add("AllegationCode", typeof(String));

            DataRow dr = null;

            DataRow drow = null;

            try
            {

                #region ####
                //if (cbldAllegation.Items.Count > 0)
                //{
                //    foreach (ListItem li in cbldAllegation.Items)
                //    {
                //        if (li.Selected)
                //        {
                //            dr = dtable2.NewRow();
                //            //dr["ID"] = objCommon.GetID(li.Value,ref Err).ToString();
                //            //dr["CODE"] = objCommon.GetCODE(li.Value, ref Err);
                //            // dr["SEQCODE"] = objCommon.GetAllegationSEQ(li.Value, ref Err);
                //            dr["SEQCODE"] = li.Value;
                //            dr["NAME"] = li.Text;
                //            dtable2.Rows.Add(dr);
                //        }
                //    }
                //}
                #endregion

                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        ViewState["AllegationSequenceNo"] = "0";
                        CRO.AllegationSeq = Convert.ToString(ViewState["AllegationSequenceNo"]);
                        CRO.AllegationSEQCode = "ALD" + CRO.AllegationSeq; //Abbrevation Required.

                        dr = dt_Allegation.NewRow();
                        dr[0] = dr2["AllegationSeq"];//CRO.AllegationSEQCode;
                        dr[1] = CRO.AllegationSeq;// dr2["CaseStageSeq"];
                        dr[2] = dr2["Allegation"];
                        dr[3] = CRO.AllegationSEQCode;
                        dt_Allegation.Rows.Add(dr);

                        ViewState["SubAllegationSequenceNo"] = "0";
                        CRO.SubAllegationSeq = Convert.ToString(ViewState["SubAllegationSequenceNo"]);
                        CRO.SubAllegationSEQCode = "SAL" + CRO.SubAllegationSeq; //Abbrevation Required.

                        drow = dt_SubAllegation.NewRow();
                        drow[0] = dr2["SubAllegationSeq"];//CRO.SubAllegationSEQCode;
                        drow[1] = CRO.SubAllegationSeq;// dr2["SubCaseStageSeq"];
                        drow[2] = dr2["SubAllegation"];
                        drow[3] = CRO.AllegationSEQCode;
                        drow[5] = dr2["AllegationSeq"];
                        dt_SubAllegation.Rows.Add(drow);

                        //dr = dt_Allegation.NewRow();
                        //dr[0] = dr2["AllegationSeq"];
                        //dr[1] = dr2["Allegation"];
                        //dt_Allegation.Rows.Add(dr);
                    }
                    dsAllegationDtl.Tables.Add(dt_Allegation);
                    dsAllegationDtl.Tables.Add(dt_SubAllegation);
                }
                else
                {
                    ViewState["AllegationSequenceNo"] = "0";
                    CRO.AllegationSeq = Convert.ToString(ViewState["AllegationSequenceNo"]);
                    CRO.AllegationSEQCode = "ALD" + CRO.AllegationSeq; //Abbrevation Required.

                    dr = dt_Allegation.NewRow();
                    dr[0] = ddlAllegation.SelectedValue.Trim();// dr2["AllegationSeq"];//CRO.AllegationSEQCode;
                    dr[1] = CRO.AllegationSeq;// dr2["CaseStageSeq"];
                    dr[2] = ddlAllegation.SelectedItem.Text.Trim(); //dr2["Allegation"];
                    dr[3] = CRO.AllegationSEQCode;
                    dt_Allegation.Rows.Add(dr);
                    dsAllegationDtl.Tables.Add(dt_Allegation);

                    ViewState["SubAllegationSequenceNo"] = "0";
                    CRO.SubAllegationSeq = Convert.ToString(ViewState["SubAllegationSequenceNo"]);
                    CRO.SubAllegationSEQCode = "SAL" + CRO.SubAllegationSeq; //Abbrevation Required. 

                    drow = dt_SubAllegation.NewRow();
                    if (ddlSubAllegation.SelectedIndex != 0)
                    {
                        drow[0] = CRO.SubAllegationSEQCode; //CRO.SubAllegationSEQCode;
                        drow[1] = ddlSubAllegation.SelectedValue.Trim();// dr2["SubCaseStageSeq"];
                        drow[2] = ddlSubAllegation.SelectedItem.Text.Trim();
                        drow[3] = CRO.AllegationSEQCode;
                        drow[5] = ddlAllegation.SelectedValue.Trim();
                        dt_SubAllegation.Rows.Add(drow);
                    }
                    else
                    {
                        dt_SubAllegation = new DataTable();
                    }
                    dsAllegationDtl.Tables.Add(dt_SubAllegation);
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dsAllegationDtl;
        }
        public DataTable Insert_CaseSubAlligation()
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
                        dr[0] = dr2["SubAllegationSeq"];
                        dr[1] = dr2["SubAllegation"];
                        dtable2.Rows.Add(dr);
                    }
                }
                else
                {
                    if (ddlSubAllegation.SelectedIndex != 0)
                    {
                        dr = dtable2.NewRow();
                        dr[0] = ddlSubAllegation.SelectedValue.Trim(); //dr2["SubAllegationSeq"];
                        dr[1] = ddlSubAllegation.SelectedItem.Text.Trim(); //dr2["SubAllegation"];
                        dtable2.Rows.Add(dr);
                    }
                    else
                    {

                        dtable2 = new DataTable();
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
            return dtable2;
        }
        public DataTable Insert_CaseTransferdtl()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable = new DataTable();
            dtable.Columns.Add("CODE", typeof(String));
            dtable.Columns.Add("NAME", typeof(String));
            dtable.Columns.Add("TYPE", typeof(String));
            dtable.Columns.Add("DATE", typeof(string));
            DataRow dr = null;
            try
            {
                string Code = string.Empty;
                string Name = string.Empty;
                string Type = string.Empty;
                for (int i = 0; i < 4; i++)
                {
                    dr = dtable.NewRow();
                    if (i == 0)
                    {
                        dr["CODE"] = ddldJurisdictionBranch.SelectedValue;
                        dr["NAME"] = ddldJurisdictionBranch.SelectedItem.Text.Replace("&", "&amp;");
                        dr["TYPE"] = "JUR";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 1)
                    {
                        dr["CODE"] = ddldNP.SelectedValue;
                        dr["NAME"] = ddldNP.SelectedItem.Text.Trim();
                        dr["TYPE"] = "NAP";
                        dr["DATE"] = DateTime.Now.ToString();//txtCaseTransactionDate.Text;
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 2)
                    {
                        dr["CODE"] = ddldCD.SelectedValue;
                        dr["NAME"] = ddldCD.SelectedItem.Text.Trim();
                        dr["TYPE"] = "CAD";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    #region ####
                    //else if (i == 3)
                    //{
                    //    dr["CODE"] = ddldCaseStage.SelectedValue;
                    //    dr["NAME"] = ddldCaseStage.SelectedItem.Text.Trim();
                    //    dr["TYPE"] = "CST";
                    //    dr["DATE"] = DateTime.Now.ToString(); // Convert.ToString(txtCaseTransactionDate.Text);
                    //    dtable.Rows.Add(dr);
                    //}
                    #endregion
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }
            return dtable;
        }

        public DataTable Insert_Amount()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable = new DataTable();
            dtable.Columns.Add("AMT", typeof(String));
            dtable.Columns.Add("TYPE", typeof(String));
            dtable.Columns.Add("DATE", typeof(string));
            DataRow dr = null;

            string Code = string.Empty;
            try
            {

                for (int i = 0; i < 2; i++)
                {
                    dr = dtable.NewRow();
                    if (i == 0)
                    {
                        dr["AMT"] = txtdOutstanding.Text;
                        dr["TYPE"] = "OUT";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 1)
                    {
                        dr["AMT"] = txtdClaimAmount.Text;
                        dr["TYPE"] = "CLM";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                }


            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtable;
        }

        public void CaseFiligdtl(string strCode)
        {
            pDetails.Visible = true;
            pnlUpload.Visible = true;
            pCustomerdtl.Visible = true;
            string Err = string.Empty;
            DataSet ds = new DataSet();
            DataTable dTable = new DataTable();
            DataTable dtCaseSubType = new DataTable();
            DataTable dtCaseParties = new DataTable();
            DataTable dtAgainst = new DataTable();
            DataTable dtDocUpload = new DataTable();
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            CaseRecordings CRO = new CaseRecordings();
            CRO.CaseTransactionSEQ = strCode;
            try
            {
                ds = objCaseRecordingBal.GetCaseFilingByCode(CRO, ref Err);
                dTable = ds.Tables[0];
                dtCaseSubType = ds.Tables[1];
                dtCaseParties = ds.Tables[2];
                dtAgainst = ds.Tables[3];
                dtDocUpload = ds.Tables[4];
                if (Err == "")
                {
                    if (dTable.Rows.Count == 1)
                    {
                        txtContractNo.Text = dTable.Rows[0]["ContractNo"].ToString();
                        BindCaseProductVerticles();
                        BindNatureOfContract();

                        ViewState["click"] = "Edit";
                        click = "Edit";
                        Panel1.Visible = false;
                        PnlAllegationDetails.Visible = true;
                        ViewState["CaseTransactionSEQ"] = strCode;
                        lblctype.Text = dTable.Rows[0]["CourtTypeName"].ToString();
                        ddldJurisdictionBranch.SelectedItem.Text = dTable.Rows[0]["JurisdictionName"].ToString();
                        lbljuribranch.Text = dTable.Rows[0]["JurisdictionName"].ToString();
                        rbldCaseType.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString();

                        txtCaseTitle.Text = dTable.Rows[0]["CaseTitle"].ToString();
                        txtOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                        txtdOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();

                        ddlCaseFiledBy.SelectedValue = dTable.Rows[0]["FBy_Code"].ToString().Trim();
                        ddldNP.SelectedValue = dTable.Rows[0]["ProceedingCode"].ToString();
                        PanelCriminal.Visible = false;
                        pnlAwardStatus.Visible = false;

                        lblnproceeding.Text = dTable.Rows[0]["ProceedingName"].ToString();
                        txtdAddress.Text = dTable.Rows[0]["Address"].ToString();
                        lbladdress.Text = dTable.Rows[0]["Address"].ToString();
                        txtdAddress.Enabled = true;
                        ViewState["AGE"] = dTable.Rows[0]["Aging"].ToString();
                        BindCaseDesc();
                        ddldCD.SelectedValue = dTable.Rows[0]["CaseDescriptionCode"].ToString();
                        BindCourtType(ddldNP.SelectedValue, ddldCD.SelectedValue);
                        casedesc.Text = dTable.Rows[0]["CaseDescriptName"].ToString();
                        txtdOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                        lblCname.Text = dTable.Rows[0]["CourtName"].ToString();
                        ViewState["CASENO"] = dTable.Rows[0]["SysCaseNo"].ToString();
                        ViewState["CoApplicantName"] = dTable.Rows[0]["CoApplicantName"].ToString();

                        ddlCaseClassification.SelectedValue = dTable.Rows[0]["Classification_Code"].ToString();
                        ddlProductVrtcl.SelectedValue = dTable.Rows[0]["ProductVerticle_cd"].ToString();
                        ddlNatureofContract.SelectedValue = dTable.Rows[0]["f_Case_NatureOfContract_cd"].ToString();
                        ddlLegalVrtcl.SelectedValue = dTable.Rows[0]["LegalVerticle_cd"].ToString();
                        ddlRisk.SelectedValue = dTable.Rows[0]["RiskType_Code"].ToString();
                        ddlBenftType.SelectedValue = dTable.Rows[0]["BenefitType_Code"].ToString();
                        ddlForCompany.SelectedValue = dTable.Rows[0]["C_CODE"].ToString();
                        txtContractBranch.Text = dTable.Rows[0]["ContractBranch"].ToString();
                        txtBenftRemarks.Text = dTable.Rows[0]["BenefitRemarks"].ToString();
                        txtImpctAnlys.Text = dTable.Rows[0]["ImpactAnalysis"].ToString();
                        txtImpctVal.Text = dTable.Rows[0]["ImpactValue"].ToString();
                        txtCaseDesc.Text = dTable.Rows[0]["CaseDescription"].ToString();
                        txtPrvsnAmount.Text = dTable.Rows[0]["ProvisioningAmount"].ToString();
                        txtPrvsnReasn.Text = dTable.Rows[0]["ProvisioningReasoning"].ToString();
                        txtPlceOfFiling.Text = dTable.Rows[0]["PlaceofFiling"].ToString();
                        txtCNRNo.Text = dTable.Rows[0]["CNRNumber"].ToString();
                        txtWinningProb.Text = dTable.Rows[0]["WinningProbability"].ToString();
                        txtAdvMobNo.Text = dTable.Rows[0]["AdvocateConact"].ToString();
                        txtAdvEmail.Text = dTable.Rows[0]["AdvocateEmail"].ToString();
                        if (dTable.Rows[0]["NoticeReceipt"].ToString() != "")
                            txtNtceRcptDt.Text = Convert.ToDateTime(dTable.Rows[0]["NoticeReceipt"].ToString()).ToString("dd/MM/yyyy");

                        if (dTable.Rows[0]["Last_Date_of_hearing"].ToString() != "")
                            txtLDtHring.Text = Convert.ToDateTime(dTable.Rows[0]["Last_Date_of_hearing"].ToString()).ToString("dd/MM/yyyy");


                        ViewState["STATUS"] = dTable.Rows[0]["ContractStatus"].ToString();
                        ddldCourtType.SelectedValue = dTable.Rows[0]["CT_CODE"].ToString();
                        txtCustomerName.Text = dTable.Rows[0]["CustName"].ToString();

                        if (dTable.Rows[0]["DateFiling"].ToString() != "")
                        {
                            string s_Date = Convert.ToDateTime(dTable.Rows[0]["DateFiling"].ToString()).ToString("dd/MM/yyyy");

                            txtdDateOfFiling.Text = (s_Date);
                            lbldatefiling.Text = (s_Date);
                        }
                        ViewState["EntityType"] = dTable.Rows[0]["EntityType"].ToString();
                        ViewState["gu_name"] = dTable.Rows[0]["GurantorName"].ToString();
                        ddldJurisdictionBranch.SelectedValue = dTable.Rows[0]["JurisdictionCode"].ToString().Trim();
                        BindAdvocate();
                        BindCourtName();
                        ddldAssignAdvocate.SelectedValue = dTable.Rows[0]["AdvocateCode"].ToString();
                        if (dTable.Rows[0]["CN_CODE"].ToString() != "0")
                        {
                            ddlCourtName.SelectedValue = dTable.Rows[0]["CN_CODE"].ToString();
                        }
                        txtdClaimAmount.Text = dTable.Rows[0]["LegalAmount"].ToString();
                        lblcamt.Text = dTable.Rows[0]["LegalAmount"].ToString();

                        ViewState["NPA_IND"] = dTable.Rows[0]["NatureOfContract"].ToString();
                        txtNPIndicator.Text = dTable.Rows[0]["NPAIndicator"].ToString();

                        txtLoanAmount.Text = dTable.Rows[0]["LoanFinanceAmt"].ToString();

                        if (dTable.Rows[0]["Contract_Date"].ToString() != "")
                            txtContractDate.Text = Convert.ToDateTime(dTable.Rows[0]["Contract_Date"].ToString()).ToString("dd/MM/yyyy");

                        txtdOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();

                        txtMarketingExecutive.Text = dTable.Rows[0]["MarketingExecutiveDesc"].ToString();
                        txtAssetDescription.Text = dTable.Rows[0]["Asset_Sector_Desc"].ToString();
                        txtCustomerCellNo.Text = dTable.Rows[0]["CustMobile"].ToString();
                        txtCustLandLine.Text = dTable.Rows[0]["CustLandline"].ToString();

                        lblCaseOwner.Text = dTable.Rows[0]["f_EntityName"].ToString();
                        txtEntityID.Text = dTable.Rows[0]["f_EntityName"].ToString();
                        hdn_Type.Value = dTable.Rows[0]["f_EntityType"].ToString();
                        hdn_Code.Value = dTable.Rows[0]["f_EntityID"].ToString();

                        if (ddldNP.SelectedItem.ToString().ToLower().Trim().Contains("criminal"))
                        {
                            PanelCriminal.Visible = true;
                            txt_FIRNo.Text = dTable.Rows[0]["Police_Complaint_FIR_No"].ToString();
                            txt_PSName.Text = dTable.Rows[0]["Police_Station_Name"].ToString();
                            txtProvisionOfAct.Text = dTable.Rows[0]["ProvisionOFActApplicable"].ToString();
                            if (dTable.Rows[0]["Date_Of_Complaint_FIR"].ToString() != "")
                                txtDtOfCmplnt.Text = Convert.ToDateTime(dTable.Rows[0]["Date_Of_Complaint_FIR"].ToString()).ToString("dd/MM/yyyy");
                            if (dtAgainst.Rows.Count > 0)
                            {
                                fnSetAgainstParties(dtAgainst);
                            }


                        }
                        else if (ddldNP.SelectedValue == "NTP7")
                        {
                            pnlAwardStatus.Visible = true;
                            DataTable dt = new DataTable();
                            dt = GetAwardDetails();
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                if (string.Empty != dt.Rows[0]["f_AwardPassedStatus"].ToString())
                                {
                                    txtAwardStatus.Text = Convert.ToString(dt.Rows[0]["f_AwardPassedStatus"]);
                                    txtAwardDate.Text = Convert.ToString(dt.Rows[0]["f_Date"]);
                                }
                            }
                        }

                        ViewState["CaseTransactionID"] = dTable.Rows[0]["CaseTransactionID"].ToString();
                        ViewState["CaseTransactionDate"] = dTable.Rows[0]["CaseTranDate"].ToString();
                        //txtCaseTransactionDate.Text = dTable.Rows[0]["CaseTranDate1"].ToString();
                        txtdCourtCaseNo.Text = dTable.Rows[0]["CourtCaseNo"].ToString();
                        lblccaseno.Text = dTable.Rows[0]["CourtCaseNo"].ToString();
                        ViewState["HearingCount"] = dTable.Rows[0]["HearingCount"].ToString();
                        ViewState["DealerCode"] = dTable.Rows[0]["DealerCode"].ToString();
                        lbladvocate.Text = dTable.Rows[0]["Advocatename"].ToString();
                        if (dTable.Rows[0]["CaseSysType"].ToString().Trim() == "1")
                        {
                            lblcasetype.Text = "New Record";
                        }
                        else if (dTable.Rows[0]["CaseSysType"].ToString().Trim() == "2")
                        {
                            lblcasetype.Text = "Old Record";
                        }

                        //lblcasetype
                        rbldCaseType.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString().Trim();
                        BindAllegation();
                        CRO.ContractNo = dTable.Rows[0]["ContractNo"].ToString();
                        CRO.CaseNo = ViewState["CASENO"].ToString();

                        dTable = objCaseRecordingBal.GetAllegationByContractNo(CRO, ref Err);



                        if (dTable != null)
                        {
                            if (dTable.Rows.Count > 0)
                            {
                                gvEdit.DataSource = dTable;
                                gvEdit.DataBind();
                                PnlAllegationDetails.Visible = true;

                            }
                            else
                            {
                                PnlAllegationDetails.Visible = false;
                            }

                        }
                        else
                        {
                            PnlAllegationDetails.Visible = false;
                        }

                        if (dtDocUpload != null)
                        {
                            if (dtDocUpload.Rows.Count > 0)
                            {
                                FileGridView.DataSource = dtDocUpload;
                                FileGridView.DataBind();
                                FileGridView.Visible = true;
                                ViewState["dt"] = dtDocUpload;

                            }
                        }
                    }
                    if (dtCaseSubType.Rows.Count > 0)
                    {
                        fnSetCaseSubType(dtCaseSubType);
                    }
                    if (dtCaseParties.Rows.Count > 0)
                    {
                        fnSetCaseParties(dtCaseParties);
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        public void fnSetCaseSubType(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (ckbCaseSubType.Items.FindByValue(row["f_CaseSubType_Code"].ToString()) != null)
                {
                    ckbCaseSubType.Items.FindByValue(row["f_CaseSubType_Code"].ToString()).Selected = true;
                }
            }

            txtCaseSubType.Text = "";
            foreach (ListItem item in ckbCaseSubType.Items)
            {
                bool blnSelectAll = true;
                if (item.Selected)
                {
                    if (string.IsNullOrEmpty(txtCaseSubType.Text.Trim()))
                    {
                        txtCaseSubType.Text = item.Text;
                    }
                    else
                    {
                        txtCaseSubType.Text = txtCaseSubType.Text + " , " + item.Text;
                    }
                }
                else
                    blnSelectAll = false;

                chkSelectAll.Checked = blnSelectAll;
            }
        }

        public void fnSetAgainstParties(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (ChkLstAgainst.Items.FindByValue(row["f_CaseAgainst_Code"].ToString()) != null)
                {
                    ChkLstAgainst.Items.FindByValue(row["f_CaseAgainst_Code"].ToString()).Selected = true;
                }
            }

            txtAgainst.Text = "";
            foreach (ListItem item in ChkLstAgainst.Items)
            {
                bool blnSelectAll = true;
                if (item.Selected)
                {
                    if (string.IsNullOrEmpty(txtAgainst.Text.Trim()))
                    {
                        txtAgainst.Text = item.Text;
                    }
                    else
                    {
                        txtAgainst.Text = txtAgainst.Text + " , " + item.Text;
                    }
                }
                else
                    blnSelectAll = false;

                ChkbxAgainst.Checked = blnSelectAll;
            }
        }
        public void fnSetCaseParties(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (chkCaseParies.Items.FindByValue(row["f_CaseParties_Code"].ToString()) != null)
                {
                    chkCaseParies.Items.FindByValue(row["f_CaseParties_Code"].ToString()).Selected = true;
                }
            }

            txtCaseParties.Text = "";
            foreach (ListItem item in chkCaseParies.Items)
            {
                bool blnSelectAll = true;
                if (item.Selected)
                {
                    if (string.IsNullOrEmpty(txtCaseParties.Text.Trim()))
                    {
                        txtCaseParties.Text = item.Text;
                    }
                    else
                    {
                        txtCaseParties.Text = txtCaseParties.Text + " , " + item.Text;
                    }
                }
                else
                    blnSelectAll = false;

                chkbCasePartiesAll.Checked = blnSelectAll;
            }
        }
        public int Update(string strSysCaseNo, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_trans, DataTable dt_Amt)
        {
            int intRes = 0;
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            try
            {
                DateTime Pre_TransactionDate = Convert.ToDateTime(ViewState["CaseTransactionDate"]);

                DateTime Cur_transactionDate = DateTime.Now; ;

                if (Cur_transactionDate >= Pre_TransactionDate)
                {
                    CRO = (CaseRecordings)SetUpdateValue(CRO);
                    //if (dt_Allegation != null && dt_SubAllegation != null)
                    intRes = objCaseRecordingBal.UpdateCaseRecording(CRO, dt_Allegation, dt_SubAllegation, dt_trans, dt_Amt, ref Err);
                    //else
                    //    intRes = objCaseRecordingBal.UpdateCaseRecording(CRO, null, null, dt_trans, dt_Amt, ref Err);
                    if (Err != "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return 0;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Transaction Date should be Greater than Previous Case Transaction Date:" + Pre_TransactionDate.ToString("dd/MM/yyyy");
                }

            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }


            return intRes;
        }
        [WebMethod]
        public static List<string> GetEmployeeName(string perfixText)
        {
            string Err = "";
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            List<string> autoFillCaseOwnersLst, CaseOunerList = new List<string>();
            autoFillCaseOwnersLst = objCaseRecordingBal.GetAutoCompleteCaseOwnerList(ref Err, perfixText);

            return autoFillCaseOwnersLst;
        }

        [WebMethod]
        public static bool CheckRecordAlreadyExists(string strCourtCaseNumber, string strContractNo)
        {
            bool blnIsExist = false;
            string Err = "";
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            blnIsExist = objCaseRecordingBal.ISDuplicateRecordExists(strCourtCaseNumber, strContractNo);

            return blnIsExist;
        }

        public void GetCourtName(string CourtName)
        {
            try
            {
                string strErr = string.Empty;
                CRO = new CaseRecordings();
                objCaseRecordingBal = new CaseRecordingBal();
                CRO.CourtName = CourtName;
                txtdAddress.Text = objCaseRecordingBal.GetCourt_Address(CRO, ref strErr);
                if (strErr != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = strErr;
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);

            }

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
                SetMenuBarButtons(false, false, true, true, true, false, false);
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Case Recording - Add";
                click = "Add";
                ViewState["click"] = "Add";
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
                Label lblmsg = ((Label)Page.Master.FindControl("lblErrormsg"));
                DataSet ds = new DataSet();
                DataTable dt_Allegation = new DataTable();
                DataTable dt_SubAllegation = new DataTable();
                DataTable dt_Trans = new DataTable();
                DataTable dt_Amount = new DataTable();
                DataTable dt_ChkCaseTrg = new DataTable();
                string AllegationList = string.Empty;
                string SubAllegationList = string.Empty;

                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if (txtdOutstanding.Text == "")
                    {
                        txtdOutstanding.Text = "0";
                    }

                    bool res = Valid();
                    int intID = 0;
                    if (res)
                    {
                        res = isNumeric(txtdOutstanding.Text, System.Globalization.NumberStyles.Float);
                        if (res)
                        {
                            res = isNumeric(txtdClaimAmount.Text, System.Globalization.NumberStyles.Float);
                            if (res)
                            {
                                #region ####
                                //foreach (ListItem li in cbldAllegation.Items)
                                //{
                                //    if (li.Selected)
                                //    {
                                //        AllegationList = AllegationList + li.Value + ",";
                                //    }

                                //}
                                //if (!string.IsNullOrEmpty(AllegationList))
                                //{
                                //    AllegationList = AllegationList.Substring(0, AllegationList.Length - 1);
                                //}

                                //dt_ChkCaseTrg = objCaseRerdingChkBal.IsCheckCaseTransactionExist(txtContractNo.Text.Trim(),
                                //   Convert.ToDouble(txtdClaimAmount.Text),
                                //   Convert.ToDateTime(txtdDateOfFiling.Text),
                                //    ddldNP.SelectedItem.ToString(),
                                //    string.Empty,
                                //    //####ddldCaseStage.SelectedItem.ToString(),
                                //    txtdCourtCaseNo.Text.Trim(),
                                //    ddldAssignAdvocate.SelectedItem.ToString(),
                                //    AllegationList, ref Err);
                                #endregion

                                DataTable dt_Dtl = null;
                                if (ViewState["MaserTable"] != null)
                                {
                                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                                    foreach (DataRow dr in dt_Dtl.Rows)
                                    {
                                        AllegationList = AllegationList + dr["Allegation"].ToString() + ",";
                                        SubAllegationList = SubAllegationList + dr["SubAllegation"].ToString() + ",";
                                    }
                                    if (!string.IsNullOrEmpty(AllegationList))
                                    {
                                        AllegationList = AllegationList.Substring(0, AllegationList.Length - 1);
                                    }
                                    if (!string.IsNullOrEmpty(AllegationList))
                                    {
                                        SubAllegationList = SubAllegationList.Substring(0, SubAllegationList.Length - 1);
                                    }
                                }
                                else
                                {
                                    if (ddlAllegation.SelectedIndex != 0)
                                    {
                                        AllegationList = ddlAllegation.SelectedItem.Text.Trim();

                                    }
                                    else
                                        AllegationList = "";
                                    if (ddlSubAllegation.SelectedIndex != 0)
                                    {
                                        if (!string.IsNullOrEmpty(AllegationList))
                                        {
                                            SubAllegationList = ddlSubAllegation.SelectedItem.Text.Trim();
                                        }
                                    }
                                    else
                                        SubAllegationList = "";
                                }
                                string ddtm = DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
                                if (ViewState["click"].ToString() == "Add")
                                {
                                    dt_ChkCaseTrg = objCaseRerdingChkBal.IsCheckCaseTransactionExistNew(txtContractNo.Text.Trim(),
                                        Convert.ToDouble(txtdClaimAmount.Text),
                                        DateTime.ParseExact(ddtm, "MM/dd/yyyy", new CultureInfo("en-US"), DateTimeStyles.None),
                                        ddldNP.SelectedItem.ToString(),
                                        txtdCourtCaseNo.Text.Trim(),
                                        ddldAssignAdvocate.SelectedValue.ToString(),
                                        //ddldAssignAdvocate.SelectedItem.ToString(),
                                        AllegationList,
                                        SubAllegationList, txtCNRNo.Text.Trim(), ref Err);
                                }

                                if (dt_ChkCaseTrg != null)
                                {
                                    if (ViewState["click"].ToString() == "Edit")
                                    {
                                        ds = Insert_CaseAlligation();
                                        dt_Trans = Insert_CaseTransferdtl();
                                        dt_Amount = Insert_Amount();
                                        intID = Insert(ds, dt_Trans, dt_Amount);//dt_Allegation, dt_SubAllegation
                                        if (intID > 0)
                                        {
                                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Record Updated Successfully with Case No." + CRO.CaseTransactionSEQ;
                                            Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                                            //CHANGES - 28-11-2022
                                            //ExceptionLog.DefaultRoutes();
                                            //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                        }
                                    }
                                    else if (dt_ChkCaseTrg.Rows[0]["CaseTransactionCount"].ToString() == "0")
                                    {
                                        ds = Insert_CaseAlligation();
                                        dt_Trans = Insert_CaseTransferdtl();
                                        dt_Amount = Insert_Amount();
                                        intID = Insert(ds, dt_Trans, dt_Amount);//dt_Allegation, dt_SubAllegation
                                        if (intID > 0)
                                        {
                                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Record Save Successfully with Case No." + "CST" + ViewState["CaseTransactionSEQ"].ToString();
                                            //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                            Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                                            //ExceptionLog.DefaultRoutes();
                                            //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                        }
                                        else
                                        {
                                            lblmsg.Text = "Something Went Wrong.";
                                        }
                                    }
                                    else
                                    {
                                        lblmsg.Text = "The details entered by you matches with the existing entry in the records. Request you to please reconfirm the details so as to avoid duplicate entries. For any query please discuss with HO Legal.";
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Case Recording data not found.";

                                }
                            }
                            else
                            {
                                lblmsg.Text = "Incorrect claim amount.";
                            }
                        }
                        else
                        {
                            lblmsg.Text = "Incorrect outstnading amount.";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    bool res = Valid();
                    int intID = 0;
                    if (res)
                    {
                        ViewState["CaseTransactionSEQ"] = Convert.ToString(Request.QueryString["Code"]);
                        res = isNumeric(txtdOutstanding.Text, System.Globalization.NumberStyles.Float);
                        if (res)
                        {
                            res = isNumeric(txtdClaimAmount.Text, System.Globalization.NumberStyles.Float);
                            if (res)
                            {
                                ds = Insert_CaseAlligation();
                                //dt_SubAllegation = Insert_CaseSubAlligation();
                                dt_Trans = Insert_CaseTransferdtl();
                                dt_Amount = Insert_Amount();
                                //if (ds != null && ds.Tables.Count > 0)
                                intID = Update(Convert.ToString(Request.QueryString["Code"]), ds.Tables[0], ds.Tables[1], dt_Trans, dt_Amount);
                                //else
                                //    intID = Update(Convert.ToString(Request.QueryString["Code"]), null, null, dt_Trans, dt_Amount);
                                if (intID > 0)
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Record updated Successfully with Case No." + CRO.CaseTransactionSEQ;
                                    // Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                    Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                                    //ExceptionLog.DefaultRoutes();
                                    //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Incorrect claim amount.";
                            }
                        }
                        else
                        {
                            lblmsg.Text = "Incorrect outstnading amount.";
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
                pDetails.Visible = true;
                pnlUpload.Visible = true;
                Panel1.Visible = false;
                //  PnlAllegationDetails.Visible = true;
                ddlCaseFiledBy.Enabled = false;
                ddlForCompany.Enabled = false;
                click = "Edit";
                ViewState["click"] = "Edit";

                // Panel1.Visible = true;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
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
                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx");
                Response.Redirect("~/Master/CommonSearchs.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("CommonSearch");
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
                lblFormName.Text = "Case Recording - Search";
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
                lblFormName.Text = "Case Recording- Search";
                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        private void fnEnableControls(bool blnStatus)
        {
            ddldAssignAdvocate.Enabled = blnStatus;
            ddldJurisdictionBranch.Enabled = blnStatus;
            ddldCD.Enabled = blnStatus;
            txtAdvEmail.Enabled = blnStatus;
            txtAdvMobNo.Enabled = blnStatus;
            txtdDateOfFiling.Enabled = blnStatus;
            ddldNP.Enabled = blnStatus;
            txtdClaimAmount.Enabled = blnStatus;
            txtdOutstanding.Enabled = blnStatus;
            ddldCourtType.Enabled = blnStatus;
            ddlCourtName.Enabled = blnStatus;
            txtCNRNo.Enabled = blnStatus;
            txtdCourtCaseNo.Enabled = blnStatus;
        }

        #endregion

        protected void gvFileUpload_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            string ideaid = Convert.ToString(FilePath.Value);
            string filename = ideaid;
            string ContentType = System.IO.Path.GetExtension(filename);
            Response.Clear();
            Response.ContentType = ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filename));
            Response.WriteFile(filename);
            Response.End();
        }

        public string GetEmpCode(string a, string b, string c)
        {
            return c.Substring((c.IndexOf(a) + a.Length), (c.IndexOf(b) - c.IndexOf(a) - a.Length));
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

        private DataTable GetAwardDetails()
        {
            DataTable dt = new DataTable();
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            dt = objCaseRecordingBal.GetAwardDetails(txtContractNo.Text);
            return dt;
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

        protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            HiddenField DocDMSID = (HiddenField)row.FindControl("DocDMSID");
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

        protected void txtdDateOfFiling_TextChanged(object sender, EventArgs e)
        {

        }


        //private void BindCourtRelatedDetails()
        //{
        //    string Err = string.Empty;
        //    objCommon = new Common();
        //    objCaseRecordingBal = new CaseRecordingBal();
        //    CRO = new CaseRecordings();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err);
        //        CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
        //        dt = objCaseRecordingBal.GetCourtRelatedDetails(CRO, ref Err);
        //        if (Err == "")
        //        {
        //            if (dt.Rows.Count > 0)
        //            {
        //                ddlCourtTypeV1.Items.Clear();
        //                ddlCourtTypeV1.DataTextField = dt.Rows[0]["f_Court_Type_Desc"].ToString();
        //                ddlCourtTypeV1.DataValueField = dt.Rows[0]["f_Court_Type_Code"].ToString();
        //                ddlCourtTypeV1.ToolTip = "Court Type Level";
        //                ddlCourtTypeV1.DataBind();


        //                ddlCityTypeV1.Items.Clear();
        //                ddlCityTypeV1.DataTextField = dt.Rows[0]["f_CityType_Desc"].ToString();
        //                ddlCityTypeV1.DataValueField = dt.Rows[0]["f_CityType_Code"].ToString();
        //                ddlCityTypeV1.ToolTip = "City Type";
        //                ddlCityTypeV1.DataBind();

        //            }
        //        }
        //        else
        //        {
        //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //        ExceptionLog.LogException(ee, ee.Source);
        //    }
        //    finally
        //    {

        //    }
        //}
    }
}