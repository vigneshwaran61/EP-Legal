using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class MonthlyProcess : System.Web.UI.Page
    {
        MonthlyProcessBAL objMPRCBal = new MonthlyProcessBAL();
        DataTable dtSpList = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Validate_Date() == true)
                    {
                        gvData.DataSource = SPList();
                        gvData.DataBind();
                        if (gvData.Rows.Count > 0)
                        {
                            ((Button)gvData.Rows[0].FindControl("btnProcess")).Visible = true;
                            ((Label)gvData.Rows[0].FindControl("lblProcess")).Visible = false;
                            UpdateRows();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        public bool Validate_Date()
        {
            string Err = string.Empty;
            lblValidationmsg.Text = "";
            try
            {
                DataTable dt_date = objMPRCBal.CheckProcessAuth("LGP", ref Err);
                if (dt_date.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    string msg = "This application will not accessible for " + DateTime.Now.ToString("MM/dd/yyyy") + " date.";
                    lblValidationmsg.Text = msg;
                    return false;
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            string SPDTL = string.Empty;
            lblSPDtl.Text = "";
            try
            {

                GridViewRow selectedRow = ((Control)sender).Parent.NamingContainer as GridViewRow;
                int rowIndex = selectedRow.RowIndex;
                ViewState["rowIndex"] = Convert.ToString(rowIndex);
                string SPName = ((Label)gvData.Rows[rowIndex].FindControl("lblSPName")).Text;
                string Month = ((Label)gvData.Rows[rowIndex].FindControl("lblMonth")).Text;
                string MonthName = ((Label)gvData.Rows[rowIndex].FindControl("lblMonthName")).Text;
                string Year = ((Label)gvData.Rows[rowIndex].FindControl("lblYear")).Text;
                string UserCode = ((Label)gvData.Rows[rowIndex].FindControl("lblUserCode")).Text;
                string ID = ((Label)gvData.Rows[rowIndex].FindControl("lblID")).Text;
                string Type = ((Label)gvData.Rows[rowIndex].FindControl("lblType")).Text;
                string SPID = ((Label)gvData.Rows[rowIndex].FindControl("lblSPID")).Text;
                //((Button)gvData.Rows[rowIndex].FindControl("btnProcess")).Enabled = false;
                string IPAddress = Request.UserHostName;
                if (SPID == "1")
                {
                    SPDTL = SPName + " ";

                }
                if (SPID == "2")
                {
                    SPDTL = SPName + " " + Month + "," + Year + "," + UserCode;

                }
                if (SPID == "3" || SPID == "4" || SPID == "5")
                {
                    SPDTL = SPName + " " + Month + "," + Year + "," + UserCode + "," + Type;

                }
                if (SPID == "6" || SPID == "7" || SPID == "8")
                {
                    SPDTL = SPName + " " + Month + "," + MonthName + "," + Year + "," + ID + "," + Type;

                }
                if (SPID == "9")
                {
                    SPDTL = SPName + " " + Month + "," + Year;

                }
                if (!string.IsNullOrEmpty(SPDTL))
                {
                    lblSPDtl.Text = SPDTL;
                    btnExecute.Visible = true;
                    lblSPDtl.Visible = true;
                }
                else
                {
                    lblSPDtl.Text = "";
                    btnExecute.Visible = false;
                    lblSPDtl.Visible = false;
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataTable SPList()
        {
            try
            {


                string Year = Convert.ToString(DateTime.Now.Year.ToString());
                string Month = Convert.ToString(DateTime.Now.Month.ToString());
                string MonthName = String.Format("{0:MMMM}", DateTime.Now);

                DataTable dtSPList = new DataTable();
                dtSPList.Columns.Add("SPName", typeof(string));
                dtSPList.Columns.Add("Month", typeof(string));
                dtSPList.Columns.Add("MonthName", typeof(string));
                dtSPList.Columns.Add("Year", typeof(string));
                dtSPList.Columns.Add("UserCode", typeof(string));
                dtSPList.Columns.Add("ID", typeof(string));
                dtSPList.Columns.Add("Type", typeof(string));
                dtSPList.Columns.Add("SPID", typeof(string));

                dtSPList.Rows.Add("Usp_Lgl_Bulk_BackupLegalProcess", Month, MonthName, Year, "23066642", "1", "0", "1");

                dtSPList.Rows.Add("Usp_Lgl_Bulk_ProcessTransferRecords", Month, MonthName, Year, "23066642", "1", "0", "2");

                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_ProcessLegalContracts", Month, MonthName, Year, "23066642", "0", "AGE", "3");
                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_ProcessLegalContracts", Month, MonthName, Year, "23066642", "0", "BD", "4");
                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_ProcessLegalContracts", Month, MonthName, Year, "23066642", "0", "DL", "5");

                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_LegalDataProcess", Month, MonthName, Year, "0", "1", "AGE>11", "6");
                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_LegalDataProcess", Month, MonthName, Year, "0", "1", "BD", "7");
                dtSPList.Rows.Add("Usp_Lgl_Bulk_Manual_LegalDataProcess", Month, MonthName, Year, "0", "1", "DL", "8");

                dtSPList.Rows.Add("Usp_Lgl_Bulk_Process_UnAllocatedContracts", Month, MonthName, Year, "23066642", "1", "0", "9");

                //if (TypeofRequest != string.Empty)
                //{
                //    DataView dv = table.DefaultView;
                //    dv.RowFilter = "CertificateType <>'" + TypeofRequest + "'";
                //}

                return dtSPList;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }

        }

        protected void btnExecute_Click(object sender, EventArgs e)
        {
            string SPDTL = string.Empty;
            string Err = string.Empty;
            try
            {
                int rowIndex = Convert.ToInt32(ViewState["rowIndex"]);
                string SPName = ((Label)gvData.Rows[rowIndex].FindControl("lblSPName")).Text;
                string Month = ((Label)gvData.Rows[rowIndex].FindControl("lblMonth")).Text;
                string MonthName = ((Label)gvData.Rows[rowIndex].FindControl("lblMonthName")).Text;
                string Year = ((Label)gvData.Rows[rowIndex].FindControl("lblYear")).Text;
                string UserCode = ((Label)gvData.Rows[rowIndex].FindControl("lblUserCode")).Text;
                string ID = ((Label)gvData.Rows[rowIndex].FindControl("lblID")).Text;
                string Type = ((Label)gvData.Rows[rowIndex].FindControl("lblType")).Text;
                string SPID = ((Label)gvData.Rows[rowIndex].FindControl("lblSPID")).Text;
                string IPAddress = Request.UserHostName;
                if (SPID == "1")
                {
                    objMPRCBal.BackupLegalProcess(ref Err);
                    SPDTL = SPName + " ";
                }

                if (SPID == "2")
                {
                    objMPRCBal.ProcessTransferRecords(Convert.ToInt32(Month), Year, "23066642", ref Err);
                    SPDTL = SPName + " " + Month + "," + Year + "," + UserCode;
                }
                if (SPID == "3" || SPID == "4" || SPID == "5")
                {
                    objMPRCBal.ProcessLegalContractsOne(Convert.ToInt32(Month), Year, "23066642", Type, ref Err);
                    SPDTL = SPName + " " + Month + "," + Year + "," + UserCode + "," + Type;
                }
                if (SPID == "6" || SPID == "7" || SPID == "8")
                {
                    objMPRCBal.LegalDataProcessOne(Convert.ToInt32(Month), MonthName, Year, ID, Type, ref Err);
                    SPDTL = SPName + " " + Month + "," + MonthName + "," + Year + "," + ID + "," + Type;
                }
                if (SPID == "9")
                {
                    objMPRCBal.UnAllocatedContracts(Convert.ToInt32(Month), Year, ref Err);
                    SPDTL = SPName + " " + Month + "," + Year;
                }

                if (!string.IsNullOrEmpty(SPDTL) && String.IsNullOrEmpty(Err))
                {
                    int res = objMPRCBal.Insert_MonthlyProcessHistory(SPID, SPName, Month, Year, "2306642", IPAddress, ref Err);
                    if (res != 0)
                    {
                        lblSPDtl.Visible = false;
                        btnExecute.Visible = false;
                        ((Label)gvData.Rows[rowIndex].FindControl("lblProcess")).Text = "Done";
                        ((Button)gvData.Rows[rowIndex].FindControl("btnProcess")).Visible = false;
                        ((Label)gvData.Rows[rowIndex].FindControl("lblProcess")).Visible = true;
                        ((Button)gvData.Rows[rowIndex + 1].FindControl("btnProcess")).Visible = true;
                        ((Label)gvData.Rows[rowIndex + 1].FindControl("lblProcess")).Visible = false;
                    }
                    else
                    {
                        objMPRCBal.Insert_MonthlyProcessHistory(SPID, SPName, Month, Year, Err, IPAddress, ref Err);
                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string Month = ((Label)e.Row.FindControl("lblMonth")).Text;
                    string Year = ((Label)e.Row.FindControl("lblYear")).Text;
                    string SPID = ((Label)e.Row.FindControl("lblSPID")).Text;
                    if (CheckMonthlyProcessHistory(Month, Year, SPID) == true)
                    {
                        ((Label)e.Row.FindControl("lblProcess")).Text = "Already Done";
                        ((Button)e.Row.FindControl("btnProcess")).Visible = false;
                        ((Label)e.Row.FindControl("lblProcess")).Visible = true;
                        //((Button)gvData.Rows[e.Row.RowIndex + 1].FindControl("btnProcess")).Visible = true;
                        //((Label)gvData.Rows[e.Row.RowIndex + 1].FindControl("lblProcess")).Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        public bool CheckMonthlyProcessHistory(string Month, string Year, string SpCode)
        {
            try
            {
                bool result = false;
                string Err = string.Empty;
                DataTable dt = objMPRCBal.Check_MonthlyProcessHistory(Month, Year, SpCode, ref Err);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string ProcessDate = dt.Rows[0]["f_Created_Date"].ToString();
                    ViewState["ProcessDate"] = ProcessDate;
                    result = true;
                }
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;

            }
        }

        protected void UpdateRows()
        {
            try
            {

                for (int i = 0; i < gvData.Rows.Count; i++)
                {
                    string Month = ((Label)gvData.Rows[i].FindControl("lblMonth")).Text;
                    string Year = ((Label)gvData.Rows[i].FindControl("lblYear")).Text;
                    string SPID = ((Label)gvData.Rows[i].FindControl("lblSPID")).Text;
                    if (CheckMonthlyProcessHistory(Month, Year, SPID) == true)
                    {
                        gvData.Rows[i].BackColor = System.Drawing.Color.LightGray;
                        ((Label)gvData.Rows[i].FindControl("lblProcess")).Text = "Done on " + Convert.ToString(ViewState["ProcessDate"]);
                        ((Button)gvData.Rows[i].FindControl("btnProcess")).Visible = false;
                        ((Label)gvData.Rows[i].FindControl("lblProcess")).Visible = true;
                        if (gvData.Rows.Count > i + 1)
                        {
                            ((Button)gvData.Rows[i + 1].FindControl("btnProcess")).Visible = true;
                            ((Label)gvData.Rows[i + 1].FindControl("lblProcess")).Visible = false;
                        }
                    }
                    else
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
    }
}