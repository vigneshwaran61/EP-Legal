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
using XMLReaderClass;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.Transfer;

namespace AkshPatal.UI.Notice
{
    public partial class Notice : System.Web.UI.Page
    {
        Label lblError = new Label();
        RecallNoticeBal objRecallNoticeBal = null;
        clsLegal objLegal = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    BindDropDown();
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
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = Err;
                    return;
                }
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
                //lblMsg.Text = ex.Message.ToString();
            }
        }

        protected void GenerateHTML()
        {
            try
            {
                string Err = string.Empty;
                objRecallNoticeBal = new RecallNoticeBal();
                DataTable dtState = objRecallNoticeBal.GetRecallNoticeDetails(Convert.ToInt32(ddlYear.SelectedValue.ToString().Trim()), ddlMonth.SelectedValue.ToString().Trim(), ddlState.SelectedValue.ToString().Trim(), ref Err);
                DataTable dtBranch = GetBranch(dtState);
                DataTable dt = null;
                if (dtBranch.Rows.Count > 0)
                {
                    string strFilePath = string.Empty;

                    for (int i = 0; i < dtBranch.Rows.Count; i++)
                    {

                        dt = GetBranchWiseNotice(dtBranch.Rows[i]["Branch"].ToString().Trim(), dtState);

                        BindHTML(dt, dtBranch.Rows[i]["Branch"].ToString().Trim());

                    }

                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Blue;
                    lblError.Text = "Notice Generated Successfully.";
                }
                else
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Record Not Found.";
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }

        }

        protected StringBuilder GetHTMLFormatForTwoPage(DataTable dt, int i)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            string strPath = Request.PhysicalApplicationPath + "XML\\Report.xml";
            string[] strFormat = GetXMLData(strPath, 0);
            StringBuilder sb = new StringBuilder();
            try
            {
                #region Dynamic HTML File Creation
                string strName = string.Empty;
                string strSignature = string.Empty;
                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    strSignature = Server.MapPath(strFormat[17].ToString().Trim());
                }
                //string strSignature = Server.MapPath(strFormat[17].ToString().Trim());
                int Total = Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim());
                int Pos_Total = 0;
                int Neg_total = 0;
                int no = 1;

                #region FirstPage Master Table
                // sb.Append("<p style='page-break-after:always;'/>");
                sb.Append("<table BORDER='0' width='720px' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr>");
                sb.Append("	<td >");
                #region FirstPage first Child Table
                sb.Append("<table width='90%'  style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td width='1%'></td><td colspan='2' align='right'> Page 1 of 2</td></tr>");
                sb.Append("<tr ><td width='1%'></td><td align='center' valign='top' ><b>" + strFormat[0].ToString() + "</b></td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top'  >" + strFormat[1].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top' >" + strFormat[2].ToString() + ".</td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td width='1%'></td><td>");
                #region FirstPage Second Child Table
                sb.Append("<table width='100%' valign='top' cellspacing='0' cellpadding='0' BORDER='0' style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td colspan='2'>To,</td><td align='Right' >DATE - " + dt.Rows[i]["RecallDate"].ToString() + "</td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                strName = "borrower ";
                sb.Append("<tr><td width='1%'></td><td colspan='2' style='text-transform:capitalize'> " + no.ToString() + ". " + dt.Rows[i]["ApplicantName"].ToString() + "</td> </tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2' style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress1"].ToString() + "</td> </tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress2"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress3"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantState"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantPinCode"].ToString() + "</td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                no = no + 1;
                #region CoapplicantName
                if (dt.Rows[i]["CoapplicantName"].ToString().Trim() != "")
                {
                    strName = strName + ", co-borrower";
                    sb.Append("<tr><td width='1%'></td><td colspan='2'>" + no.ToString() + ". " + dt.Rows[i]["CoapplicantName"].ToString() + "</td> </tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress1"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress2"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress3"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoApplicantState"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoApplicantPinCode"].ToString() + "</td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    no = no + 1;
                }
                #endregion
                #region GurantorName
                if (dt.Rows[i]["GurantorName"].ToString().Trim() != "")
                {
                    strName = strName + " and guarantor";
                    sb.Append("<tr><td width='1%'></td><td colspan='2'> " + no.ToString() + ". " + dt.Rows[i]["GurantorName"].ToString() + "</td> </tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress1"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress2"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress3"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorState"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorPinCode"].ToString() + "</td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                }
                #endregion
                sb.Append("<tr><td width='1%'></td><td colspan='2'>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2'> <b> <u style='text-decoration: none;border-bottom:1px dashed;font-size:9pt'>" + strFormat[3].ToString() + "</u> " + dt.Rows[i]["ContractNumber"] + "</b></td></tr> ");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2'> <p  style='text-indent:50px'>" + strFormat[4].ToString() + dt.Rows[i]["ContractNumber"] + " dated " + dt.Rows[i]["ContractDate"].ToString() + " " + strFormat[5].ToString() + " " + strName + " " + strFormat[6].ToString().Trim());
                if ((dt.Rows[i]["AssetName"].ToString().Trim() != "") && (dt.Rows[i]["AssetName"].ToString().Trim() != "N/A"))
                {
                    sb.Append(" </br> Make " + dt.Rows[i]["AssetName"] + "");
                }
                if ((dt.Rows[i]["RegnNo"].ToString().Trim() != "") && (dt.Rows[i]["RegnNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append(" Regn. No.  " + dt.Rows[i]["RegnNo"] + "");
                }
                if ((dt.Rows[i]["EngineNo"].ToString().Trim() != "") && (dt.Rows[i]["EngineNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append("</br> Engine No. - " + dt.Rows[i]["EngineNo"] + " ");
                }
                if ((dt.Rows[i]["ChasisNo"].ToString().Trim() != "") && (dt.Rows[i]["ChasisNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append("and chasis No.-" + dt.Rows[i]["ChasisNo"] + "</p></td></tr>");
                }
                sb.Append("<tr><td>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'><Td colspan='2'><p  style='text-indent:50px'> " + strFormat[7].ToString() + " " + dt.Rows[i]["PRDCTY"] + " " + strFormat[8].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("<tr><td width='1%'><Td colspan='2'><p  style='text-indent:50px'> " + strFormat[9].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("<tr><td width='1%'><Td colspan='2'><p  style='text-indent:50px'> " + strFormat[10].ToString() + "<span class='WebRupee'>Rs</span> " + dt.Rows[i]["SumOfContractValue"].ToString() + strFormat[11].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion FirstPage Second Child Table
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion FirstPage First Child Table
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion FirstPage Master Table

                #region SecondPage
                sb.Append("<p style='page-break-after:always;'/>");
                #region SecondPage Master Table
                sb.Append("<table BORDER='0' width='720px' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr>");
                sb.Append("	<td >");
                #region SecondPage first Child Table
                sb.Append("<table width='90%'  style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td width='1%'></td><td colspan='2' align='right'> Page 2 of 2</td></tr>");
                sb.Append("<tr ><td width='1%'></td><td align='center' valign='top' ><b>" + strFormat[0].ToString() + "</b></td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top'  >" + strFormat[1].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top' >" + strFormat[2].ToString() + ".</td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr>");
                sb.Append("<tr><td width='1%'></td><td>");
                #region SecondPage Second Child Table
                sb.Append("<table width='100%' cellspacing='0'  cellpadding='0' BORDER='0' style='font-size:8pt;font-family:Verdana' >");
                sb.Append("<tr><td width='1%'></td><td style='font-weight:bold;font-size:8pt'>Name</td><td style='font-weight:bold;font-size:8pt'>Contract No.</td><td style='font-weight:bold;font-size:8pt'>Recall Date</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='font-weight:bold;font-size:8pt'>-------------</td><td style='font-weight:bold;font-size:8pt'>-----------------</td><td style='font-weight:bold;font-size:8pt'>----------------------</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='font-size:8pt'>" + dt.Rows[i]["ApplicantName"] + "</td><td style='font-size:8pt'>" + dt.Rows[i]["ContractNumber"] + "</td><td style='font-size:8pt'>" + dt.Rows[i]["RecallDate"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("<tr><td width='1%'></td><td colspan='3' style='font-weight:bold;font-size:8pt'> " + strFormat[12].ToString() + " " + dt.Rows[i]["ContractNumber"] + " " + strFormat[13].ToString().Trim() + " " + dt.Rows[i]["RecallDate"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'>---------------------------------------------------------------------------------------------------------------------------</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'><table width='100%' style='font-size:8pt'  align='center'>");
                sb.Append("<tr><td width='1%'></td><td>DUE HEAD</td><td>AMOUNT(Rs.)</td><td>DEDUCTIONS HEAD</td><td>AMOUNT(Rs.)</td></tr>");
                sb.Append("<tr><td width='1%'></td><td>-----------------</td><td>----------------</td><td>---------------------</td><td>----------------</td></tr>");
                #region AmountOutstanding
                if (dt.Rows[i]["AmountOutstanding"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()) < 0)
                    {
                        Neg_total = Math.Abs(Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td></td><td></td><td>Amount Outstanding</td><td >" + dt.Rows[i]["AmountOutstanding"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Amount Outstanding</td><td>" + dt.Rows[i]["AmountOutstanding"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion AmountOutstanding
                #region FuturePrincipleLoan
                if (dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Future Principal Loan</td><td>" + dt.Rows[i]["FuturePrincipleLoan"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Future Principal Loan</td><td>" + dt.Rows[i]["FuturePrincipleLoan"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion FuturePrincipleLoan
                #region PenalityOnClosure
                if (dt.Rows[i]["PenalityOnClosure"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Penalty On Closure</td><td>" + dt.Rows[i]["PenalityOnClosure"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Penalty On Closure</td><td>" + dt.Rows[i]["PenalityOnClosure"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion PenalityOnClosure
                #region InterveneingCharges
                if (dt.Rows[i]["InterveneingCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Interveneing Chrgs</td><td>" + dt.Rows[i]["InterveneingCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Interveneing Chrgs</td><td>" + dt.Rows[i]["InterveneingCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion InterveneingCharges
                #region DelayedPaymentCharges
                if (dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Delayed Payment Chrgs</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Delayed Payment Chrgs</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion DelayedPaymentCharges
                #region Chqreturncharges
                if (dt.Rows[i]["Chqreturncharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Cheque return charges</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Cheque return charges</td><td>" + dt.Rows[i]["Chqreturncharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion Chqreturncharges
                #region RepossessionExps
                if (dt.Rows[i]["RepossessionExps"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Repossession Exps</td><td>" + dt.Rows[i]["RepossessionExps"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Repossession Exps</td><td>" + dt.Rows[i]["RepossessionExps"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion RepossessionExps
                #region ParkingCharges
                if (dt.Rows[i]["ParkingCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Parking Charges</td><td>" + dt.Rows[i]["ParkingCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Parking Charges</td><td>" + dt.Rows[i]["ParkingCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion ParkingCharges
                #region TravellingDebits
                if (dt.Rows[i]["TravellingDebits"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Travelling Debits</td><td>" + dt.Rows[i]["TravellingDebits"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Travelling Debits</td><td>" + dt.Rows[i]["TravellingDebits"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion TravellingDebits
                #region BankCharges
                if (dt.Rows[i]["BankCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Bank Charges</td><td>" + dt.Rows[i]["BankCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Bank Charges</td><td>" + dt.Rows[i]["BankCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion BankCharges
                #region InsurancePremium
                if (dt.Rows[i]["InsurancePremium"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Insurance Premium</td><td>" + dt.Rows[i]["InsurancePremium"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>nsurance Premium</td><td>" + dt.Rows[i]["InsurancePremium"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion InsurancePremium
                #region MLSInsurancePremium
                if (dt.Rows[i]["MLSInsurancePremium"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>MLS Insurance Premium</td><td>" + dt.Rows[i]["MLSInsurancePremium"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>MLS Insurance Premium</td><td>" + dt.Rows[i]["MLSInsurancePremium"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion MLSInsurancePremium
                #region AdvEMI
                if (dt.Rows[i]["AdvEMI"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Adv EMI</td><td>" + dt.Rows[i]["AdvEMI"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Adv EMI</td><td>" + dt.Rows[i]["AdvEMI"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion AdvEMI
                #region SecurityBalance
                if (dt.Rows[i]["SecurityBalance"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Security Balance</td><td>" + dt.Rows[i]["SecurityBalance"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Security Balance</td><td>" + dt.Rows[i]["SecurityBalance"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion SecurityBalance
                #region SDRebate
                if (dt.Rows[i]["SDRebate"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>SD Rebate</td><td>" + dt.Rows[i]["SDRebate"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>SD Rebate</td><td>" + dt.Rows[i]["SDRebate"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion
                #region OtherDebitsWaiver
                if (dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Other Debits/Waiver</td><td>" + dt.Rows[i]["OtherDebitsWaiver"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Other Debits/Waiver</td><td>" + dt.Rows[i]["OtherDebitsWaiver"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion OtherDebitsWaiver
                #region SPLDeposit
                if (dt.Rows[i]["SPLDeposit"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>SPL Deposit</td><td>" + dt.Rows[i]["SPLDeposit"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>SPL Deposit</td><td>" + dt.Rows[i]["SPLDeposit"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion SPLDeposit
                #region Total
                sb.Append("<tr><td width='1%'></td><td></td><td>---------------------</td><td colspan='2'></td></tr>");
                if ((Pos_Total > 0) && (Neg_total > 0))
                {

                    sb.Append("<tr><td width='1%'></td><td align='center'>Total</td><td>" + Pos_Total.ToString() + "</td><td >Total</td><td>" + Neg_total.ToString() + "</td></tr>");
                }
                else if ((Pos_Total > 0) && (Neg_total <= 0))
                {
                    sb.Append("<tr><td width='1%'></td><td align='center'>Total</td><td>" + Pos_Total.ToString() + "</td><td ></td><td></td></tr>");
                }
                else if ((Pos_Total > 0) && (Neg_total <= 0))
                {
                    sb.Append("<tr><td width='1%'></td><td align='center'></td><td></td><td >Total</td><td>" + Neg_total.ToString() + "</td></tr>");
                }

                sb.Append("<tr><td>&nbsp;</td></tr> ");

                sb.Append("<tr><td width='1%'></td><td align='center' style='font-weight:bold'>NET AMOUNT PAYABLE Rs.</td><td>" + (Pos_Total - Neg_total).ToString() + "</td><td colspan='2'></td></tr>");
                #endregion Total

                sb.Append("</table>");
                sb.Append("<tr><td>&nbsp;</td></tr> ");
                sb.Append(" <tr><Td><br></td></tr>");
                sb.Append(" <tr><Td><br></td></tr>");
                if (dt.Rows[i]["SumOfContractValue"].ToString() == (Pos_Total - Neg_total).ToString())
                {
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[14].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td><img width='100px' height='38px' src='" + strSignature + "' /></td></tr> ");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr> ");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[15].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[16].ToString() + "</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td width='1%'></td><td colspan='3'><h4>************** MISMATCH ****************</h4></td></tr>");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr> ");
                }
                sb.Append("</table>");
                #endregion SecondPage Second Child

                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion SecondPage First  Child Table
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                #endregion SecondPage Master Table
                #endregion SeconPage

                no = 0;

                #endregion
                strName = "";
            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            return sb;
        }

        protected StringBuilder GetHTMLFormatForOnePage(DataTable dt, int i)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            string strPath = Request.PhysicalApplicationPath + "\\XML\\Report.xml";
            string[] strFormat = GetXMLData(strPath, 0);
            StringBuilder sb = new StringBuilder();
            try
            {
                #region Dynamic HTML File Creation
                string strName = string.Empty;
                string strSignature = string.Empty;
                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    strSignature = Server.MapPath(strFormat[17].ToString().Trim());
                }
                //string strSignature = Server.MapPath(strFormat[17].ToString().Trim());
                int Total = Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()) + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim());
                int Pos_Total = 0;
                int Neg_total = 0;
                int no = 1;

                #region FirstPage Master Table
                // sb.Append("<p style='page-break-after:always;'/>");
                sb.Append("<table BORDER='0' width='720px' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr>");
                sb.Append("	<td >");
                #region FirstPage first Child Table
                sb.Append("<table width='90%'  style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td width='1%'></td><td colspan='2' align='right'> Page 1 of 1</td></tr>");
                sb.Append("<tr ><td width='1%'></td><td align='center' valign='top' ><b>" + strFormat[0].ToString() + "</b></td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top'  >" + strFormat[1].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td align='center' valign='top' >" + strFormat[2].ToString() + ".</td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td width='1%'></td><td>");
                #region FirstPage Second Child Table
                sb.Append("<table width='100%' valign='top' cellspacing='0' cellpadding='0' BORDER='0' style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td colspan='2'>To,</td><td align='Right' >DATE - " + dt.Rows[i]["RecallDate"].ToString() + "</td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                sb.Append("<tr><td><br></td></tr>");
                strName = "borrower ";
                sb.Append("<tr><td width='1%'></td><td colspan='2' style='text-transform:capitalize'> " + no.ToString() + ". " + dt.Rows[i]["ApplicantName"].ToString() + "</td> </tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2' style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress1"].ToString() + "</td> </tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress2"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantAddress3"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantState"].ToString() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td style='text-transform:capitalize'>" + dt.Rows[i]["ApplicantPinCode"].ToString() + "</td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                no = no + 1;
                #region CoapplicantName
                if (dt.Rows[i]["CoapplicantName"].ToString().Trim() != "")
                {
                    strName = "borrower and co-borrower";
                    sb.Append("<tr><td width='1%'></td><td colspan='2'>" + no.ToString() + ". " + dt.Rows[i]["CoapplicantName"].ToString() + "</td> </tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress1"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress2"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoapplicantAddress3"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoApplicantState"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["CoApplicantPinCode"].ToString() + "</td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    no = no + 1;
                }
                #endregion
                #region GurantorName
                if (dt.Rows[i]["GurantorName"].ToString().Trim() != "")
                {
                    strName = "borrower , co-borrower and guarantor";
                    sb.Append("<tr><td width='1%'></td><td colspan='2'> " + no.ToString() + ". " + dt.Rows[i]["GurantorName"].ToString() + "</td> </tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress1"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress2"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorAddress3"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorState"].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td>" + dt.Rows[i]["GurantorPinCode"].ToString() + "</td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                    sb.Append(" <tr><td><br></td></tr>");
                }
                #endregion
                sb.Append("<tr><td width='1%'></td><td colspan='2'>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2'> <b> <u style='text-decoration: none;border-bottom:1px dashed;font-size:9pt'>" + strFormat[3].ToString() + "</u> " + dt.Rows[i]["ContractNumber"] + "</b></td></tr> ");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append(" <tr><td><br></td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='2'> <p  style='text-indent:50px'>" + strFormat[4].ToString() + dt.Rows[i]["ContractNumber"] + " dated " + dt.Rows[i]["ContractDate"].ToString() + " " + strFormat[5].ToString() + " " + strName + " " + strFormat[6].ToString().Trim());
                if ((dt.Rows[i]["AssetName"].ToString().Trim() != "") && (dt.Rows[i]["AssetName"].ToString().Trim() != "N/A"))
                {
                    sb.Append(" </br> Make " + dt.Rows[i]["AssetName"] + "");
                }
                if ((dt.Rows[i]["RegnNo"].ToString().Trim() != "") && (dt.Rows[i]["RegnNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append(" Regn. No.  " + dt.Rows[i]["RegnNo"] + "");
                }
                if ((dt.Rows[i]["EngineNo"].ToString().Trim() != "") && (dt.Rows[i]["EngineNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append("</br> Engine No. - " + dt.Rows[i]["EngineNo"] + " ");
                }
                if ((dt.Rows[i]["ChasisNo"].ToString().Trim() != "") && (dt.Rows[i]["ChasisNo"].ToString().Trim() != "N/A"))
                {
                    sb.Append("and chasis No.-" + dt.Rows[i]["ChasisNo"] + "</p></td></tr>");
                }
                sb.Append("<tr><td>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'><Td colspan='2'><p  style='text-indent:50px'> " + strFormat[7].ToString() + " " + dt.Rows[i]["PRDCTY"] + " " + strFormat[8].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("<tr><td width='1%'><Td colspan='2'><p  style='text-indent:50px'> " + strFormat[9].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("<tr><td width='1%'><td colspan='2'><p  style='text-indent:50px'> " + strFormat[10].ToString() + "<span class='WebRupee'>Rs</span> " + dt.Rows[i]["SumOfContractValue"].ToString() + strFormat[11].ToString() + "</p></td></tr>");
                sb.Append("<tr><td><br></td></tr> ");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td width='1%'><td colspan='2'>");

                /*************************************CALCULATION**************************************************************/
                sb.Append("<table width='100%' cellspacing='0'  cellpadding='0' BORDER='0' style='font-size:8pt;font-family:Verdana' >");

                sb.Append("<tr><td width='1%'></td><td colspan='3' style='font-weight:bold;font-size:8pt'> " + strFormat[12].ToString() + " " + dt.Rows[i]["ContractNumber"] + " " + strFormat[13].ToString().Trim() + " " + dt.Rows[i]["RecallDate"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'>---------------------------------------------------------------------------------------------------------------------------</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr>");
                sb.Append("<tr><td width='1%'></td><td colspan='3'>");
                /*******************************************CALCULATION Sub TABLE ***************************************************/
                sb.Append("<table width='100%' style='font-size:8pt'  align='center'>");
                sb.Append("<tr><td width='1%'></td><td>DUE HEAD</td><td>AMOUNT(Rs.)</td><td>DEDUCTIONS HEAD</td><td>AMOUNT(Rs.)</td></tr>");
                sb.Append("<tr><td width='1%'></td><td>-----------------</td><td>----------------</td><td>---------------------</td><td>----------------</td></tr>");
                #region AmountOutstanding
                if (dt.Rows[i]["AmountOutstanding"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()) < 0)
                    {
                        Neg_total = Math.Abs(Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td></td><td></td><td>Amount Outstanding</td><td >" + dt.Rows[i]["AmountOutstanding"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Amount Outstanding</td><td>" + dt.Rows[i]["AmountOutstanding"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion AmountOutstanding
                #region FuturePrincipleLoan
                if (dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Future Principal Loan</td><td>" + dt.Rows[i]["FuturePrincipleLoan"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Future Principal Loan</td><td>" + dt.Rows[i]["FuturePrincipleLoan"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion FuturePrincipleLoan
                #region PenalityOnClosure
                if (dt.Rows[i]["PenalityOnClosure"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Penalty On Closure</td><td>" + dt.Rows[i]["PenalityOnClosure"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Penalty On Closure</td><td>" + dt.Rows[i]["PenalityOnClosure"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion PenalityOnClosure
                #region InterveneingCharges
                if (dt.Rows[i]["InterveneingCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Interveneing Chrgs</td><td>" + dt.Rows[i]["InterveneingCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Interveneing Chrgs</td><td>" + dt.Rows[i]["InterveneingCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion InterveneingCharges
                #region DelayedPaymentCharges
                if (dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Delayed Payment Chrgs</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Delayed Payment Chrgs</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion DelayedPaymentCharges
                #region Chqreturncharges
                if (dt.Rows[i]["Chqreturncharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Cheque return charges</td><td>" + dt.Rows[i]["DelayedPaymentCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Cheque return charges</td><td>" + dt.Rows[i]["Chqreturncharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion Chqreturncharges
                #region RepossessionExps
                if (dt.Rows[i]["RepossessionExps"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Repossession Exps</td><td>" + dt.Rows[i]["RepossessionExps"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Repossession Exps</td><td>" + dt.Rows[i]["RepossessionExps"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion RepossessionExps
                #region ParkingCharges
                if (dt.Rows[i]["ParkingCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Parking Charges</td><td>" + dt.Rows[i]["ParkingCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Parking Charges</td><td>" + dt.Rows[i]["ParkingCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion ParkingCharges
                #region TravellingDebits
                if (dt.Rows[i]["TravellingDebits"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Travelling Debits</td><td>" + dt.Rows[i]["TravellingDebits"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Travelling Debits</td><td>" + dt.Rows[i]["TravellingDebits"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion TravellingDebits
                #region BankCharges
                if (dt.Rows[i]["BankCharges"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Bank Charges</td><td>" + dt.Rows[i]["BankCharges"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Bank Charges</td><td>" + dt.Rows[i]["BankCharges"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion BankCharges
                #region InsurancePremium
                if (dt.Rows[i]["InsurancePremium"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Insurance Premium</td><td>" + dt.Rows[i]["InsurancePremium"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>nsurance Premium</td><td>" + dt.Rows[i]["InsurancePremium"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion InsurancePremium
                #region MLSInsurancePremium
                if (dt.Rows[i]["MLSInsurancePremium"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>MLS Insurance Premium</td><td>" + dt.Rows[i]["MLSInsurancePremium"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>MLS Insurance Premium</td><td>" + dt.Rows[i]["MLSInsurancePremium"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion MLSInsurancePremium
                #region AdvEMI
                if (dt.Rows[i]["AdvEMI"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Adv EMI</td><td>" + dt.Rows[i]["AdvEMI"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Adv EMI</td><td>" + dt.Rows[i]["AdvEMI"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion AdvEMI
                #region SecurityBalance
                if (dt.Rows[i]["SecurityBalance"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Security Balance</td><td>" + dt.Rows[i]["SecurityBalance"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Security Balance</td><td>" + dt.Rows[i]["SecurityBalance"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion SecurityBalance
                #region SDRebate
                if (dt.Rows[i]["SDRebate"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>SD Rebate</td><td>" + dt.Rows[i]["SDRebate"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>SD Rebate</td><td>" + dt.Rows[i]["SDRebate"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion
                #region OtherDebitsWaiver
                if (dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>Other Debits/Waiver</td><td>" + dt.Rows[i]["OtherDebitsWaiver"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>Other Debits/Waiver</td><td>" + dt.Rows[i]["OtherDebitsWaiver"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion OtherDebitsWaiver
                #region SPLDeposit
                if (dt.Rows[i]["SPLDeposit"].ToString().Trim() != "0")
                {
                    if (Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim()) < 0)
                    {
                        Neg_total = Neg_total + Math.Abs(Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim()));
                        sb.Append("<tr><td width='1%'></td><td colspan='2'></td><td>SPL Deposit</td><td>" + dt.Rows[i]["SPLDeposit"].ToString() + "</td></tr>");
                    }
                    else
                    {
                        Pos_Total = Pos_Total + Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim());
                        sb.Append("<tr><td width='1%'></td><td>SPL Deposit</td><td>" + dt.Rows[i]["SPLDeposit"].ToString() + "</td><td colspan='2'></td></tr>");
                    }
                }
                #endregion SPLDeposit
                #region Total
                sb.Append("<tr><td width='1%'></td><td></td><td>---------------------</td><td colspan='2'></td></tr>");
                if ((Pos_Total > 0) && (Neg_total > 0))
                {
                    sb.Append("<tr><td width='1%'></td><td align='center'>Total</td><td>" + Pos_Total.ToString() + "</td><td >Total</td><td>" + Neg_total.ToString() + "</td></tr>");
                }
                else if ((Pos_Total > 0) && (Neg_total <= 0))
                {
                    sb.Append("<tr><td width='1%'></td><td align='center'>Total</td><td>" + Pos_Total.ToString() + "</td><td ></td><td></td></tr>");
                }
                else if ((Pos_Total > 0) && (Neg_total <= 0))
                {
                    sb.Append("<tr><td width='1%'></td><td align='center'></td><td></td><td >Total</td><td>" + Neg_total.ToString() + "</td></tr>");
                }

                sb.Append("<tr><td>&nbsp;</td></tr> ");

                sb.Append("<tr><td width='1%'></td><td align='center' style='font-weight:bold'>NET AMOUNT PAYABLE Rs.</td><td>" + (Pos_Total - Neg_total).ToString() + "</td><td colspan='2'></td></tr>");
                #endregion Total
                sb.Append("</table>");
                /*******************************************END CALCULATION Sub TABLE ***************************************************/
                sb.Append("</td></tr> ");
                sb.Append("<tr><td>&nbsp;</td></tr> ");
                sb.Append(" <tr><Td><br></td></tr>");
                sb.Append(" <tr><Td><br></td></tr>");
                if (dt.Rows[i]["SumOfContractValue"].ToString() == (Pos_Total - Neg_total).ToString())
                {
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[14].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td><img width='100px' height='38px' src='" + strSignature + "' /></td></tr> ");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr> ");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[15].ToString() + "</td></tr>");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'> " + strFormat[16].ToString() + "</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td width='1%'></td><td colspan='3'><h4************** MISMATCH ****************</h4></td></tr>");
                    sb.Append("<tr><td width='1%'></td><td colspan='3'>&nbsp;</td></tr> ");
                }
                sb.Append("</table>");
                /*******************************************END CALCULATION  ***************************************************/
                sb.Append("</td></tr> ");
                sb.Append("</table>");
                #endregion FirstPage Second Child Table
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                #endregion FirstPage First Child Table
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                #endregion FirstPage Master Table



                no = 0;

                #endregion

            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            return sb;
        }

        protected void BindHTML(DataTable dt, string strBranchName)
        {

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
                    int Pos_Count = 0;
                    int Neg_Count = 0;
                    if (dt.Rows[i]["ApplicantName"].ToString().Trim() != "")
                    {
                        count = count + 1;

                        #region AmountOutstanding
                        if (dt.Rows[i]["AmountOutstanding"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["AmountOutstanding"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion AmountOutstanding

                        #region FuturePrincipleLoan
                        if (dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["FuturePrincipleLoan"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion FuturePrincipleLoan

                        #region PenalityOnClosure
                        if (dt.Rows[i]["PenalityOnClosure"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["PenalityOnClosure"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion PenalityOnClosure

                        #region InterveneingCharges
                        if (dt.Rows[i]["InterveneingCharges"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["InterveneingCharges"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion InterveneingCharges

                        #region DelayedPaymentCharges
                        if (dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["DelayedPaymentCharges"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion DelayedPaymentCharges

                        #region Chqreturncharges
                        if (dt.Rows[i]["Chqreturncharges"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["Chqreturncharges"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion Chqreturncharges

                        #region RepossessionExps
                        if (dt.Rows[i]["RepossessionExps"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["RepossessionExps"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion RepossessionExps

                        #region ParkingCharges
                        if (dt.Rows[i]["ParkingCharges"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["ParkingCharges"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion ParkingCharges

                        #region TravellingDebits
                        if (dt.Rows[i]["TravellingDebits"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["TravellingDebits"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion TravellingDebits

                        #region BankCharges
                        if (dt.Rows[i]["BankCharges"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["BankCharges"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion BankCharges

                        #region InsurancePremium
                        if (dt.Rows[i]["InsurancePremium"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["InsurancePremium"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion InsurancePremium

                        #region MLSInsurancePremium
                        if (dt.Rows[i]["MLSInsurancePremium"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["MLSInsurancePremium"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion MLSInsurancePremium

                        #region AdvEMI
                        if (dt.Rows[i]["AdvEMI"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["AdvEMI"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion AdvEMI

                        #region SecurityBalance
                        if (dt.Rows[i]["SecurityBalance"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["SecurityBalance"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion SecurityBalance

                        #region SDRebate
                        if (dt.Rows[i]["SDRebate"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["SDRebate"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion

                        #region OtherDebitsWaiver
                        if (dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["OtherDebitsWaiver"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion OtherDebitsWaiver

                        #region SPLDeposit
                        if (dt.Rows[i]["SPLDeposit"].ToString().Trim() != "0")
                        {
                            if (Convert.ToInt32(dt.Rows[i]["SPLDeposit"].ToString().Trim()) < 0)
                            {
                                Neg_Count = Neg_Count + 1;
                            }
                            else
                            {
                                Pos_Count = Pos_Count + 1;
                            }
                        }
                        #endregion SPLDeposit
                    }
                    if (dt.Rows[i]["GurantorName"].ToString().Trim() != "")
                    {
                        count = count + 1;
                    }
                    if (dt.Rows[i]["CoapplicantName"].ToString().Trim() != "")
                    {
                        count = count + 1;
                    }
                    strFilePath_one = GetFilePath("OneParty");
                    if (count == 1)
                    {
                        strFilePath_one = GetFilePath("OneParty");
                        sb_One.Append("<html>");
                        sb_One.Append("<head>");
                        sb_One.Append("<link rel='stylesheet' type='text/css' href='http://cdn.webrupee.com/font'/>");
                        sb_One.Append("</head>");
                        sb_One.Append("<body >");

                        sb_One.Append("<p style='page-break-after:always;'/>");
                        if ((count == 1) && (Pos_Count < 3) && (Neg_Count < 3))
                        {
                            sb_One.Append(GetHTMLFormatForOnePage(dt, i).ToString());
                        }
                        else
                        {
                            sb_One.Append(GetHTMLFormatForTwoPage(dt, i).ToString());
                        }
                        sb_One.Append("</body></html>");
                    }
                    else if (count == 2)
                    {
                        //strFilePath_Two = GetFilePath("TwoParty");
                        sb_Two.Append("<html>");
                        sb_Two.Append("<head>");
                        sb_Two.Append("<link rel='stylesheet' type='text/css' href='http://cdn.webrupee.com/font'/>");
                        sb_Two.Append("</head>");
                        sb_Two.Append("<body >");

                        sb_Two.Append("<p style='page-break-after:always;'/>");
                        sb_Two.Append(GetHTMLFormatForTwoPage(dt, i).ToString());
                        sb_Two.Append("</body></html>");
                    }
                    else if (count == 3)
                    {
                        //strFilePath_Three = GetFilePath("ThreeParty");
                        sb_Three.Append("<html>");
                        sb_Three.Append("<head>");
                        sb_Three.Append("<link rel='stylesheet' type='text/css' href='http://cdn.webrupee.com/font'/>");
                        sb_Three.Append("</head>");
                        sb_Three.Append("<body >");

                        sb_Three.Append("<p style='page-break-after:always;'/>");
                        sb_Three.Append(GetHTMLFormatForTwoPage(dt, i).ToString());
                        sb_Three.Append("</body></html>");
                    }



                }
                StreamWriter sw;
                string strHTMLfilePath;
                strHTMLfilePath = strFilePath_one + "\\" + strBranchName + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                if (!string.IsNullOrEmpty(sb_One.ToString().Trim()))
                {
                    // strHTMLfilePath = strFilePath_one + "\\" + strBranchName + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                    sw = new StreamWriter(strHTMLfilePath, true);
                    sw.Write(Convert.ToString(sb_One));
                    sw.Close();
                }

                if (!string.IsNullOrEmpty(sb_Two.ToString().Trim()))
                {
                    // strHTMLfilePath = strFilePath_Two + "\\" + strBranchName + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                    sw = new StreamWriter(strHTMLfilePath, true);
                    sw.Write(Convert.ToString(sb_Two));
                    sw.Close();
                }

                if (!string.IsNullOrEmpty(sb_Three.ToString().Trim()))
                {
                    // strHTMLfilePath = strFilePath_Three + "\\" + strBranchName + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                    sw = new StreamWriter(strHTMLfilePath, true);
                    sw.Write(Convert.ToString(sb_Three));
                    sw.Close();
                }

            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            //return sb;
        }

        protected string[] GetXMLData(string strPath, int i)
        {
            string[] strFormat = null;
            try
            {

                string AllValue = XMLReaderClass.XMLReaderClass.ReadXML(1, strPath);
                string[] XML_MailValue_Arr = AllValue.Split('|');
                if (XML_MailValue_Arr.Length > 1)
                {
                    strFormat = XML_MailValue_Arr;
                }

            }
            catch (Exception ex)
            {
                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
            return strFormat;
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
                }
                else if (ddlMonth.SelectedValue == "0")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select Month";
                }
                else if (ddlState.SelectedValue == "0")
                {
                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Please select State";
                }
                else
                {
                    GenerateHTML();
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

        protected string GetFilePath(string strPath)
        {
            string strFilePath = string.Empty;
            try
            {
                //  strFilePath = Request.PhysicalApplicationPath + "\\NOTICE\\"  + ddlYear.SelectedItem.Text.Trim();
                strFilePath = Convert.ToString(ConfigurationManager.AppSettings["NOTICE"]) + "\\" + ddlYear.SelectedItem.Text.Trim();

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

                foreach (DataRow row in dt.Rows)
                {
                    string rowValue = row["Branch"] as String;

                    if (rowValue.Contains(filter))
                    {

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
    }
}