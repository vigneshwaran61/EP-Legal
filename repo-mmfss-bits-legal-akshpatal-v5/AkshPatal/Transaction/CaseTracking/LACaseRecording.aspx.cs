using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.MasterPage;
using System.Globalization;
using System.Web.Services;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;


namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LACaseRecording : System.Web.UI.Page
    {
        MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient objMFEKA_Seq = new MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient();
        Sequence.WebService objSequence = new Sequence.WebService();
        LA_Sequence2.MMFSL_SEQUENCESoapClient objLASeq = new LA_Sequence2.MMFSL_SEQUENCESoapClient();

        LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
        CaseRecordings CRO = null;
        CaseRecordingBal objCaseRecordingBal = null;
        Common objCommon = null;
        UserLogin objUserLogin = new UserLogin();
        string Err = string.Empty;
        CaseRecordingBal objCaseRerdingChkBal = new CaseRecordingBal();

        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            //txtdClaimAmount.Attributes.Add("onKeyPress", "return onlyNumbers(this);");
            //txtdOutstanding.Attributes.Add("onKeyPress", "return onlyNumbers(this);");
            Label lblErrormsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblErrormsg.Text = "";
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                MaserEventDefination();
                if (!IsPostBack)
                {
                    BindDropDown();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    // txtCaseTransactionDate.Attributes.Add("ReadOnly", "true");
                    txtdDateOfFiling.Attributes.Add("ReadOnly", "true");
                    txtdCourtCaseNo.Attributes.Add("ReadOnly", "true");
                    txtEntityID.Attributes.Add("ReadOnly", "true");
                    if (Request.QueryString["Code"] != null)
                    {
                        ddlCaseFiledBy.Enabled = false;
                        ddlForCompany.Enabled = false;

                        Panel1.Visible = false;
                        PnlAllegationDetails.Visible = true;
                        lblFormName.Text = "LACase Recording - Edit";
                        CaseFiligdtl(Convert.ToString(Request.QueryString["Code"]));
                        GetContractdtl_lglAcc();
                        CheckContractToEdit_LA();
                        //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                        //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                        //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;


                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        ddlCaseFiledBy.Enabled = true;
                        ddlForCompany.Enabled = true;
                        Panel1.Visible = false;
                        PnlAllegationDetails.Visible = false;
                        lblFormName.Text = "LACase Recording- Add";
                    }
                    else
                    {
                        Session["Event"] = "";
                        // Response.Redirect("~/Transaction/CaseTracking/Search_LA.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        ExceptionLog.DefaultRoutes();
                        Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }

                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        //protected void txtContractNo_TextChanged(object sender, EventArgs e)
        //{
        //    //GetContract();

        //}
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                GetContract();
                GetClaimAmount_LA();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddldNP_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCaseDesc();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddldCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //####cbldAllegation.Items.Clear();
                ddlAllegation.Items.Clear();
                BindAllegation();
                //####BindCaseStage();
                //ddldCourtType.Items.Clear();
                string NatureProceeding_Seq = ddldNP.SelectedValue.ToString();
                string CaseDescription_Seq = ddldCD.SelectedValue.ToString();
                BindCourtType(NatureProceeding_Seq, CaseDescription_Seq);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void rbldCaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbldCaseType.SelectedValue == "1")
                {
                    txtdOutstanding.Text = txtOutstanding.Text;
                    txtdClaimAmount.Text = lblClaimAmount.Text;
                    txtdDateOfFiling.Focus();
                    // txtdClaimAmount.Focus();
                }
                else if (rbldCaseType.SelectedValue == "2")
                {
                    txtdOutstanding.Text = txtOutstanding.Text;
                    txtdClaimAmount.Text = lblClaimAmount.Text;
                    txtdDateOfFiling.Focus();
                    // txtdOutstanding.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void ddldJurisdictionBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

            // BindAdvocate();

        }
        protected void ddldCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindCourtName();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddlForCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtContractNo.Enabled = true;
                txtContractNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void ddlCourtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtdAddress.Enabled = true;
                GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblAllegationExists.Visible = false;
                DataTable dtMaster = new DataTable();
                DataTable dTable = new DataTable();
                if (ddlAllegation.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Allegation.";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                }
                else if (ddlSubAllegation.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Sub Allegation.";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                }
                else
                {
                    CaseRecordings CRO = new CaseRecordings();
                    CRO.ContractNo = txtContractNo.Text.ToString().Trim();
                    objCaseRecordingBal = new CaseRecordingBal();
                    dTable = objCaseRecordingBal.GetAllegationByContractNo(CRO, ref Err);
                    if (dTable.Rows.Count > 0 && dTable != null)
                    {
                        gvEdit.DataSource = dTable;
                        gvEdit.DataBind();
                    }

                    if (ViewState["MaserTable"] != null)
                    {
                        dtMaster = (DataTable)ViewState["MaserTable"];
                    }
                    else
                    {
                        dtMaster.Columns.Add("SelectType", typeof(string));
                        dtMaster.Columns.Add("SrNo", typeof(string));
                        dtMaster.Columns.Add("Allegation", typeof(string));
                        dtMaster.Columns.Add("SubAllegation", typeof(string));
                        dtMaster.Columns.Add("AllegationSeq", typeof(string));
                        dtMaster.Columns.Add("SubAllegationSeq", typeof(string));
                    }

                    BindMasterTable(dtMaster, dTable);
                }
            }
            catch (Exception ex)
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void ddlAllegation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlSubAllegation.ClearSelection();

                BindSubAllegation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                string Allegation = ((Label)gvAdd.Rows[RowId].FindControl("lblAllegation")).Text;
                string SubAllegation = ((Label)gvAdd.Rows[RowId].FindControl("lblSubAllegation")).Text;
                int PRowId = 0;
                if (ViewState["RowIndex"] != null)
                {
                    PRowId = Convert.ToInt32(ViewState["RowIndex"]);
                }
                DataTable dtMaster = new DataTable();
                if (ViewState["MaserTable"] != null)
                {
                    dtMaster = (DataTable)ViewState["MaserTable"];
                }
                dtMaster = RemoveMaster(dtMaster, Allegation, SubAllegation);
                gvAdd.DataSource = dtMaster;
                gvAdd.DataBind();
                ViewState["RowIndex"] = null;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        #endregion

        #region Function
        private void BindFiledBy()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                dt = objLACaseRecordingBal.GetCaseFiledDetails_LA(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCaseFiledBy.Items.Clear();
                        ddlCaseFiledBy.Items.Add(new ListItem("Please select", "0"));
                        ddlCaseFiledBy.DataSource = dt;
                        ddlCaseFiledBy.DataTextField = "Name";
                        ddlCaseFiledBy.DataValueField = "Code";
                        ddlCaseFiledBy.ToolTip = "Select Filed By";
                        ddlCaseFiledBy.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
        }
        private void BindCompany()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                dt = objLACaseRecordingBal.GetCompanyDetails_LA(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlForCompany.Items.Clear();
                        ddlForCompany.Items.Add(new ListItem("Please select", "0"));
                        ddlForCompany.DataTextField = "Name";
                        ddlForCompany.DataValueField = "Code";
                        ddlForCompany.ToolTip = "Select Company";
                        ddlForCompany.DataSource = dt;
                        ddlForCompany.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }

        }
        private void BindProceeding()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                DataTable dt = objLACaseRecordingBal.GetNatureProceeding_LA(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldNP.Items.Clear();
                        ddldNP.Items.Add(new ListItem("Please Select", "0"));
                        ddldNP.DataTextField = "NP_NAME";
                        ddldNP.DataValueField = "NP_Code";
                        ddldNP.ToolTip = "Select Proceeding";
                        ddldNP.DataSource = dt;
                        ddldNP.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }
        }
        private void BindJurisdiction()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.EntityID = objUserLogin.EntityID;
                CRO.UserName = objUserLogin.UserName;
                // CRO.UserName = objUserLogin.EntityID;
                dt = objLACaseRecordingBal.Get_ARB_JurisdictionBranch_LA(ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldJurisdictionBranch.Items.Clear();
                        ddldJurisdictionBranch.Items.Add(new ListItem("Please Select", "0"));
                        ddldJurisdictionBranch.DataTextField = "f_JurisdictionName";
                        ddldJurisdictionBranch.DataValueField = "f_JurisdictionCode";
                        ddldJurisdictionBranch.ToolTip = "Select Jurisdiction";
                        ddldJurisdictionBranch.DataSource = dt;
                        ddldJurisdictionBranch.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }

        }
        private void BindCourtType(string NatureProceeding_Seq, string CaseDescription_Seq)
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            DataTable dt = new DataTable();
            try
            {
                CRO.NatureProceedingSEQCode = NatureProceeding_Seq;
                CRO.CaseDescriptionSEQCODE = CaseDescription_Seq;
                dt = objLACaseRecordingBal.GetCourtType_LA(CRO, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddldCourtType.DataTextField = "NAME";
                        ddldCourtType.DataValueField = "CODE";
                        ddldCourtType.Items.Clear();
                        ddldCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddldCourtType.DataSource = dt;
                        ddldCourtType.ToolTip = "Select Court Type";
                        ddldCourtType.DataBind();
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                    else
                    {
                        ddldCourtType.Items.Clear();
                        ddldCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }
        }
        public void BindDropDown()
        {
            try
            {
                BindFiledBy();
                BindCompany();
                BindJurisdiction();
                BindProceeding();
                BindAdvocate();
                //BindCourtType();
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

        }
        public void GetContract()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.ForeColor = System.Drawing.Color.Red;
                if (ddlCaseFiledBy.SelectedValue == "0")
                {
                    lblmsg.Text = "Select Filed By";
                    ddlCaseFiledBy.Focus();
                    txtCustomerName.Text = "";
                    txtContractBranch.Text = "";
                    txtNPIndicator.Text = "";
                }
                else if (ddlForCompany.SelectedValue == "0")
                {
                    lblmsg.Text = "Select Company";
                    ddlForCompany.Focus();
                    txtCustomerName.Text = "";
                    txtContractBranch.Text = "";
                    txtNPIndicator.Text = "";
                }
                else if (txtContractNo.Text == "")
                {
                    lblmsg.Text = "Required Contract No.";
                    txtContractNo.Focus();
                    txtCustomerName.Text = "";
                    txtContractBranch.Text = "";
                    txtNPIndicator.Text = "";
                }
                else
                {
                    CRO = new CaseRecordings();
                    CRO.ContractNo = txtContractNo.Text.ToString().Trim();
                    DataTable dtExists = objLACaseRecordingBal.CheckContractExists_CST_LA(CRO, ref Err);
                    if (dtExists.Rows.Count != 0)
                    {
                        if (Convert.ToString(dtExists.Rows[0][0]) != "0")
                        {
                            lblmsg.Text = Convert.ToString(dtExists.Rows[0][0]);
                            return;

                        }
                    }
                    DataTable dTable = new DataTable();
                    dTable = GetContractDetail();
                    if (dTable.Rows.Count == 1)
                    {
                        GetContractdtl_lglAcc();
                        pCustomerdtl.Visible = true;
                        pDetails.Visible = true;
                        txtCustomerName.Text = dTable.Rows[0]["NAME"].ToString();
                        ViewState["EntityType"] = dTable.Rows[0]["PRDCTY"].ToString();
                        ViewState["gu_name"] = dTable.Rows[0]["gu_name"].ToString();
                        txtContractBranch.Text = dTable.Rows[0]["BRNDES"].ToString();
                        ViewState["STATUS"] = dTable.Rows[0]["STATUS"].ToString();
                        ViewState["AGE"] = dTable.Rows[0]["AGE"].ToString();
                        txtNPIndicator.Text = dTable.Rows[0]["NPA_IND"].ToString();
                        ViewState["NPA_IND"] = dTable.Rows[0]["NPA_IND"].ToString();
                        txtLoanAmount.Text = dTable.Rows[0]["FIN_AMOUNT"].ToString();
                        txtContractDate.Text = dTable.Rows[0]["HPA_DATE1"].ToString();
                        txtOutstanding.Text = dTable.Rows[0]["OUTSTAND"].ToString();
                        txtMarketingExecutive.Text = dTable.Rows[0]["EMP_NAME"].ToString();
                        txtAssetDescription.Text = dTable.Rows[0]["ASSDES"].ToString();
                        txtCustomerCellNo.Text = dTable.Rows[0]["MOBILE_NO"].ToString();
                        txtCustLandLine.Text = dTable.Rows[0]["RESI_TELEPHONE"].ToString();
                        ViewState["DealerCode"] = dTable.Rows[0]["FA_Dealer"].ToString();
                        txtEntityID.Text = dTable.Rows[0]["CASEOWNER_NAME"].ToString();
                        hdn_Type.Value = dTable.Rows[0]["CASEOWNER_TYPE"].ToString();
                        hdn_Code.Value = dTable.Rows[0]["CASEOWNER_CODE"].ToString();
                        txtdDateOfFiling.Text = dTable.Rows[0]["DATEOFFILING"].ToString();

                        lblmsg.Text = "";
                        ddlForCompany.Enabled = false;
                        ddlCaseFiledBy.Enabled = false;
                        txtContractNo.Enabled = false;
                        rbldCaseType.Focus();
                        //  txtdDateOfFiling.Text = "DD/MM/YYYY";
                        //ddldAssignAdvocate.Items.Clear();
                    }
                    else
                    {
                        lblmsg.Text = "Invalid Contract Number";
                        txtContractNo.Focus();
                        txtCustomerName.Text = "";
                        ViewState["EntityType"] = null;
                        ViewState["gu_name"] = null;
                        txtContractBranch.Text = "";
                        ViewState["STATUS"] = null;
                        ViewState["AGE"] = null;
                        txtNPIndicator.Text = "";
                        ViewState["NPA_IND"] = "";
                        txtLoanAmount.Text = "";
                        txtContractDate.Text = "";
                        txtOutstanding.Text = "";
                        txtMarketingExecutive.Text = "";
                        txtAssetDescription.Text = "";
                        txtCustomerCellNo.Text = "";
                        txtCustLandLine.Text = "";
                    }


                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        private DataTable GetContractDetail()
        {
            string Err = string.Empty;
            objLACaseRecordingBal = new LACaseRecordingBal();
            CRO = new CaseRecordings();
            CRO.ContractNo = txtContractNo.Text.Trim();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objLACaseRecordingBal.GetCaseDetailsByContractNo(CRO, ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return null;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objLACaseRecordingBal = null;
            }

            return dTable;
        }
        private DataTable GetContractdtl_lglAcc()
        {
            try
            {
                string Err = string.Empty;
                LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
                CRO = new CaseRecordings();
                CRO.ContractNo = txtContractNo.Text.Trim();
                DataTable dtContract = new DataTable();
                dtContract = objLACaseRecordingBal.GetContractDetails_LA(CRO, ref Err);
                // PnlUpContractDetails.Visible = true;
                if (dtContract.Rows.Count != 0)
                {
                    //lblCustomerClusterId.Text = "123456";
                    //lblRecallCode.Text = "Recall Code";
                    //lblRecallDate.Text = "21/01/2014";
                    //lblLotSeqNo.Text = "LALHD307";
                    //lblLotCode.Text = "Test Lotcode 123";
                    //lblLotdate.Text = "21/01/2014";
                    //lblBatchSeqNo.Text = "LABHD307";
                    //lblBatchCode.Text = "TestBacth Code 123";
                    //lblBatchDate.Text = "21/01/2014";
                    //lblAllocationHeaderSeq.Text = "LAAHD6";
                    //lblAllocationHeaderCode.Text = "Test All Hdr Code";
                    //lblAllocationDetailCode.Text = "Test All Dtl Code";
                    //lblAllocationDate.Text = "21/01/2014";
                    lblCustomerClusterId.Text = Convert.ToString(dtContract.Rows[0]["CUSTOMERCLUSTERID"]);
                    lblRecallCode.Text = "";
                    lblRecallDate.Text = Convert.ToString(dtContract.Rows[0]["RECALLDATE"]);
                    lblLotSeqNo.Text = Convert.ToString(dtContract.Rows[0]["LOTSEQ"]);
                    lblLotCode.Text = Convert.ToString(dtContract.Rows[0]["LOTCODE"]);
                    lblLotdate.Text = Convert.ToString(dtContract.Rows[0]["LOTDATE"]);
                    lblBatchSeqNo.Text = Convert.ToString(dtContract.Rows[0]["BATCHSEQ"]);

                    lblBatchCode.Text = Convert.ToString(dtContract.Rows[0]["BATCHCODE"]);
                    lblBatchDate.Text = Convert.ToString(dtContract.Rows[0]["BATCHDATE"]);
                    lblAllocationHeaderSeq.Text = Convert.ToString(dtContract.Rows[0]["Alloc_HdrSeq"]);
                    lblAllocationHeaderCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationHDRCode"]);
                    lblAllocationDetailCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationDTLCode"]);
                    lblAllocationDate.Text = Convert.ToString(dtContract.Rows[0]["ALLOCATIONDATE"]);
                }
                else
                {
                    lblCustomerClusterId.Text = "";
                    lblRecallCode.Text = "";
                    lblRecallDate.Text = "";
                    lblLotSeqNo.Text = "";
                    lblLotCode.Text = "";
                    lblLotdate.Text = "";
                    lblBatchSeqNo.Text = "";
                    lblBatchCode.Text = "";
                    lblBatchDate.Text = "";
                    lblAllocationHeaderSeq.Text = "";
                    lblAllocationHeaderCode.Text = "";
                    lblAllocationDetailCode.Text = "";
                    lblAllocationDate.Text = "";

                }

                return dtContract;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public void CheckContractToEdit_LA()
        {
            try
            {
                objCaseRecordingBal = new CaseRecordingBal();
                CRO = new CaseRecordings();
                CRO.ContractNo = txtContractNo.Text.Trim();
                DataTable dtContract = new DataTable();
                dtContract = objLACaseRecordingBal.CheckContractToEdit_LA(CRO, ref Err);
                if (dtContract != null)
                {
                    if (dtContract.Rows.Count != 0)
                    {
                        if (Convert.ToString(dtContract.Rows[0][0]) == "1")
                        {
                            // IF 1 THEN RECORD IS EDITED AND UPDATED 
                            SetMenuBarButtons(true, false, false, true, false, false, false);
                        }
                        else
                        {
                            // IF 0 THEN RECORD ID ONLY FOR VIEW 
                            SetMenuBarButtons(false, false, false, true, false, false, false);

                        }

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

        public void GetClaimAmount_LA()
        {
            try
            {
                objLACaseRecordingBal = new LACaseRecordingBal();
                CRO = new CaseRecordings();
                CRO.ContractNo = txtContractNo.Text.Trim();
                DataTable dtClaimAmt = new DataTable();
                dtClaimAmt = objLACaseRecordingBal.GetClaimAmount_LA(CRO, ref Err);
                if (dtClaimAmt != null)
                {
                    if (dtClaimAmt.Rows.Count != 0)
                    {
                        lblClaimAmount.Text = Convert.ToString(dtClaimAmt.Rows[0]["recall_settle"]);
                    }

                }
                else
                {
                    lblClaimAmount.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        private void BindCaseDesc()
        {
            objCommon = new Common();
            try
            {
                if (ddldNP.SelectedValue != "")
                {
                    string Err = string.Empty;
                    objCaseRecordingBal = new CaseRecordingBal();
                    CRO = new CaseRecordings();
                    CRO.NatureProceedingSEQCode = ddldNP.SelectedValue.ToString();
                    DataTable dTable = objLACaseRecordingBal.GetCaseDescription_LA(CRO, ref Err);
                    if (Err == "")
                    {
                        if (dTable.Rows.Count > 0)
                        {
                            ddldCD.DataTextField = "CD_NAME";
                            ddldCD.DataValueField = "CD_CODE";
                            ddldCD.Items.Clear();
                            ddldCD.Items.Add(new ListItem("Please Select", "0"));
                            ddldCD.DataSource = dTable;
                            ddldCD.ToolTip = "Select Case Description";
                            ddldCD.DataBind();
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return;
                    }
                }

            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }
        }
        #region Commented ####
        //private void BindCaseStage()
        //{
        //    string Err = string.Empty;
        //    objCommon = new Common();
        //    objCaseRecordingBal = new CaseRecordingBal();
        //    CRO = new CaseRecordings();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //       // CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
        //        CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
        //        if (ddldCD.SelectedValue != "")
        //        {
        //            //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
        //            CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
        //            dt = objCaseRecordingBal.GetCaseStagedByCode(CRO, ref Err);
        //            if (Err == "")
        //            {
        //                if (dt.Rows.Count > 0)
        //                {
        //                    ddldCaseStage.DataTextField = "NAME";
        //                    ddldCaseStage.DataValueField = "CODE";
        //                    ddldCaseStage.ToolTip = "Select Case Stages";
        //                    ddldCaseStage.Items.Clear();
        //                    ddldCaseStage.Items.Add(new ListItem("Please select", "0"));
        //                    ddldCaseStage.DataSource = dt;
        //                    ddldCaseStage.DataBind();
        //                }

        //            }
        //            else
        //            {
        //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //       // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //    finally
        //    {
        //        objCaseRecordingBal = null;
        //    }
        //}

        //private void BindAllegation()
        //{
        //    string Err = string.Empty;
        //    objCommon = new Common();
        //    objCaseRecordingBal = new CaseRecordingBal();
        //    CRO = new CaseRecordings();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        //CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
        //        CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
        //        if (ddldCD.SelectedValue != "")
        //        {
        //            //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
        //            CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
        //            dt = objCaseRecordingBal.GetAllegationByCode(CRO, ref Err);

        //            if (Err == "")
        //            {
        //                cbldAllegation.DataTextField = "NAME";
        //                cbldAllegation.DataValueField = "CODE";
        //                cbldAllegation.DataSource = dt;

        //                cbldAllegation.ToolTip = "Select Alligation";
        //                cbldAllegation.DataBind();


        //                cbAll.DataTextField = "NAME";
        //                cbAll.DataValueField = "CODE";
        //                cbAll.DataSource = dt;
        //                cbAll.DataBind();
        //            }
        //            else
        //            {
        //                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //    finally
        //    {
        //        objCaseRecordingBal = null;
        //    }

        //}
        #endregion

        private void BindAllegation()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            try
            {
                //CRO.NatureProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue,ref Err);
                CRO.NatureProceedingSEQCode = ddldNP.SelectedValue;
                if (ddldCD.SelectedValue != "")
                {
                    //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue,ref Err);
                    CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                    dt = objLACaseRecordingBal.GetAllegationByCode_LA(CRO, ref Err);

                    if (Err == "")
                    {
                        if (dt.Rows.Count > 0)
                        {
                            ddlAllegation.DataTextField = "NAME";
                            ddlAllegation.DataValueField = "CODE";
                            ddlAllegation.Items.Clear();
                            ddlAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegation.DataSource = dt;
                            ddlAllegation.ToolTip = "Select Allegation";
                            ddlAllegation.DataBind();

                            ddlAllegationEdit.DataTextField = "NAME";
                            ddlAllegationEdit.DataValueField = "CODE";
                            ddlAllegationEdit.Items.Clear();
                            ddlAllegationEdit.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegationEdit.DataSource = dt;
                            ddlAllegationEdit.ToolTip = "Select Allegation";
                            ddlAllegationEdit.DataBind();
                        }
                        else
                        {
                            ddlAllegation.Items.Clear();
                            ddlAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlAllegationEdit.Items.Clear();
                            ddlAllegationEdit.Items.Add(new ListItem("Please Select", "0"));
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    }
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }
        }
        private void BindSubAllegation()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            try
            {
                //CRO.AllegationSeq = ddlAllegation.SelectedValue;
                if (ddlAllegation.SelectedValue != "")
                {
                    CRO.AllegationSeq = ddlAllegation.SelectedValue;
                    dt = objLACaseRecordingBal.GetSubAllegation_LA(CRO, ref Err);

                    if (Err == "")
                    {
                        if (dt.Rows.Count > 0)
                        {
                            ddlSubAllegation.DataTextField = "NAME";
                            ddlSubAllegation.DataValueField = "CODE";
                            ddlSubAllegation.Items.Clear();
                            ddlSubAllegation.Items.Add(new ListItem("Please Select", "0"));
                            ddlSubAllegation.DataSource = dt;
                            ddlSubAllegation.ToolTip = "Select Sub Allegation";
                            ddlSubAllegation.DataBind();
                        }
                        else
                        {
                            ddlSubAllegation.Items.Clear();
                            ddlSubAllegation.Items.Add(new ListItem("Please Select", "0"));
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    }
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objCaseRecordingBal = null;
            }
        }
        private void BindCourtName()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dt = new DataTable();
            try
            {
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err);
                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.JurisdicationCode = ddldJurisdictionBranch.SelectedValue.ToString();
                dt = objLACaseRecordingBal.GetCourtName_LA(CRO, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.DataTextField = "NAME";
                        ddlCourtName.DataValueField = "CODE";
                        ddlCourtName.ToolTip = "Select Court Name";
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.DataSource = dt;
                        ddlCourtName.DataBind();
                    }
                    else
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {

            }
        }
        private void BindMasterTable(DataTable dtMaster, DataTable dTable)
        {
            try
            {
                DataRow dr = null;
                DataRow[] drAllExists = null;
                DataRow[] drSubAllExists = null;
                DataRow[] drAllExists_Added = null;
                DataRow[] drSubAllExists_Added = null;
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.ForeColor = System.Drawing.Color.Blue;

                //drAllExists = dtMaster.Select("Allegation LIKE '%" + ddlAllegation.SelectedItem.Text.Trim() + "%'");
                //drSubAllExists = dtMaster.Select("SubAllegation LIKE '%" + ddlSubAllegation.SelectedItem.Text.Trim() + "%'");

                if (string.IsNullOrEmpty(ddlSubAllegation.SelectedItem.Text.Trim()))
                { }
                else
                {
                    drAllExists = dtMaster.Select("Allegation LIKE '%" + ddlAllegation.SelectedItem.Text.Trim() + "%'");
                    drSubAllExists = dtMaster.Select("SubAllegation LIKE '%" + ddlSubAllegation.SelectedItem.Text.Trim() + "%'");
                }
                if (string.IsNullOrEmpty(ddlSubAllegation.SelectedItem.Text.Trim()))
                { }
                else
                {
                    drAllExists_Added = dTable.Select("Allegation LIKE '%" + ddlAllegation.SelectedItem.Text.Trim() + "%'");
                    drSubAllExists_Added = dTable.Select("SubAllegation LIKE '%" + ddlSubAllegation.SelectedItem.Text.Trim() + "%'");
                }


                if (drAllExists.Length > 0 && drSubAllExists.Length > 0)
                {
                    lblAllegationExists.Text = "Allegation entry already added";
                    lblAllegationExists.Visible = true;
                    // lblmsg.Text = "Allegation Entry already added";

                }
                else if (drAllExists_Added.Length > 0 && drSubAllExists_Added.Length > 0)
                {
                    lblAllegationExists.Text = "Allegation entry already exist";
                    lblAllegationExists.Visible = true;
                    //  lblmsg.Text = "Allegation Entry already exist";

                }
                else
                {
                    dr = dtMaster.NewRow();
                    dr[2] = ddlAllegation.SelectedItem.Text.Trim();
                    dr[3] = ddlSubAllegation.SelectedItem.Text.Trim();
                    dr[4] = ddlAllegation.SelectedValue.Trim();
                    dr[5] = ddlSubAllegation.SelectedValue.Trim();
                    dtMaster.Rows.Add(dr);
                    ViewState["MaserTable"] = dtMaster;

                    gvAdd.DataSource = dtMaster;
                    gvAdd.DataBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected DataTable RemoveMaster(DataTable dtMaster, string Allegation, string SubAllegation)
        {
            try
            {
                DataRow[] dr = null;

                dr = dtMaster.Select("Allegation='" + Allegation + "' AND SubAllegation='" + SubAllegation + "'");

                if (dr.Length > 0)
                {
                    dtMaster.Rows.Remove(dr[0]);
                    ViewState["MaserTable"] = dtMaster;
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtMaster;
        }
        public void MaserEventDefination()
        {
            try
            {
                AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
                ((AkshPatal.MasterPage.AkshPatal)this.Master).AddBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_AddBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).EditBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_EditBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).QueryBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_QueryBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).ReportBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_ReportBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;

                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).CausesValidation = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).CausesValidation = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        public bool Valid()
        {
            try
            {
                Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                lblmsg.ForeColor = System.Drawing.Color.Red;
                bool Res = true;
                if (Convert.ToDecimal(txtdOutstanding.Text) < 0)
                {
                    Res = false;
                    lblmsg.Text = "Outstanding Amount Should be positive.";
                }

                // else if ((txtCaseTransactionDate.Text == "") || (txtCaseTransactionDate.Text == "DD/MM/YYYY"))
                //{
                //    Res = false;
                //    lblmsg.Text = "Please enter transaction Date.";
                //}
                else if (ddlCaseFiledBy.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Filed By.";
                }
                else if (ddlForCompany.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select company.";
                }
                else if (txtContractNo.Text == "")
                {
                    Res = false;
                    lblmsg.Text = "Please enter Contract No..";
                }
                else if (ddldJurisdictionBranch.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Jurisdiction Branch.";
                }
                else if (ddldAssignAdvocate.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select assign Advocate.";
                }
                else if (ddldCourtType.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select court type.";
                }
                else if (ddlCourtName.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select court name.";
                }
                else if ((txtdDateOfFiling.Text == "") || (txtdDateOfFiling.Text == "DD/MM/YYYY"))
                {
                    Res = false;
                    lblmsg.Text = "Please enter Date of Filling.";
                }
                else if (ddldNP.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Nature of Proceeding.";
                }
                else if (ddldCD.SelectedValue == "0")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Description.";
                }
                else if (txtEntityID.Text == "")
                {
                    Res = false;
                    lblmsg.Text = "Please select Case Owner.";
                }
                //####else if (ddldCaseStage.SelectedValue == "0")
                //####{
                //####    Res = false;
                //####    lblmsg.Text = "Please select Case Stage.";
                //####}

                return Res;

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

        }
        public bool isNumeric(string val, System.Globalization.NumberStyles NumberStyle)
        {
            try
            {
                Double result;
                return Double.TryParse(val, NumberStyle,
                    System.Globalization.CultureInfo.CurrentCulture, out result);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

        }
        public int Insert(DataSet dsAllegationDtl, DataTable dt_Trans, DataTable dt_Amt)//DataTable dt_Allegation, DataTable dt_SubAllegation
        {
            int intRes = 0;
            string[] strRes = new string[2];
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable2 = new DataTable();
            try
            {
                string f_date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                //CRO.DateFiling = DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy hh:ss:mm", CultureInfo.CreateSpecificCulture("en-US"));
                CRO.DateFiling = Convert.ToDateTime(txtdDateOfFiling.Text.Trim());
                //CRO.DateFiling = DateTime.ParseExact(txtdDateOfFiling.Text.Trim(), "dd/MM/yyyy", null);
                //CRO.DateFiling = Convert.ToDateTime(newdate);
                CRO.ID = Convert.ToInt32("1");
                dtable2 = objCaseRecordingBal.GetDayValidity(CRO, ref Err);
                if (Err == "")
                {
                    if (dtable2.Rows[0][0].ToString() == "True")
                    {
                        CRO.ContractNo = txtContractNo.Text.Trim();
                        DataTable dtable1 = new DataTable();
                        dtable1 = objCaseRecordingBal.GetCaseDetailsByContractNo(CRO, ref Err);
                        if (Err == "")
                        {
                            if (dtable1.Rows.Count == 1)
                            {
                                CRO.ContractDt = Convert.ToDateTime(dtable1.Rows[0]["HPA_DATE1"].ToString());
                                //CRO.ContractDt = DateTime.ParseExact(dtable1.Rows[0]["HPA_DATE"].ToString(), "dd/MM/yyyy HH:mm:ss", null);

                                string Cd_Date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                                if (CRO.ContractDt <= Convert.ToDateTime(Cd_Date))
                                {
                                    CRO = (CaseRecordings)SetInsertValue(CRO, dtable1);
                                    strRes = objLACaseRecordingBal.SaveCaseRecording(CRO, dsAllegationDtl.Tables[0], dsAllegationDtl.Tables[1], dt_Trans, dt_Amt, ref Err);//dt_Allegation, dt_SubAllegation
                                    if (Err == "")
                                    {
                                        intRes = Convert.ToInt32(strRes[0]);
                                        ViewState["CaseTransactionSEQ"] = strRes[0].ToString();
                                    }
                                    else
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Date of Filing Should be greater than Contract Date";
                                }
                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                            return 0;
                        }
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return 0;
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return intRes;
        }
        public Object SetInsertValue(CaseRecordings CRO, DataTable dtable1)
        {
            DataTable dt = new DataTable();
            objCommon = new Common();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.ABR = "CST";
                CRO.SEQ = Convert.ToInt32(objSequence.GetLegalSysCaseNo());
                CRO.CaseTransactionSEQ = "CST" + Convert.ToString(CRO.SEQ);
                CRO.CustLandLine = dtable1.Rows[0]["RESI_TELEPHONE"].ToString().Trim();
                CRO.CustMobile = dtable1.Rows[0]["MOBILE_NO"].ToString().Trim();
                CRO.CustAddress = dtable1.Rows[0]["PLACE"].ToString() + "," + dtable1.Rows[0]["ROAD_NAME"].ToString() + "," + dtable1.Rows[0]["LANDMARK"].ToString() + "," + dtable1.Rows[0]["POSTOFFICE"].ToString();
                CRO.CustCityCode = "";//dtable1.Rows[0]["CustTalukCode"].ToString();
                CRO.CustTalukaCode = dtable1.Rows[0]["TALUK"].ToString().Trim();
                CRO.CustTalukaDesc = dtable1.Rows[0]["CITY_VILLAGE"].ToString().Trim();
                CRO.CustCityDesc = dtable1.Rows[0]["CITY_VILLAGE"].ToString().Trim();
                CRO.CustBranchCode = dtable1.Rows[0]["BRANCH"].ToString().Trim();
                CRO.CustBranchDesc = dtable1.Rows[0]["BRNDES"].ToString().Trim();
                CRO.CustRegionCode = dtable1.Rows[0]["REGION"].ToString().Trim();
                CRO.CustRegionDesc = dtable1.Rows[0]["RGNDES"].ToString().Trim();
                CRO.CustStateCode = dtable1.Rows[0]["STATE"].ToString().Trim();
                CRO.CustStateDesc = dtable1.Rows[0]["STATE_DES"].ToString().Trim();
                CRO.CustZoneCode = dtable1.Rows[0]["ZONE"].ToString().Trim();
                CRO.CustZoneDesc = dtable1.Rows[0]["ZONE_DES"].ToString().Trim();
                CRO.MarketingExecutiveCode = dtable1.Rows[0]["MKTG_EXEC"].ToString().Trim();
                CRO.MarketingExecutiveDesc = dtable1.Rows[0]["EMP_NAME"].ToString().Trim();
                CRO.ManufacturerCode = dtable1.Rows[0]["MANUFACTUR"].ToString().Trim();
                CRO.ManufacturerDesc = dtable1.Rows[0]["MANUDES"].ToString().Trim();
                CRO.SectorOfLoan = dtable1.Rows[0]["SECTOR"].ToString().Trim();
                CRO.BranchIRR = Convert.ToSingle(dtable1.Rows[0]["BRAN_IRR"].ToString());
                CRO.CompanyIRR = Convert.ToSingle(dtable1.Rows[0]["COMP_IRR"].ToString());
                CRO.MovingLoanOutstandingAmt = Convert.ToSingle("0.0");
                CRO.InstallmentsNo = Convert.ToSingle(dtable1.Rows[0]["NOOFINSTL"].ToString());
                CRO.FirstAging = Convert.ToInt32(dtable1.Rows[0]["AGE"].ToString());
                CRO.MovingAging = Convert.ToInt32("0");
                CRO.FirstNPA = Convert.ToChar(dtable1.Rows[0]["NPA_IND"].ToString());
                CRO.LoanInvoiceValue = Convert.ToSingle(dtable1.Rows[0]["INV_VALUE"].ToString().Trim());
                CRO.LoanFinanceAmt = Convert.ToSingle(dtable1.Rows[0]["FIN_AMOUNT"].ToString().Trim());
                CRO.LoanFinanceCharge = Convert.ToSingle(dtable1.Rows[0]["FIN_CHARGE"].ToString().Trim());
                CRO.ReFinanceIndecator = Convert.ToChar(dtable1.Rows[0]["REFINANCE"].ToString().Trim());
                CRO.Asset_Sector_Desc = dtable1.Rows[0]["ASSDES"].ToString().Trim();
                CRO.LoanTenure = Convert.ToSingle(dtable1.Rows[0]["TENURE"].ToString().Trim());
                CRO.Asset_Sector_Code = dtable1.Rows[0]["ASSET_CD"].ToString().Trim();
                CRO.AssetCode = dtable1.Rows[0]["ASSET_CD"].ToString().Trim();
                CRO.AssetDesc = dtable1.Rows[0]["ASSDES"].ToString().Trim();
                CRO.DealerCode = "";// dtable1.Rows[0]["DealerCode"].ToString();
                CRO.DealerName = "";// dtable1.Rows[0]["DealerName"].ToString(); 
                CRO.Address = txtdAddress.Text.Trim();

                CRO.AdvocateSEQCode = ddldAssignAdvocate.SelectedValue;

                CRO.AdvocateName = Convert.ToString(ddldAssignAdvocate.SelectedItem.Text.Trim());
                CRO.Aging = Convert.ToString(ViewState["AGE"]).Trim();

                CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                //  CRO.CaseDescriptionCode = objCommon.GetCODE((ddldCD.SelectedValue).Trim(),ref Err);
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                //CRO.CaseStageID = Convert.ToInt32(objCommon.GetID(ddldCaseStage.SelectedValue.Trim(), ref Err));
                //CRO.CaseStageCode = objCommon.GetCODE(ddldCaseStage.SelectedValue.Trim(), ref Err);
                //CRO.CaseStageSEQCode = objCommon.GetSEQCode(ddldCaseStage.SelectedValue.Trim(), ref Err);
                //####CRO.CaseStageSEQCode = ddldCaseStage.SelectedValue;
                //####CRO.CaseStageName = Convert.ToString(ddldCaseStage.SelectedItem.Text.Trim());
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                CRO.CoApplicantName = "";
                CRO.CollectAmtPostNotice = "";
                CRO.CollectAmtPreNotice = "";
                CRO.CaseSysType = Convert.ToChar(rbldCaseType.SelectedItem.Value);

                CRO.FirstLoanOutstandingAmt = Convert.ToSingle(txtdOutstanding.Text.Trim());

                CRO.CompanyCode = ddlForCompany.SelectedValue;
                CRO.CompanyName = Convert.ToString(ddlForCompany.SelectedItem.Text.Trim());
                CRO.ContractBranch = txtContractBranch.Text;
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.ContractStatus = Convert.ToString(ViewState["STATUS"]).Trim();

                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.CourtTypeName = Convert.ToString(ddldCourtType.SelectedItem.Text.Trim());
                CRO.CustName = txtCustomerName.Text.Trim();

                CRO.EntityType = objUserLogin.EntityType;

                CRO.FBy_Code = ddlCaseFiledBy.SelectedValue;
                CRO.FiledByName = Convert.ToString(ddlCaseFiledBy.SelectedItem.Text.Trim());
                CRO.GurantorName = Convert.ToString(ViewState["gu_name"]).Trim();
                //CRO.JurisdictionID = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationName = Convert.ToString(ddldJurisdictionBranch.SelectedItem.Text.Trim());
                CRO.LegalAmount = Convert.ToDecimal(txtdClaimAmount.Text.Trim());
                CRO.Location = "";//((TextBox)ContentPlaceHolder1.FindControl("txtLocation")).Text;
                CRO.NatureOfContract = Convert.ToString(ViewState["NPA_IND"]);
                CRO.NPAIndicator = txtNPIndicator.Text.Trim();
                //CRO.ProceedingID = objCommon.GetID(ddldNP.SelectedValue ,ref Err);
                //CRO.ProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingSEQCode = ddldNP.SelectedValue;

                CRO.ProceedingName = Convert.ToString(ddldNP.SelectedItem.Text.Trim());

                CRO.CourtSEQCODE = ddlCourtName.SelectedValue;
                CRO.CourtName = Convert.ToString(ddlCourtName.SelectedItem.Text.Trim());

                CRO.CaseTranDate = DateTime.Now; // DateTime.ParseExact(c_Date, "dd/MM/yyyy", null);
                CRO.ContractNo = txtContractNo.Text.Trim();

                CRO.CaseNo = Convert.ToString(ViewState["CaseNo"]);
                CRO.SessionID = Convert.ToInt64(objUserLogin.SessionID);
                CRO.FormCode = objUserLogin.FormIDCode;
                CRO.CreatedBy = objUserLogin.UserName;
                CRO.CreatedByUName = objUserLogin.EntityName;
                CRO.CreatedIP = objUserLogin.LoginIP;
                //CRO.CourtCaseNo = txtdCourtCaseNo.Text.Trim();
                string CourtCaseSeq = objLASeq.GET_LGL_ARB_COURTCASENO_SEQ();
                CRO.CourtCaseNo = "CCN" + CourtCaseSeq;
                CRO.CreatedID = objUserLogin.EntityID;
                CRO.CreatedType = objUserLogin.EntityType;
                CRO.DealerCode = Convert.ToString(ViewState["DealerCode"]);

                CRO.CaseOwnerName = txtEntityID.Text.ToString().Trim();
                CRO.CaseOwnerID = hdn_Code.Value.Trim();
                CRO.CaseOwnerType = hdn_Type.Value.Trim();
                CRO.CustomerClusterId = lblCustomerClusterId.Text;
                //CRO.RecallCode = lblRecallCode.Text;
                //CRO.RecallDate = Convert.ToDateTime(lblRecallDate.Text);
                //CRO.LotSeqNo = lblLotSeqNo.Text.ToString().Trim();
                //CRO.Lotcode = lblLotCode.Text.ToString().Trim();
                //CRO.Lotdate = Convert.ToDateTime(lblLotdate.Text);
                //CRO.BatchSeq = lblBatchSeqNo.Text.ToString().Trim();
                //CRO.Batchcode = lblBatchCode.Text.ToString().Trim();
                //CRO.BatchDate = Convert.ToDateTime(lblBatchDate.Text);
                //CRO.AllocationHdrSeq = lblAllocationHeaderSeq.Text.ToString().Trim();
                //CRO.AllocationHdrCode = lblAllocationHeaderCode.Text.ToString().Trim();
                //CRO.AllocationDtlCode = lblAllocationDetailCode.Text.ToString().Trim();

                //CRO.AllocationDate = Convert.ToDateTime(lblAllocationDate.Text);
                CRO.ContractCanc = 0;
                CRO.CaseType = "A";


            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return CRO;
        }
        public Object SetUpdateValue(CaseRecordings CRO)
        {
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                CRO.CaseTransactionSEQ = Convert.ToString(ViewState["CaseTransactionSEQ"]);
                CRO.CaseNo = Convert.ToString(ViewState["CASENO"]);
                string f_date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                CRO.DateFiling = Convert.ToDateTime(txtdDateOfFiling.Text.Trim());
                //CRO.AdvocateID = objCommon.GetID(ddldAssignAdvocate.SelectedValue,ref Err);
                //CRO.AdvocateCode = objCommon.GetCODE(ddldAssignAdvocate.SelectedValue, ref Err);
                //CRO.AdvocateSEQCode = objCommon.GetSEQCode(ddldAssignAdvocate.SelectedValue, ref Err);
                CRO.AdvocateSEQCode = ddldAssignAdvocate.SelectedValue;
                CRO.AdvocateName = Convert.ToString(ddldAssignAdvocate.SelectedItem.Text.Trim());
                CRO.Aging = Convert.ToString(ViewState["AGE"]).Trim();
                //CRO.CaseDescriptionID = objCommon.GetID(ddldCD.SelectedValue, ref Err);
                //CRO.CaseDescriptionCode = objCommon.GetCODE(ddldCD.SelectedValue, ref Err);
                //CRO.CaseDescriptionSEQCODE = objCommon.GetSEQCode(ddldCD.SelectedValue, ref Err);
                CRO.CaseDescriptionSEQCODE = ddldCD.SelectedValue;
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                //CRO.CaseStageID = objCommon.GetID(ddldCaseStage.SelectedValue, ref Err);
                //CRO.CaseStageCode = objCommon.GetCODE(ddldCaseStage.SelectedValue, ref Err);
                //CRO.CaseStageSEQCode = objCommon.GetSEQCode(ddldCaseStage.SelectedValue, ref Err);
                //####CRO.CaseStageSEQCode = ddldCaseStage.SelectedValue;
                //####CRO.CaseStageName = Convert.ToString(ddldCaseStage.SelectedItem.Text.Trim());
                CRO.CaseDescriptionName = Convert.ToString(ddldCD.SelectedItem.Text.Trim());
                CRO.CoApplicantName = "";
                CRO.CollectAmtPostNotice = "";
                CRO.CollectAmtPreNotice = "";
                CRO.CaseSysType = Convert.ToChar(rbldCaseType.SelectedItem.Value);
                CRO.FirstLoanOutstandingAmt = Convert.ToSingle(txtOutstanding.Text.Trim());
                //CRO.CompanyID = objCommon.GetID(ddlForCompany.SelectedValue, ref Err);
                //CRO.CompanyCode = objCommon.GetCODE(ddlForCompany.SelectedValue, ref Err);
                CRO.CompanyCode = ddlForCompany.SelectedValue;
                CRO.CompanyName = Convert.ToString(ddlForCompany.SelectedItem.Text.Trim());
                CRO.ContractBranch = txtContractBranch.Text.Trim();
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.ContractStatus = Convert.ToString(ViewState["STATUS"]).Trim();
                //CRO.CourtTypeID = objCommon.GetID(ddldCourtType.SelectedValue, ref Err);
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err).Trim();
                //CRO.CourtTypeCode = objCommon.GetCODE(ddldCourtType.SelectedValue,ref Err).Trim();

                CRO.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                CRO.CourtTypeName = Convert.ToString(ddldCourtType.SelectedItem.Text.Trim());
                CRO.CustName = txtCustomerName.Text.Trim();
                string s_Date = convertTo_MMDDYYYY(txtdDateOfFiling.Text.Trim());
                CRO.DateFiling = DateTime.ParseExact(s_Date, "dd/MM/yyyy", null);
                CRO.EntityType = objUserLogin.EntityType;
                // CRO.FiledByID = objCommon.GetID(ddlCaseFiledBy.SelectedValue, ref Err);
                //CRO.FBy_Code = objCommon.GetCODE(ddlCaseFiledBy.SelectedValue, ref Err);
                CRO.FBy_Code = ddlCaseFiledBy.SelectedValue;
                CRO.FiledByName = Convert.ToString(ddlCaseFiledBy.SelectedItem.Text.Trim());
                CRO.GurantorName = Convert.ToString(ViewState["gu_name"]).Trim();
                //CRO.JurisdictionID = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue).Trim();
                CRO.JurisdicationName = Convert.ToString(ddldJurisdictionBranch.SelectedItem.Text.Trim());
                CRO.LegalAmount = Convert.ToDecimal(txtdClaimAmount.Text.Trim());
                CRO.Location = "";
                CRO.NatureOfContract = Convert.ToString(ViewState["NPA_IND"]).Trim();
                CRO.NPAIndicator = txtNPIndicator.Text.Trim();
                //CRO.ProceedingID = objCommon.GetID(ddldNP.SelectedValue, ref Err);
                //CRO.ProceedingSEQCode = objCommon.GetSEQCode(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingSEQCode = ddldNP.SelectedValue;
                //CRO.ProceedingCode = objCommon.GetCODE(ddldNP.SelectedValue, ref Err);
                CRO.ProceedingName = Convert.ToString(ddldNP.SelectedItem.Text.Trim());
                //CRO.CourtID = objCommon.GetID(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtCode = objCommon.GetCODE(ddlCourtName.SelectedValue, ref Err);
                //CRO.CourtSEQCode = objCommon.GetSEQCode(ddlCourtName.SelectedValue, ref Err);
                CRO.CourtSEQCode = ddlCourtName.SelectedValue;
                CRO.CourtName = Convert.ToString(ddlCourtName.SelectedItem.Text).Trim();
                CRO.CaseTranDate = DateTime.Now; //Convert.ToDateTime(txtCaseTransactionDate.Text.Trim());
                CRO.ContractNo = txtContractNo.Text.Trim();
                CRO.Address = txtdAddress.Text.Trim();
                //  CRO.CaseNo = Convert.ToString(ViewState["CaseNo"]).Trim();
                CRO.CourtCaseNo = txtdCourtCaseNo.Text.Trim();
                CRO.SessionID = Convert.ToInt64(objUserLogin.SessionID);
                CRO.FormCode = objUserLogin.FormIDCode;
                CRO.UpdatedBy = objUserLogin.UserName.Trim();
                CRO.UpdatedByUName = objUserLogin.EntityName.Trim();
                CRO.UpdatedIP = objUserLogin.LoginIP;
                CRO.UpdatedID = objUserLogin.EntityID;
                CRO.UpdatedType = objUserLogin.EntityType;
                CRO.DealerCode = Convert.ToString(ViewState["DealerCode"]);
                CRO.CaseOwnerID = hdn_Code.Value.Trim();
                CRO.CaseOwnerType = hdn_Type.Value.Trim();
                CRO.CaseOwnerName = txtEntityID.Text.ToString().Trim();
                if (ChkCancelContract.Checked)
                {
                    CRO.ContractCanc = 1;
                    CRO.ContractCancduid = objUserLogin.EntityID;
                }
                else
                {
                    CRO.ContractCanc = 0;

                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return CRO;
        }
        private string convertTo_MMDDYYYY(string sDate)
        {
            try
            {
                string sMMDDYYYY = sDate;

                return sMMDDYYYY;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        private string convertTo_ddMMyyyyhhssmm(string sDate)
        {
            try
            {
                string ddMMyyyyhhssmm = sDate;

                return ddMMyyyyhhssmm;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        private void BindAdvocate()
        {
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dTable = new DataTable();
            CRO.JurisdicationCode = Convert.ToString(ddldJurisdictionBranch.SelectedValue);
            try
            {
                dTable = objLACaseRecordingBal.GetAdvocate_LA(ref Err);
                if (Err == "")
                {
                    ddldAssignAdvocate.Items.Clear();
                    ddldAssignAdvocate.Items.Add(new ListItem("Please select", "0"));
                    if (dTable.Rows.Count != 0)
                    {
                        ddldAssignAdvocate.DataSource = dTable;
                        ddldAssignAdvocate.DataTextField = "FullName";
                        ddldAssignAdvocate.DataValueField = "CODE";
                        ddldAssignAdvocate.ToolTip = "Select Advocate";
                        ddldAssignAdvocate.DataBind();
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                    return;
                }
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }


        }
        public DataSet Insert_CaseAlligation()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataSet dsAllegationDtl = new DataSet();
            DataTable dt_Allegation = new DataTable();
            DataTable dt_SubAllegation = new DataTable();
            DataTable dt_Dtl = new DataTable();
            CRO = new CaseRecordings();
            objCommon = new Common();

            dt_Allegation.Columns.Add("SEQ", typeof(String));
            dt_Allegation.Columns.Add("SEQCODE", typeof(String));
            dt_Allegation.Columns.Add("NAME", typeof(String));
            DataRow dr = null;

            dt_SubAllegation.Columns.Add("SEQ", typeof(String));
            dt_SubAllegation.Columns.Add("SEQCODE", typeof(String));
            dt_SubAllegation.Columns.Add("NAME", typeof(String));
            dt_SubAllegation.Columns.Add("DTLSEQ", typeof(String));
            DataRow drow = null;

            try
            {
                #region ####
                //if (cbldAllegation.Items.Count > 0)
                //{
                //    foreach (ListItem li in cbldAllegation.Items)
                //    {
                //        if (li.Selected)
                //        {
                //            dr = dtable2.NewRow();
                //            //dr["ID"] = objCommon.GetID(li.Value,ref Err).ToString();
                //            //dr["CODE"] = objCommon.GetCODE(li.Value, ref Err);
                //            // dr["SEQCODE"] = objCommon.GetAllegationSEQ(li.Value, ref Err);
                //            dr["SEQCODE"] = li.Value;
                //            dr["NAME"] = li.Text;
                //            dtable2.Rows.Add(dr);
                //        }
                //    }
                //}
                #endregion

                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        ViewState["AllegationSequenceNo"] = objMFEKA_Seq.GET_LGL_ALLEGATIONDTL_SEQ();
                        CRO.AllegationSeq = Convert.ToString(ViewState["AllegationSequenceNo"]);
                        CRO.AllegationSEQCode = "ALD" + CRO.AllegationSeq; //Abbrevation Required.

                        dr = dt_Allegation.NewRow();
                        dr[0] = CRO.AllegationSEQCode;
                        dr[1] = CRO.AllegationSeq;// dr2["CaseStageSeq"];
                        dr[2] = dr2["Allegation"];
                        dt_Allegation.Rows.Add(dr);

                        ViewState["SubAllegationSequenceNo"] = objMFEKA_Seq.GET_LGL_SUBALLEGATIONDTL_SEQ();
                        CRO.SubAllegationSeq = Convert.ToString(ViewState["SubAllegationSequenceNo"]);
                        CRO.SubAllegationSEQCode = "SALD" + CRO.SubAllegationSeq; //Abbrevation Required.

                        drow = dt_SubAllegation.NewRow();
                        drow[0] = CRO.SubAllegationSEQCode;
                        drow[1] = CRO.SubAllegationSeq;// dr2["SubCaseStageSeq"];
                        drow[2] = dr2["SubAllegation"];
                        drow[3] = CRO.AllegationSEQCode;
                        dt_SubAllegation.Rows.Add(drow);

                        //dr = dt_Allegation.NewRow();
                        //dr[0] = dr2["AllegationSeq"];
                        //dr[1] = dr2["Allegation"];
                        //dt_Allegation.Rows.Add(dr);
                    }
                    dsAllegationDtl.Tables.Add(dt_Allegation);
                    dsAllegationDtl.Tables.Add(dt_SubAllegation);
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dsAllegationDtl;
        }
        public DataTable Insert_CaseSubAlligation()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataTable dtable2 = new DataTable();
            DataTable dt_Dtl = new DataTable();
            objCommon = new Common();
            dtable2.Columns.Add("SEQCODE", typeof(String));
            dtable2.Columns.Add("NAME", typeof(String));
            DataRow dr = null;
            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        dr = dtable2.NewRow();
                        dr[0] = dr2["SubAllegationSeq"];
                        dr[1] = dr2["SubAllegation"];
                        dtable2.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtable2;
        }
        public DataTable Insert_CaseTransferdtl()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable = new DataTable();
            dtable.Columns.Add("CODE", typeof(String));
            dtable.Columns.Add("NAME", typeof(String));
            dtable.Columns.Add("TYPE", typeof(String));
            dtable.Columns.Add("DATE", typeof(string));
            DataRow dr = null;
            try
            {
                string Code = string.Empty;
                string Name = string.Empty;
                string Type = string.Empty;
                for (int i = 0; i < 4; i++)
                {
                    dr = dtable.NewRow();
                    if (i == 0)
                    {
                        dr["CODE"] = ddldJurisdictionBranch.SelectedValue;
                        dr["NAME"] = ddldJurisdictionBranch.SelectedItem.Text;
                        dr["TYPE"] = "JUR";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 1)
                    {
                        dr["CODE"] = ddldNP.SelectedValue;
                        dr["NAME"] = ddldNP.SelectedItem.Text.Trim();
                        dr["TYPE"] = "NAP";
                        dr["DATE"] = DateTime.Now.ToString();//txtCaseTransactionDate.Text;
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 2)
                    {
                        dr["CODE"] = ddldCD.SelectedValue;
                        dr["NAME"] = ddldCD.SelectedItem.Text.Trim();
                        dr["TYPE"] = "CAD";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    #region ####
                    //else if (i == 3)
                    //{
                    //    dr["CODE"] = ddldCaseStage.SelectedValue;
                    //    dr["NAME"] = ddldCaseStage.SelectedItem.Text.Trim();
                    //    dr["TYPE"] = "CST";
                    //    dr["DATE"] = DateTime.Now.ToString(); // Convert.ToString(txtCaseTransactionDate.Text);
                    //    dtable.Rows.Add(dr);
                    //}
                    #endregion
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }
            return dtable;
        }

        public DataTable Insert_Amount()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            DataTable dtable = new DataTable();
            dtable.Columns.Add("AMT", typeof(String));
            dtable.Columns.Add("TYPE", typeof(String));
            dtable.Columns.Add("DATE", typeof(string));
            DataRow dr = null;

            string Code = string.Empty;
            try
            {

                for (int i = 0; i < 2; i++)
                {
                    dr = dtable.NewRow();
                    if (i == 0)
                    {
                        dr["AMT"] = txtdOutstanding.Text;
                        dr["TYPE"] = "OUT";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                    else if (i == 1)
                    {
                        dr["AMT"] = txtdClaimAmount.Text;
                        dr["TYPE"] = "CLM";
                        dr["DATE"] = DateTime.Now.ToString();//Convert.ToString(txtCaseTransactionDate.Text);
                        dtable.Rows.Add(dr);
                    }
                }


            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtable;
        }

        public void CaseFiligdtl(string strCode)
        {
            pDetails.Visible = false;
            pCustomerdtl.Visible = true;
            // PnlUpContractDetails.Visible = true;
            string Err = string.Empty;
            DataTable dTable = new DataTable();
            CaseRecordingBal objCaseRecordingBal = new CaseRecordingBal();
            CaseRecordings CRO = new CaseRecordings();
            CRO.CaseTransactionSEQ = strCode;
            try
            {
                dTable = objLACaseRecordingBal.GetCaseFilingByCode_LA(CRO, ref Err);
                if (Err == "")
                {
                    if (dTable.Rows.Count == 1)
                    {
                        Panel1.Visible = true;
                        PnlAllegationDetails.Visible = true;
                        ViewState["CaseTransactionSEQ"] = strCode;
                        lblctype.Text = dTable.Rows[0]["CourtTypeName"].ToString();

                        ddldJurisdictionBranch.SelectedItem.Text = dTable.Rows[0]["JurisdictionName"].ToString();
                        lbljuribranch.Text = dTable.Rows[0]["JurisdictionName"].ToString();
                        rbldCaseType.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString();

                        txtOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                        lblout.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();

                        ddlCaseFiledBy.SelectedValue = dTable.Rows[0]["FBy_Code"].ToString().Trim();
                        ddldNP.SelectedValue = dTable.Rows[0]["ProceedingCode"].ToString();
                        lblnproceeding.Text = dTable.Rows[0]["ProceedingName"].ToString();
                        txtdAddress.Text = dTable.Rows[0]["Address"].ToString();
                        lbladdress.Text = dTable.Rows[0]["Address"].ToString();
                        txtdAddress.Enabled = true;
                        ViewState["AGE"] = dTable.Rows[0]["Aging"].ToString();
                        BindCaseDesc();
                        ddldCD.SelectedValue = dTable.Rows[0]["CaseDescriptionCode"].ToString();
                        BindCourtType(ddldNP.SelectedValue, ddldCD.SelectedValue);
                        //***ddldCourtType.SelectedItem.Text = dTable.Rows[0]["CourtTypeName"].ToString();
                        ddldCourtType.SelectedValue = dTable.Rows[0]["CT_CODE"].ToString();
                        casedesc.Text = dTable.Rows[0]["CaseDescriptName"].ToString();
                        //####BindCaseStage();
                        //####ddldCaseStage.SelectedValue = dTable.Rows[0]["CaseStageCode"].ToString().Trim();
                        //####lblcstage.Text = dTable.Rows[0]["caseStageName"].ToString().Trim();
                        txtdOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                        //lblou
                        //***ddlCourtName.SelectedItem.Text = dTable.Rows[0]["CourtName"].ToString();
                        lblCname.Text = dTable.Rows[0]["CourtName"].ToString();
                        ViewState["CASENO"] = dTable.Rows[0]["SysCaseNo"].ToString();
                        //####ddldCaseStage.SelectedValue = dTable.Rows[0]["CaseStageCode"].ToString();
                        ViewState["CoApplicantName"] = dTable.Rows[0]["CoApplicantName"].ToString();

                        ddlForCompany.SelectedValue = dTable.Rows[0]["C_CODE"].ToString();
                        txtContractBranch.Text = dTable.Rows[0]["ContractBranch"].ToString();

                        txtContractNo.Text = dTable.Rows[0]["ContractNo"].ToString();

                        ViewState["STATUS"] = dTable.Rows[0]["ContractStatus"].ToString();

                        txtCustomerName.Text = dTable.Rows[0]["CustName"].ToString();
                        if (dTable.Rows[0]["DateFiling"].ToString() == null || dTable.Rows[0]["DateFiling"].ToString() == "")
                        {
                            txtdDateOfFiling.Text = "";
                            lbldatefiling.Text = "";
                        }
                        else
                        {
                            string s_Date = Convert.ToDateTime(dTable.Rows[0]["DateFiling"].ToString()).ToString("dd/MM/yyyy");
                            txtdDateOfFiling.Text = (s_Date);
                            lbldatefiling.Text = (s_Date);
                        }

                        ViewState["EntityType"] = dTable.Rows[0]["EntityType"].ToString();
                        ViewState["gu_name"] = dTable.Rows[0]["GurantorName"].ToString();
                        //ddldJurisdictionBranch.SelectedValue = dTable.Rows[0]["JurisdictionID"].ToString();
                        ddldJurisdictionBranch.SelectedValue = dTable.Rows[0]["JurisdictionCode"].ToString().Trim();
                        BindAdvocate();
                        BindCourtName();
                        ddldAssignAdvocate.SelectedValue = dTable.Rows[0]["AdvocateCode"].ToString();
                        if (dTable.Rows[0]["CN_CODE"].ToString() != "0")
                        {
                            ddlCourtName.SelectedValue = dTable.Rows[0]["CN_CODE"].ToString();
                        }
                        txtdClaimAmount.Text = dTable.Rows[0]["LegalAmount"].ToString();
                        lblcamt.Text = dTable.Rows[0]["LegalAmount"].ToString();

                        ViewState["NPA_IND"] = dTable.Rows[0]["NatureOfContract"].ToString();
                        txtNPIndicator.Text = dTable.Rows[0]["NPAIndicator"].ToString();

                        txtLoanAmount.Text = dTable.Rows[0]["LoanFinanceAmt"].ToString();
                        if (dTable.Rows[0]["Contract_Date"].ToString() == null || dTable.Rows[0]["Contract_Date"].ToString() == "")
                        {
                            txtContractDate.Text = "";
                        }
                        else
                        {
                            txtContractDate.Text = Convert.ToDateTime(dTable.Rows[0]["Contract_Date"].ToString()).ToString("dd/MM/yyyy");
                        }



                        txtdOutstanding.Text = dTable.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                        txtMarketingExecutive.Text = dTable.Rows[0]["MarketingExecutiveDesc"].ToString();
                        txtAssetDescription.Text = dTable.Rows[0]["Asset_Sector_Desc"].ToString();
                        txtCustomerCellNo.Text = dTable.Rows[0]["CustMobile"].ToString();
                        txtCustLandLine.Text = dTable.Rows[0]["CustLandline"].ToString();

                        lblCaseOwner.Text = dTable.Rows[0]["f_EntityName"].ToString();
                        txtEntityID.Text = dTable.Rows[0]["f_EntityName"].ToString();
                        hdn_Type.Value = dTable.Rows[0]["f_EntityType"].ToString();
                        hdn_Code.Value = dTable.Rows[0]["f_EntityID"].ToString();

                        lblCustomerClusterId.Text = dTable.Rows[0]["f_CustomerClusterId"].ToString();
                        lblRecallCode.Text = dTable.Rows[0]["f_RecallCode"].ToString();
                        lblRecallDate.Text = dTable.Rows[0]["RecallDate"].ToString();
                        lblLotSeqNo.Text = dTable.Rows[0]["f_Lot_HdrSeq"].ToString();
                        lblLotCode.Text = dTable.Rows[0]["f_Lot_Hdr_UserCd"].ToString();
                        lblLotdate.Text = dTable.Rows[0]["Lotdate"].ToString();
                        lblBatchSeqNo.Text = dTable.Rows[0]["f_Batch_HdrSeq"].ToString();
                        lblBatchCode.Text = dTable.Rows[0]["f_Batch_Hdr_UserCd"].ToString();
                        lblBatchDate.Text = dTable.Rows[0]["BatchDate"].ToString();
                        lblAllocationHeaderSeq.Text = dTable.Rows[0]["f_Alloc_HdrSeq"].ToString();
                        lblAllocationHeaderCode.Text = dTable.Rows[0]["f_AllocationHdrCode"].ToString();
                        lblAllocationDetailCode.Text = dTable.Rows[0]["f_AllocationDtlCode"].ToString();
                        lblAllocationDate.Text = dTable.Rows[0]["AllocationDate"].ToString();


                        ViewState["CaseTransactionID"] = dTable.Rows[0]["CaseTransactionID"].ToString();
                        ViewState["CaseTransactionDate"] = dTable.Rows[0]["CaseTranDate"].ToString();
                        //txtCaseTransactionDate.Text = dTable.Rows[0]["CaseTranDate1"].ToString();
                        txtdCourtCaseNo.Text = dTable.Rows[0]["CourtCaseNo"].ToString();
                        lblccaseno.Text = dTable.Rows[0]["CourtCaseNo"].ToString();
                        ViewState["HearingCount"] = dTable.Rows[0]["HearingCount"].ToString();
                        ViewState["DealerCode"] = dTable.Rows[0]["DealerCode"].ToString();
                        lbladvocate.Text = dTable.Rows[0]["Advocatename"].ToString();
                        if (dTable.Rows[0]["CaseSysType"].ToString().Trim() == "1")
                        {
                            lblcasetype.Text = "New Record";
                        }
                        else if (dTable.Rows[0]["CaseSysType"].ToString().Trim() == "2")
                        {
                            lblcasetype.Text = "Old Record";
                        }

                        //lblcasetype
                        rbldCaseType.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString().Trim();
                        BindAllegation();

                        //ddlAllegation.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString().Trim();
                        //ddlSubAllegation.SelectedValue = dTable.Rows[0]["CaseSysType"].ToString().Trim();
                        CRO.ContractNo = dTable.Rows[0]["ContractNo"].ToString();
                        dTable = objCaseRecordingBal.GetAllegationByContractNo(CRO, ref Err);
                        if (dTable != null)
                        {
                            if (dTable.Rows.Count > 0)
                            {
                                gvEdit.DataSource = dTable;
                                gvEdit.DataBind();
                                PnlAllegationDetails.Visible = true;

                            }
                            else
                            {
                                PnlAllegationDetails.Visible = false;
                            }

                        }
                        else
                        {
                            PnlAllegationDetails.Visible = false;
                        }

                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        public int Update(string strSysCaseNo, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_trans, DataTable dt_Amt)
        {
            int intRes = 0;
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            objCaseRecordingBal = new CaseRecordingBal();
            CRO = new CaseRecordings();
            try
            {
                DateTime Pre_TransactionDate = Convert.ToDateTime(ViewState["CaseTransactionDate"]);
                DateTime Cur_transactionDate = DateTime.Now; ;

                if (Cur_transactionDate >= Pre_TransactionDate)
                {
                    CRO = (CaseRecordings)SetUpdateValue(CRO);
                    intRes = objLACaseRecordingBal.UpdateCaseRecording_LA(CRO, dt_Allegation, dt_SubAllegation, dt_trans, dt_Amt, ref Err);
                    if (Err != "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return 0;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Transaction Date should be Greater than Previous Case Transaction Date:" + Pre_TransactionDate.ToString("dd/MM/yyyy");
                }

            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }


            return intRes;
        }
        public void GetCourtName(string CourtName)
        {
            try
            {
                string strErr = string.Empty;
                CRO = new CaseRecordings();
                objCaseRecordingBal = new CaseRecordingBal();
                CRO.CourtName = CourtName;
                txtdAddress.Text = objCaseRecordingBal.GetCourt_Address(CRO, ref strErr);
                if (strErr != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = strErr;
                }
            }
            catch (Exception ee)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

        }
        #endregion

        #region MasterEvent
        private void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = btnEdit;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = btnReport;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = btnSave;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = btnCancel;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = btnHelp;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = btnAdd;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = btnSearch;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            try
            {
                SetMenuBarButtons(false, false, true, true, true, false, false);
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LACase Recording - Add";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblmsg = ((Label)Page.Master.FindControl("lblErrormsg"));
                DataSet ds = new DataSet();
                DataTable dt_Allegation = new DataTable();
                DataTable dt_SubAllegation = new DataTable();
                DataTable dt_Trans = new DataTable();
                DataTable dt_Amount = new DataTable();
                DataTable dt_ChkCaseTrg = new DataTable();
                string AllegationList = string.Empty;
                string SubAllegationList = string.Empty;

                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if (txtdOutstanding.Text == "")
                    {
                        txtdOutstanding.Text = "0";
                    }

                    bool res = Valid();
                    int intID = 0;
                    if (res)
                    {
                        res = isNumeric(txtdOutstanding.Text, System.Globalization.NumberStyles.Float);
                        if (res)
                        {
                            res = isNumeric(txtdClaimAmount.Text, System.Globalization.NumberStyles.Float);
                            if (res)
                            {
                                #region ####
                                //foreach (ListItem li in cbldAllegation.Items)
                                //{
                                //    if (li.Selected)
                                //    {
                                //        AllegationList = AllegationList + li.Value + ",";
                                //    }

                                //}
                                //if (!string.IsNullOrEmpty(AllegationList))
                                //{
                                //    AllegationList = AllegationList.Substring(0, AllegationList.Length - 1);
                                //}

                                //dt_ChkCaseTrg = objCaseRerdingChkBal.IsCheckCaseTransactionExist(txtContractNo.Text.Trim(),
                                //   Convert.ToDouble(txtdClaimAmount.Text),
                                //   Convert.ToDateTime(txtdDateOfFiling.Text),
                                //    ddldNP.SelectedItem.ToString(),
                                //    string.Empty,
                                //    //####ddldCaseStage.SelectedItem.ToString(),
                                //    txtdCourtCaseNo.Text.Trim(),
                                //    ddldAssignAdvocate.SelectedItem.ToString(),
                                //    AllegationList, ref Err);
                                #endregion

                                DataTable dt_Dtl = null;
                                if (ViewState["MaserTable"] != null)
                                {
                                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                                }

                                if (dt_Dtl != null || dt_Dtl.Rows.Count != 0)
                                {
                                    foreach (DataRow dr in dt_Dtl.Rows)
                                    {
                                        AllegationList = AllegationList + dr["Allegation"].ToString() + ",";
                                        SubAllegationList = SubAllegationList + dr["SubAllegation"].ToString() + ",";
                                    }
                                    if (!string.IsNullOrEmpty(AllegationList))
                                    {
                                        AllegationList = AllegationList.Substring(0, AllegationList.Length - 1);
                                    }
                                    if (!string.IsNullOrEmpty(AllegationList))
                                    {
                                        SubAllegationList = SubAllegationList.Substring(0, SubAllegationList.Length - 1);
                                    }

                                    dt_ChkCaseTrg = objCaseRerdingChkBal.IsCheckCaseTransactionExistNew(txtContractNo.Text.Trim(),
                                       Convert.ToDouble(txtdClaimAmount.Text),
                                       Convert.ToDateTime(txtdDateOfFiling.Text),
                                        ddldNP.SelectedItem.ToString(),
                                        txtdCourtCaseNo.Text.Trim(),
                                        ddldAssignAdvocate.SelectedItem.ToString(),
                                        AllegationList,
                                        SubAllegationList, "", ref Err);

                                    if (dt_ChkCaseTrg != null)
                                    {
                                        if (dt_ChkCaseTrg.Rows[0]["CaseTransactionCount"].ToString() == "0")
                                        {
                                            ds = Insert_CaseAlligation();
                                            //dt_SubAllegation = Insert_CaseSubAlligation();
                                            dt_Trans = Insert_CaseTransferdtl();
                                            dt_Amount = Insert_Amount();
                                            intID = Insert(ds, dt_Trans, dt_Amount);//dt_Allegation, dt_SubAllegation
                                            if (intID > 0)
                                            {
                                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Record Save Successfully with Case No." + ExceptionLog.Encrypt(CRO.CaseTransactionSEQ, true);
                                                // Response.Redirect("~/Transaction/CaseTracking/Search_LA.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);

                                                ExceptionLog.DefaultRoutes();
                                                Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                            }
                                        }
                                        else
                                        {
                                            lblmsg.Text = "The details entered by you matches with the existing entry in the records. Request you to please reconfirm the details so as to avoid duplicate entries. For any query please discuss with HO Legal.";
                                        }
                                    }
                                    else
                                    {
                                        lblmsg.Text = "Case Recording data not found.";

                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "First add aleast one Allegation";

                                }

                            }
                            else
                            {
                                lblmsg.Text = "Incorrect claim amount.";
                            }
                        }
                        else
                        {
                            lblmsg.Text = "Incorrect outstnading amount.";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    bool res = Valid();
                    int intID = 0;
                    if (res)
                    {
                        ViewState["CaseTransactionSEQ"] = Convert.ToString(Request.QueryString["Code"]);
                        res = isNumeric(txtdOutstanding.Text, System.Globalization.NumberStyles.Float);
                        if (res)
                        {
                            res = isNumeric(txtdClaimAmount.Text, System.Globalization.NumberStyles.Float);
                            if (res)
                            {
                                ds = Insert_CaseAlligation();
                                if (ds.Tables.Count > 0)
                                {
                                    //dt_SubAllegation = Insert_CaseSubAlligation();
                                    dt_Trans = Insert_CaseTransferdtl();
                                    dt_Amount = Insert_Amount();
                                    intID = Update(Convert.ToString(Request.QueryString["Code"]), ds.Tables[0], ds.Tables[1], dt_Trans, dt_Amount);
                                    if (intID > 0)
                                    {
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Record updated Successfully with Case No." + ExceptionLog.Encrypt(CRO.CaseTransactionSEQ, true);
                                        // Response.Redirect("~/Transaction/CaseTracking/Search_LA.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);

                                        ExceptionLog.DefaultRoutes();
                                        Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "First add aleast one Allegation.";
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Incorrect claim amount.";
                            }
                        }
                        else
                        {
                            lblmsg.Text = "Incorrect outstnading amount.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {
            try
            {
                pDetails.Visible = true;
                TRCancelContarct.Visible = true;
                Panel1.Visible = false;
                // PnlAllegationDetails.Visible = true;
                ddlCaseFiledBy.Enabled = false;
                ddlForCompany.Enabled = false;

                // Panel1.Visible = true;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Transaction/CaseTracking/Search_LA.aspx");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LACase Recording - Search";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LACase Recording- Search";
                // Response.Redirect("~/Transaction/CaseTracking/Search_LA.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);

                ExceptionLog.DefaultRoutes();
                Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #endregion
    }
}