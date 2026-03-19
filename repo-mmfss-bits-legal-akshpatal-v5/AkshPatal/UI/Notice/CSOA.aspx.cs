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
using AkshPatal.Transfer;

namespace AkshPatal.UI.Notice
{
    public partial class CSOA : System.Web.UI.Page
    {
        RecallNoticeBal objRecallNoticeBal = null;
        clsLegal objLegal = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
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
                    lblMsg.Text = Err;
                    return;
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void GenerateHTML()
        {
            try
            {
                string Err = string.Empty;
                objRecallNoticeBal = new RecallNoticeBal();
                DataTable dtState = objRecallNoticeBal.GetCSOADetails(Convert.ToInt32(ddlYear.SelectedValue.ToString().Trim()), ddlMonth.SelectedValue.ToString().Trim(), ddlState.SelectedValue.ToString().Trim(), ref Err);
                DataTable dtBranch = GetBranch(dtState);
                DataTable dt = null;

                string strFilePath = GetFilePath();

                for (int i = 0; i < dtBranch.Rows.Count; i++)
                {
                    string strHTMLfilePath = strFilePath + "\\" + dtBranch.Rows[i]["Branch"].ToString().Trim() + "-" + ddlYear.SelectedItem.Text.Trim() + "-" + ddlMonth.SelectedItem.Text.Trim() + ".html";
                    dt = GetBranchWiseNotice(dtBranch.Rows[i]["Branch"].ToString().Trim(), dtState);
                    StreamWriter sw = new StreamWriter(strHTMLfilePath);
                    StringBuilder sb = BindHTML(dt);
                    sw.Write(Convert.ToString(sb));
                    sw.Close();
                }
                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = "Successfully Done.";
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               
            }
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
                sb.Append("	<td valign='top' >");
                #region FirstPage first Child Table
                sb.Append("<table width='95%'  style='font-size:9pt;font-family:Verdana' >");
                sb.Append("<tr><td valign='top' width='1%'></td><td valign='top' colspan='2' align='right'> Page 1 of 1</td></tr>");
                sb.Append("<tr ><td valign='top' width='1%'></td><td valign='top' align='center' valign='top' ><b>" + strFormat[0].ToString() + "</b></td></tr>");
                sb.Append("<tr><td valign='top' width='1%'></td><td valign='top' align='center' valign='top'  >" + strFormat[1].ToString() + "</td></tr>");
                sb.Append("<tr><td valign='top' width='1%'></td><td valign='top' align='center' valign='top' >" + strFormat[2].ToString() + ".</td></tr>");
                sb.Append("<tr><td valign='top' ><br></td></tr>");
                sb.Append("<tr><td valign='top' ><br></td></tr>");
                sb.Append("<tr><td valign='top' ><br></td></tr>");
                sb.Append("<tr><td valign='top' width='1%'></td><td valign='top' >");
                #region SecondChild Table
                sb.Append("<table BORDER='0' width='100%' align='center'  style='font-size:8pt;font-family:Verdana'>");
                #region Sub-Header Table
                sb.Append("<tr><td><table BORDER='0' width='100%' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr>");
                sb.Append("<td valign='top'  width='60%' style='font-size:9pt;font-family:Verdana'>MMFSL-REPORT  S T A T E M E N T    O F    A C C O U N T</td><td valign='top' width='20%' colspan='2'>   Date:  " + dt.Rows[i]["SettlementDate"].ToString().Trim() + "</td><td valign='top'  align='right' colspan='4'>  User ID: HOSUN  </td></tr>");
                sb.Append("<tr><td valign='top' colspan='7'><hr style='color:black;height:1px' /> </td></tr>");
                sb.Append("<tr><td valign='top' width='15%'>Contract No</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left' width='25%' >" + dt.Rows[i]["ContractNo"].ToString().Trim() + "</td><td valign='top' align='left'>ContractDate</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left'>" + dt.Rows[i]["ContractDate"].ToString().Trim() + "</td><td valign='top' align='left'>Contract Type</td><td valign='top' >:</td><td valign='top' >NEW</td></tr>");
                sb.Append("<tr>");
                sb.Append("</table></td></tr>");
                #endregion
                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");
                sb.Append("<td valign='top'  align='center' style='font-size:9pt;font-family:Verdana'>Customer Details</td></tr>");
                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");

                #region Customer Table
                sb.Append("<tr><td><table BORDER='0' width='100%' align='center'  style='font-size:8pt;font-family:Verdana'>");


                sb.Append("<tr><td valign='top' align='left'>Customer Name</td><td valign='top' >:</td><td valign='top' align='left' colspan='2'>" + dt.Rows[i]["ApplicantName"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>Branch</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["BRANCHNAME"].ToString().Trim() + "</td><td valign='top' >Cutoff Date</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["ContractDate"].ToString().Trim() + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td valign='top' >Place</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left' colspan='2'>" + dt.Rows[i]["ApplicantPlace"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>PostOffice</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["ApplicantPostOffice"].ToString().Trim() + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td valign='top' align='left'>RoadName</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left' colspan='2'>" + dt.Rows[i]["ApplicantRoad_Name"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>Landmark</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left'>" + dt.Rows[i]["ApplicantLandMark"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' align='left'>City/Town/Village</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' align='left' colspan='2'>" + dt.Rows[i]["ApplicantCity_Village"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>State</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["ApplicantState_Code"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>District</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["ApplicantDistrict_Code"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' align='left'>Taluk</td><td valign='top' >:</td><td valign='top' align='left' colspan='2'>" + dt.Rows[i]["ApplicantTaluk"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>Pincode</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["ApplicantPinCode"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' >Residence No</td><td valign='top' >:</td><td valign='top' align='left' colspan='2'>" + dt.Rows[i]["RESI_TELEPHONE"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' align='left'>Mobile</td><td valign='top' >:</td><td valign='top' align='left'>" + dt.Rows[i]["co_mobile_no"].ToString().Trim() + "</td></tr>");
                sb.Append("</table></td></tr>");
                #endregion

                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");
                sb.Append("<td valign='top'  align='center' style='font-size:9pt;font-family:Verdana'>Asset Details</td></tr>");
                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");



                #region Asset Table
                sb.Append("<tr><td><table BORDER='0' width='100%' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr><td valign='top' >Asset </td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["AssetDetails"].ToString().Trim() + "</td>");
                sb.Append("<td valign='top' >Accounting Date</td><td valign='top' >:</td><td valign='top' >AccountingDate</td><td valign='top' >Status Date</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["StatusDate"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' >Contract Status</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["CONTRACTSTATUS"].ToString().Trim() + "</td><td valign='top' >Product</td><td valign='top' >:</td><td valign='top' >ProductNAME</td></tr>");
                sb.Append("<tr><td valign='top' >Vehicle No.</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["VehicleNo"].ToString().Trim() + "</td><td valign='top' >Engine No.</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["EngineNo"].ToString().Trim() + "</td><td valign='top' >Chasis No.</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["ChasisNo"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' >Dealer</td><td valign='top' >:</td><td valign='top' colspan='2'>DealerNAME</td></tr>");
                sb.Append("<tr><td valign='top' >Tenure[Months]</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["TENURE"].ToString().Trim() + "</td><td valign='top' >Instal Frequency</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["PRDCTY"].ToString().Trim() + "</td><td valign='top' >No Of Instalments</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["NoOfInstallments"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' >First Instl Date</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["FirstInstDueDate"].ToString().Trim() + "</td><td valign='top' >Last Instl Date</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["LastInstDueDate"].ToString().Trim() + " </td></tr>");
                sb.Append("<tr><td valign='top' >Finance Amount</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["FinanceAmount"].ToString().Trim() + "</td><td valign='top' >Financial Charges</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["FinanceCharge"].ToString().Trim() + "</td><td valign='top' >Agreement Value</td><td valign='top' >:</td><td valign='top' >" + dt.Rows[i]["SumOfContractValue"].ToString().Trim() + "</td></tr>");
                sb.Append("<tr><td valign='top' >Contact Employee</td><td valign='top' >:</td><td valign='top' colspan='2'>" + dt.Rows[i]["EMP_NAME"].ToString().Trim() + "</td><td valign='top' >Asset Cost</td><td valign='top' >:</td><td valign='top' >AssetCost</td></tr>");
                sb.Append("<tr><td valign='top' >RC Status</td><td valign='top' >:</td><td valign='top' colspan='2'>RCStatus</td><td valign='top' >RC DATE</td><td valign='top' >:</td><td valign='top' >RCDATE</td><td valign='top' >Adv/Arrear Indicator</td><td valign='top' >:</td><td valign='top' >Adv/ArrearIndicator</td></tr>");
                sb.Append("</table></td></tr>");
                #endregion

                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");
                sb.Append("<td valign='top'  align='center' style='font-size:9pt;font-family:Verdana'>Insurance Details</td></tr>");
                sb.Append("<tr><td valign='top' ><hr style='color:black;height:1px' /> </td></tr>");
                #region Insurance Table
                sb.Append("<tr><td><table BORDER='0' width='100%' align='center'  style='font-size:8pt;font-family:Verdana'>");
                sb.Append("<tr><td valign='top' >Policy no</td><td valign='top' >:</td><td valign='top' colspan='2'>Policyno</td><td valign='top' >Plcy St Cover Dt</td><td valign='top' >:</td><td valign='top' >PlcyStCover Dt</td><td valign='top' >Plcy End Cover Dt</td><td valign='top' >:</td><td valign='top' >PlcyEndCoverDt</td></tr>");
                sb.Append("<tr><td valign='top' >Premium Amount</td><td valign='top' >:</td><td valign='top' colspan='2'>PremiumAmount</td><td valign='top' >Insured Amount</td><td valign='top' >:</td><td valign='top' >InsuredAmount</td><td valign='top' >Insurance By</td><td valign='top' >:</td> <td valign='top' > InsuranceBy</td> </tr>");
                sb.Append("<tr><td valign='top' >Insurance Company</td><td valign='top' >:</td><td valign='top' colspan='2'>InsuranceCompany</td>");
                sb.Append("<td valign='top' >Insurance Branch</td><td valign='top' >:</td><td valign='top' >InsuranceBranch</td></tr>");
                sb.Append("<tr><td valign='top' >Security Deposit</td><td valign='top' >:</td> <td valign='top' colspan='2'>Security Deposit</td><td valign='top' > SD Rate</td><td valign='top' >:</td><td valign='top' >SDRate</td>");
                sb.Append("<td valign='top' >SD Interest Frq</td><td valign='top' >:</td><td valign='top' >SDInterestFrq</td></tr>");
                sb.Append("<tr><td valign='top' >Maturity Date</td> <td valign='top' >:</td><td valign='top' colspan='2'>MaturityDate</td><td valign='top' >SD Date</td><td valign='top' >:</td> <td valign='top' >SDDate</td><td valign='top' >SD Maturity Date");
                sb.Append("</td><td valign='top' >:</td><td valign='top' >SDMaturityDate</td></tr><tr><td valign='top' >SD Period in Months</td><td valign='top' >:</td><td valign='top' colspan='2'>SDPeriodinMonths</td><td valign='top' > SD Maturity Value</td><td valign='top' >:</td>");
                sb.Append("<td valign='top' >SDMaturityValue</td><td valign='top' >SD Interest Type</td><td valign='top' >:</td></tr> </table>");
                sb.Append("</table></td></tr>");
                #endregion
                #endregion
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
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
            return sb;
        }

        protected StringBuilder BindHTML(DataTable dt)
        {

            StringBuilder sb = new StringBuilder();
            try
            {
                sb.Append("<html>");
                sb.Append("<head>");
                sb.Append("<link rel='stylesheet' type='text/css' href='http://cdn.webrupee.com/font'/>");

                sb.Append("</head>");
                sb.Append("<body >");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int count = 0;
                    int Pos_Count = 0;
                    int Neg_Count = 0;
                    sb.Append("<p style='page-break-after:always;'/>");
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

                    if ((count == 1) && (Pos_Count < 3) && (Neg_Count < 3))
                    {
                        sb.Append(GetHTMLFormatForOnePage(dt, i).ToString());
                    }
                    else
                    {
                        sb.Append(GetHTMLFormatForOnePage(dt, i).ToString());
                        // sb.Append(GetHTMLFormatForTwoPage(dt, i).ToString());
                    }
                }
                sb.Append("</body></html>");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
            return sb;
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
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please select Year";
                }
                else if (ddlMonth.SelectedValue == "0")
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please select Month";
                }
                else if (ddlState.SelectedValue == "0")
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please select State";
                }
                else
                {
                    GenerateHTML();
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message.ToString();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected string GetFilePath()
        {
            string strFilePath = string.Empty;
            try
            {
                // strFilePath = Request.PhysicalApplicationPath + "\\CSOA_Details\\" + ddlYear.SelectedItem.Text.Trim();
                strFilePath = Convert.ToString(ConfigurationManager.AppSettings["CSOA"]) + "\\" + ddlYear.SelectedItem.Text.Trim();
                CreateFolder(strFilePath);
                strFilePath = strFilePath + "\\" + ddlMonth.SelectedItem.Text.Trim();
                CreateFolder(strFilePath);
                strFilePath = strFilePath + "\\" + ddlState.SelectedItem.Text.Trim();
                CreateFolder(strFilePath);
            }
            catch (Exception ex)
            {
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
                ExceptionLog.LogException(ex, ex.Source);
             //   throw ex;
            }
            return dt_BranchWiseNotice;
        }
    }
}