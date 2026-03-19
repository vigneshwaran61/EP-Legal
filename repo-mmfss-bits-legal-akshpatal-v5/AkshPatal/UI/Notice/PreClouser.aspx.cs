using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Xml;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI.Notice
{
    public partial class PreClouser : System.Web.UI.Page
    {
        Label lblError = new Label();
        RecallNoticeBal objRecallNoticeBal = null;
        clsLegal objLegal = null;
        RecallNoticeTextBal objrecallNoticeTextBal = null;
        RecallNoticeText objRecallNoticetext = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    BindDropDown();
                    //GenerateHTML();
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }

        protected void BindDropDown()
        {
            objRecallNoticeBal = new RecallNoticeBal();
            string Err = string.Empty;
            try
            {
                objLegal = new clsLegal();
                DataTable dt = objLegal.GeMonth();
                ddlMonth.DataSource = dt;
                ddlMonth.DataValueField = "f_Month";
                ddlMonth.DataTextField = "f_Month";
                ddlMonth.DataBind();

                DataTable dtYear = objLegal.GetYear();
                ddlYear.DataSource = dtYear;
                ddlYear.DataValueField = "f_Year";
                ddlYear.DataTextField = "f_Year";
                ddlYear.DataBind();

                DataTable dtState = objRecallNoticeBal.GetLegalStateDetails(ref Err);
                if (Err == "")
                {
                    ddlState.DataSource = dtState;
                    ddlState.DataValueField = "STATE_DES";
                    ddlState.DataTextField = "STATE_DES";
                    ddlState.DataBind();
                }
                else
                {
                    //lblMsg.Text = Err;
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = Err;
                    return;
                }
            }
            catch (Exception ex)
            {
                //lblMsg.Text = ex.Message.ToString();
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {

                if (ddlYear.SelectedValue == "0")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select Year";
                    //lblMsg.ForeColor = System.Drawing.Color.Red;
                    //lblMsg.Text = "Please select Year";
                }
                else if (ddlMonth.SelectedValue == "0")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select Month";
                    //lblMsg.ForeColor = System.Drawing.Color.Red;
                    //lblMsg.Text = "Please select Month";
                }
                else if (ddlState.SelectedValue == "0")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select State";
                    //lblMsg.ForeColor = System.Drawing.Color.Red;
                    //lblMsg.Text = "Please select State";
                }
                else
                {
                    GenerateTextFile();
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

        public void GenerateTextFile()
        {
            try
            {
                string Err = string.Empty;
                objRecallNoticeBal = new RecallNoticeBal();
                objrecallNoticeTextBal = new RecallNoticeTextBal();
                objRecallNoticetext = new RecallNoticeText();
                objRecallNoticetext.Year = Convert.ToInt32(ddlYear.SelectedValue.ToString().Trim());
                objRecallNoticetext.Month = ddlMonth.SelectedValue.ToString().Trim();
                objRecallNoticetext.State = ddlState.SelectedValue.ToString().Trim();
                DataTable dtState = objrecallNoticeTextBal.GetDetails(objRecallNoticetext, ref Err); //objRecallNoticeBal.GetRecallNoticeDetails(Convert.ToInt32(ddlYear.SelectedValue.ToString().Trim()), ddlMonth.SelectedValue.ToString().Trim(), ddlState.SelectedValue.ToString().Trim(), ref Err);
                DataTable dtBranch = GetBranch(dtState);
                DataTable dt = null;

                if (dtBranch.Rows.Count > 0)
                {

                    for (int i = 0; i < dtBranch.Rows.Count; i++)
                    {

                        dt = GetBranchWiseNotice(dtBranch.Rows[i]["Branch"].ToString().Trim(), dtState);
                        //StringBuilder sb = GetTextFormat(dt);
                        //GetTextFormat(dt, strTextfilePath);
                        GenerateHTML(dt, dtBranch.Rows[i]["Branch"].ToString().Trim());

                    }

                    //lblMsg.Text = "Notice Generated Successfully :" + strFilePath;
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Blue;
                    lblError.Text = "PreClosure Generated Successfully";
                }
                else
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Record not found !!";
                    //lblMsg.Text = "Record not found !!";
                }

            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected string GetFilePath(string strPath)
        {
            string strFilePath = string.Empty;
            try
            {
                // strFilePath = Request.PhysicalApplicationPath + "\\PreClouser\\" + ddlYear.SelectedItem.Text.Trim();
                strFilePath = Convert.ToString(ConfigurationManager.AppSettings["PRECLOUSER"]) + "\\" + ddlYear.SelectedItem.Text.Trim();

                CreateFolder(strFilePath);
                strFilePath = strFilePath + "\\" + ddlMonth.SelectedItem.Text.Trim();
                CreateFolder(strFilePath);
                strFilePath = strFilePath + "\\" + ddlState.SelectedItem.Text.Trim();
                strFilePath = strFilePath + "\\" + strPath.Trim();
                CreateFolder(strFilePath);
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            return strFilePath;
        }

        protected void CreateFolder(string strPath)
        {
            try
            {
                System.IO.DirectoryInfo dinfo = new DirectoryInfo(strPath);
                if (!dinfo.Exists) //checks if the directory already exists or not  
                {
                    dinfo.Create();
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

        protected DataTable GetBranch(DataTable dt)
        {
            DataTable dtBranch = new DataTable();
            try
            {
                dtBranch = dt.DefaultView.ToTable(true, "Branch");
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtBranch;
        }

        private DataTable GetBranchWiseNotice(string filter, DataTable dt)
        {
            DataTable dt_BranchWiseNotice = dt.Clone();
            try
            {
                // Now search the DataSet 
                foreach (DataRow row in dt.Rows)
                {
                    string rowValue = row["Branch"] as String;

                    if (rowValue.Contains(filter))
                    {
                        // Need to add this row to the DataTable object 
                        dt_BranchWiseNotice.ImportRow(row);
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
            return dt_BranchWiseNotice;
        }

        public void GenerateHTML(DataTable dt, string strBranch)
        {
            //DataTable dt,string  path
            string strFilePath_one = string.Empty;
            string strFilePath_Two = string.Empty;
            string strFilePath_Three = string.Empty;
            StringBuilder sb_One = new StringBuilder();
            StringBuilder sb_Two = new StringBuilder();
            StringBuilder sb_Three = new StringBuilder();
            try
            {

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    int count = 0;
                    if (dt.Rows[i]["ApplicantName"].ToString().Trim() != "")
                    {

                        count = count + 1;
                    }
                    if (dt.Rows[i]["GurantorName"].ToString().Trim() != "")
                    {
                        count = count + 1;
                    }
                    if (dt.Rows[i]["CoapplicantName"].ToString().Trim() != "")
                    {
                        count = count + 1;
                    }
                    if (count == 1)
                    {
                        strFilePath_one = GetFilePath("OneParty");
                        sb_One.Append(GetHTML(dt, i));
                    }
                    else if (count == 2)
                    {
                        strFilePath_Two = GetFilePath("TwoParty");
                        sb_Two.Append(GetHTML(dt, i));
                    }
                    else if (count == 3)
                    {
                        strFilePath_Three = GetFilePath("ThreeParty");
                        sb_Three.Append(GetHTML(dt, i));
                    }

                }
                string strTextfilePath = strFilePath_one + "\\" + strBranch + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                StreamWriter sw = new StreamWriter(strTextfilePath);
                sw.Write(sb_One);
                sw.Close();

                strTextfilePath = strFilePath_Two + "\\" + strBranch + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                sw = new StreamWriter(strTextfilePath);
                sw.Write(sb_Two);
                sw.Close();

                strTextfilePath = strFilePath_Three + "\\" + strBranch + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                sw = new StreamWriter(strTextfilePath);
                sw.Write(sb_Three);
                sw.Close();
                // divtr.InnerHtml = sb.ToString();
                //return sb;
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            //    return sb;
        }

        protected StringBuilder GetHTML(DataTable dt, int i)
        {

            StringBuilder sb = new StringBuilder();
            int NegTotal = 0;
            int PosTotal = 0;
            try
            {
                #region Header detail
                if (dt.Rows[i]["CoapplicantName"].ToString() != "" && dt.Rows[i]["GurantorName"].ToString() != "")
                {
                    sb.Append("<table align='center' style='font-family: Verdana; font-size: 9pt; font-weight: normal' width='100%'>");
                    sb.Append("<tr>");
                    sb.Append("<td valign='top' align='right'>");
                    sb.Append("Page 1 of 2");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                }
                sb.Append("<table align='center' style='font-family: Verdana; font-size: 9pt; font-weight: normal' width='720px'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4' align='center'>");
                sb.Append("<b>MAHINDRA AND MAHINDRA FINANCIAL SERVICES LTD.</b>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4' align='center'>");
                sb.Append("2ND FLR, SADHANA HOUSE,BEHIND MAHINDRA TOWERS,570 P B MARG,WORLI,");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4' align='center'>");
                sb.Append("MUMBAI-400018,MAHARASTRA.");
                sb.Append("<br/>");
                sb.Append("<br/>");
                sb.Append("<br/>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion

                #region
                sb.Append("<table align='center' width='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");

                sb.Append("<td width='50%'>");
                sb.Append("RECALL SETTLEMENT");
                sb.Append("</td>");

                sb.Append("<td>");
                sb.Append("</td>");

                sb.Append("<td>");
                sb.Append("Settlement Working Sheet");
                sb.Append("</td>");

                sb.Append("<td>");
                sb.Append("</td>");

                sb.Append("</tr>");

                sb.Append("<tr>");

                sb.Append("<td>");
                sb.Append("Contract Number : " + dt.Rows[i]["ContractNumber"].ToString());
                sb.Append("</td>");

                sb.Append("<td>");
                //sb.Append();
                sb.Append("</td>");

                sb.Append("<td>");
                sb.Append("Settlement Date");
                sb.Append("</td>");

                sb.Append("<td align='left'>");
                sb.Append(dt.Rows[i]["SettlementDate"].ToString());
                sb.Append("</td>");

                sb.Append("</tr>");

                sb.Append("<tr>");

                sb.Append("<td>");
                //sb.Append("Contract Number : " + dt.Rows[i]["ContractNumber"].ToString());
                sb.Append("</td>");

                sb.Append("<td>");
                //sb.Append();
                sb.Append("</td>");

                sb.Append("<td>");
                sb.Append("Settlement Method");
                sb.Append("</td>");

                sb.Append("<td align='left'>");
                sb.Append("Principal Outstanding");
                sb.Append("</td>");

                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion
                #region Applicant Details
                sb.Append("<table align='center' width='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr valign='top'>");
                sb.Append("<td width='50%'>");
                #region Applicant
                sb.Append("<table width='100%' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");
                sb.Append("<td><u>");
                sb.Append("Customer Details");
                sb.Append("</u></td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td colspan='3'>");
                sb.Append(dt.Rows[i]["ApplicantName"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr valign='top'>");
                sb.Append("<td>");
                sb.Append("PREMISES/PLACE");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ApplicantAddress1"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ApplicantAddress1"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr valign='top'>");
                sb.Append("<td>");
                sb.Append("ROADNAME");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ApplicantAddress2"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ApplicantAddress2"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("CITY/TOWN/VILLAGE");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ApplicantAddress3"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ApplicantAddress3"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("STATE");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ApplicantState"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ApplicantState"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("DISTRICT");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["Ap_District"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["Ap_District"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("TALUK");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["Ap_Taluka"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["Ap_Taluka"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("PINCODE");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ApplicantPinCode"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ApplicantPinCode"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("RESIDENCE NUMBER");
                sb.Append("</td>");
                sb.Append("<td>:");
                sb.Append("</td>");
                sb.Append("<td>");
                if (dt.Rows[i]["ResiPhone"].ToString() != "")
                {
                    sb.Append(dt.Rows[i]["ResiPhone"].ToString());
                }
                else
                {
                    sb.Append("N/A");
                }
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion
                sb.Append("</td>");
                sb.Append("<td width='50%'>");
                #region Guarantor details
                if (dt.Rows[i]["GurantorName"].ToString() != "")
                {
                    sb.Append("<table width='100%' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='3'><u>");
                    sb.Append("Guarantor Details");
                    sb.Append("<u></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr><td colspan='3'>");
                    sb.Append(dt.Rows[i]["GurantorName"].ToString());
                    sb.Append("</td></tr>");

                    sb.Append("<tr valign='top'>");
                    sb.Append("<td>");
                    sb.Append("PREMISES/PLACE");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["GurantorAddress1"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["GurantorAddress1"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr valign='top'>");
                    sb.Append("<td>");
                    sb.Append("ROADNAME");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["GurantorAddress2"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["GurantorAddress2"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("CITY/TOWN/VILLAGE");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["GurantorAddress3"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["GurantorAddress3"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("STATE");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["GurantorState"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["GurantorState"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("DISTRICT");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["Gu_District"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["Gu_District"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("TALUK");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["Ap_Taluka"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["Ap_Taluka"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("PINCODE");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["GurantorPinCode"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["GurantorPinCode"].ToString());
                    }
                    else
                    {
                        sb.Append(dt.Rows[i]["GurantorPinCode"].ToString());
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("MOBILE NUMBER");
                    sb.Append("</td>");
                    sb.Append("<td>:");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    if (dt.Rows[i]["gu_mobile_no"].ToString() != "")
                    {
                        sb.Append(dt.Rows[i]["gu_mobile_no"].ToString());
                    }
                    else
                    {
                        sb.Append("N/A");
                    }
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                }
                else
                {
                    #region Co-Applicant
                    if (dt.Rows[i]["CoapplicantName"].ToString() != "")
                    {
                        sb.Append("<table align='center' width='100%' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                        sb.Append("<tr>");
                        sb.Append("<td><u>");
                        sb.Append("Co-Applicant Details");
                        sb.Append("<u></td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr><td colspan='3'>");
                        sb.Append(dt.Rows[i]["CoapplicantName"].ToString());
                        sb.Append("</td></tr>");

                        sb.Append("<tr valign='top'>");
                        sb.Append("<td>");
                        sb.Append("PREMISES/PLACE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress1"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress1"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr valign='top'>");
                        sb.Append("<td>");
                        sb.Append("ROADNAME");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress2"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress2"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("CITY/TOWN/VILLAGE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress3"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress3"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("STATE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoApplicantState"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoApplicantState"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("DISTRICT");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["Co_District"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["Co_District"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("TALUK");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["Co_Taluk"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["Co_Taluk"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("PINCODE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoApplicantPinCode"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoApplicantPinCode"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("MOBILE NUMBER");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["co_mobile_no"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["co_mobile_no"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        sb.Append("</table>");
                    }

                    #endregion
                }
                #endregion
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion

                sb.Append("<table align='center' style='font-family: Verdana; font-size: 8pt; font-weight: normal' width='720px'>");
                sb.Append("<tr valign='top'>");
                sb.Append("<td width='50%'>");
                #region Gurantor
                if (dt.Rows[i]["GurantorName"].ToString() != "")
                {
                    if (dt.Rows[i]["CoapplicantName"].ToString() != "")
                    {
                        sb.Append("<table align='center' width='100%' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                        sb.Append("<tr>");
                        sb.Append("<td><u>");
                        sb.Append("Co-Applicant Details");
                        sb.Append("<u></td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr><td colspan='3'>");
                        sb.Append(dt.Rows[i]["CoapplicantName"].ToString());
                        sb.Append("</td></tr>");

                        sb.Append("<tr valign='top'>");
                        sb.Append("<td>");
                        sb.Append("PREMISES/PLACE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress1"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress1"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr valign='top'>");
                        sb.Append("<td>");
                        sb.Append("ROADNAME");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress2"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress2"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("CITY/TOWN/VILLAGE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoapplicantAddress3"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoapplicantAddress3"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("STATE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoApplicantState"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoApplicantState"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("DISTRICT");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["Co_District"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["Co_District"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("TALUK");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["Co_Taluk"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["Co_Taluk"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("PINCODE");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["CoApplicantPinCode"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["CoApplicantPinCode"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("MOBILE NUMBER");
                        sb.Append("</td>");
                        sb.Append("<td>:");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        if (dt.Rows[i]["co_mobile_no"].ToString() != "")
                        {
                            sb.Append(dt.Rows[i]["co_mobile_no"].ToString());
                        }
                        else
                        {
                            sb.Append("N/A");
                        }
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        sb.Append("</table>");
                    }
                }

                #endregion
                sb.Append("</td>");
                sb.Append("<td width='50%'>");
                sb.Append("<table align='center' widt='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                #region Contract details
                sb.Append("<table align='center' width='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");
                sb.Append("<td align='center' colspan='6'>");
                sb.Append("<hr/>CONTRACT DETAILS<hr/>");
                sb.Append("</td>");
                sb.Append("</tr>");



                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Branch");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["Branch"].ToString());
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append("Tenure");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(dt.Rows[i]["TENURE"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Agreement Date");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["AgreementDate"].ToString());
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append("Repayment Frequency");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(dt.Rows[i]["PRDCTY"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Finance Amount");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["FinanceAmount"].ToString());
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append("No of Instalments");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(dt.Rows[i]["NoOfInstallments"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Finance Charges");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["FinanceCharge"].ToString());
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append("First Inst Due Date");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(dt.Rows[i]["FirstInstDueDate"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Total Repayable");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["FinanceAmount"].ToString()) + Convert.ToInt32(dt.Rows[i]["FinanceCharge"].ToString()))));
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append("Last Inst Due Date");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(":");
                sb.Append("</td>");
                sb.Append("<td> ");
                sb.Append(dt.Rows[i]["LastInstDueDate"].ToString());
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                #endregion

                #region Asset Details
                sb.Append("<table align='center' width='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");
                sb.Append("<td align='center' colspan='6'>");
                sb.Append("<hr/>ASSET DETAILS<hr/>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td><u>");
                sb.Append("ASSET DESCRIPTION");
                sb.Append("</u></td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td><u>");
                sb.Append("REGN NUMBER");
                sb.Append("</u></td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["AssetName"].ToString());
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append(dt.Rows[i]["RegnNo"].ToString());
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                if (dt.Rows[i]["CoapplicantName"].ToString() != "" && dt.Rows[i]["GurantorName"].ToString() != "")
                {
                    sb.Append("<div style='page-break-after: always;'></div>");
                    #region Header detail
                    sb.Append("<table align='center' style='font-family: Verdana; font-size: 9pt; font-weight: normal' width='100%'>");
                    sb.Append("<tr>");
                    sb.Append("<td valign='top' align='right'>");
                    sb.Append("Page 2 of 2");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("<table align='center' style='font-family: Verdana; font-size: 9pt; font-weight: normal' width='720px'>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='4' align='center'>");
                    sb.Append("<b>MAHINDRA AND MAHINDRA FINANCIAL SERVICES LTD.</b>");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='4' align='center'>");
                    sb.Append("2ND FLR, SADHANA HOUSE,BEHIND MAHINDRA TOWERS,570 P B MARG,WORLI,");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='4' align='center'>");
                    sb.Append("MUMBAI-400018,MAHARASTRA.");
                    sb.Append("<br/>");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");

                    sb.Append("<br/>");
                    sb.Append("<br/>");
                    sb.Append("<table align='center' style='font-family: Verdana; font-size: 9pt; font-weight: normal' width='720px'>");
                    sb.Append("<tr>");
                    sb.Append("<td>");
                    sb.Append("Name : " + dt.Rows[i]["ApplicantName"].ToString());
                    sb.Append("</td>");
                    sb.Append("<td>");
                    sb.Append("Contract Number : " + dt.Rows[i]["ContractNumber"].ToString());
                    sb.Append("</td>");
                    sb.Append("<td align='right'>");
                    sb.Append("Settlement Date : ");
                    sb.Append("</td>");
                    sb.Append("<td>");
                    sb.Append(dt.Rows[i]["SettlementDate"].ToString());
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<table>");
                    #endregion
                }
                #region Ammount
                sb.Append("<table align='center' width='720px' style='font-family: Verdana; font-size: 8pt; font-weight: normal'>");
                sb.Append("<tr>");
                sb.Append("<td colapan='4'>");
                sb.Append("</br>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4'>");
                sb.Append("SETTLEMENT WORKING BREAKUP ");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4'>");
                sb.Append("<hr/>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td width='25%'>");
                sb.Append("DUE HEAD");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("AMOUNT(Rs.)");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("DEDUCTIONS HEAD");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("AMOUNT(Rs.)");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='4'>");
                sb.Append("<hr/>");
                sb.Append("</td>");
                sb.Append("</tr>");
                #region AmmountUotstanding
                //if Amount Outstanding is positive
                if (Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Amount Outstanding");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["AmountOutstanding"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString());
                    }
                    else
                    {
                        //if Amount Outstanding is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Amount Outstanding");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString());
                    }
                }
                #endregion
                #region futurePrincipleloan
                //if Future Principal Loan is positive
                if (Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Future Principal Loan");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["FuturePrincipleLoan"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString());
                    }
                    else
                    {
                        //if Future Principal Loan is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Future Principal Loan");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString());
                    }
                }
                #endregion
                #region Penalty on Closure
                // if Penalty On Closure is positive
                if (Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Penalty On Closure");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["PenalityOnClosure"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString());
                    }
                    else
                    {
                        // if Penalty On Closure is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Penalty On Closure");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString());
                    }
                }
                #endregion
                #region interveneing Charge
                //if Interveneing Chrgs ispositive
                if (Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Interveneing Chrgs");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["InterveneingCharges"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString());
                    }
                    else
                    {
                        //if Interveneing Chrgs is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Interveneing Chrgs");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>"); NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString());
                    }
                }
                #endregion
                #region Delayed Finance Charges
                //if Addl Finance Charges is positive
                if (Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Delayed Finance Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["DelayedPaymentCharges"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString());
                    }
                    else
                    {
                        //if Addl Finance Charges is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Delayed Finance Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString());
                    }
                }
                #endregion

                #region CheqReturnCharges
                //if cheq return charges is positive
                if (Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Cheque return charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["Chqreturncharges"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString());
                    }
                    else
                    {
                        //if cheq return charges is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Cheque return charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString());
                    }
                }
                #endregion
                #region RepossessionExps
                //if Repossession Exps is positive
                if (Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Repossession Exps");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["RepossessionExps"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString());
                    }
                    else
                    {
                        //if Repossession Exps is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Repossession Exps");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString());
                    }
                }
                #endregion
                #region ParkingCharges
                //if ParkingCharges is positive
                if (Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Parking Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["ParkingCharges"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString());
                    }
                    else
                    {
                        //if Parking Charges is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Parking Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString());
                    }
                }
                #endregion
                #region Travellingdebits
                //if Travelling Debits is positive
                if (Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Travelling Debits");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["TravellingDebits"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString());
                    }
                    else
                    {
                        //if Travelling Debits is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Travelling Debits");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString());
                    }
                }
                #endregion
                #region BankCharges
                //if BankCharges is positive
                if (Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Bank Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["BankCharges"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString());
                    }
                    else
                    {
                        //if Bank Charges is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Bank Charges");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString());
                    }
                }
                #endregion
                #region InsurancePremium
                //if InsurancePremium is positive
                if (Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Insurance Premium");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["InsurancePremium"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString());
                    }
                    else
                    {
                        //if InsurancePremium is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Insurance Premium");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString());
                    }
                }
                #endregion
                #region MLSInsurancePremium
                //if MLSInsurancePremium is positive
                if (Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("MLS Insurance Premium");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["MLSInsurancePremium"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString());
                    }
                    else
                    {
                        //if MLSInsurancePremium is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("MLS Insurance Premium");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString());
                    }
                }
                #endregion
                #region AdvEMI
                //if AdvEMI is positive
                if (Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Adv EMI");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["AdvEMI"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString());
                    }
                    else
                    {
                        //if AdvEMI is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Adv EMI");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString());
                    }
                }
                #endregion
                #region SecurityBalance
                //if SecurityBalance is positive
                if (Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Security Balance");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["SecurityBalance"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString());
                    }
                    else
                    {
                        //if SecurityBalance is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Security Balance");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString());
                    }
                }
                #endregion
                #region SDRebate
                //if SDRebate is positive
                if (Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("SD Rebate");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["SDRebate"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString());
                    }
                    else
                    {
                        //if SDRebate is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("SD Rebate");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString());
                    }
                }
                #endregion
                #region OtherDebitsWaiver
                //if OtherDebitsWaiver is positive
                if (Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("Other Debits/Waiver");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["OtherDebitsWaiver"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString());
                    }
                    else
                    {
                        //if OtherDebitsWaiver is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("Other Debits/Waiver");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString());
                    }
                }
                #endregion
                #region SPLDeposit
                //if SPLDeposit is positive
                if (Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString()) != 0)
                {
                    if (Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString()) > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("SPL Deposit");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(dt.Rows[i]["SPLDeposit"].ToString());
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        PosTotal = PosTotal + Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString());
                    }
                    else
                    {
                        //if SPLDeposit is Negative
                        sb.Append("<tr>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append("SPL Deposit");
                        sb.Append("</td>");
                        sb.Append("<td>");
                        sb.Append(Convert.ToString(Math.Abs(Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString()))));
                        sb.Append("</td>");
                        sb.Append("</tr>");
                        NegTotal = NegTotal + Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString());
                    }
                }
                #endregion

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("</td>");
                if (PosTotal != 0)
                {
                    sb.Append("<td>");
                    sb.Append("<hr/>");
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td>");
                    //sb.Append("<hr/>");
                    sb.Append("</td>");
                }
                sb.Append("<td>");
                sb.Append("</td>");
                if (NegTotal != 0)
                {
                    sb.Append("<td>");
                    sb.Append("<hr/>");
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td>");
                    //sb.Append("<hr/>");
                    sb.Append("</td>");
                }
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td>");
                sb.Append("Total");
                sb.Append("</td>");
                if (PosTotal != 0)
                {
                    sb.Append("<td>");
                    sb.Append(Convert.ToString(PosTotal));
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td>");
                    //sb.Append(Convert.ToString(PosTotal));
                    sb.Append("</td>");
                }
                sb.Append("<td>");
                sb.Append("</td>");
                if (NegTotal != 0)
                {
                    sb.Append("<td>");
                    sb.Append(Convert.ToString(Math.Abs(NegTotal)));
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td>");
                    //sb.Append(Convert.ToString(PosTotal));
                    sb.Append("</td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td><b>");
                sb.Append("NET AMOUNT PAYABLE Rs.");
                sb.Append("</b></td>");
                sb.Append("<td><b>");
                sb.Append(Convert.ToInt32(PosTotal + NegTotal));
                sb.Append("</b></td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("<td>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("<div style='page-break-after: always;'></div>");
                #endregion
                #endregion
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            return sb;
        }
    }
}