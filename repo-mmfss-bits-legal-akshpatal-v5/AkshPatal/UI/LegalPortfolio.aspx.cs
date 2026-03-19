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
    public partial class LegalPortfolio : System.Web.UI.Page
    {
        LegalPortfolioBAL objLegalPortfolioBAL = new LegalPortfolioBAL();
        UserLoginBO objUserLoginBO = null;
        LegalPortfolioBO objLegalPortfolioBO = new LegalPortfolioBO();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {
                    ((UpdateProgress)this.Master.FindControl("upProgClaimantSearch")).AssociatedUpdatePanelID = updateData.UniqueID;
                    BindCountryGroup();
                    //Session["CountryGroup"] = null;
                    //if (Session["CountryGroup"] != null)
                    //{
                    //    DataTable dtCountryGroup = (DataTable)Session["CountryGroup"];
                    //    gvCountryGroup.DataSource = dtCountryGroup;
                    //    gvCountryGroup.DataBind();
                    //}
                    //if (Session["ZonalManager"] != null)
                    //{
                    //    TRZonal.Visible = true;
                    //    DataTable dtZonalManager = (DataTable)Session["ZonalManager"];
                    //    gvZonalManager.DataSource = dtZonalManager;
                    //    gvZonalManager.DataBind();
                    //}
                    //if (Session["ZonalSubOrdinates"] != null)
                    //{
                    //    TRZonalSubOrdinates.Visible = true;
                    //    DataTable dtZonalSubOrdinates = (DataTable)Session["ZonalSubOrdinates"];
                    //    gvZonalSubOrdinates.DataSource = dtZonalSubOrdinates;
                    //    gvZonalSubOrdinates.DataBind();
                    //}
                    //if (Session["SubOrdinates_contacts"] != null)
                    //{
                    //    TRSubOrdinates_contacts.Visible = true;
                    //    DataTable dtSubOrdinates_contacts = (DataTable)Session["SubOrdinates_contacts"];
                    //    gvSubOrdinates_contacts.DataSource = dtSubOrdinates_contacts;
                    //    gvSubOrdinates_contacts.DataBind();
                    //}
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        protected void MessageUpdate(Color objColor, string msg)
        {
            try
            {
                Label lblErr = (Label)Master.FindControl("lblErrormsg");
                lblErr.ForeColor = objColor;
                lblErr.Text = msg;
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }
        public void BindCountryGroup()
        {
            try
            {

                DataTable dt = objLegalPortfolioBAL.GetCounrtyGroupName();
                if (dt.Rows.Count != 0)
                {

                    pnlCountryGroup.Visible = true;
                    gvCountryGroup.Visible = true;
                    gvCountryGroup.DataSource = dt;
                    gvCountryGroup.DataBind();
                    // Session["CountryGroup"] = dt;
                }
                else
                {
                    pnlCountryGroup.Visible = false;
                    gvCountryGroup.Visible = false;

                }
                //ddlCountryGroup.DataValueField = "COUNTRYDESC";
                //ddlCountryGroup.DataTextField = "CountryGroupName";

                //ddlCountryGroup.DataSource = dt;
                //ddlCountryGroup.DataBind();
                //ddlCountryGroup.Items.Add(new ListItem("Please select", "0"));
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void gvCountryGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    TRZonalSubOrdinates.Visible = false;
                    TRZonalManager_dtls.Visible = false;
                    TRSubOrdinates_contacts.Visible = false;
                    TRZonalSubOrdinates_dtls.Visible = false;
                    GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    Label lblCOUNTRYDESC = (Label)row.FindControl("lblCOUNTRYDESC");
                    string CG_id = lblCOUNTRYDESC.Text.ToString().Trim();
                    objLegalPortfolioBO.CountryDesc = CG_id;

                    Label lblEMPID = (Label)row.FindControl("lblEMPID");
                    lblCGSapcode_dtl.Text = lblEMPID.Text;
                    LinkButton lnkCountryGroup = (LinkButton)row.FindControl("lnkCountryGroup");
                    lblCGName_dtl.Text = lnkCountryGroup.Text;
                    TRCG_dtls.Visible = true;

                    BindZonalName(CG_id);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void BindZonalName(string CG_ID)
        {
            try
            {

                DataTable dt = objLegalPortfolioBAL.GetZonalName(CG_ID);
                if (dt.Rows.Count != 0)
                {
                    TRZonal.Visible = true;
                    gvZonalManager.DataSource = dt;
                    gvZonalManager.DataBind();
                    Session["ZonalManager"] = dt;

                }
                else
                {
                    TRZonal.Visible = false;

                }

                //ddlZonal.DataValueField = "EMPID";
                //ddlZonal.DataTextField = "ZonalName";
                //ddlZonal.DataSource = dt;
                //ddlZonal.DataBind();
                //ddlZonal.Items.Add(new ListItem("Please select", "0"));
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void gvZonalManager_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    TRSubOrdinates_contacts.Visible = false;
                    TRZonalSubOrdinates_dtls.Visible = false;
                    GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    Label lblZONE = (Label)row.FindControl("lblZONE");
                    string ZONE = lblZONE.Text.ToString().Trim();
                    objLegalPortfolioBO.Zone = ZONE;

                    Label lblSapcode = (Label)row.FindControl("lblSapcode");
                    lblZonalManagerSapcode_dtls.Text = lblSapcode.Text;
                    LinkButton lnkZonalManager = (LinkButton)row.FindControl("lnkZonalManager");
                    lblZonalManagerName_dtls.Text = lnkZonalManager.Text;
                    TRZonalManager_dtls.Visible = true;

                    BindZonalSubOrdinates(ZONE);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void BindZonalSubOrdinates(string ZONE)
        {
            try
            {

                DataTable dt = objLegalPortfolioBAL.GetZonalSubOrdinates(ZONE);
                if (dt.Rows.Count != 0)
                {
                    TRZonalSubOrdinates.Visible = true;
                    gvZonalSubOrdinates.DataSource = dt;
                    gvZonalSubOrdinates.DataBind();
                    Session["ZonalSubOrdinates"] = dt;
                }
                else
                {
                    TRZonalSubOrdinates.Visible = false;

                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void gvZonalSubOrdinates_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    Label lblSapcode = (Label)row.FindControl("lblSapcode");
                    string Sapcode = lblSapcode.Text.ToString().Trim();
                    objLegalPortfolioBO.SapCode = Sapcode;

                    Label lblSapcodezsub = (Label)row.FindControl("lblSapcode");
                    lblZonalSubOrdSapcode_dtls.Text = lblSapcodezsub.Text;
                    LinkButton lnkZonalManagersub = (LinkButton)row.FindControl("lnkZonalManager");
                    lblZonalSubOrdName_dtls.Text = lnkZonalManagersub.Text;
                    TRZonalSubOrdinates_dtls.Visible = true;

                    BindZonalSubOrdinates_Contracts(Sapcode);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        public void BindZonalSubOrdinates_Contracts(string Sapcode)
        {
            try
            {

                DataTable dt = objLegalPortfolioBAL.GetZonalSubOrdinates_CONTRACTS(Sapcode);
                if (dt.Rows.Count != 0)
                {
                    TRSubOrdinates_contacts.Visible = true;
                    gvSubOrdinates_contacts.DataSource = dt;
                    gvSubOrdinates_contacts.DataBind();
                    Session["SubOrdinates_contacts"] = dt;
                }
                else
                {
                    TRSubOrdinates_contacts.Visible = false;

                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void gvSubOrdinates_contacts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    LinkButton lnkContractNo = (LinkButton)row.FindControl("lnkContractNo");
                    string ContractNo = lnkContractNo.Text.ToString().Trim();
                    objLegalPortfolioBO.ContractNo = ContractNo;
                    Label lblContractName = (Label)row.FindControl("lblContractName");
                    string Name = lblContractName.Text;

                    IframeContractdtls.Attributes["src"] = "LegalPortfolioReport.aspx?ContractNo=" + ContractNo + "&Name=" + Name + "#toolbar=0&zoom=20";

                    btnExists.Visible = true;
                    this.ModalPopupExtender2.Show();
                    //Response.Redirect("../UI/LegalPortfolioReport.aspx?ContractNo=" + ContractNo);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}