using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using BusinessAnalysis;
using BusinessObject;
using System.Net;
using System.Text;
using System.IO;
using System.Data;
using System.Drawing;
using Ionic.Zip;
using DataAccessLayer;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class UploadFile : System.Web.UI.Page
    {
        UploadFileBAL objBAL = new UploadFileBAL();
        UserLogin objUserLogin = null;
        string nasUserId = string.Empty;
        string nasPassword = string.Empty;
        string IDM_DOMAIN = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                MaserEventDefination();
                txtCourtName.Attributes.Add("ReadOnly", "true");
                SetMenuBarButtons(false, false, false, true, false, false, false);
                objUserLogin = (UserLogin)Session["objUserLogin"];
                if (!IsPostBack)
                {

                }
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

        protected void Upload_Click(object sender, EventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                MessageUpdate(string.Empty, Color.Green);

                txtContract.Enabled = true;
                if (string.IsNullOrEmpty(txtContract.Text.Trim()))
                {
                    txtContract.Enabled = false;
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please provide contract No.";
                    return;
                }
                txtContract.Enabled = false;
                if (ddlType.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select document type.";
                    return;
                }
                if (ddlType.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select case number.";
                    return;
                }
                //if (string.IsNullOrEmpty(txtCourtName.Text.Trim()))
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please provide Court.";
                //    return;
                //}
                if (!fileUpload.HasFile)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select file to Upload.";
                    return;
                }
                string Err = string.Empty;
                DMSFileUploadBO objBO = new DMSFileUploadBO();
                objBO.ma = ConfigurationManager.AppSettings["DMSMahindraAction"].ToString();
                if (ddlType.SelectedValue == "I")
                    objBO.docType = "AKSHPATAL_INTERIM_ORDER";
                else if (ddlType.SelectedValue == "F")
                    objBO.docType = "AKSHPATAL_FINAL_ORDER";
                objBO.username = ConfigurationManager.AppSettings["DMSUsername"].ToString();
                objBO.contractNo = txtContract.Text.Trim();
                objBO.courtSequence = Convert.ToString(ViewState["CourtSequence"]);
                objBO.courtCaseNo = ddlCaseNumber.SelectedValue;
                string[] str = fileUpload.FileName.Split('.');
                objBO.fileExtension = str[str.Length - 1];
                txtContract.Enabled = false;
                objBO.filePath = ConfigurationManager.AppSettings["DMSFileUploadLocation"].ToString() + objBO.docType + "_" + DateTime.Now.Ticks + "." + objBO.fileExtension;

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    fileUpload.SaveAs(objBO.filePath);
                }
                //fileUpload.SaveAs(objBO.filePath);
                Session["DMSFileUploadBO"] = objBO;
                object[] returnValue = postDMSUpload(objBO.username, objBO.ma, objBO.docType, objBO.contractNo, objBO.courtSequence, objBO.courtCaseNo, objBO.fileExtension, objBO.filePath, ref Err);
                if (Convert.ToString(returnValue[0]).Trim().ToLower() == "success")
                {
                    objBO.dmsDocId = Convert.ToString(returnValue[1]).Trim();
                    objBAL.InsertDMSFileLog(objBO.contractNo, "SUCCESS", objBO.courtCaseNo, objBO.courtSequence, objBO.dmsDocId, objBO.docType, objUserLogin.EntityID, objUserLogin.EntityID, objUserLogin.EntityName, objBO.filePath, objBO.fileExtension, txtRemark.Text.Trim(), ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "File uploaded successfully.";
                    ClearAll();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "File upload Fail.";
                }
                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(string.Empty, Color.Green);

                txtContract.Enabled = true;
                if (string.IsNullOrEmpty(txtContract.Text.Trim()))
                {
                    txtContract.Enabled = false;
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please provide contract No.";
                    return;
                }
                txtContract.Enabled = false;
                if (ddlType.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select document type.";
                    return;
                }
                //if (ddlCaseNumber.SelectedIndex == 0)
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select case number.";
                //    return;
                //}
                //if (string.IsNullOrEmpty(txtCourtName.Text.Trim()))
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please provide Court.";
                //    return;
                //}

                DMSFileUploadBO objBO = new DMSFileUploadBO();
                string Err = string.Empty;
                objBO.username = ConfigurationManager.AppSettings["DMSUsername"].ToString();
                txtContract.Enabled = true;
                string contract = txtContract.Text.Trim();
                txtContract.Enabled = false;
                if (ddlType.SelectedValue == "I")
                    objBO.docType = "AKSHPATAL_INTERIM_ORDER";
                else if (ddlType.SelectedValue == "F")
                    objBO.docType = "AKSHPATAL_FINAL_ORDER";
                string caseNo = string.Empty; // ddlCaseNumber.SelectedValue;
                string courtCode = string.Empty; //Convert.ToString(ViewState["CourtSequence"]);
                string returnUrl = HttpContext.Current.Request.Url.AbsoluteUri;
                DataTable dt = objBAL.GetDMSFileUploadInfo(txtContract.Text.Trim(), objBO.docType, caseNo, courtCode, ref Err);
                if (dt == null)
                {
                    MessageUpdate(Err, Color.Red);
                    return;
                }
                if (dt.Rows.Count == 0)
                {
                    MessageUpdate("Data not found for provided contract and type.", Color.Blue);
                    return;
                }
                string[] kfv = new string[] { txtContract.Text.Trim() };
                string actionName = ConfigurationManager.AppSettings["DMSMahindraAction"].ToString();
                postDMSDownload2(kfv, actionName, objBO.docType, objBO.username, contract, ref Err);
                //string[] fileName = new string[dt.Rows.Count];

                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    object[] obj = postDMSDownload(objBO.username, Convert.ToString(dt.Rows[0]["f_DMSDoc_Id"]), ref Err);
                //    if (obj[0].ToString().Trim().ToLower() == "success")
                //    {
                //        string str = ConvertFile(obj[2].ToString().Trim(), (byte[])obj[1], caseNo.Trim());
                //        fileName[i] = str;                  
                //    }
                //}
                //fileName = fileName.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                //DownloadZip(fileName, contract);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        protected void btnGetData_Click(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(string.Empty, Color.Green);
                if (string.IsNullOrEmpty(txtContract.Text.Trim()))
                {
                    MessageUpdate("Please provide contract no.", Color.Blue);
                    return;
                }
                string err = string.Empty;
                DataTable dt = objBAL.GetContractTransactInfo(txtContract.Text.Trim(), ref err);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataView view = new DataView(dt);
                        DataTable distinctValues = view.ToTable(true, "CourtCaseNo");
                        ddlCaseNumber.DataTextField = "CourtCaseNo";
                        ddlCaseNumber.DataValueField = "CourtCaseNo";
                        ddlCaseNumber.DataSource = distinctValues;
                        ddlCaseNumber.DataBind();
                        ddlCaseNumber.Items.Insert(0, "--Please Select--");
                        ddlCaseNumber.SelectedIndex = 0;
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data is not found for provided Contract No.";
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = err;
                }

                ddlCaseNumber.Enabled = true;
                ddlType.Enabled = true;
                txtCourtName.Enabled = true;
                txtContract.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        protected void ddlCaseNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(string.Empty, Color.Green);
                if (string.IsNullOrEmpty(txtContract.Text.Trim()))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please provide contract No.";
                    return;
                }
                string err = string.Empty;
                DataTable dt = objBAL.GetContractCourtDetails(txtContract.Text.Trim(), ddlCaseNumber.SelectedValue, ref err);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCourtName.Text = Convert.ToString(dt.Rows[0]["CourtName"]);
                        ViewState["CourtSequence"] = Convert.ToString(dt.Rows[0]["f_CourtName_Seq"]);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data is not found for provided Contract No.";
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = err;
                }
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
            
        }

        public void MessageUpdate(string msg, Color clr)
        {
            try
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = clr;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = msg;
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
                ClearAll();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        public void MaserEventDefination()
        {
            try
            {
                AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
                ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
        
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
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

        void ClearAll()
        {
            try
            {
                txtContract.Enabled = true;
                txtContract.Text = string.Empty;
                ddlType.SelectedIndex = 0;
                ddlCaseNumber.Items.Clear();
                ddlCaseNumber.Items.Insert(0, "--Please Select--");
                ddlCaseNumber.SelectedIndex = 0;
                txtCourtName.Text = string.Empty;
                txtRemark.Text = string.Empty;
                ddlCaseNumber.Enabled = false;
                ddlType.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        void DownloadFile(string filePath, string fileName)
        {
            try
            {

                nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                FileInfo file = new FileInfo(filePath);
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AppendHeader("Content-Disposition", "attachment; filename = " + fileName);
                Response.AppendHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/download";
                Response.WriteFile(file.FullName);
                Response.Flush();
                Response.Close();
                Response.End();

                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        public void postDMSDownload2(string[] kfv, string actionName, string docTypeName, string userName, string contractNo, ref string Err)
        {
            try
            {

                nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);


                DMSDocumentDownload.DownloadDocument_Type2Client objService = new DMSDocumentDownload.DownloadDocument_Type2Client();
                object[] obj = objService.downloadDocument_Type2(kfv, actionName, docTypeName, userName, 0);

                string statusValue = (string)obj[0];
                if (statusValue.Equals("success"))
                {
                    string fileExt = (string)obj[2];

                    string fileName = (string)obj[3];

                    double fileSize = (double)obj[4];

                    byte[] byteArry = (byte[])obj[1];
                    string contract = (contractNo).Replace(' ', '_').Replace('/', '_').Replace('\\', '_');
                    string fileName1 = contract + "_" + DateTime.Now.Ticks + "." + fileExt;
                    string filePath = ConfigurationManager.AppSettings["DMSFileUploadLocation"].ToString() + fileName1;
                    FileStream _fs = new FileStream(filePath, FileMode.Create);
                    _fs.Write(byteArry, 0, byteArry.Length);
                    _fs.Close();
                    DownloadFile(filePath, fileName1);
                }
                else
                {
                    MessageUpdate("Unable to download files.", Color.Red);
                }
                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                MessageUpdate(ex.Message.ToString(), Color.Red);
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        /*
      public void postDMSUpload(string username, string moduleName, string documentType, string contractNo, string courtSeq, string returnUrl, string caseNo, ref string Err)
      {
          try
          {
              string remoteUrl = ConfigurationManager.AppSettings["DMSFileUpload"].ToString();
              Response.Clear();
              StringBuilder sb = new StringBuilder();
              sb.Append("<html>");
              sb.AppendFormat(@"<body onload='document.forms[""form""].submit()'>");
              sb.AppendFormat("<form name='form' action='{0}' method='post'>", remoteUrl);
              sb.AppendFormat("<input type='hidden' name='MA' value='{0}'>", moduleName);
              sb.AppendFormat("<input type='hidden' name='DT' value='{0}'>", documentType);
              sb.AppendFormat("<input type='hidden' name='UN' value='{0}'>", username);
              sb.AppendFormat("<input type='hidden' name='CONTRACT_NO' value='{0}'>", contractNo);
              sb.AppendFormat("<input type='hidden' name='COURT' value='{0}'>", courtSeq);
              sb.AppendFormat("<input type='hidden' name='CASE_NO' value='{0}'>", caseNo);
              sb.AppendFormat("<input type='hidden' name='ReturnURL' value='{0}'>", returnUrl);
              sb.Append("</form>");
              sb.Append("</body>");
              sb.Append("</html>");

              Response.Write(sb.ToString());

              Response.End();
          }
          catch (Exception ex)
          {
              Err = ex.Message.ToString();
              //return null;
          }
      }

      public void postDMSView(string username, string moduleName, string contractNo,string returnURL, ref string Err)
      {
          try
          {
              string remoteUrl = ConfigurationManager.AppSettings["DMSFileView"].ToString();
              Response.Clear();
              StringBuilder sb = new StringBuilder();
              sb.Append("<html>");
              sb.AppendFormat(@"<body onload='document.forms[""form""].submit()'>");
              sb.AppendFormat("<form name='form' action='{0}' method='post'>", remoteUrl);
              sb.AppendFormat("<input type='hidden' name='MA' value='{0}'>", moduleName);
              sb.AppendFormat("<input type='hidden' name='UN' value='{0}'>", username);
              sb.AppendFormat("<input type='hidden' name='requestOrAppNo' value='{0}'>", contractNo);
              //sb.AppendFormat("<input type='hidden' name='ReturnURL' value='{0}'>", returnURL);
              sb.Append("</form>");
              sb.Append("</body>");
              sb.Append("</html>");

              Response.Write(sb.ToString());

              Response.End();
          }
          catch (Exception ex)
          {
              Err = ex.Message.ToString();
              //return null;
          }
      }
          
      public string EncodeTo64(string toEncode)
      {

          byte[] toEncodeAsBytes

                = System.Text.ASCIIEncoding.ASCII.GetBytes(toEncode);

          string returnValue

                = System.Convert.ToBase64String(toEncodeAsBytes);

          return returnValue;

      }
      */
        /*
       string ConvertFile(string fileExtension, byte[] fileContent, string contractNo)
       {
           string filePath = string.Empty;
           //if (fileExtension == "pdf" || fileExtension == "doc" || fileExtension == "docx")
           //{
               string contract = (contractNo).Replace(' ', '_').Replace('/', '_').Replace('\\', '_');
               string fileName = contract + "_" + DateTime.Now.Ticks + "_1." + fileExtension;
                filePath = ConfigurationManager.AppSettings["DMSFileUploadLocation"].ToString() + fileName;
               FileStream _fs = new FileStream(filePath, FileMode.Create);
               _fs.Write(fileContent, 0, fileContent.Length);
               _fs.Close();
               //DownloadFile(filePath, fileName);
           //}           
           //else
           //{
           //    MessageUpdate("Unable to download file ." + fileExtension, Color.Red);
           //}
           return filePath;
       }

       void DownloadZip(string [] filePaths, string contractNo)
       {
           using (ZipFile zip = new ZipFile())
           {

               zip.AlternateEncodingUsage = ZipOption.AsNecessary;

               zip.AddDirectoryByName("Files");

               foreach (string fileName in filePaths)
               {
                   if(File.Exists(fileName))
                       zip.AddFile(fileName, "Files");
               }

               Response.Clear();

               Response.BufferOutput = false;

               string zipName = contractNo+"_"+DateTime.Now.Ticks;

               Response.ContentType = "application/zip";

               Response.AddHeader("content-disposition", "attachment; filename=" + zipName+".zip");

               zip.Save(Response.OutputStream);

               Response.End();

           }
       }
       */
        /*
        public object[] postDMSDownload(string username, string[] keyFieldValueList, string documentType, string actinName, int downloadAllOrLatest, ref string Err)
        {
            try
            {
                //DMSDocumentDownload.DownloadDocumentService objService = new DMSDocumentDownload.DownloadDocumentService();
                // object[] obj = objService.downloadDocument_Type2(keyFieldValueList, actinName, documentType, username, downloadAllOrLatest);
                //return obj;
                return null;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }
        
        public object[] postDMSDownload(string username, string docId, ref string Err)
        {
            try
            {
                DMSDocumentDownload.DownloadDocumentService objService = new DMSDocumentDownload.DownloadDocumentService();
                object[] obj = objService.downloadDocument(docId, username);
                return obj;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        */
    }
}