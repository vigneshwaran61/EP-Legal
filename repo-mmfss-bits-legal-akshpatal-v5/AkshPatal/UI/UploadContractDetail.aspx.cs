using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
////using Microsoft.ApplicationBlocks.Data;
using System.Linq;
//using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Xml.Linq;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.MFEKA_SEQ_Service;
using AkshPatal.Transfer;

namespace AkshPatal.UI
{
    public partial class UploadContractDetail : System.Web.UI.Page
    {
        UserLoginBAL2 UBAL = new UserLoginBAL2();
        UserLoginBO objuserlogin = new UserLoginBO();
        UploadContractDetailBO upload_contract_dtl = null;
        UploadContractDetailBAL upload_contract_dtl_BAL = null;

        DataTable dt_BulkData;
        clsLegal objclsLegalBal = new clsLegal();
        //StateWiseContractAllocation objSWCA = new StateWiseContractAllocation();
        Label lblError = new Label();
        MFEKA_SEQ_ServiceSoapClient SQN = new MFEKA_SEQ_ServiceSoapClient();
        public DateTime sTime { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                    //below line is to prevent duplicate entry on page load - Step.1
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                    //end Step.1

                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    BindDropDown();
                    BindDropDown2();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            
        }
        //below line is to prevent duplicate entry on page load - Step.4
        void Page_PreRender(object obj, EventArgs e)
        {
            try
            {
                ViewState["update"] = Session["update"];
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        //end Step.4
        private bool Validation()
        {
            try
            {
                bool IsValid = true;
                if (ddlyyyymm.SelectedIndex == 0)
                {
                    IsValid = false;
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                }
                else if (!BulkFileUpload.HasFile)
                {
                    IsValid = false;
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please browse the file.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                }
                else if (ddlType.SelectedIndex == 0)
                {
                    IsValid = false;
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select type.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                }
                return IsValid;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
           

        }

        protected void btn_Upload_Click(object sender, EventArgs e)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            lblError = (Label)Master.FindControl("lblErrormsg");
            lblError.Text = "";

            sTime = DateTime.Now;

            string RefNo = "LGLUC" + SQN.GET_LGL_CONTRUPLD_SEQ();//Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, 10).ToUpper();
            string DEntityId = string.Empty;
            string DRequestType = string.Empty;
            string Err = string.Empty;
            try
            {
                //below line is to prevent duplicate entry on page load - Step.2
                if (Session["update"].ToString() == ViewState["update"].ToString())
                {

                    if (Validation())
                    {
                        string ContentType = System.IO.Path.GetExtension(BulkFileUpload.FileName);
                        string filename = RefNo + ContentType;
                        //string filename = "BasicExcel" + ContentType;
                        if (ContentType.ToLower() == ".xls" || ContentType.ToLower() == ".xlsx")//ContentType.ToLower() == ".xls" || 
                        {
                            //excel storing in G:\Legal Document\UploadLitigatedCases
                            string strPath = ConfigurationManager.AppSettings["UPLOADPATH"].ToString();
                            string path = Path.Combine(strPath, filename);

                            using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                            {
                                BulkFileUpload.SaveAs(path);
                            }
                            //BulkFileUpload.SaveAs(path);

                            dt_BulkData = ecl(path, ContentType, RefNo);
                            string dVal = string.Empty;
                            DataTable Finaldt = new DataTable();

                            if (dt_BulkData != null)
                            {
                                if (dt_BulkData.Rows.Count > 0)
                                {
                                    //REmove Null Rows
                                    foreach (DataRow dr in dt_BulkData.Rows)
                                    {
                                        if ((String.IsNullOrEmpty(dr[0].ToString())))
                                        {
                                            dr.Delete();
                                        }

                                    }
                                    dt_BulkData.AcceptChanges();

                                    if (dt_BulkData.Rows.Count > 0)
                                    {
                                        //bool doUpload = false;
                                        //string[] columnNames = new string[] { "ContractNo" };

                                        string msg = string.Empty;
                                        Finaldt = removeColumn(dt_BulkData, ref msg);
                                        if (!String.IsNullOrEmpty(msg))
                                        {
                                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = msg;
                                            ((UpdatePanel)this.Master.FindControl("update")).Update();
                                            return;
                                        }


                                        string FileName = string.Format(ConfigurationManager.AppSettings["UPLOADPATH"].ToString() + "\\{0}", RefNo + ContentType);

                                        string OverFlowMsg = string.Empty;

                                        OverFlowMsg = InsertXML(path, ContentType, RefNo);

                                        if (String.IsNullOrEmpty(OverFlowMsg))
                                        {
                                            UpdateCreatedDetails(RefNo);
                                            SortContractDtl(RefNo);
                                            InsertHdr(RefNo, FileName);

                                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "File uploaded successfully. Please note Refrence No : " + RefNo + " </b> to track your recent uploaded records.";
                                            ((UpdatePanel)this.Master.FindControl("update")).Update();

                                            Reset();
                                        }
                                        else
                                        {
                                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = OverFlowMsg;
                                            ((UpdatePanel)this.Master.FindControl("update")).Update();
                                        }

                                    }
                                    else
                                    {
                                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                                        ((UpdatePanel)this.Master.FindControl("update")).Update();
                                    }
                                }
                            }
                        }
                        else
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "File you are trying to upload is not in correct format or corrupted.Save as your file in .xls or .xlsx Format then try to upload.";
                            ((UpdatePanel)this.Master.FindControl("update")).Update();
                        }
                    }


                    //below line is to prevent duplicate entry on page load - Step.3
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                    //end Step.3
                }
                //end Step.2

            }
            catch (Exception ex)
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                ExceptionLog.LogException(ex, ex.Source);
            }
            ShowPopup.Hide();
        }
        private DataTable removeColumn(DataTable dt, ref string msg)
        {
            try
            {
                for (int i = 1; i < dt.Columns.Count; i++)
                {
                    var column = from row in dt.AsEnumerable()
                                 select new
                                 {
                                     colVal = row[i].ToString().Trim(),
                                 };

                    var col = column.Distinct().ToArray();
                    bool invalid = false;
                    foreach (var c in col)
                    {
                        string val = c.colVal;
                        if (val.Trim().Length > 0)
                        {
                            msg = "Data is not in correct format.Please follow the template file.";
                            break;
                        }
                        else
                        {
                            invalid = true;
                        }
                    }

                    if (invalid)
                    {
                        dt.Columns.RemoveAt(i);
                        i--;
                    }
                }
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
            
            return dt;
        }
        public DataTable ecl(string path, string fileExtension, string RefNo)
        {
            try
            {
                // Create new OleDbDataAdapter that is used to build a DataSet
                DataSet objDataset1 = new DataSet();

                String sConnectionString = "";
                if (fileExtension == ".xls")
                {
                    //connexction string for excel 1998-2003
                    sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\";";
                }
                else if (fileExtension == ".xlsx")
                {
                    //connexction string for excel 2008-2010
                    sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 12.0 Xml;HDR=No;IMEX=1\";";
                }

                // Create connection object by using the preceding connection string.
                OleDbConnection objConn = new OleDbConnection(sConnectionString);
                // Open connection with the database.
                objConn.Open();
                // The code to follow uses a SQL SELECT command to display the data from the worksheet.
                DataTable dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string excelSheetname = dt.Rows[0][2].ToString();
                // Create new OleDbCommand to return data from worksheet.
                OleDbCommand objCmdSelect = new OleDbCommand("SELECT * FROM [" + excelSheetname + "]".ToString(), objConn);
                //OleDbCommand objCmdSelect = new OleDbCommand("SELECT *,'" + RefNo + "' AS [REFERENCENO],'" + ddlyyyymm.SelectedItem.Text + "' AS [YYYYMM] FROM [" + excelSheetname + "] ORDER BY 1 DESC".ToString(), objConn);
                // based on the preceding SQL SELECT statement.
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();
                // Pass the Select command to the adapter.
                objAdapter1.SelectCommand = objCmdSelect;
                objAdapter1.Fill(objDataset1, "XLData");

                objDataset1.Tables[0].Rows[0].Delete();
                objDataset1.Tables[0].Columns[0].ColumnName = "ContractNo";
                objDataset1.AcceptChanges();

                //// Clean up objects.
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
        #region insert & delete Contract Details
        private string InsertXML(string path, string fileExtension, string RefNo)
        {
            try
            {
                string OverFlowMsg = string.Empty;
                // Create new OleDbDataAdapter that is used to build a DataSet
                DataSet objDataset1 = new DataSet();
                String sConnectionString = "";
                if (fileExtension == ".xls")
                {
                    //connexction string for excel 1998-2003
                    sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\";";
                }
                else if (fileExtension == ".xlsx")
                {
                    //connexction string for excel 2008-2010
                    sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 12.0 Xml;HDR=No;IMEX=1\";";
                }

                // Create connection object by using the preceding connection string.
                OleDbConnection objConn = new OleDbConnection(sConnectionString);
                // Open connection with the database.
                objConn.Open();
                // The code to follow uses a SQL SELECT command to display the data from the worksheet.
                DataTable dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string excelSheetname = dt.Rows[0][2].ToString();
                // Create new OleDbCommand to return data from worksheet.
                OleDbCommand objCmdSelect = new OleDbCommand("SELECT *,'" + RefNo + "' AS [REFERENCENO],'" + ddlyyyymm.SelectedItem.Text + "' AS [YYYYMM] FROM [" + excelSheetname + "]".ToString(), objConn);
                // based on the preceding SQL SELECT statement.
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();
                // Pass the Select command to the adapter.
                objAdapter1.SelectCommand = objCmdSelect;
                objAdapter1.Fill(objDataset1, "XLData");

                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                ////////////// ############# NOTE ############## Below newly added filed update through procedure 
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "CreatedID", DataType = typeof(string), DefaultValue = objuserlogin.EntityID.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "MonthId", DataType = typeof(string), DefaultValue = yyyymmIds[0].ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "YearId", DataType = typeof(string), DefaultValue = yyyymmIds[1].ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "CreatedType", DataType = typeof(string), DefaultValue = objuserlogin.EntityType.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "CreatedBy", DataType = typeof(string), DefaultValue = objuserlogin.CreatedBy.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "CreatedIP", DataType = typeof(string), DefaultValue = objuserlogin.CreatedIp.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "SessionID", DataType = typeof(string), DefaultValue = objuserlogin.SessionId.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "FormIDCode", DataType = typeof(string), DefaultValue = objuserlogin.FormCode.ToString() });
                //objDataset1.Tables[0].Columns.Add(new DataColumn { ColumnName = "CreatedByUName", DataType = typeof(string), DefaultValue = objuserlogin.CreatedByUname.ToString() });

                objDataset1.Tables[0].Columns[2].ColumnName = "ContractNo";
                objDataset1.Tables[0].Rows[0].Delete();
                objDataset1.AcceptChanges();
                //REmove Null Rows
                foreach (DataRow dr in objDataset1.Tables[0].Rows)
                {
                    if ((String.IsNullOrEmpty(dr[2].ToString())))
                    {
                        dr.Delete();
                    }
                    else
                    {
                        dr[2] = dr[2].ToString().Trim();
                    }
                }
                objDataset1.AcceptChanges();

                //data should be less than 2 lac
                if (objDataset1.Tables[0].Rows.Count <= 200000)
                {
                    #region XML Code
                    //string kXML = objDataset1.GetXml().ToUpper();
                    string kXML = GetContractForUploadXML(objDataset1.Tables[0]);
                    //XmlDataDocument xDoc = new XmlDataDocument();
                    //xDoc.LoadXml(objDataset1.GetXml());
                    //string val = xDoc.InnerXml;
                    int res;
                    string Err = string.Empty;
                    upload_contract_dtl_BAL = new UploadContractDetailBAL();
                    upload_contract_dtl = new UploadContractDetailBO();
                    upload_contract_dtl.ContractXML = kXML;//.Replace('\n', ' ').Replace('\r', ' ')
                    upload_contract_dtl_BAL.InsertContractXML(upload_contract_dtl, ref Err);
                    #endregion
                    //// Clean up objects.
                    objConn.Close();
                }
                else
                {
                    OverFlowMsg = "Data Limit Is 2 Lac Only.";
                }
                return OverFlowMsg;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
           
            

        }
        public string GetContractForUploadXML(DataTable dt)
        {
            try
            {
                XDocument LegalString = new XDocument(new XDeclaration("1.0", "utf-8", "true"),
                                new XElement("NEWDATASET", from cust in dt.AsEnumerable()
                                                           select new XElement("XLDATA",
                                                           new XElement("REFERENCENO", cust["REFERENCENO"]),
                                                           new XElement("YYYYMM", cust["YYYYMM"]),
                                                           new XElement("CONTRACTNO", cust["CONTRACTNO"])
                                                               //new XElement("CREATEDID", cust["CREATEDID"]),
                                                               //new XElement("MONTHID", cust["MONTHID"]),
                                                               //new XElement("YEARID", cust["YEARID"]),
                                                               //new XElement("CREATEDTYPE", cust["CREATEDTYPE"]),
                                                               //new XElement("CREATEDBY", cust["CREATEDBY"]),
                                                               //new XElement("CREATEDIP", cust["CREATEDIP"]),
                                                               //new XElement("SESSIONID", cust["SESSIONID"]),
                                                               //new XElement("FORMIDCODE", cust["FORMIDCODE"]),
                                                               //new XElement("CREATEDBYUNAME", cust["CREATEDBYUNAME"])
       )));

                return LegalString.ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return string.Empty;
               // throw ex;
            }
        }
        private void SortContractDtl(string ReferenceNo)
        {
            try
            {
                int res;
                string Err = string.Empty;

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.RefNo = ReferenceNo;
                // upload_contract_dtl.Contract_No = contractNo;
                res = upload_contract_dtl_BAL.SortContractDetail(upload_contract_dtl, ref Err);
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           

        }
        protected void InsertHdr(string RefNo, string FileName)
        {
            try
            {
                int res;
                string Err = string.Empty;

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.RefNo = RefNo;
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;

                upload_contract_dtl.CreatedID = objuserlogin.EntityID;
                upload_contract_dtl.CreatedType = objuserlogin.EntityType;
                upload_contract_dtl.CreatedBy = objuserlogin.CreatedBy;
                upload_contract_dtl.CreatedIP = objuserlogin.CreatedIp;
                upload_contract_dtl.SessionID = objuserlogin.SessionId;
                upload_contract_dtl.FormIDCode = objuserlogin.FormCode;
                upload_contract_dtl.CreatedByUName = objuserlogin.CreatedByUname;
                upload_contract_dtl.FileName = FileName;
                upload_contract_dtl.sTime = sTime;
                upload_contract_dtl.eTime = DateTime.Now;

                res = upload_contract_dtl_BAL.InsertHdr(upload_contract_dtl, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            

        }
        private void UpdateCreatedDetails(string RefNo)
        {
            try
            {
                List<string> yyyymmIds = GetYYYYMMId();
                int res;
                string Err = string.Empty;

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.RefNo = RefNo;
                upload_contract_dtl.MonthId = yyyymmIds[0].ToString();
                upload_contract_dtl.YearId = yyyymmIds[1].ToString();

                upload_contract_dtl.CreatedID = objuserlogin.EntityID;
                upload_contract_dtl.CreatedType = objuserlogin.EntityType;
                upload_contract_dtl.CreatedBy = objuserlogin.CreatedBy;
                upload_contract_dtl.CreatedIP = objuserlogin.CreatedIp;
                upload_contract_dtl.SessionID = objuserlogin.SessionId;
                upload_contract_dtl.FormIDCode = objuserlogin.FormCode;
                upload_contract_dtl.CreatedByUName = objuserlogin.CreatedByUname;

                res = upload_contract_dtl_BAL.UpdateCreatedDetails(upload_contract_dtl, ref Err);
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        #endregion
        protected void ImgbtnDownload_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);

                FileInfo file;
                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    file = new FileInfo(Server.MapPath("~\\Template\\BulkContractFormat.xlsx"));
                }
                //FileInfo file = new FileInfo(Server.MapPath("~\\Template\\BulkContractFormat.xlsx"));
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AppendHeader("Content-Disposition", "attachment; filename = BulkContractFormat.xlsx");
                Response.AppendHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/download";
                Response.WriteFile(file.FullName);
                Response.Flush();
                Response.Close();
                Response.End();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            
        }
        protected void BindDropDown()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.GetContractType();
                if (dtType.Rows.Count > 0)
                {
                    ddlType.DataSource = dtType;
                    ddlType.DataTextField = "TYPENAME";
                    ddlType.DataValueField = "TypeId";
                    ddlType.DataBind();
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        protected void BindDropDown2()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.GetyyyymmForUpload();

                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymm.DataSource = dtType;
                    ddlyyyymm.DataTextField = "F_YYYYMM";
                    ddlyyyymm.DataValueField = "F_ID";
                    ddlyyyymm.DataBind();
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
              //  throw ex;
            }
        }
        protected int GetAvailabilityContract(string contractNo)
        {
            try
            {
                int row_return = 0;
                string Err = string.Empty;
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.Contract_No = contractNo;
                DataTable dt = upload_contract_dtl_BAL.GetAvailabilityContract(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    row_return = int.Parse(dt.Rows[0].ItemArray[0].ToString());
                }
                return row_return;
            }
            catch (Exception ex)
            {
             ExceptionLog.LogException(ex, ex.Source);
             return 0;
            }
            

        }
        //get yearId & MonthId by YYYYMMM
        protected List<string> GetYYYYMMId()
        {
            try
            {
                List<string> yyyymmIds = new List<string>();
                string Err = string.Empty;
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                //upload_contract_dtl.Contract_No = contractNo;
                DataTable dt = upload_contract_dtl_BAL.GetYYYYMMId(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    yyyymmIds.Add(dt.Rows[0].ItemArray[0].ToString());
                    yyyymmIds.Add(dt.Rows[0].ItemArray[1].ToString());

                }

                return yyyymmIds;

            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
                 return null;
            }
            
        }
        private void Reset()
        {
            try
            {
                BulkFileUpload.Dispose();
                ddlType.SelectedIndex = 0;
                ddlyyyymm.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}