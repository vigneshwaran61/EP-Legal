using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Configuration;
using DatabaseAccess;
using System.Text;
using System.Web.SessionState;
using System.IO;
using System.Data;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI.Contract
{
    public partial class Contract_Download : System.Web.UI.Page
    {
        string Err = string.Empty;
        Label lblError = new Label();
        HttpSessionState objsession = HttpContext.Current.Session;
        ContractDownloadBal objContractDownloadBal = null;
        ContractDownloadBO objContractDownloadBO = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = "";
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Contract Download";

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
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = ex.Message.ToString();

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
                // objContractDownloadBO.SapCode = "24002690";
                ddlState.Items.Clear();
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

        //private void ExportToExcel()
        //{
        //    //First fetch all records from grid to dataset
        //    DataSet dset = new DataSet();
        //    dset.Tables.Add();
        //    //First Add Columns from gridview to excel
        //    for (int i = 0; i < gridView.Columns.Count; i++) //GridView is id of gridview
        //    {
        //        dset.Tables[0].Columns.Add(gridView.Columns[i].HeaderText);
        //    }
        //    //add rows to the table 
        //    System.Data.DataRow dr1;
        //    for (int i = 0; i < gridView.Rows.Count; i++)
        //    {
        //        dr1 = dset.Tables[0].NewRow(); //For Example There are only 3 columns into gridview
        //        System.Web.UI.WebControls.Label lblCCName =
        //          (System.Web.UI.WebControls.Label)gridView.Rows[i].Cells[0].FindControl("lblCCName");
        //        System.Web.UI.WebControls.Label lblItemName =
        //          (System.Web.UI.WebControls.Label)gridView.Rows[i].Cells[0].FindControl("lblItemName");
        //        System.Web.UI.WebControls.Label lblItemCode =
        //          (System.Web.UI.WebControls.Label)gridView.Rows[i].Cells[0].FindControl("lblItemCode");
        //        dr1[0] = lblCCName.Text.ToString();
        //        dr1[1] = lblItemName.Text.ToString();
        //        dr1[2] = lblItemCode.Text.ToString();
        //        dset.Tables[0].Rows.Add(dr1);
        //    }
        //    //below code is export dset to excel
        //    ApplicationClass excel = new ApplicationClass();
        //    Workbook wBook;
        //    Worksheet wSheet;
        //    wBook = excel.Workbooks.Add(System.Reflection.Missing.Value);
        //    wSheet = (Worksheet)wBook.ActiveSheet;
        //    System.Data.DataTable dt = dset.Tables[0];
        //    System.Data.DataColumn dc = new DataColumn();
        //    int colIndex = 0;
        //    int rowIndex = 4;
        //    foreach (DataColumn dcol in dt.Columns)
        //    {
        //        colIndex = colIndex + 1;
        //        excel.Cells[5, colIndex] = dcol.ColumnName;
        //    }
        //    foreach (DataRow drow in dt.Rows)
        //    {
        //        rowIndex = rowIndex + 1;
        //        colIndex = 0;
        //        foreach (DataColumn dcol in dt.Columns)
        //        {
        //            colIndex = colIndex + 1;
        //            excel.Cells[rowIndex + 1, colIndex] = drow[dcol.ColumnName];
        //        }
        //    }
        //    wSheet.Columns.AutoFit();
        //    // Server File Path Where you want to save excel file.
        //    String strFileName = Server.MapPath("~\\Images\\StockStatement.xls");
        //    Boolean blnFileOpen = false;
        //    try
        //    {
        //        System.IO.FileStream fileTemp = File.OpenWrite(strFileName);
        //        fileTemp.Close();
        //    }
        //    catch
        //    {
        //        blnFileOpen = false;
        //    }
        //    if (System.IO.File.Exists(strFileName))
        //    //It checks if file exists then it delete that file.
        //    {
        //        System.IO.File.Delete(strFileName);
        //    }


        //    //For Saving excel file on Server
        //        wBook.SaveAs(strFileName, XlFileFormat.xlExcel12,
        //      System.Reflection.Missing.Value, System.Reflection.Missing.Value,
        //      false, false, XlSaveAsAccessMode.xlShared,
        //      XlSaveConflictResolution.xlLocalSessionChanges, false,
        //      System.Reflection.Missing.Value, System.Reflection.Missing.Value, false);


        //Range oRng;
        //wSheet.Cells[1, 2] = lblOffice1.Text;
        //wSheet.Cells[3, 2] = lblCostCenter1.Text;
        //wSheet.Cells[4, 1] = lblOfficeName1.Text;
        //wSheet.get_Range("B1", "B1").Font.Bold = true;
        //wSheet.get_Range("B1", "B1").Font.ColorIndex = 55;
        //wSheet.get_Range("B3", "B3").Font.ColorIndex = 55;
        //wSheet.get_Range("A4", "A4").Font.ColorIndex = 55;
        //wSheet.get_Range("B1", "E1").Merge(Type.Missing);
        //wSheet.get_Range("B3", "E3").Merge(Type.Missing);
        //wSheet.get_Range("B1", "B1").HorizontalAlignment = Constants.xlCenter;
        //wSheet.get_Range("B3", "B3").HorizontalAlignment = Constants.xlCenter;
        //wSheet.get_Range("B3", "B3").Font.Bold = true;
        //wSheet.get_Range("A4", "A4").Font.Bold = true;
        //wSheet.get_Range("A4", "A4").HorizontalAlignment = Constants.xlLeft;
        //wSheet.get_Range("A5", "P5").Font.Bold = true;
        //wSheet.get_Range("A5", "P5").Interior.ColorIndex = 43;
        //wSheet.Name = "Stock Statement";

        ////AutoFit columns
        //oRng = wSheet.get_Range("A1", "P1"); 
        //oRng.EntireColumn.AutoFit();

        //}

        public void ExportDataSetToExcel(string filename)
        {
            try
            {

                Response.ClearContent();
                Response.Buffer = true;
                Response.ContentType = "application/ms-excel";
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Customers.xls"));
                Response.Charset = "";
                this.EnableViewState = false;

                //HttpResponse response = HttpContext.Current.Response;
                //HttpSessionState objsession = HttpContext.Current.Session;

                // first let's clean up the response.object


                //response.Clear();
                //response.Charset = "";

                // set the response mime type for excel
                //response.ContentType = "application/vnd.ms-excel";
                //response.AddHeader("Content-Disposition", "fileattachment;filename=\"" + filename + ".xls\"");

                // create a string writer
                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {
                        DataTable dt = new DataTable();
                        dt = (DataTable)ViewState["gv"];
                        // instantiate a datagrid
                        DataGrid dg = new DataGrid();
                        //Items.DataSource = dt;
                        dg.DataSource = dt;
                        dg.DataBind();

                        dg.RenderControl(htw);
                        Response.Write(sw.ToString());
                        Response.End();
                    }
                }

                //string attachment = "attachment; filename=FileName.xls";
                //HttpContext.Current.Response.Clear();
                //HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                //HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                //string sTab = "";
                //foreach (DataColumn dc in dt.Columns)
                //{
                //    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                //    sTab = "\t";
                //}
                //HttpContext.Current.Response.Write("\n");

                //int j;
                //foreach (DataRow dr in dt.Rows)
                //{
                //    sTab = "";
                //    for (j = 0; j < dt.Columns.Count; j++)
                //    {
                //        HttpContext.Current.Response.Write(sTab + dr[j].ToString());
                //        sTab = "\t";
                //    }
                //    HttpContext.Current.Response.Write("\n");
                //}
                //HttpContext.Current.Response.End();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
              
            }
        }

        public void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                objContractDownloadBal = new ContractDownloadBal();
                objContractDownloadBO = new ContractDownloadBO();
                objContractDownloadBO.CreatedBy = HttpContext.Current.Session["username"].ToString();
                objContractDownloadBO.CreatedByUname = HttpContext.Current.Session["EntityName"].ToString();
                objContractDownloadBO.SessionID = Convert.ToInt32(HttpContext.Current.Session["SessionID"]);
                objContractDownloadBO.CreatedIP = Request.UserHostName;

                for (int i = 0; i < gvData.Rows.Count; i++)
                {
                    objContractDownloadBO.BatchCode = Convert.ToInt32(gvData.Rows[i].Cells[0].Text);
                    objContractDownloadBO.BranchCode = gvData.Rows[i].Cells[1].Text;
                    objContractDownloadBO.StateCode = gvData.Rows[i].Cells[2].Text;
                    objContractDownloadBO.StateName = gvData.Rows[i].Cells[3].Text;
                    objContractDownloadBO.MonthName = gvData.Rows[i].Cells[4].Text;
                    objContractDownloadBO.Year = gvData.Rows[i].Cells[5].Text;
                    int Result = objContractDownloadBal.InsertDownload(objContractDownloadBO, ref Err);
                }
                ExportDataSetToExcel("TestExcel");
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                
            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                pnlDetails.Visible = true;
                DataTable testdt = new DataTable();
                testdt.Columns.Add("f_ContractBatchCode", typeof(int));
                testdt.Columns.Add("f_Branch", typeof(string));
                testdt.Columns.Add("f_StateCd", typeof(string));
                testdt.Columns.Add("f_StateName", typeof(string));
                testdt.Columns.Add("f_Month", typeof(string));
                testdt.Columns.Add("f_Year", typeof(int));
                DataRow dr = testdt.NewRow();
                dr["f_ContractBatchCode"] = 100000;
                dr["f_Branch"] = "HO";
                dr["f_StateCd"] = "MH";
                dr["f_StateName"] = "Maharastra";
                dr["f_Month"] = "February";
                dr["f_Year"] = 2012;
                testdt.Rows.Add(dr);
                gvData.DataSource = testdt;
                gvData.DataBind();
                ViewState["gv"] = testdt;
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetState();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetState();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
              
            }
        }
    }
}