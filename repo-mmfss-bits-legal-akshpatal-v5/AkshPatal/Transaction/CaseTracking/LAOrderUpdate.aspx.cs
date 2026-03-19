using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.SessionState;
using System.Data.SqlClient;
using System.Configuration;
using BusinessAnalysis;
using BusinessObject;
using System.Web.Services;
//using ErrorLogwithPage;


namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LAOrderUpdate : System.Web.UI.Page
    {
        //Sequence.WebService objSequence = new Sequence.WebService();
        OrderUpdatesBal objOrderUpdatesBal = null;
        LAOrderUpdatesBal objLAOrderUpdatesBal = null;

        UserLogin objUserLogin = null;
        BusinessObject.OrderUpdates objOrderUpdates = null;
        Common objCommon = null;
        string Err = string.Empty;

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
            MaserEventDefination();
            txtouFromDate.Attributes.Add("ReadOnly", "True");
            txtouToDate.Attributes.Add("ReadOnly", "True");
            txtouOrderDate.Attributes.Add("ReadOnly", "True");
            txtouHearingNo.Attributes.Add("Readonly", "true");
            if (!IsPostBack)
            {
                BindDropDown();
                SearchData.Visible = false;
                GetJudgmentCategory();
                GetBranchDetails();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                if (Request.QueryString["Code"] != null)
                {
                    lblFormName.Text = "LAOrder Update - Edit";
                    // tblSearch.Visible = false; 

                    pHeader.Visible = false;
                    divHearingDetail.Visible = true;
                    divOrderDetail.Visible = true;
                    ViewState["Code"] = Request.QueryString["Code"].ToString();
                    OrderHearingUpdate();
                    ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = true;
                    ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                    Panel1.Visible = true;
                    divOrderDetail.Visible = false;


                }
                else if (Convert.ToString(Session["Event"]) == " : Add")
                {
                    lblFormName.Text = "LAOrder Update - Add";
                    //tblSearch.Visible = true;


                    divHearingDetail.Visible = false;
                    divOrderDetail.Visible = false;
                }
                else
                {
                    Session["Event"] = "";
                    //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                }
            }
        }

        protected void ddlSearchBY_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (ddlSearchBY.SelectedValue != "0")
            {
                txtSearch.Enabled = true;
                txtSearch.Focus();
            }
        }

        private void GetBranchDetails()
        {
            try
            {
                objUserLogin = new UserLogin();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                objOrderUpdates.UserName = Convert.ToString(objUserLogin.UserName);
                objOrderUpdates.EntityID = Convert.ToString(objUserLogin.EntityID);
                DataTable dt = objOrderUpdatesBal.GetJuridictionDetails(objOrderUpdates, ref Err);

                ddlouJuriBranch.DataSource = dt;
                ddlouJuriBranch.DataTextField = "BRNDES";
                ddlouJuriBranch.DataValueField = "branch";
                ddlouJuriBranch.ToolTip = "Select Jurisdiction";
                ddlouJuriBranch.DataBind();
                ddlouJuriBranch.Items.Insert(0, "Please Select");

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        private void BindContractDetails()
        {
            DataTable dtContract = new DataTable();
            DataTable dtContractNo = new DataTable();
            LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();
            string Err = string.Empty;
            //dtContractNo = SearchHearingUpdate();
            CaseRecordings CRO = new CaseRecordings();
            CRO.ContractNo = txtSearch.Text.ToString().Trim();
            dtContract = objLACaseRecordingBal.GetContractDetails_LA(CRO, ref Err);

            if (dtContract.Rows.Count != 0)
            {
                lblCustomerClusterId.Text = Convert.ToString(dtContract.Rows[0]["CUSTOMERCLUSTERID"]);
                lblRecallCode.Text = "";
                lblRecallDate.Text = Convert.ToString(dtContract.Rows[0]["RECALLDATE"]);
                lblLotCode.Text = Convert.ToString(dtContract.Rows[0]["LOTCODE"]);
                lblLotdate.Text = Convert.ToString(dtContract.Rows[0]["LOTDATE"]);

                lblBatchCode.Text = Convert.ToString(dtContract.Rows[0]["BATCHCODE"]);
                lblBatchDate.Text = Convert.ToString(dtContract.Rows[0]["BATCHDATE"]);
                lblAllocationHeaderCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationHDRCode"]);
                lblAllocationDetailCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationDTLCode"]);
                lblAllocationDate.Text = Convert.ToString(dtContract.Rows[0]["ALLOCATIONDATE"]);

            }
            else
            {
                lblCustomerClusterId.Text = "";
                lblRecallCode.Text = "";
                lblRecallDate.Text = "";
                lblLotCode.Text = "";
                lblLotdate.Text = "";

                lblBatchCode.Text = "";
                lblBatchDate.Text = "";
                lblAllocationHeaderCode.Text = "";
                lblAllocationDetailCode.Text = "";
                lblAllocationDate.Text = "";
            }

        }
        protected void BingGrid()
        {
            try
            {
                DataTable dt = new DataTable();
                Label lblmsg = (Label)Master.FindControl("lblErrormsg");
                if (ddlouJuriBranch.SelectedIndex == 0)
                {
                    lblmsg.Text = "Please Select Branch!!";
                    gvouCaseData.DataSource = dt;
                    gvouCaseData.DataBind();
                    //gvouCaseData.Visible = false;
                }
                else
                {
                    dt = OrderSearch();
                    if (dt.Rows.Count != 0)
                    {
                        BindContractDetails();
                        PnlUpContractDetails.Visible = true;
                        gvouCaseData.DataSource = dt;
                        gvouCaseData.DataBind();
                        this.gvouCaseData.Visible = true;
                        gvouCaseData.Visible = true;
                        SearchData.Visible = true;
                        lblmsg.ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Case Found!";
                    }
                    else
                    {
                        PnlUpContractDetails.Visible = false;
                        gvouCaseData.Visible = false;
                        SearchData.Visible = false;
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        lblmsg.Text = "Case Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected DataTable OrderSearch()
        {
            DataTable dt = new DataTable();
            try
            {
                objLAOrderUpdatesBal = new LAOrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();

                if (ddlouJuriBranch.SelectedValue != "0")
                {
                    if (ddlouJuriBranch.SelectedValue != "")
                    {
                        objOrderUpdates.JuridictionID = ddlouJuriBranch.SelectedValue.ToString().Trim();
                    }
                    if (ddlSearchBY.SelectedValue == "1")
                    {
                        objOrderUpdates.ContractNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "2")
                    {
                        objOrderUpdates.CourtNumber = txtSearch.Text.Trim();
                    }
                    else if (ddlSearchBY.SelectedValue == "3")
                    {
                        objOrderUpdates.CaseNo = txtSearch.Text.Trim();
                    }

                    if ((txtouFromDate.Text == "DD/MM/YYYY") || (txtouFromDate.Text == ""))
                    {
                        objOrderUpdates.StartDate = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_StartDt = convertTo_MMDDYYYY(txtouFromDate.Text);
                        objOrderUpdates.StartDate = Convert.ToDateTime(s_StartDt);
                    }
                    if ((txtouToDate.Text == "DD/MM/YYYY") || (txtouToDate.Text == ""))
                    {

                        objOrderUpdates.EndDate = Convert.ToDateTime("01/01/1900");
                    }
                    else
                    {
                        string s_EndDt = convertTo_MMDDYYYY(txtouToDate.Text);
                        objOrderUpdates.EndDate = Convert.ToDateTime(s_EndDt);
                    }
                }
                else
                {
                    objOrderUpdates.StartDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    objOrderUpdates.EndDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                }
                dt = objLAOrderUpdatesBal.SearchOrderHearing_LA(objOrderUpdates, ref Err);

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
            return dt;
        }

        private string convertTo_MMDDYYYY(string sDate)
        {
            string sMMDDYYYY = sDate;
            return sMMDDYYYY;
        }

        protected void btnouSearch_Click(object sender, EventArgs e)
        {
            BingGrid();
            txtouHearingNo.Text = "";
            txtouOrderDate.Text = "DD/MM/YYYY";
            divOrderDetail.Visible = false;
            divHearingDetail.Visible = false;
        }

        protected void gvhyperbtnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                SearchData.Visible = false;
                Cleartext();
                txtouOrderDate.Text = "DD/MM/YYYY";
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                Label lnk = (Label)gvouCaseData.Rows[RowId].FindControl("lblouCaseNO");
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                DataTable dt = new DataTable();
                Label CasetranID = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionID");
                // Label lblCaseTranCode = (Label)gvouCaseData.Rows[RowId].FindControl("lblCaseTransactionCODE");
                ViewState["CaseTransactionID"] = CasetranID.Text;
                ViewState["SeqNo"] = lnk.Text;
                //ViewState["SysCaseNO"] = lnk.Text;
                objOrderUpdates.SequenceNo = lnk.Text;
                dt = objOrderUpdatesBal.GetOrderHearingDetail(objOrderUpdates, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {
                    divOrderDetail.Visible = true;
                    divHearingDetail.Visible = true;
                    txtouCustomerName.Text = dt.Rows[0]["CustName"].ToString();
                    txtouLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txtouContractDate.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txtouOutstanding.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txtouMarketingExc.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txtouAssetDesc.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txtouCustCellNo.Text = dt.Rows[0]["CustMobile"].ToString();
                    txtouCustLandLine.Text = dt.Rows[0]["CustLandline"].ToString();
                    txtouContractBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txtouNPAIndicator.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    txtouContraNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txtouForComp.Text = dt.Rows[0]["CompanyName"].ToString();
                    ViewState["SysCaseNo"] = dt.Rows[0]["SysCaseNo"].ToString();
                }
                else
                {
                    tblrec.Visible = false;
                    tblorder.Visible = false;
                }

                objOrderUpdates.CaseNo = Convert.ToString(ViewState["SeqNo"]);
                DataTable dtOrder = objOrderUpdatesBal.GetOrderCount(objOrderUpdates, ref Err);
                if (dtOrder.Rows.Count > 0)
                {
                    int num = Convert.ToInt32(dtOrder.Rows[0]["OrderCount"].ToString());
                    int newnum = num + 1;
                    ViewState["Order"] = Convert.ToString(newnum);
                    ViewState["SequenceNo"] = //objSequence.GetLegalSequenceForOrderNo();
                    lblouOrderRefNo.Text = "CSO" + "0";
                    // lblouOrderRefNo.Text = Convert.ToString(ViewState["SysCaseNo"]) + "/O/" + newnum;
                    ViewState["Orderref"] = lblouOrderRefNo.Text;
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void GetJudgmentCategory()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                DataTable dt = objOrderUpdatesBal.GetJudgementCategory(ref Err);
                ViewState["Judge"] = dt;
                ddlouJudgCatagory.DataSource = dt;
                ddlouJudgCatagory.DataValueField = "JudgementCode";
                ddlouJudgCatagory.DataTextField = "JugementName";
                ddlouJudgCatagory.DataBind();
                ddlouJudgCatagory.Items.Insert(0, "-----Please Select-----");
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void lnkouProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtouOrderDate.Text == "DD/MM/YYYY")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                }
                else
                {
                    objOrderUpdatesBal = new OrderUpdatesBal();
                    objOrderUpdates = new BusinessObject.OrderUpdates();
                    objOrderUpdates.ValidationDT = txtouOrderDate.Text;
                    objOrderUpdates.ValidationVAL = Convert.ToInt32("3");
                    DataTable dt = objOrderUpdatesBal.GetDayValidity(objOrderUpdates, ref Err);
                    if (dt.Rows[0][0].ToString() == "True")
                    {
                        objOrderUpdates.Next_Hearing_Date = DateTime.ParseExact(txtouOrderDate.Text, "dd/MM/yyyy", null);
                        objOrderUpdates.CaseTransactionCode = Convert.ToString(ViewState["CaseTransactionCODE"]);
                        objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                        if (objOrderUpdates.Next_Hearing_Date < DateTime.Now)
                        {
                            DataTable dtchech = objOrderUpdatesBal.CheckOrderHearing(objOrderUpdates, ref Err);
                            if (dtchech.Rows.Count != 0)
                            {
                                if (dtchech.Rows[0]["orderrefrenceno"].ToString() == "")//OrderID
                                {
                                    // tblHearingOrder.Visible = true;

                                    txtouHearingNo.Text = dtchech.Rows[0]["Hearing_ReferenceNo"].ToString();
                                    ViewState["Hearing_ReferenceNo"] = txtouHearingNo.Text;
                                    ViewState["HearingSequence"] = dtchech.Rows[0]["f_hearing_seq"].ToString();
                                    txtouProceedingRemark.Text = dtchech.Rows[0]["Proceeding_Remark"].ToString();//
                                    ViewState["HearingID"] = dtchech.Rows[0]["HearingID"].ToString();//HearingID
                                    lblouHearingId.Text = dtchech.Rows[0]["hearing_referenceno"].ToString();//hearing_referenceno
                                    //lblmsg.Text = "Hearing Found on this Date!!";
                                    objOrderUpdates.CaseTransactionCode = Convert.ToString(ViewState["CaseTransactionCODE"]);
                                    objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                                    dt = objOrderUpdatesBal.GetCaseTransactionCode(objOrderUpdates, ref Err);
                                    if (dt.Rows.Count == 1)
                                    {
                                        // ViewState["NPCODE"] = dt.Rows[0]["ProceedingCode"].ToString();
                                        // ViewState["CDCODE"] = dt.Rows[0]["CaseDescriptionCode"].ToString();
                                        ViewState["NPCODE"] = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                                        ViewState["CDCODE"] = dt.Rows[0]["f_CaseDescription_Seq"].ToString();


                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Found!";
                                    }
                                    else
                                    {
                                        ViewState["CDCODE"] = "";
                                        ViewState["NPCODE"] = "";
                                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Hearing Not Found!";
                                    }
                                }
                                else
                                {

                                    Cleartext();
                                    //lblmsg.Text = "Order already exits for this Particular Hearing Date: " + txthearingdate.Text;
                                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order already exits for this Particular Hearing Date: " + txtouOrderDate.Text;

                                }
                            }
                            else
                            {

                                Cleartext();
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "No Hearing found on particular date: " + txtouOrderDate.Text;

                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Order Date Cann't be Greater than Todays date.. ";
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "The date selected In Order Date is less than the configuration settings. Contact application administrator.";

                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }

        protected void ddlouJudgCatagory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objOrderUpdates = new OrderUpdates();
                if (Convert.ToString(ViewState["CDCODE"]) != "" && Convert.ToString(ViewState["NPCODE"]) != "")
                {
                    objCommon = new Common();
                    objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString().Trim()); //objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString().Trim(), ref Err);
                    //####GetCaseStage(objOrderUpdates.JudgementID);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        public void MaserEventDefination()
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

        #region ####
        //protected void GetCaseStage(int JudgeID)
        //{
        //    try
        //    {
        //        objOrderUpdatesBal = new OrderUpdatesBal();
        //        objOrderUpdates = new BusinessObject.OrderUpdates();
        //        objOrderUpdates.CD_CODE = Convert.ToString(ViewState["CDCODE"]);
        //        objOrderUpdates.NP_CODE = Convert.ToString(ViewState["NPCODE"]);
        //        objOrderUpdates.JudgementID = JudgeID;
        //        #region ####
        //        //DataTable dt = objOrderUpdatesBal.GetAllCaseStage(objOrderUpdates, ref Err);
        //        //if (dt.Rows.Count > 0)
        //        //{
        //        //    ddlouCaseStage.DataSource = dt;
        //        //    ddlouCaseStage.DataValueField = "CODE";
        //        //    ddlouCaseStage.DataTextField = "CSTG_Name";
        //        //    ddlouCaseStage.DataBind();
        //        //    ddlouCaseStage.Items.Insert(0, "--Select--");
        //        //}
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }
        //}
        #endregion

        public void OrderHearingUpdate()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                objOrderUpdates = new BusinessObject.OrderUpdates();
                objCommon = new Common();
                Panel1.Visible = true;

                DataTable dt = new DataTable();
                objOrderUpdates.OrderSeq = Convert.ToString(ViewState["Code"]);/////./order reference number
                dt = objOrderUpdatesBal.GetOrderSelectID(objOrderUpdates, ref Err);
                if (dt.Rows[0][0].ToString() != "")
                {

                    string Code = dt.Rows[0]["JudgementID"].ToString();//+ "-" + dt.Rows[0]["JudgementCode"].ToString();
                    //ddlouJudgCatagory.SelectedValue = dt.Rows[0]["JudgementID"].ToString() + "-" + dt.Rows[0]["JudgementCode"].ToString();
                    ddlouJudgCatagory.SelectedValue = dt.Rows[0]["JudgementID"].ToString();
                    ViewState["CaseTranSeq"] = dt.Rows[0]["f_CaseTransaction_Seq"].ToString();
                    DataTable ju = (DataTable)ViewState["Judge"];
                    DataRow[] dr = null;
                    dr = ju.Select("JudgementCode='" + Code + "'");
                    if (dr.Length > 0)
                    {
                        lbljudge.Text = dr[0][1].ToString();
                    }


                    ddlouOrderFavor.SelectedValue = dt.Rows[0]["OrderFavorTo"].ToString();
                    lblFav.Text = dt.Rows[0]["OrderFavorTo"].ToString();

                    txtouDecreedAmt.Text = dt.Rows[0]["DecreadeAmount"].ToString();
                    lblDecr.Text = dt.Rows[0]["DecreadeAmount"].ToString();
                    txtouDescription.Text = dt.Rows[0]["Description"].ToString();
                    lbldescription.Text = dt.Rows[0]["Description"].ToString();
                    ViewState["NPCODE"] = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                    //***ddldNP.SelectedValue =  dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                    ViewState["CDCODE"] = dt.Rows[0]["f_CaseDescription_Seq"].ToString();
                    //***BindCaseDesc();
                    //***ddldCD.SelectedValue = dt.Rows[0]["f_CaseDescription_Seq"].ToString();
                    //***BindCourtType(ddldNP.SelectedValue, ddldCD.SelectedValue);

                    //ddlouJudgCatagory.SelectedValue = dt.Rows[0]["CaseDescriptionCode"].ToString();
                    //####GetCaseStage(Convert.ToInt32(dt.Rows[0]["JudgementID"].ToString()));
                    //ddlouCaseStage.SelectedValue = dt.Rows[0]["CaseStageId"].ToString() + "-" + dt.Rows[0]["CaseStageCode"].ToString() + "-" + dt.Rows[0]["f_casestage_seq"].ToString();
                    //####ddlouCaseStage.SelectedValue = dt.Rows[0]["f_casestage_seq"].ToString();
                    lblcasestage.Text = dt.Rows[0]["Next_CaseStageName"].ToString();
                    txtouCustomerName.Text = dt.Rows[0]["CustName"].ToString();
                    txtouLoanAmt.Text = dt.Rows[0]["LoanFinanceAmt"].ToString();
                    txtouContractDate.Text = dt.Rows[0]["Contract_Date"].ToString();
                    txtouOutstanding.Text = dt.Rows[0]["FirstLoanOutstandingAmt"].ToString();
                    txtouMarketingExc.Text = dt.Rows[0]["MarketingExecutiveDesc"].ToString();
                    txtouAssetDesc.Text = dt.Rows[0]["Asset_Sector_Desc"].ToString();
                    txtouCustCellNo.Text = dt.Rows[0]["CustMobile"].ToString();
                    txtouCustLandLine.Text = dt.Rows[0]["CustLandline"].ToString();
                    txtouContractBranch.Text = dt.Rows[0]["ContractBranch"].ToString();
                    txtouNPAIndicator.Text = dt.Rows[0]["NPAIndicator"].ToString();
                    txtouContraNo.Text = dt.Rows[0]["ContractNo"].ToString();
                    txtouCaseFiledBy.Text = dt.Rows[0]["FiledByName"].ToString();
                    txtouForComp.Text = dt.Rows[0]["CompanyName"].ToString();
                    lblouOrderRefNo.Text = dt.Rows[0]["OrderRefNo"].ToString();
                    lblref.Text = dt.Rows[0]["OrderRefNo"].ToString();
                    txtouOrderDate.Text = Convert.ToDateTime(dt.Rows[0]["DateOfOrder"].ToString()).ToString("dd/MM/yyyy");
                    lblOrder.Text = Convert.ToDateTime(dt.Rows[0]["DateOfOrder"].ToString()).ToString("dd/MM/yyyy");
                    //lblNaturePro.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    txtouProceedingRemark.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    lblProRema.Text = dt.Rows[0]["Proceeding_Remark"].ToString();
                    // UpNPDetails.Update();
                    txtouHearingNo.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    lblHearing.Text = dt.Rows[0]["Hearing_ReferenceNo"].ToString();
                    // Uphrefrence.Update();
                    lnkouProcess.Visible = false;
                    //Image1.Visible = false;
                    txtouOrderDate.Enabled = false;
                    ddlouJudgCatagory.Enabled = true;
                    //####ddlouCaseStage.Enabled = true;
                    ddlouOrderFavor.Enabled = true;
                    txtouDecreedAmt.Enabled = true;
                    txtouDescription.Enabled = true;
                }
                else
                {

                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        private void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
        {
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = btnEdit;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = btnReport;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = btnSave;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = btnCancel;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = btnHelp;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = btnAdd;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = btnSearch;
        }

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "LAOrder Update - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            objUserLogin = new UserLogin();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new BusinessObject.OrderUpdates();
            objCommon = new Common();
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                if (Request.QueryString["Code"] == null || Request.QueryString["Code"] == "")
                {
                    if (txtouOrderDate.Text == "DD/MM/YYYY")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select hearing date on which order has to be place";
                    }
                    else if (lblouHearingId.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Hearing ID Is Null";
                    }
                    else if (ddlouJudgCatagory.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Judgement Catagory";
                    }
                    //####else if (ddlouCaseStage.SelectedIndex == 0)
                    //####{
                    //####    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //####    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "select Case Stage";
                    //####}
                    else if (ddldNP.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Nature of Proceeding.";
                    }
                    else if (ddldCD.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Case Description.";
                    }
                    else if (ddldCourtType.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Type.";
                    }
                    else if (ddlCourtName.SelectedIndex == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Court Name.";
                    }
                    else
                    {
                        if (txtouOrderDate.Text != "DD/MM/YYYY")
                        {
                            // objOrderUpdates.Case_TransactionID = Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.Case_TransactionID = 0;
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.Next_Hearing_Date = Convert.ToDateTime(txtouOrderDate.Text);

                            objOrderUpdates.Abr = "CSO";
                            DataTable dt = new DataTable();
                            dt = objOrderUpdatesBal.GetOrderHearingDetail_Order(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.CaseNo = dt.Rows[0]["SysCaseNo"].ToString();
                                objOrderUpdates.ContractNumber = dt.Rows[0]["ContractNo"].ToString();
                                objOrderUpdates.CourtNumber = dt.Rows[0]["CourtCaseNo"].ToString();
                                objOrderUpdates.CaseDate = Convert.ToDateTime(dt.Rows[0]["CaseTranDate1"].ToString());
                                objOrderUpdates.AdvocateName = dt.Rows[0]["AdvocateName"].ToString();
                                objOrderUpdates.AdvocateSeq = dt.Rows[0]["f_Advocate_Seq"].ToString();

                            }

                            //objOrderUpdates.Case_TransactionID=Convert.ToInt32(ViewState["CaseTransactionID"]);
                            objOrderUpdates.HearingID = 0; //Convert.ToInt32(lblouHearingId.Text);
                            //objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                            objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);
                            dt = objOrderUpdatesBal.GetOrderHearingCount(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.HearingCount = Convert.ToInt32(dt.Rows[0][0].ToString());
                            }
                            // objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                            // objOrderUpdates.CaseStageCode =objCommon.GetCODE( ddlouCaseStage.SelectedValue.ToString().Trim(),ref Err);
                            //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                            //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();
                            objOrderUpdates.NatureProceeding = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtTypeName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.CourtNameSEQCode = ddldNP.SelectedValue.ToString().Trim();
                            objOrderUpdates.CourtName = ddldNP.SelectedItem.ToString().Trim();
                            objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString().Trim());//objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            //objOrderUpdates.JudgementCode =objCommon.GetCODE( ddlouJudgCatagory.SelectedValue.ToString().Trim(),ref Err);
                            objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                            objOrderUpdates.OrderDate = DateTime.ParseExact(txtouOrderDate.Text, "dd/MM/yyyy", null);
                            if (txtouDecreedAmt.Text != "")
                            {
                                objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                            }
                            else
                            {
                                objOrderUpdates.DecreadeAmount = 0;
                            }
                            objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                            objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);
                            objOrderUpdates.CustomerName = txtouCustomerName.Text;
                            objOrderUpdates.Description = txtouDescription.Text;
                            objOrderUpdates.CreatedIP = objUserLogin.LoginIP;
                            objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                            objOrderUpdates.CreatedBY = objUserLogin.UserName;
                            objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                            // objOrderUpdates.CaseStageCode = ddlouCaseStage.SelectedValue.ToString();
                            objOrderUpdates.CreatedByUname = objUserLogin.EntityName;
                            objOrderUpdates.CreatedID = objUserLogin.EntityID;
                            objOrderUpdates.CreatedType = objUserLogin.EntityType;
                            objOrderUpdates.Tran_Type = 'F';
                            objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                            dt = objOrderUpdatesBal.OrderPassing(objOrderUpdates, ref Err);
                            if (dt.Rows.Count == 1)
                            {
                                objOrderUpdates.Seq = Convert.ToInt32(dt.Rows[0]["f_Sequence"].ToString());
                                objOrderUpdates.OrderSeq = dt.Rows[0]["OrderRefNo"].ToString();
                                objOrderUpdates.OredrRefNo = dt.Rows[0]["OrderRefNo"].ToString();
                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Save Successfully with Order Ref No. " + lblouOrderRefNo.Text;
                                objOrderUpdates.CaseNo = Convert.ToString(ViewState["SysCaseNO"]);
                                objOrderUpdates.OrderID = Convert.ToInt32(dt.Rows[0]["OrderID"].ToString());
                                //objOrderUpdates.HearingID = Convert.ToInt32(dt.Rows[0]["HearingID"].ToString());
                                objOrderUpdates.Hearing_Ref_No = txtouHearingNo.Text;
                                objOrderUpdates.OrderCount = Convert.ToInt32(Convert.ToString(ViewState["Order"]));
                                objOrderUpdates.Hearing_Seq = Convert.ToString(ViewState["HearingSequence"]);
                                objOrderUpdates.SequenceNo = Convert.ToString(ViewState["SeqNo"]);

                                int Horder = objOrderUpdatesBal.UpdateOrderCount(objOrderUpdates);
                                Horder = objOrderUpdatesBal.UpdateHearingOrderID(objOrderUpdates);

                                // objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                                // objOrderUpdates.CaseStageCode = objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                                //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();
                                //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                                objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["SeqNo"]);

                                objOrderUpdatesBal.UpdateHearingStage(objOrderUpdates, ref Err);
                                //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);
                                //ExceptionLog.DefaultRoutes();
                                //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                            }
                            else
                            {
                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed";
                            }
                        }
                        else
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Date Not in Proper Format";
                        }
                    }
                }
                else if (Request.QueryString["Code"] != null || Request.QueryString["Code"] != "")
                {
                    DataTable dt = new DataTable();
                    objOrderUpdates.OrderSeq = Convert.ToString(ViewState["Code"]);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(ddlouCaseStage.SelectedValue.ToString());
                    // objOrderUpdates.CaseStageCode =objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString(),ref Err);
                    // objOrderUpdates.CaseStageID = Convert.ToInt32(objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err));

                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString(); //objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    objOrderUpdates.JudgementID = Convert.ToInt32(ddlouJudgCatagory.SelectedValue.ToString());// Convert.ToInt32(objCommon.GetID(ddlouJudgCatagory.SelectedValue.ToString(), ref Err));
                    //objOrderUpdates.JudgementCode = objCommon.GetCODE(ddlouJudgCatagory.SelectedValue.ToString(), ref Err); ;
                    if (txtouDecreedAmt.Text != "")
                    {
                        objOrderUpdates.DecreadeAmount = Convert.ToInt64(txtouDecreedAmt.Text);
                    }
                    else
                    {
                        objOrderUpdates.DecreadeAmount = 0;
                    }
                    objOrderUpdates.Description = txtouDescription.Text;
                    objOrderUpdates.OrderFavorTO = ddlouOrderFavor.SelectedValue.ToString();
                    objOrderUpdates.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objOrderUpdates.UpdatedBy = objUserLogin.UserName;
                    objOrderUpdates.UpdatedIP = objUserLogin.LoginIP;
                    objOrderUpdates.FormIDCode = objUserLogin.FormIDCode;
                    objOrderUpdates.UpdatedByUname = objUserLogin.EntityName;
                    objOrderUpdates.UpdatedID = objUserLogin.EntityID;
                    objOrderUpdates.UpdatedType = objUserLogin.EntityType;
                    int result = objOrderUpdatesBal.HearingOrderUpdate(objOrderUpdates);

                    //objOrderUpdates.CaseStageID = objCommon.GetID(ddlouCaseStage.SelectedValue.ToString(), ref Err);
                    //objOrderUpdates.CaseStageCode = objCommon.GetCODE(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageSequence = ddlouCaseStage.SelectedValue.ToString().Trim();// objCommon.GetSEQCode(ddlouCaseStage.SelectedValue.ToString().Trim(), ref Err);
                    //####objOrderUpdates.CaseStageName = ddlouCaseStage.SelectedItem.Text;
                    objOrderUpdates.CaseTransaction_seq = Convert.ToString(ViewState["CaseTranSeq"]);

                    objOrderUpdatesBal.UpdateHearingStage(objOrderUpdates, ref Err);
                    if (result == 1)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Order Updated Successfully with Order Ref No." + ExceptionLog.Encrypt(lblouOrderRefNo.Text, true);
                        //Response.Redirect("~/Transaction/CaseTracking/Search.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text);

                        //CHANGES - 28-11-2022

                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                Panel1.Visible = false;
                divOrderDetail.Visible = true;
            }
            catch (Exception ex)
            {
            }
        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            //Response.Redirect("~/Transaction/CaseTracking/Search.aspx");

            //CHANGES - 28-11-2022
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx");
            //ExceptionLog.DefaultRoutes();
            //Response.RedirectToRoute("MasterSearch");
        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "LAOrder Update - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "LAOrder Update Search";

        }

        protected void Cleartext()
        {
            try
            {
                //tblHearingOrder.Visible = false;
                txtouHearingNo.Text = "";
                txtouProceedingRemark.Text = "";
                txtouDecreedAmt.Text = "";
                txtouDescription.Text = "";
                lblouHearingId.Text = "";
                //####ddlouCaseStage.Items.Clear();
                //####ddlouCaseStage.Items.Insert(0, "--Please select--");
            }
            catch (Exception ex)
            {

            }
        }

        protected void chkSearch_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkSearch.Checked)
            //{
            //    ddlSearchBY.Enabled = true;
            //}
            //else
            //{
            //    ddlSearchBY.SelectedValue = "0";
            //    ddlSearchBY.Enabled = false;
            //    txtSearch.Text = "";
            //    txtSearch.Enabled = false;
            //}
        }

        protected void chkDate_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkDate.Checked)
            //{
            //    Image1.Enabled = true;
            //    Image2.Enabled = true;
            //}
            //else
            //{
            //    Image1.Enabled = true;
            //    Image2.Enabled = true;
            //    txtouToDate.Text = "DD/MM/YYYY";
            //    txtouFromDate.Text = "DD/MM/YYYY";
            //}
        }

        #region Modified On 17/12/2013.

        private void BindNatureProceeding()
        {
            try
            {
                objOrderUpdatesBal = new OrderUpdatesBal();
                DataTable dt = objOrderUpdatesBal.GetNatureProceeding(ref Err);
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
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        private void BindCourtType(string NP_Code, string CD_Code)
        {
            string Err = string.Empty;
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new OrderUpdates();
            DataTable dt = new DataTable();
            try
            {
                objOrderUpdates.NP_CODE = NP_Code;
                objOrderUpdates.CD_CODE = CD_Code;
                dt = objOrderUpdatesBal.GetCourtType(objOrderUpdates, ref Err);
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
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }

        private void BindCourtName()
        {
            string Err = string.Empty;
            objCommon = new Common();
            objOrderUpdatesBal = new OrderUpdatesBal();
            objOrderUpdates = new OrderUpdates();
            DataTable dt = new DataTable();
            try
            {
                objOrderUpdates.CourtTypeSEQCode = ddldCourtType.SelectedValue;
                objOrderUpdates.JuridictionSEQCode = ddlouJuriBranch.SelectedValue.ToString();
                dt = objOrderUpdatesBal.GetCourtName(objOrderUpdates, ref Err);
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
            }
            finally
            {

            }
        }

        public void BindDropDown()
        {
            try
            {
                BindNatureProceeding();
                //BindCourtType();
            }
            catch (Exception ee)
            {
                // ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
        }

        protected void ddldNP_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCaseDesc();
        }

        protected void ddldCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCourtName();
        }

        protected void ddlCourtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
        }

        protected void ddldCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ddldCourtType.Items.Clear();
            string NP_Code = ddldNP.SelectedValue.ToString();
            string CD_Code = ddldCD.SelectedValue.ToString();
            BindCourtType(NP_Code, CD_Code);
        }

        private void BindCaseDesc()
        {
            objCommon = new Common();
            try
            {
                if (ddldNP.SelectedValue != "")
                {
                    string Err = string.Empty;
                    objOrderUpdatesBal = new OrderUpdatesBal();
                    objOrderUpdates = new OrderUpdates();
                    // CRO.NatureProceedingSEQCode = Convert.ToString(objCommon.GetSEQCode(ddldNP.SelectedValue.ToString(),ref Err));
                    objOrderUpdates.NP_CODE = ddldNP.SelectedValue.ToString();
                    DataTable dTable = objOrderUpdatesBal.GetCaseDescriptionByNPCode(objOrderUpdates, ref Err);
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
            }
            finally
            {
                objOrderUpdatesBal = null;
            }
        }
        #endregion
    }
}