using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Configuration;
using DatabaseAccess;
using System.Text;
using System.Web.SessionState;
using System.IO;
using System.Data.OleDb;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.Transfer;

namespace AkshPatal.UI.Contract
{
    public partial class Contract_Upload : System.Web.UI.Page
    {
        string Err = string.Empty;
        Label lblError = new Label();
        string filename;
        HttpSessionState objsession = HttpContext.Current.Session;
        ContractDownloadBal objContractDownloadBal = null;
        ContractDownloadBO objContractDownloadBO = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = "";
                if (!IsPostBack)
                {
                    GetMonth();
                    GetYear();
                    ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    ddlYear.SelectedItem.Text = DateTime.Now.Year.ToString();
                    GetState();
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }

        protected void GetMonth()
        {
            try
            {
                DataTable dt = new DataTable();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBal = new ContractDownloadBal();
                dt = objContractDownloadBal.GetMonth(ref Err);
                ddlMonth.DataSource = dt;
                ddlMonth.DataBind();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void GetYear()
        {
            try
            {
                DataTable dt = new DataTable();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBal = new ContractDownloadBal();
                dt = objContractDownloadBal.GetYear(ref Err);
                ddlYear.DataSource = dt;
                ddlYear.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void GetState()
        {
            try
            {
                DataTable dt = new DataTable();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBal = new ContractDownloadBal();
                objContractDownloadBO.SapCode = Convert.ToString(HttpContext.Current.Session["SapCode"]);
                objContractDownloadBO.MonthCode = ddlMonth.SelectedValue.ToString();
                objContractDownloadBO.YearCode = ddlYear.SelectedItem.Text;
                dt = objContractDownloadBal.GetState(objContractDownloadBO, ref Err);
                ddlState.DataSource = dt;
                ddlState.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void getBranch()
        {
            try
            {
                DataTable dt = new DataTable();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBal = new ContractDownloadBal();
                objContractDownloadBO.MonthCode = ddlMonth.SelectedValue.ToString();
                objContractDownloadBO.YearCode = ddlYear.SelectedItem.Text;
                objContractDownloadBO.StateCode = ddlState.SelectedValue.ToString();
                dt = objContractDownloadBal.GetBranch(objContractDownloadBO, ref Err);
                ddlBranch.DataSource = dt;
                ddlBranch.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlState.SelectedIndex != 0)
                {
                    getBranch();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);


            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                filename = FileUpload1.FileName.ToString();
                if (filename == "")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select File";
                }
                //lblMsg.Text = "Please select file path..!";
                else
                {
                    if (filename.EndsWith(".xls"))
                    {
                        Import();
                    }
                    else
                    {
                        lblError = (Label)Master.FindControl("lblErrormsg");
                        lblError.ForeColor = System.Drawing.Color.Red;
                        lblError.Text = "Please select Excel File";
                    }
                }

            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Import()
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                //string sheetname = "";
                string connstr = "";

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    FileUpload1.SaveAs(Server.MapPath(filename));
                }
                //FileUpload1.SaveAs(Server.MapPath(filename));
                if (filename.EndsWith(".xls"))
                {
                    connstr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Server.MapPath(filename) + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (filename.EndsWith(".xlsx"))
                {
                    connstr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath(filename) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }

                //if (filename.EndsWith(".xls"))
                //{
                //    connstr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath(filename) + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\";";
                //}
                //else
                //{
                //    connstr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath(filename) + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\";";
                //}
                OleDbConnection conn = new OleDbConnection(connstr);
                //string strSQL = "SELECT * FROM [" + Server.MapPath(filename) + "]"; 
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                conn.Open();
                dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                //if (dt == null)
                //{
                //    return null;
                //}

                String[] excelSheets = new String[dt.Rows.Count];
                int i = 0;

                // Add the sheet name to the string array.

                foreach (DataRow row in dt.Rows)
                {
                    excelSheets[i] = row["TABLE_NAME"].ToString();
                    i++;
                }

                // Loop through all of the sheets if you want too...

                for (int j = 0; j < excelSheets.Length; j++)
                {
                    // Query each excel sheet.
                    OleDbDataAdapter da;
                    da = new OleDbDataAdapter("SELECT * FROM [" + excelSheets[j] + "]", connstr);
                    da.Fill(ds);

                }


                Session["GRID"] = ds.Tables[0];
                gvDetails.DataSource = ds;
                gvDetails.DataBind();
                //IgDgPO.Visible = true;
                conn.Close();

                objContractDownloadBal = new ContractDownloadBal();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBO.CreatedBy = HttpContext.Current.Session["username"].ToString();
                objContractDownloadBO.CreatedByUname = HttpContext.Current.Session["EntityName"].ToString();
                objContractDownloadBO.SessionID = Convert.ToInt32(HttpContext.Current.Session["SessionID"]);
                objContractDownloadBO.CreatedIP = Request.UserHostName;
                for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                {
                    objContractDownloadBO.BatchCode = Convert.ToInt32(ds.Tables[0].Rows[k][0].ToString());
                    objContractDownloadBO.ContractNo = "345";
                    objContractDownloadBO.BranchCode = ds.Tables[0].Rows[k][1].ToString();
                    objContractDownloadBO.StateCode = ds.Tables[0].Rows[k][2].ToString();
                    objContractDownloadBO.StateName = ds.Tables[0].Rows[k][3].ToString();
                    objContractDownloadBO.MonthName = ds.Tables[0].Rows[k][4].ToString();
                    objContractDownloadBO.Year = ds.Tables[0].Rows[k][5].ToString();
                    objContractDownloadBO.ProcessFlag = "U";
                    int Result = objContractDownloadBal.InsertUpload(objContractDownloadBO, ref Err);

                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }

    }
}