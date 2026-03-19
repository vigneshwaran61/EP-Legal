using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Configuration;
//using BITSBindDatatoGrid;
using DatabaseAccess;
using System.Text;
using System.Globalization;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class LinkPreviuosMonthData : System.Web.UI.Page
    {
        clsLegal objclsLegal = new clsLegal();
        Label lblError = new Label();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                HttpContext.Current.Session["FormID"] = "0";
                HttpContext.Current.Session["FormIDCode"] = "";

                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Font.Bold = true;
                lblError.Text = "";
                btnProcess.Focus();
                ViewState["StateID"] = null;
                ViewState["StateCode"] = null;
                string[] Statedtl = Request.Form[hfStateId.UniqueID].ToString().Split('|');
                if (Statedtl[0] == "")
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select proper State";
                }
                else
                {
                    DateTime now = DateTime.Now;
                    // DateTime dt = DateTime.Now.ToString("MMMMM");
                    ViewState["StateID"] = Statedtl[0].ToString().Trim();
                    ViewState["StateCode"] = Statedtl[1].ToString().Trim();
                    ViewState["State"] = txtState.Text.ToString();
                    objclsLegal.StateCd = ViewState["StateCode"].ToString();
                    objclsLegal.Month = "March";//GetMonthName(DateTime.Now.Month - 1);
                    objclsLegal.Year = DateTime.Now.Year;
                    DataTable dt = objclsLegal.GetPreviousMonth_LnkLegalEmployeeByState(objclsLegal);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        objclsLegal.HrisCd = dt.Rows[i]["f_HrisCd"].ToString().Trim();
                        objclsLegal.SAPCd = dt.Rows[i]["EMpCode"].ToString().Trim();
                        objclsLegal.EmpName = dt.Rows[i]["EMPNAME"].ToString().Trim();
                        objclsLegal.BrnCd = dt.Rows[i]["f_BrnCd"].ToString().Trim();
                        objclsLegal.BrnNm = dt.Rows[i]["BRANCH_NAME"].ToString().Trim();
                        objclsLegal.StateCd = dt.Rows[i]["f_StateGeoCd"].ToString().Trim();
                        objclsLegal.StateSNCd = dt.Rows[i]["f_StateSNCd"].ToString().Trim();
                        objclsLegal.StateNm = dt.Rows[i]["State"].ToString().Trim();
                        objclsLegal.Month = GetMonthName(DateTime.Now.Month);
                        objclsLegal.Year = DateTime.Now.Year;
                        objclsLegal.Createdby = HttpContext.Current.Session["username"].ToString();
                        objclsLegal.Updatedby = HttpContext.Current.Session["username"].ToString();
                        objclsLegal.SessionID = Convert.ToInt64(HttpContext.Current.Session["SessionID"]);
                        objclsLegal.Createdip = Request.UserHostAddress;
                        objclsLegal.Updatedip = Request.UserHostAddress;
                        objclsLegal.FormID = Convert.ToInt64(HttpContext.Current.Session["FormID"]);
                        objclsLegal.FormIDCode = HttpContext.Current.Session["FormIDCode"].ToString();
                        InsertLegalEmpLnkBranch();
                        lblError.ForeColor = System.Drawing.Color.Blue;

                        lblError.Text = i + 1 + " Record Updated";
                    }
                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Blue;
                        lblMessage.Text = "For the State " + txtState.Text.ToString() + " " + dt.Rows.Count + " Branch Wise Employee Map for month " + objclsLegal.Month + " year " + objclsLegal.Year + "";
                    }
                    else
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "There is No Record to Process";
                    }

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public static string GetMonthName(int month, bool abbreviate, IFormatProvider provider)
        {
            try
            {
                DateTimeFormatInfo info = DateTimeFormatInfo.GetInstance(provider);
                if (abbreviate)
                    return info.GetAbbreviatedMonthName(month);
                return info.GetMonthName(month);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return "";

            }
        }
        public static string GetMonthName(int month)
        {
            try
            {
                return GetMonthName(month, false, null);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return "";

            }
        }
        public void InsertLegalEmpLnkBranch()
        {
            bool Res = false;
            try
            {
                string Err = string.Empty;
                Res = objclsLegal.InsertLegalEmployeeLnkBranch(objclsLegal, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
              //  throw ex;

            }
        }
    }
}