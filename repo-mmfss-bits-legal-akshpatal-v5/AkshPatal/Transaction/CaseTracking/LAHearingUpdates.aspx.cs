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
using System.Web.Services;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LAHearingUpdates : System.Web.UI.Page
    {
        LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
        LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
        Sequence.WebService objsequence = new Sequence.WebService();
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        Common objCommon = null;
        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022

                Response.Redirect("~/Error/ErrorPage.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }

            Label lblErrormsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblErrormsg.Text = "";
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {

                try
                {
                    setDateToReadOnly();
                    FillJuricBranch();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    if (Request.QueryString["Code"] != null)
                    {
                        lblFormName.Text = "LAHearing Updates - Edit";
                        pHeader.Visible = false;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                        HearingDetails(Convert.ToString(Request.QueryString["Code"]));

                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "LAHearing Updates - Add";
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                        //CHANGES - 28-11-2022
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("Search", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }

                }
                catch (Exception ex)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ExceptionLog.LogException(ex, ex.Source);
                }

            }
        }
        protected void btnhusearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validate_Search())
                {
                    //string Err = string.Empty;
                    //CaseRecordings CRO = new CaseRecordings();
                    //CRO.ContractNo = txtSearch.Text.ToString().Trim();
                    //DataTable dtExists = objLACaseRecordingBal.CheckBatchApproved_LA(CRO, ref Err);
                    //if (dtExists.Rows.Count != 0)
                    //{
                    //    if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                    //    {
                    //        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Batch is not approved for the contract";

                    //        return;

                    //    }
                    //}
                    BindGrid();
                    BindContractDetails();

                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void gvbtnSelect_click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                Label lblSysCaseNo = (Label)gvhuCaseData.Rows[RowId].FindControl("lblSysCaseNo");

                ViewState["CaseNo"] = lblSysCaseNo.Text;
                string Rowid = lblSysCaseNo.Text.Trim();
                Bind_casedtl(Rowid);
                pPrevHeader.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected void ddlSearchBY_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (ddlSearchBY.SelectedValue != "0")
                {
                    txtSearch.Enabled = true;
                    txtSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void lnkbtnShowPrevHearing_Click(object sender, EventArgs e)
        {
            try
            {
                GetAllPreviousHearingDetail();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        //protected void ddlhuCotcasstg_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string CaseStageCode = ddlhuCotcasstg.SelectedValue.Trim();
        //    string CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim(); ;
        //    FillSubCaseStage(CaseStageCode, CaseStageName);
        //}

        #endregion
        #region Function
        private void FillJuricBranch()
        {
            string Err = string.Empty;
            objsession = HttpContext.Current.Session;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            string strUserName = string.Empty;
            // strUserName = objUserLogin.UserName;
            strUserName = objUserLogin.EntityID;
            try
            {
                dTable = objHearingUpdateBal.GetJuricdictionBranch(strUserName, ref Err);
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlhuJuridic_Branch.DataTextField = "BRNDES";
                        ddlhuJuridic_Branch.DataValueField = "branch";
                        ddlhuJuridic_Branch.ToolTip = "Select Jurisdiction";
                        ddlhuJuridic_Branch.DataSource = dTable;
                        ddlhuJuridic_Branch.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                objHearingUpdateBal = null;
            }

        }

        private void BindGrid()
        {
            try
            {
                DataTable dTable1 = new DataTable();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;

                if (ddlhuJuridic_Branch.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Branch!!";
                    ddlhuJuridic_Branch.Focus();
                }
                else
                {
                    dTable1 = SearchHearingUpdate();
                    if (dTable1.Rows.Count != 0)
                    {
                        gvhuCaseData.DataSource = dTable1;
                        gvhuCaseData.DataBind();
                        // this.gvhuCaseData.Visible = true;
                        pGrid.Visible = true;
                        pDetail.Visible = false;
                        PnlUpContractDetails.Visible = true;
                    }
                    else
                    {
                        PnlUpContractDetails.Visible = false;
                        pGrid.Visible = false;
                        pDetail.Visible = false;
                        pPrevHeader.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        private void BindContractDetails()
        {
            try
            {
                DataTable dtContract = new DataTable();
                DataTable dtContractNo = new DataTable();
                objHearingUpdateBal = new HearingUpdateBal();
                string Err = string.Empty;
                //dtContractNo = SearchHearingUpdate();
                CaseRecordings CRO = new CaseRecordings();
                CRO.ContractNo = txtSearch.Text.ToString().Trim();
                dtContract = objLACaseRecordingBal.GetContractDetails_LA(CRO, ref Err);

                if (dtContract.Rows.Count != 0)
                {
                    lblCustomerClusterId.Text = "123456";
                    lblRecallCode.Text = "Recall Code";
                    lblRecallDate.Text = "21/01/2014";
                    lblLotSeqNo.Text = "LALHD307";
                    lblLotCode.Text = "Test Lotcode 123";
                    lblLotdate.Text = "21/01/2014";
                    lblBatchSeqNo.Text = "LABHD307";
                    lblBatchCode.Text = "TestBacth Code 123";
                    lblBatchDate.Text = "21/01/2014";
                    lblAllocationHeaderSeq.Text = "LAAHD6";
                    lblAllocationHeaderCode.Text = "Test All Hdr Code";
                    lblAllocationDetailCode.Text = "Test All Dtl Code";
                    lblAllocationDate.Text = "21/01/2014";
                    //lblCustomerClusterId.Text = Convert.ToString(dtContract.Rows[0]["CUSTOMERCLUSTERID"]);
                    //lblRecallCode.Text = "";
                    //lblRecallDate.Text = Convert.ToString(dtContract.Rows[0]["RECALLDATE"]);
                    //lblLotSeqNo.Text = Convert.ToString(dtContract.Rows[0]["LOTSEQ"]);
                    //lblLotCode.Text = Convert.ToString(dtContract.Rows[0]["LOTCODE"]);
                    //lblLotdate.Text = Convert.ToString(dtContract.Rows[0]["LOTDATE"]);
                    // lblBatchSeqNo.Text = Convert.ToString(dtContract.Rows[0]["BATCHSEQ"]);

                    //lblBatchCode.Text = Convert.ToString(dtContract.Rows[0]["BATCHCODE"]);
                    //lblBatchDate.Text = Convert.ToString(dtContract.Rows[0]["BATCHDATE"]);
                    //lblAllocationHeaderSeq.Text = Convert.ToString(dtContract.Rows[0]["Alloc_HdrSeq"]);
                    //lblAllocationHeaderCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationHDRCode"]);
                    //lblAllocationDetailCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationDTLCode"]);
                    //lblAllocationDate.Text = Convert.ToString(dtContract.Rows[0]["ALLOCATIONDATE"]);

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
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        protected DataTable SearchHearingUpdate()
        {
            HBO = new HearingUpdate();
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            string Err = string.Empty;
            try
            {
                if (ddlhuJuridic_Branch.SelectedValue != "0")
                {
                    if (ddlhuJuridic_Branch.SelectedValue != "")
                    {
                        HBO.JurisdictionID = ddlhuJuridic_Branch.SelectedValue.ToString().Trim();
                    }
                    if (ddlSearchBY.SelectedValue == "1")
                    {
                        HBO.ContractNo = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "2")
                    {
                        HBO.CourtCaseNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "3")
                    {
                        HBO.CaseNo = txtSearch.Text.Trim();
                    }

                    if ((txthufrom.Text == "DD/MM/YYYY") || (txthufrom.Text == ""))
                    {
                        HBO.StartDt = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_StartDt = convertTo_MMDDYYYY(txthufrom.Text);
                        HBO.StartDt = Convert.ToDateTime(s_StartDt);
                    }
                    if ((txthuto.Text == "DD/MM/YYYY") || (txthuto.Text == ""))
                    {

                        HBO.EndDt = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_EndDt = convertTo_MMDDYYYY(txthuto.Text);
                        HBO.EndDt = Convert.ToDateTime(s_EndDt);
                    }
                }
                else
                {
                    HBO.StartDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    HBO.EndDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                }
                dTable = objLAHearingUpdateBal.UpdateHearingSearch_LA(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            finally
            {

            }
            return dTable;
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
        private void Bind_casedtl(string strId)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = "";

            HBO.CaseTransaction_seq = strId;
            dt = objHearingUpdateBal.HearingDetail(HBO, ref Err);
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            ViewState["SequenceNo"] = objsequence.GetLegalSequenceForHearingNo();

            lblhuhrno.Text = "CSH" + Convert.ToString(ViewState["SequenceNo"]);
            try
            {
                if (dt.Rows[0][0].ToString() != "")
                {
                    pGrid.Visible = false;
                    pDetail.Visible = true;
                    txthuLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    //string SysCase = dt.Rows[0]["SysCaseNo"].ToString();
                    txthuConDt.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txthuOutstnd.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txthuMarkExe.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txthuAssest.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txthuCustCell.Text = dt.Rows[0]["CustMobile"].ToString();
                    txthuCustLandline.Text = dt.Rows[0]["CustLandline"].ToString();
                    txthuConBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txthuNPAIndi.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    TxthuConNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txthuFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txthuCompany.Text = dt.Rows[0]["CompanyName"].ToString();
                    txthuprocname.Text = dt.Rows[0]["ProceedingName"].ToString();
                    txthuprehdate.Text = dt.Rows[0]["PDate"].ToString();
                    txthuCustName.Text = dt.Rows[0]["CustName"].ToString();
                    // lblhuhrno.Text = SysCase + "/H/" + (Convert.ToInt32(GetHeraingCount(strId)) + 1).ToString(); 
                    //ViewState["CaseNo"] = dt.Rows[0]["SysCaseNo"].ToString();
                    txtSysCaseno.Text = dt.Rows[0]["SysCaseNo"].ToString();
                    txtCourtCaseno.Text = dt.Rows[0]["CourtCaseNo"].ToString();
                    ViewState["DateFiling"] = dt.Rows[0]["PDate"].ToString();
                    //ViewState["Prev_CourtCaseID"] = dt.Rows[0]["CourtCaseStageID"].ToString();
                    //ViewState["Prev_CourtCaseCode"] = dt.Rows[0]["CourtCaseStageCode"].ToString();
                    ViewState["Prev_CourtCaseName"] = dt.Rows[0]["CaseStageName"].ToString();
                    ViewState["Prev_CourtCaseSeq"] = dt.Rows[0]["CaseStageSeq"].ToString();
                    //FillCase();
                    //if (dt.Rows[0]["CaseStageSeq"].ToString() != "")
                    //{
                    //    //ddlhuCotcasstg.SelectedValue = dt.Rows[0]["CourtCaseStageID"].ToString().Trim() + "-" + dt.Rows[0]["CourtCaseStageCode"].ToString().Trim() + "-" + dt.Rows[0]["CaseStageSeq"].ToString().Trim();
                    //    ddlhuCotcasstg.SelectedValue = dt.Rows[0]["CaseStageSeq"].ToString().Trim();
                    //}
                    //if (!string.IsNullOrEmpty(dt.Rows[0]["SubCaseStageSeq"].ToString()))
                    //{
                    //    ddlSubCaseStage.SelectedValue = dt.Rows[0]["SubCaseStageSeq"].ToString().Trim();
                    //}
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    txthunexthdate.Enabled = true;
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {
                //FillCase();
            }
        }
        private string GetHeraingCount(string strcaseNo)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            string Err = "";
            string strhearingCount = string.Empty;
            try
            {
                HBO.CaseNo = strcaseNo;
                strhearingCount = objHearingUpdateBal.GetHearingCount(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return strhearingCount;
        }

        #region Commented.
        /*
        private void FillCase()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
            string Err = "";
            dTable = objHearingUpdateBal.GetCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlhuCotcasstg.Items.Clear();
                        ddlhuCotcasstg.Items.Add(new ListItem("Please select", "0"));
                        ddlhuCotcasstg.DataSource = dTable;
                        ddlhuCotcasstg.DataValueField = "Code1";
                        ddlhuCotcasstg.DataTextField = "NAme";
                        ddlhuCotcasstg.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
            finally
            {
                objHearingUpdateBal = null;
            }

        }
        private void FillSubCaseStage(string CaseStageCode, string CaseStageName)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseStageCode = CaseStageCode;// Convert.ToString(ViewState["CaseNo"]);
            HBO.CaseStageName = CaseStageName;
            string Err = "";
            dTable = objHearingUpdateBal.GetSubCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem("Please select", "0"));
                        ddlSubCaseStage.DataSource = dTable;
                        ddlSubCaseStage.DataValueField = "CODE";
                        ddlSubCaseStage.DataTextField = "NAME";
                        ddlSubCaseStage.DataBind();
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
            finally
            {
                objHearingUpdateBal = null;
            }
        }
        */
        #endregion

        public Object SetInsertValue(HearingUpdate HBO)
        {
            DataTable dt = new DataTable();
            DataTable dt_Prev_Hearingdtl = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objCommon = new Common();
            string Err = string.Empty;
            try
            {
                dt = GetHearingDetail();

                if (dt.Rows.Count > 0)
                {
                    // HBO.CaseTransactionID = Convert.ToString(dt.Rows[0]["CaseTransactionID"]);
                    HBO.CaseNo = txtSysCaseno.Text;
                    HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    HBO.CourtCaseNumber = Convert.ToString(dt.Rows[0]["CourtCaseNo"]);
                    HBO.ContractNo = Convert.ToString(dt.Rows[0]["ContractNo"]);
                    HBO.AdvocateSeq = Convert.ToString(dt.Rows[0]["f_Advocate_Seq"]);
                    HBO.AdvocateName = Convert.ToString(dt.Rows[0]["AdvocateName"]);
                    HBO.CustName = Convert.ToString(dt.Rows[0]["custname"]);
                    dt_Prev_Hearingdtl = GetPreviousHearingDetail();
                    if (dt_Prev_Hearingdtl.Rows.Count > 0)
                    {
                        HBO.Previous_Hearing_Date = DateTime.ParseExact(dt_Prev_Hearingdtl.Rows[0]["Next_Hearing_Date"].ToString(), "dd/MM/yyyy", null);
                        //HBO.Previous_CaseStageID = Convert.ToInt32(dt_Prev_Hearingdtl.Rows[0]["Next_CaseStageID"]);
                        // HBO.Previous_CaseStageCode = Convert.ToString(dt_Prev_Hearingdtl.Rows[0]["Next_CaseStageCode"]);
                    }
                    else
                    {
                        string Pt_Date = convertTo_MMDDYYYY(txthuprehdate.Text);
                        HBO.Previous_Hearing_Date = DateTime.ParseExact(Pt_Date, "dd/MM/yyyy", null);
                    }
                    //HBO.Previous_CaseStageID = Convert.ToInt32(ViewState["Prev_CourtCaseID"]);
                    //HBO.Previous_CaseStageCode = Convert.ToString(ViewState["Prev_CourtCaseCode"]);
                    HBO.Previous_CaseStageName = Convert.ToString(ViewState["Prev_CourtCaseName"]);
                    HBO.PreCaseStage_seq = Convert.ToString(ViewState["Prev_CourtCaseSeq"]);
                    HBO.Hearing_ReferenceNo = lblhuhrno.Text;
                    //HBO.Next_CaseStageID = objCommon.GetID(ddlhuCotcasstg.SelectedValue, ref Err);
                    //HBO.Next_CaseStageCode = objCommon.GetCODE(ddlhuCotcasstg.SelectedValue, ref Err);

                    #region Commented.
                    //////HBO.Next_CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();
                    //////HBO.Next_SubCaseStageName = ddlSubCaseStage.SelectedItem.Text.Trim();
                    ////////HBO.NextCaseStage_seq = objCommon.GetSEQCode(ddlhuCotcasstg.SelectedValue, ref Err);
                    //////HBO.NextCaseStage_seq = ddlhuCotcasstg.SelectedValue;
                    //////HBO.Next_SubCaseStage_seq = ddlSubCaseStage.SelectedValue;
                    #endregion

                    HBO.Proceeding_Remark = txthuremark.Text;

                    HBO.CaseStage_Abr = "CSD";//Change after Discussion.
                    HBO.SubCaseStage_Abr = "SCSD";//Change after Discussion.

                    //ViewState["CaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                    //ViewState["SubCaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                    //HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                    //HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                    //HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq;
                    //HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq;
                    //HBO.CaseStage_Mst = ddlhuCotcasstg.SelectedValue.Trim();
                    //HBO.SubCaseStage_Mst = ddlSubCaseStage.SelectedValue.Trim();
                    HBO.CaseStage_Dtl = HBO.CaseStage_Sequence;

                    HBO.Abr = "CSH";
                    HBO.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                    HBO.Hearingupdate_seq = "CSH" + Convert.ToString(ViewState["SequenceNo"]);
                    string t_Date = convertTo_MMDDYYYY(txthunexthdate.Text);
                    HBO.Next_Hearing_Date = DateTime.ParseExact(t_Date, "dd/MM/yyyy", null);
                    HBO.CreatedIP = objUserLogin.LoginIP;
                    HBO.CreatedBy = objUserLogin.UserName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    HBO.CreatedID = objUserLogin.EntityID;
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormID = 1;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedByUName = objUserLogin.EntityName;
                    //CBO.FormIDCode = "";
                    HBO.Tran_Type = 'F';
                    HBO.Tag = 'F';
                    HBO.Active = true;
                    HBO.CustomerClusterId = lblCustomerClusterId.Text;
                    HBO.RecallCode = lblRecallCode.Text;
                    HBO.RecallDate = Convert.ToDateTime(lblRecallDate.Text);
                    HBO.LotSeqNo = lblLotSeqNo.Text.ToString().Trim();
                    HBO.Lotcode = lblLotCode.Text.ToString().Trim();
                    HBO.Lotdate = Convert.ToDateTime(lblLotdate.Text);
                    HBO.BatchSeq = lblBatchSeqNo.Text.ToString().Trim();
                    HBO.Batchcode = lblBatchCode.Text.ToString().Trim();
                    HBO.BatchDate = Convert.ToDateTime(lblBatchDate.Text);
                    HBO.AllocationHdrSeq = lblAllocationHeaderSeq.Text.ToString().Trim();
                    HBO.AllocationHdrCode = lblAllocationHeaderCode.Text.ToString().Trim();
                    HBO.AllocationDtlCode = lblAllocationDetailCode.Text.ToString().Trim();

                    HBO.AllocationDate = Convert.ToDateTime(lblAllocationDate.Text);
                    HBO.CaseType = "A";

                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return HBO;
        }
        public Object SetUpdateValue(HearingUpdate HBO)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            objCommon = new Common();
            try
            {
                HBO.HearingCode = lblhuhrno.Text;
                HBO.Hearingupdate_seq = Request.QueryString["Code"];
                // HBO.Next_CaseStageID = objCommon.GetID(ddlhuCotcasstg.SelectedValue, ref Err);
                // HBO.Next_CaseStageCode = objCommon.GetCODE(ddlhuCotcasstg.SelectedValue, ref Err);
                //HBO.NextCaseStage_seq = objCommon.GetSEQCode(ddlhuCotcasstg.SelectedValue, ref Err);
                //HBO.NextCaseStage_seq = ddlhuCotcasstg.SelectedValue;
                //HBO.Next_CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();

                //HBO.Next_SubCaseStage_seq = ddlSubCaseStage.SelectedValue;
                //HBO.Next_SubCaseStageName = ddlSubCaseStage.SelectedItem.Text.Trim();

                HBO.Proceeding_Remark = txthuremark.Text;
                HBO.Previous_Hearing_Date = Convert.ToDateTime(txthuprehdate.Text);
                string t_Date = convertTo_MMDDYYYY(txthunexthdate.Text);
                HBO.Next_Hearing_Date = DateTime.ParseExact(t_Date, "dd/MM/yyyy", null);
                HBO.UpdatedIp = objUserLogin.LoginIP;
                HBO.UpdatedBy = objUserLogin.UserName;
                HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                HBO.FormIDCode = objUserLogin.FormIDCode;
                HBO.UpdatedByUName = objUserLogin.EntityName;
                HBO.UpdatedID = objUserLogin.EntityID;
                HBO.UpdatedType = objUserLogin.EntityType;
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

            return HBO;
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
        public DataTable GetHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                dt = objHearingUpdateBal.GetHearingDetail(HBO, ref Err);
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return dt;
        }
        public DataTable GetPreviousHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                dt = objHearingUpdateBal.PreviousHearingDetail(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return dt;
        }
        private string Insert_Hearingdtl(string strcaseNo, DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intHearingID = 0;
            int intRes = 0;
            string intHearingCode = string.Empty;
            string Err = "";
            string strhearingCount = string.Empty;
            try
            {
                HBO = (HearingUpdate)SetInsertValue(HBO);
                if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                {
                    intHearingID = objLAHearingUpdateBal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intHearingID > 0)
                    {
                        intRes = objHearingUpdateBal.UpdateHearingCount(HBO, ref Err);
                        objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                        if (intRes > 0)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Save Successfully with Hearing No :" + ExceptionLog.Encrypt(lblhuhrno.Text, true);
                            //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);

                            //ExceptionLog.DefaultRoutes();
                            //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        }
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Filing Date and Previouse Hearing Date.";

                }

            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return strhearingCount;
        }
        private bool Update_Hearingdtl()
        {
            bool Res = false;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intRes = 0;
            string Err = "";
            try
            {
                HBO = (HearingUpdate)SetUpdateValue(HBO);
                if (HBO.Previous_Hearing_Date < HBO.Next_Hearing_Date)
                {
                    intRes = objHearingUpdateBal.UpdateHearingdtl(HBO, ref Err);
                    HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    objHearingUpdateBal.UpdateHearingStage(HBO, ref Err);

                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (intRes > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Updated Successfully";
                        Res = true;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Date Should be greater than Previouse Hearing Date.";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
        }
        public void HearingDetails(string strHearingCode)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            //ddlhuCotcasstg.Visible = false;
            //ddlSubCaseStage.Visible = false;
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            HBO.Hearingupdate_seq = strHearingCode;
            lblhuhrno.Text = strHearingCode;
            string Err = string.Empty;
            dt = objHearingUpdateBal.GetHearingdetailsByCode(HBO, ref Err);

            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
            txthunexthdate.Enabled = false;
            //ddlhuCotcasstg.Visible = false;
            //ddlSubCaseStage.Visible = false;
            txthunexthdate.Enabled = false;
            Image3.Visible = false;
            txthuremark.Enabled = false;
            lblCaseStage.Visible = true;
            //lblSubCaseStage.Visible = true;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    pDetail.Visible = true;
                    txthunexthdate.Enabled = true;
                    txthuCustName.Text = dt.Rows[0]["CustName"].ToString();
                    txthuLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txthuConDt.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txthuOutstnd.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txthuMarkExe.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txthuAssest.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txthuCustCell.Text = dt.Rows[0]["CustMobile"].ToString();
                    txthuCustLandline.Text = dt.Rows[0]["CustLandline"].ToString();
                    txthuConBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txthuNPAIndi.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    TxthuConNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txthuFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txthuCompany.Text = dt.Rows[0]["CompanyName"].ToString();
                    txthuprehdate.Text = dt.Rows[0]["Previous_Hearing_Date"].ToString();
                    txthunexthdate.Text = dt.Rows[0]["Next_Hearing_Date"].ToString();
                    txtSysCaseno.Text = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    txthuprocname.Text = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    string ContractNo = dt.Rows[0]["ContractNo"].ToString();

                    #region Commented.
                    //HBO.ContractNo = ContractNo;
                    //objHearingUpdateBal = new HearingUpdateBal();
                    //DataTable dTable = objHearingUpdateBal.GetCaseStageByContractNo(ContractNo, ref Err);
                    //if (dTable.Rows.Count > 0 && dTable != null)
                    //{
                    //    gvEdit.DataSource = dTable;
                    //    gvEdit.DataBind();
                    //}
                    #endregion

                    lblCaseStage.Visible = true;
                    if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]) != "")
                    {
                        lblCaseStage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    }
                    else
                    {
                        lblCaseStage.Text = dt.Rows[0]["caseStageName"].ToString();
                    }
                    //lblSubCaseStage.Visible = true;
                    //if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]) != "")
                    //{
                    //    lblSubCaseStage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    //}
                    //else
                    //{
                    //    lblSubCaseStage.Text = dt.Rows[0]["caseStageName"].ToString();
                    //}

                    // ViewState["CaseNo"] = txtSysCaseno.Text;
                    txtCourtCaseno.Text = dt.Rows[0]["CourtCaseNo"].ToString();
                    ViewState["CaseNo"] = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    #region Commented.
                    /*
                    FillCase();
                    //ddlhuCotcasstg.SelectedValue = dt.Rows[0]["Next_CaseStageID"].ToString().Trim() + "-" + dt.Rows[0]["Next_CaseStageCode"].ToString().Trim() + "-" + dt.Rows[0]["f_nextcasestage_seq"].ToString().Trim();
                    if (Convert.ToString(dt.Rows[0]["f_nextcasestage_seq"]).Trim() != "")
                    {
                        ddlhuCotcasstg.SelectedValue = dt.Rows[0]["f_nextcasestage_seq"].ToString().Trim();
                    }
                    else
                    {
                        ddlhuCotcasstg.SelectedValue = dt.Rows[0]["f_CaseStage_Seq"].ToString().Trim();
                    }
                    if (Convert.ToString(dt.Rows[0]["f_next_Subcasestage_seq"]).Trim() != "")
                    {
                        ddlSubCaseStage.SelectedValue = dt.Rows[0]["f_next_Subcasestage_seq"].ToString().Trim();
                    }
                    else
                    {
                        ddlSubCaseStage.SelectedValue = dt.Rows[0]["f_SubCaseStage_Seq"].ToString().Trim();
                    }
                    */
                    #endregion
                    txthuremark.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    lblhuhrno.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    ViewState["HaeringID"] = dt.Rows[0]["HearingID"].ToString();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Updated";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            finally
            {

            }
        }
        private void setDateToReadOnly()
        {
            try
            {
                txthufrom.Attributes.Add("ReadOnly", "true");
                txthufrom.Attributes.Add("ReadOnly", "true");
                txthuto.Attributes.Add("ReadOnly", "true");
                txthuto.Attributes.Add("ReadOnly", "true");
                txthunexthdate.Attributes.Add("ReadOnly", "true");
                txthunexthdate.Attributes.Add("ReadOnly", "true");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        private int GetHearingStatus()
        {
            int intCount = 0;
            string Err = string.Empty;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            try
            {
                HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                HBO.ContractNo = TxthuConNo.Text;
                intCount = objHearingUpdateBal.GetHearingStatus(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return intCount;
        }
        private int GetHearingOrderCheck(string strHearingCode)
        {
            int intCount = 0;
            string Err = string.Empty;
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            try
            {
                HBO.CaseNo = Convert.ToString(ViewState["CaseNo"]);
                HBO.ContractNo = TxthuConNo.Text;
                HBO.Hearingupdate_seq = strHearingCode;
                intCount = objHearingUpdateBal.CheckHearingOrderExist(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return intCount;
        }
        public void GetAllPreviousHearingDetail()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            DataTable dt = new DataTable();
            string Err = string.Empty;
            try
            {
                HBO.CaseNo = Convert.ToString(ViewState["CaseNo"]);
                dt = objHearingUpdateBal.Get_AllPreviousHearingDetails(HBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (dt != null)
                {
                    gvData.DataSource = dt;
                    gvData.DataBind();
                    pPrevHearing.Visible = true;
                }
                else
                {
                    pPrevHearing.Visible = false;
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }

        }
        public bool Validate_Search()
        {
            bool Res = true;
            try
            {
                if ((ddlhuJuridic_Branch.Visible == true) && (ddlhuJuridic_Branch.SelectedValue == "0"))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select Jurisdiction Branch.";
                    Res = false;
                }
                //else if ((chkSearch.Checked == false) && (chkDate.Checked == false))
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select atleast one search Criteria.";
                //    Res = false;
                //}
                else if ((ddlSearchBY.SelectedValue != "") && (txtSearch.Text == "") && (((txthufrom.Text == "DD/MM/YYYY") || (txthufrom.Text == "")) && ((txthuto.Text != "DD/MM/YYYY") && (txthuto.Text != ""))))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a serach Criteria.";
                    Res = false;
                }

                else if (((txthufrom.Text != "DD/MM/YYYY") && (txthufrom.Text != "")) && ((txthuto.Text == "DD/MM/YYYY") || (txthuto.Text == "")))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a both Date.";
                    Res = false;
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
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
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LAHearing Updates - Add";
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
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if ((txthunexthdate.Text == "") || (txthunexthdate.Text == "DD/MM/YYYY"))
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Next Hearing Date";
                    }
                    //else if (ddlhuCotcasstg.SelectedValue == "0")
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Cse Stage";
                    //}
                    //else if (ddlSubCaseStage.SelectedValue == "0")
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Sub Cse Stage";
                    //}
                    else
                    {
                        string strHearingCode = string.Empty;
                        string strCaseNo = Convert.ToString(ViewState["CaseNo"]);
                        HBO = new HearingUpdate();
                        objHearingUpdateBal = new HearingUpdateBal();
                        DataTable dtable = new DataTable();
                        string Err = string.Empty;
                        string CaseStageList = string.Empty;
                        string SubCaseStageList = string.Empty;
                        DataTable dt_CaseStage = new DataTable();
                        DataTable dt_SubCaseStage = new DataTable();

                        int intHearingStatusCount = GetHearingStatus();

                        if (Page.IsValid)
                        {
                            HBO.ValidationDt = txthunexthdate.Text;
                            HBO.ValidationVal = Convert.ToInt32("2");
                            dtable = objHearingUpdateBal.Fn_GetDayValidity(HBO, ref Err);
                            if (dtable.Rows[0][0].ToString() == "True")
                            {
                                HBO.ContractNo = TxthuConNo.Text;
                                DataTable dtValidContractDt = new DataTable();
                                if (intHearingStatusCount == 0)
                                {
                                    //DataTable dt_Dtl = null;
                                    //if (ViewState["MaserTable"] != null)
                                    //{
                                    //    dt_Dtl = (DataTable)ViewState["MaserTable"];
                                    //}
                                    //foreach (DataRow dr in dt_Dtl.Rows)
                                    //{
                                    //    CaseStageList = CaseStageList + dr["CaseStage"].ToString() + ",";
                                    //    SubCaseStageList = SubCaseStageList + dr["SubCaseStage"].ToString() + ",";
                                    //}
                                    //if (!string.IsNullOrEmpty(CaseStageList))
                                    //{
                                    //    CaseStageList = CaseStageList.Substring(0, CaseStageList.Length - 1);
                                    //}
                                    //if (!string.IsNullOrEmpty(SubCaseStageList))
                                    //{
                                    //    SubCaseStageList = SubCaseStageList.Substring(0, SubCaseStageList.Length - 1);
                                    //}

                                    //dt_CaseStage = Insert_CaseStage();
                                    //dt_SubCaseStage = Insert_SubCaseStage();

                                    strHearingCode = Insert_Hearingdtl(strCaseNo, dt_CaseStage, dt_SubCaseStage);
                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Final Order is already placed for this Hearing.";
                                }
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "The date selected In case of filling is less than the configuration settings. Contact application administrator.";
                            }
                            Session["Event"] = " : Search";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    if (txthunexthdate.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Next Hearing Date";
                    }
                    //else if (ddlhuCotcasstg.SelectedValue == "")
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Cse Stage";
                    //}
                    //else if (ddlSubCaseStage.SelectedValue == "")
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Sub Cse Stage";
                    //}
                    else
                    {
                        bool result = false;
                        int intHearingStatusCount = GetHearingStatus();
                        int intHearingOrderCheck = GetHearingOrderCheck(Convert.ToString(Request.QueryString["Code"]));
                        if (Page.IsValid)
                        {
                            if (intHearingStatusCount == 0)
                            {
                                if (intHearingOrderCheck == 0)
                                {
                                    result = Update_Hearingdtl();
                                }
                                else
                                {
                                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order is already placed for this Case.You can't modify record";
                                }
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Final Order is already placed for this Hearing.You can't modify record";
                            }
                            if (result == true)
                            {
                                HttpContext.Current.Session["SubModName"] = "Hearing Updates";
                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing updated Successfully with Hearing No :" + ExceptionLog.Encrypt(lblhuhrno.Text, true);
                                Session["Event"] = " : Search";
                                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                //    ExceptionLog.DefaultRoutes();
                                //    Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                //
                                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                            }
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
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                txthunexthdate.Enabled = true;
                //ddlhuCotcasstg.Visible = true;
                //ddlSubCaseStage.Visible = true;
                txthunexthdate.Enabled = true;
                Image3.Visible = true;
                txthuremark.Enabled = true;
                lblCaseStage.Visible = false;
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
                // Response.Redirect("~/Transaction/CaseTracking/Search.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch");
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx", false);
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
                lblFormName.Text = "LAHearing Updates - Search";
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
                lblFormName.Text = "LAHearing Updates Search";
                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #endregion

        #region Commented.
        /*
        private void BindMasterTable(DataTable dtMaster)
        {
            DataRow dr = null;
            DataRow[] drAllExists = null;
            DataRow[] drSubAllExists = null;

            drAllExists = dtMaster.Select("CaseStage='" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "'");
            drSubAllExists = dtMaster.Select("SubCaseStage='" + ddlSubCaseStage.SelectedItem.Text.Trim() + "'");

            string lblCaseStage = Convert.ToString(drAllExists);
            string lblSubCaseStage = Convert.ToString(drSubAllExists);

            if (lblCaseStage == ddlhuCotcasstg.SelectedItem.Text.Trim() && lblSubCaseStage == ddlSubCaseStage.SelectedItem.Text.Trim())
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Sub Case Stage already exist";
            }
            else
            {
                dr = dtMaster.NewRow();
                dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                dr[3] = ddlSubCaseStage.SelectedItem.Text.Trim();
                dr[4] = ddlhuCotcasstg.SelectedValue.Trim();
                dr[5] = ddlSubCaseStage.SelectedValue.Trim();
                dtMaster.Rows.Add(dr);
                ViewState["MaserTable"] = dtMaster;

                gvAdd.DataSource = dtMaster;
                gvAdd.DataBind();
            }
        }
        protected DataTable RemoveMaster(DataTable dtMaster, string CaseStage, string SubCaseStage)
        {
            try
            {
                DataRow[] dr = null;

                dr = dtMaster.Select("CaseStage='" + CaseStage + "' AND SubCaseStage='" + SubCaseStage + "'");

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
            }
            return dtMaster;
        }
        public DataTable Insert_CaseStage()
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
                        dr[0] = dr2["CaseStageSeq"];
                        dr[1] = dr2["CaseStage"];
                        dtable2.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dtable2;
        }
        public DataTable Insert_SubCaseStage()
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
                        dr[0] = dr2["SubCaseStageSeq"];
                        dr[1] = dr2["SubCaseStage"];
                        dtable2.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dtable2;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtMaster = new DataTable();
                if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Case Stage.";
                }
                else if (ddlSubCaseStage.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Sub Case Stage.";
                }
                else
                {
                    if (ViewState["MaserTable"] != null)
                    {
                        dtMaster = (DataTable)ViewState["MaserTable"];
                    }
                    else
                    {
                        dtMaster.Columns.Add("SelectType", typeof(string));
                        dtMaster.Columns.Add("SrNo", typeof(string));
                        dtMaster.Columns.Add("CaseStage", typeof(string));
                        dtMaster.Columns.Add("SubCaseStage", typeof(string));
                        dtMaster.Columns.Add("CaseStageSeq", typeof(string));
                        dtMaster.Columns.Add("SubCaseStageSeq", typeof(string));
                    }

                    BindMasterTable(dtMaster);
                }
            }
            catch (Exception ex)
            { }
        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            int RowId = row.RowIndex;
            string CaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblCaseStage")).Text;
            string SubCaseStage = ((Label)gvAdd.Rows[RowId].FindControl("lblSubCaseStage")).Text;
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
            dtMaster = RemoveMaster(dtMaster, CaseStage, SubCaseStage);
            gvAdd.DataSource = dtMaster;
            gvAdd.DataBind();
            ViewState["RowIndex"] = null;
        }
        */
        #endregion
    }
}