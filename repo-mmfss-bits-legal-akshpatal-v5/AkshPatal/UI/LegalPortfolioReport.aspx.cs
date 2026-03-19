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
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class LegalPortfolioReport : System.Web.UI.Page
    {
        LegalPortfolioBAL objLegalPortfolioBAL = new LegalPortfolioBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["ContractNo"] != null || Request.QueryString["Name"] != null)
                {
                    string ContractNo = Convert.ToString(Request.QueryString["ContractNo"]);
                    ContractInfo(ContractNo);
                    lblContractNo.Text = ContractNo;
                    lblContractName.Text = Convert.ToString(Request.QueryString["Name"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void btnback_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("../UI/LegalPortfolio.aspx");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void MessageUpdate(Color objColor, string msg)
        {
            //Label lblErr = (Label)Master.FindControl("lblErrormsg");
            //lblErr.ForeColor = objColor;
            //lblErr.Text = msg;
            //((UpdatePanel)this.Master.FindControl("update")).Update();
        }
        public void ContractInfo(string ContractNo)
        {
            try
            {
                DataTable dt = objLegalPortfolioBAL.GetContractInfo(ContractNo);
                if (dt.Rows.Count != 0)
                {
                    lblMessage.Visible = false;
                    gvPortfolioRpt.DataSource = dt;
                    gvPortfolioRpt.DataBind();
                    gvPortfolioRpt.Visible = true;
                    TRLitigated.Visible = true;
                    TRAgeAllocation.Visible = true;
                    TRNatureOfContract_ALL.Visible = true;
                    TRNatureOfContract.Visible = true;
                    TRCurrentAge.Visible = true;
                    TRTotalReceivableAsonDate.Visible = true;
                    //    lblVisited.Text = Convert.ToString(dt.Rows[0]["Visited"]);
                    //    lblVehicleAvailable.Text = Convert.ToString(dt.Rows[0]["VehicleAvailable"]);
                    //    lblBorrowerAvailable.Text = Convert.ToString(dt.Rows[0]["BorrowerAvailable"]);
                    //    lblBorrowerAddress.Text = Convert.ToString(dt.Rows[0]["BorrowerAddress"]);
                    //    lblGuarantorAddress.Text = Convert.ToString(dt.Rows[0]["GuarantorAddress"]);
                    //    lblPotential.Text = Convert.ToString(dt.Rows[0]["Potential"]);
                    //    lblImmovableproperty.Text = Convert.ToString(dt.Rows[0]["ImmovableProperty"]);
                    //    lblGender.Text = Convert.ToString(dt.Rows[0]["Gender"]);
                    //    lblSourceofincome.Text = Convert.ToString(dt.Rows[0]["SourceOfIncome"]);
                    //    lblAwardPassed.Text = Convert.ToString(dt.Rows[0]["AwardPassed"]);
                    lblLitigated.Text = Convert.ToString(dt.Rows[0]["Litigated"]);
                    lblAgeAllocation.Text = Convert.ToString(dt.Rows[0]["AgeAllocation"]);
                    lblNatureOfContractAsOnDate_All.Text = Convert.ToString(dt.Rows[0]["NatureOfContractAsOnDate"]);
                    lblNatureOfContractAsOnDate.Text = Convert.ToString(dt.Rows[0]["NatureOfContractAsOnDate"]);
                    lblCurrentAgeAsOnDate.Text = Convert.ToString(dt.Rows[0]["CurrentAgeAsOnDate"]);
                    lnkTotalReceivableAsonDate.Text = Convert.ToString(dt.Rows[0]["TotalReceivableAsonDate"]);
                    if (lblNatureOfContractAsOnDate.Text == "AGE")
                    {
                        lnkTotalReceivableAsonDate.ToolTip += "Total Outstanding + Future Principal Amount + 3%penalty charges on future principal amount + AFC To Be Received (AFC to be received to be calculated by AFC Receivables-AFC Received)";
                    }
                    if (lblNatureOfContractAsOnDate.Text == "BD")
                    {
                        lnkTotalReceivableAsonDate.ToolTip = "baddebt_woff_amt + AFC To Be Received (AFC to be received can be calculated by subtracting AFC Receivables-AFC Received)";
                    }
                    if (lblNatureOfContractAsOnDate.Text == "DL")
                    {
                        lnkTotalReceivableAsonDate.ToolTip = "Loss_booked + AFC To Be Received (AFC to be received to be calculated by subtracting AFC Receivables-AFC Received)";
                    }

                }
                else
                {
                    TRAgeAllocation.Visible = false;
                    TRNatureOfContract_ALL.Visible = false;
                    gvPortfolioRpt.Visible = false;
                    TRLitigated.Visible = false;
                    TRNatureOfContract.Visible = false;
                    TRCurrentAge.Visible = false;
                    lblMessage.Visible = true;
                    TRTotalReceivableAsonDate.Visible = false;
                    lblMessage.Text = "Portfolio Entry has been not done for this Contract.";
                    //MessageUpdate(Color.Red, "No data found");
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                //MessageUpdate(Color.Red, ex.Message.ToString());
            }

        }
    }
}