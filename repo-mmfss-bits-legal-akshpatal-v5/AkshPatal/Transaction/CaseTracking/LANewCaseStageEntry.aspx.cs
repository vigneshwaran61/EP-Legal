using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BusinessObject;
using BusinessAnalysis;
using System.Web.SessionState;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;
using System.Web.Services;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class LANewCaseStageEntry : System.Web.UI.Page
    {
        MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient objMFEKA_Seq = new MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient();
        Sequence.WebService objsequence = new Sequence.WebService();
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        Common objCommon = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            Label lblErrormsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblErrormsg.Text = "";

            MaserEventDefination();

            if (!IsPostBack)
            {
                try
                {
                    pHeader.Visible = true;
                    tdDetails.Visible = false;
                    tdAddNewEntry.Visible = false;
                    setDateToReadOnly();
                    //FillJuricBranch();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    SetMenuBarButtons(false, false, false, true, false, true, true);
                }
                catch (Exception ex)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ExceptionLog.LogException(ex, ex.Source);
                }
            }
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
                dTable = objHearingUpdateBal.GetJuricdictionBranch(strUserName, ref  Err);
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
        private void setDateToReadOnly()
        {
            try
            {
                txtPreHearing.Attributes.Add("ReadOnly", "true");
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
            //txthufrom.Attributes.Add("ReadOnly", "true");
            //txthufrom.Attributes.Add("ReadOnly", "true");
            //txthuto.Attributes.Add("ReadOnly", "true");
            //txthuto.Attributes.Add("ReadOnly", "true");
            //txthunexthdate.Attributes.Add("ReadOnly", "true");
            
        }

        private void FillCase()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HBO = new HearingUpdate();
            string Err = string.Empty;
            //dTable = objHearingUpdateBal.Get_Ddl_CaseStages(ref Err);

            HBO.ContractNo = txtSearch.Text.Trim();
            //dt = objHearingUpdateBal.GetCaseStageDetailsBO(HBO, ref Err);
            //if (dt.Rows.Count != 0)
            //{
            //HBO.CaseTransaction_seq = Convert.ToString(dt.Rows[0]["SysCaseNo"]);
            HBO.CaseTransaction_seq = ddlCaseTraansactionSeq.SelectedValue;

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
                    else
                    {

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
            //}
            //else
            //{
            //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "No Hearing has been done for the contarct";

            //}

        }
        private void FillSubCaseStage(string CaseStageCode, string CaseStageName)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            HBO = new HearingUpdate();
            HBO.CaseStageCode = CaseStageCode;
            HBO.CaseStageName = CaseStageName;
            string Err = "";
            dTable = objHearingUpdateBal.GetSubCasedtl(HBO, ref Err);
            try
            {
                if (Err == "")
                {
                    if (dTable.Rows.Count > 0)
                    {
                        trSubCaseStageDDl.Visible = true;
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem("Please select", "0"));
                        ddlSubCaseStage.DataSource = dTable;
                        ddlSubCaseStage.DataValueField = "CODE";
                        ddlSubCaseStage.DataTextField = "NAME";
                        ddlSubCaseStage.DataBind();
                    }
                    else
                    {
                        ddlSubCaseStage.Items.Clear();
                        ddlSubCaseStage.Items.Add(new ListItem(null, null));
                        trSubCaseStageDDl.Visible = false;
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
                //objHearingUpdateBal = null;
            }
        }
        private void BindMasterTable(DataTable dtMaster)
        {
            try
            {
                DataRow dr = null;
                if (ddlSubCaseStage.SelectedIndex < 0)
                {
                    DataRow[] drExists = null;
                    DataRow[] drSubExists = null;
                    //ddlSubCaseStage.Items.Add(new ListItem("Please select", "0"));
                    if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedItem.Text))
                    {
                        drExists = dtMaster.Select("CaseStage LIKE '%" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "%'");
                    }
                    else
                    {
                        drExists = dtMaster.Select("CaseStage LIKE '%" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "%'");
                        drSubExists = dtMaster.Select("SubCaseStage LIKE '%" + ddlSubCaseStage.SelectedItem.Text.Trim() + "%'");
                    }
                    if (drSubExists != null)
                    {
                        if (drExists.Length > 0 && drSubExists.Length > 0)
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Entry Already Exist.";
                        }
                        else
                        {
                            dr = dtMaster.NewRow();
                            dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                            dr[3] = "N/A";
                            dr[4] = ddlhuCotcasstg.SelectedValue.Trim();
                            dr[5] = "N/A";

                            dtMaster.Rows.Add(dr);
                            ViewState["MaserTable"] = dtMaster;

                            gvAdd.Visible = true;
                            gvAdd.DataSource = dtMaster;
                            gvAdd.DataBind();
                        }
                    }
                    else
                    {
                        if (drExists.Length > 0)
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Entry Already Exist.";
                        }
                        else
                        {
                            dr = dtMaster.NewRow();
                            dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                            dr[3] = "N/A";
                            dr[4] = ddlhuCotcasstg.SelectedValue.Trim();
                            dr[5] = "N/A";

                            dtMaster.Rows.Add(dr);
                            ViewState["MaserTable"] = dtMaster;

                            gvAdd.Visible = true;
                            gvAdd.DataSource = dtMaster;
                            gvAdd.DataBind();
                        }
                    }
                }
                else
                {
                    DataRow[] drExists = null;
                    DataRow[] drSubExists = null;
                    drExists = dtMaster.Select("CaseStage LIKE '%" + ddlhuCotcasstg.SelectedItem.Text.Trim() + "%'");
                    drSubExists = dtMaster.Select("SubCaseStage LIKE '%" + ddlSubCaseStage.SelectedItem.Text.Trim() + "%'");
                    if (drExists.Length > 0 && drSubExists.Length > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Entry Already Exist.";
                    }
                    else
                    {
                        if (ddlSubCaseStage.SelectedItem.Text.Trim() == "Please select")
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Sub Case Stage.";
                        }
                        else
                        {
                            dr = dtMaster.NewRow();
                            dr[2] = ddlhuCotcasstg.SelectedItem.Text.Trim();
                            if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedItem.Text.Trim()))
                                dr[3] = "N/A";
                            else
                                dr[3] = ddlSubCaseStage.SelectedItem.Text.Trim();
                            dr[4] = ddlhuCotcasstg.SelectedValue.Trim();
                            if (string.IsNullOrEmpty(ddlSubCaseStage.SelectedItem.Text.Trim()))
                                dr[5] = "N/A";
                            else
                                dr[5] = ddlSubCaseStage.SelectedValue.Trim();

                            dtMaster.Rows.Add(dr);
                            ViewState["MaserTable"] = dtMaster;

                            gvAdd.Visible = true;
                            gvAdd.DataSource = dtMaster;
                            gvAdd.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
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
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dtMaster;
        }
        public Object SetInsertValue(HearingUpdate HBO, string Flag)
        {
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            objCommon = new Common();
            objHearingUpdateBal = new HearingUpdateBal();
            string Err = string.Empty;
            try
            {
                if (Flag == "1")
                {
                    dt = objHearingUpdateBal.Get_CaseStage_BODetail_WithoutDate(HBO, ref Err);
                    HBO.Hearingupdate_seq = string.Empty;
                }
                if (Flag == "2")
                {
                    dt = objHearingUpdateBal.GetCaseStageDetailsBO(HBO, ref Err);
                    HBO.Hearingupdate_seq = Convert.ToString(dt.Rows[0]["f_Hearing_Seq"]);
                }
                if (dt.Rows.Count > 0)
                {
                    //HBO.CaseTransaction_seq = Convert.ToString(ViewState["CaseNo"]);
                    HBO.CourtCaseNumber = Convert.ToString(dt.Rows[0]["CourtCaseNo"]);
                    HBO.ContractNo = Convert.ToString(dt.Rows[0]["ContractNo"]);
                    //HBO.CaseTransactionID = Convert.ToString(dt.Rows[0]["CaseTransactionID"]);
                    //HBO.CaseNo = Convert.ToString(dt.Rows[0]["SysCaseNo"]);
                    //HBO.CaseTransaction_seq = Convert.ToString(dt.Rows[0]["f_SysCase_Seq"]);

                    HBO.CaseStage_Abr = "CSD";
                    HBO.SubCaseStage_Abr = "SCSD";

                    HBO.CaseStage_Mst = ddlhuCotcasstg.SelectedValue.Trim();
                    HBO.SubCaseStage_Mst = ddlSubCaseStage.SelectedValue.Trim();

                    HBO.CreatedIP = objUserLogin.LoginIP;
                    HBO.CreatedBy = objUserLogin.UserName;
                    HBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    HBO.CreatedID = objUserLogin.EntityID;
                    HBO.CreatedType = objUserLogin.EntityType;
                    HBO.FormID = 2;
                    HBO.FormIDCode = objUserLogin.FormIDCode;
                    HBO.CreatedByUName = objUserLogin.EntityName;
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
        public DataSet Insert_CaseStage()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataSet dsCaseStageDtl = new DataSet();
            DataTable dt_CaseStage = new DataTable();

            DataTable dt_Dtl = new DataTable();
            DataTable dt_SubCaseStage = new DataTable();
            objCommon = new Common();

            dt_CaseStage.Columns.Add("SEQ", typeof(String));
            dt_CaseStage.Columns.Add("SEQCODE", typeof(String));
            dt_CaseStage.Columns.Add("NAME", typeof(String));
            DataRow dr = null;

            dt_SubCaseStage.Columns.Add("SEQ", typeof(String));
            dt_SubCaseStage.Columns.Add("SEQCODE", typeof(String));
            dt_SubCaseStage.Columns.Add("NAME", typeof(String));
            dt_SubCaseStage.Columns.Add("DTLSEQ", typeof(String));
            DataRow drow = null;

            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    dt_Dtl = (DataTable)ViewState["MaserTable"];
                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        //if (dtable2.Rows.Count > 0)
                        //{
                        //    if (Convert.ToString(dr2["CaseStage"]) != Convert.ToString(dr["NAME"]))
                        //    {
                        ViewState["CaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_CASESTAGENDTL_SEQ();
                        HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                        HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq; //Abbrevation Required.

                        dr = dt_CaseStage.NewRow();
                        dr[0] = HBO.CaseStage_Sequence;
                        dr[1] = HBO.CaseStage_seq;// dr2["CaseStageSeq"];
                        dr[2] = dr2["CaseStage"];
                        dt_CaseStage.Rows.Add(dr);

                        ViewState["SubCaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_SUBCASESTAGENDTL_SEQ();
                        HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                        HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq; //Abbrevation Required.

                        drow = dt_SubCaseStage.NewRow();
                        drow[0] = HBO.SubCaseStage_Sequence;
                        drow[1] = HBO.SubCaseStage_seq;// dr2["SubCaseStageSeq"];
                        drow[2] = dr2["SubCaseStage"];
                        drow[3] = HBO.CaseStage_Sequence;
                        dt_SubCaseStage.Rows.Add(drow);

                        //    }
                        //}
                        //else
                        //{
                        //    ViewState["CaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                        //    //ViewState["SubCaseStageSequenceNo"] = objsequence.GetLegalSequenceForHearingNo();//Required Seq.
                        //    HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                        //    //HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                        //    HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq;
                        //    //HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq;
                        //    dr = dtable2.NewRow();
                        //    dr[0] = HBO.CaseStage_Sequence;
                        //    dr[1] = HBO.CaseStage_seq;// dr2["CaseStageSeq"];
                        //    dr[2] = dr2["CaseStage"];
                        //    dtable2.Rows.Add(dr);
                        //}
                    }
                    dsCaseStageDtl.Tables.Add(dt_CaseStage);
                    dsCaseStageDtl.Tables.Add(dt_SubCaseStage);
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return dsCaseStageDtl;
        }
        public DataTable Insert_SubCaseStage()
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            DataTable dtable2 = new DataTable();
            DataTable dt_Dtl = new DataTable();
            objCommon = new Common();

            dtable2.Columns.Add("SEQ", typeof(String));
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
                        ViewState["SubCaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_SUBCASESTAGENDTL_SEQ();
                        HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                        HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq;//Abbrevation Required.

                        dr = dtable2.NewRow();
                        dr[0] = HBO.SubCaseStage_Sequence;
                        dr[1] = HBO.SubCaseStage_seq;// dr2["SubCaseStageSeq"];
                        dr[2] = dr2["SubCaseStage"];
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
        private int Insert_CaseStagedtl(string ContractNo, DataSet ds_CaseStageDtl, string Flag)// DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intRes = 0;
            string Err = "";
            try
            {
                HBO.ContractNo = ContractNo;
                HBO.CaseTransaction_seq = ddlCaseTraansactionSeq.SelectedValue;
                HBO = (HearingUpdate)SetInsertValue(HBO, Flag);
                intRes = objLAHearingUpdateBal.InsertCaseStagedtl_LA(HBO, ds_CaseStageDtl.Tables[0], ds_CaseStageDtl.Tables[1], ref Err);
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return intRes;
        }
        private void ClearData()
        {
            try
            {
                txtSearch.Text = string.Empty;
                ddlhuCotcasstg.SelectedValue = "0";
                txtPreHearing.Text = string.Empty;
                ViewState["MaserTable"] = null;
                btnhusearch.Visible = false;
                TRtransactioSeq.Visible = false;
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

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
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                //if (string.IsNullOrEmpty(txtSearch.Text))
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract No.";
                //    SetMenuBarButtons(false, false, true, true, false, true, false);
                //}
                //else
                //{
                SetMenuBarButtons(false, false, true, true, false, false, false);
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LANew Case Stage Entry - Add";
                tdDateSelection.Visible = true;
                rdbDateSelection.SelectedValue = "1";
                btnhusearch.Visible = true;
                TRtransactioSeq.Visible = true;
                ddlCaseTraansactionSeq.Items.Clear();
                ddlCaseTraansactionSeq.Items.Add(new ListItem("Please select", "0"));
                //pDetail.Visible = true;
                // BindContractDetails();
                TBbContractDetails.Visible = true;
                PnlUpContractDetails.Visible = true;
                tdDetails.Visible = false;
                tdAddNewEntry.Visible = true;
                //FillCase();
                //GetNatureProceedingID();
                //}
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
                string Flag = string.Empty;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                if (rdbDateSelection.SelectedValue == "1")
                {
                    Flag = "1";
                }
                else if (rdbDateSelection.SelectedValue == "2")
                {
                    Flag = "2";
                }
                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract No.";
                }
                else if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select  Court Case Stage";
                }
                else
                {
                    HBO = new HearingUpdate();
                    objHearingUpdateBal = new HearingUpdateBal();
                    DataTable dtable = new DataTable();
                    string Err = string.Empty;
                    string CaseStageList = string.Empty;
                    string SubCaseStageList = string.Empty;
                    DataSet ds = new DataSet();
                    DataTable dt_CaseStage = new DataTable();
                    DataTable dt_SubCaseStage = new DataTable();
                    int Res = 0;

                    HBO.ContractNo = txtSearch.Text;

                    DataTable dt_Dtl = null;
                    if (ViewState["MaserTable"] != null)
                    {
                        dt_Dtl = (DataTable)ViewState["MaserTable"];
                    }
                    foreach (DataRow dr in dt_Dtl.Rows)
                    {
                        CaseStageList = CaseStageList + dr["CaseStage"].ToString() + ",";
                        SubCaseStageList = SubCaseStageList + dr["SubCaseStage"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(CaseStageList))
                    {
                        CaseStageList = CaseStageList.Substring(0, CaseStageList.Length - 1);
                    }
                    if (!string.IsNullOrEmpty(SubCaseStageList))
                    {
                        SubCaseStageList = SubCaseStageList.Substring(0, SubCaseStageList.Length - 1);
                    }

                    ds = Insert_CaseStage();
                    Res = Insert_CaseStagedtl(HBO.ContractNo, ds, Flag);//, dt_CaseStage, dt_SubCaseStage);

                    if (Res > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Saved Successfully for Contract No - " + HBO.ContractNo + ".";
                        pHeader.Visible = true;
                        tdDetails.Visible = false;
                        tdAddNewEntry.Visible = false;
                        pDetail.Visible = false;
                        TBbContractDetails.Visible = false;
                        PnlUpContractDetails.Visible = false;
                        setDateToReadOnly();
                        txtSearch.Text = "";
                        TRtransactioSeq.Visible = false;
                        ddlCaseTraansactionSeq.ClearSelection();
                        gvAdd.Visible = false;
                        gvAdd = null;
                        ddlhuCotcasstg.ClearSelection();
                        ddlSubCaseStage.ClearSelection();
                        //FillJuricBranch();
                        SetMenuBarButtons(false, false, false, true, false, true, false);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Unable to Save Case Stage.";
                        pHeader.Visible = true;
                        tdDetails.Visible = false;
                        tdAddNewEntry.Visible = false;
                        TBbContractDetails.Visible = false;
                        PnlUpContractDetails.Visible = false;
                        pDetail.Visible = false;
                        setDateToReadOnly();
                        //FillJuricBranch();
                        SetMenuBarButtons(false, false, false, true, false, true, false);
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
                //txthunexthdate.Enabled = true;
                //ddlhuCotcasstg.Visible = true;
                //ddlSubCaseStage.Visible = true;
                //txthunexthdate.Enabled = true;
                //Image3.Visible = true;
                //txthuremark.Enabled = true;
                //lblCaseStage.Visible = false;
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
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;
                SetMenuBarButtons(false, false, false, true, false, true, true);
                pHeader.Visible = true;
                pDetail.Visible = false;
                tdDetails.Visible = false;
                TBbContractDetails.Visible = false;
                PnlUpContractDetails.Visible = false;
                tdAddNewEntry.Visible = false;
                setDateToReadOnly();
                //FillJuricBranch();
                ClearData();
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
                lblFormName.Text = "LANew Case Stage Entry - Search";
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
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "LANew Case Stage Entry - Search";

                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Contract No.";
                }
                else
                {
                    string Err = string.Empty;
                    string ContractNo = txtSearch.Text.Trim();
                    LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
                    DataTable dTable = objLAHearingUpdateBal.GetCaseStageByContractNo_LA(ContractNo, ref Err);
                    if (dTable.Rows.Count > 0 && dTable != null)
                    {
                        pDetail.Visible = true;
                        TBbContractDetails.Visible = false;
                        PnlUpContractDetails.Visible = false;
                        tdDetails.Visible = true;
                        gvAdd.Visible = false;
                        tdDateSelection.Visible = false;
                        trDate.Visible = false;
                        gvEdit.DataSource = dTable;
                        gvEdit.DataBind();
                    }
                    else
                    {
                        tdDetails.Visible = false;
                        ClearData();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data Not Found.";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        #endregion

        protected void btnhusearch_Click(object sender, EventArgs e)
        {
            try
            {
                string Err = string.Empty;
                DataTable dt = new DataTable();
                LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();

                if (txtSearch.Text == "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please enter contract no.";
                }
                else if (ddlCaseTraansactionSeq.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select CaseNo";
                }
                else
                {
                    string ContractNo = txtSearch.Text.Trim();
                    string CaseTransaction_Seq = ddlCaseTraansactionSeq.SelectedValue;

                    dt = objLAHearingUpdateBal.CheckContractType(ContractNo, ref Err);
                    if (dt != null)
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["Type"].ToString().Trim() == "N")
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data Not Found.";
                            }
                            else
                            {
                                DataTable dTable = objLAHearingUpdateBal.Get_CaseStageDtl_CSTSeq_LA(ContractNo, CaseTransaction_Seq, ref Err);
                                //DataTable dTable = objHearingUpdateBal.GetCaseStageByContractNo(ContractNo, ref Err);
                                if (dTable.Rows.Count > 0 && dTable != null)
                                {
                                    pDetail.Visible = true;
                                    tdDetails.Visible = true;
                                    gvEdit.DataSource = dTable;
                                    gvEdit.DataBind();
                                }
                                else
                                {
                                    gvEdit.DataSource = null;
                                    tdDetails.Visible = false;
                                }
                                BindContractDetails();
                                FillCase();
                                pDetail.Visible = true;
                            }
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
                LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();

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
        protected void ddlhuCotcasstg_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string CaseStageCode = ddlhuCotcasstg.SelectedValue.Trim();
                string CaseStageName = ddlhuCotcasstg.SelectedItem.Text.Trim();
                FillSubCaseStage(CaseStageCode, CaseStageName);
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
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = string.Empty;
                DataTable dtMaster = new DataTable();
                DataTable dTable = new DataTable();
                if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Case Stage.";
                }
                else
                {
                    //string ContractNo = txtSearch.Text.Trim();
                    //string Err = string.Empty;
                    //// objHearingUpdateBal = new HearingUpdateBal();

                    //LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
                    //dTable = objLAHearingUpdateBal.GetCaseStageByContractNo_LA(ContractNo, ref Err);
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
            { ExceptionLog.LogException(ex, ex.Source); }
        }
        protected void lnkRemove_Click(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
            
        }

        protected void rdbDateSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdbDateSelection.SelectedValue == "1")
                {
                    gvAdd.Visible = false;
                    gvAdd = null;
                    ViewState["MaserTable"] = null;
                    pDetail.Visible = true;
                    TBbContractDetails.Visible = true;
                    PnlUpContractDetails.Visible = true;
                    tdDetails.Visible = true;
                    tdAddNewEntry.Visible = true;
                    trDate.Visible = false;
                    btnAdd.Visible = true;
                    SetMenuBarButtons(false, false, true, true, false, false, true);
                    trCaseStage.Visible = true;
                    FillCase();
                    //GetNatureProceedingID();
                    FillSubCaseStage(string.Empty, string.Empty);
                }
                else if (rdbDateSelection.SelectedValue == "2")
                {
                    gvAdd.Visible = false;
                    gvAdd = null;
                    ViewState["MaserTable"] = null;
                    string Err = string.Empty;
                    pDetail.Visible = true;
                    TBbContractDetails.Visible = true;
                    PnlUpContractDetails.Visible = true;
                    tdDetails.Visible = true;
                    tdAddNewEntry.Visible = true;
                    //trDate.Visible = true;
                    FillCase();
                    //GetNatureProceedingID();
                    FillSubCaseStage(string.Empty, string.Empty);
                    HearingUpdate HBO = new HearingUpdate();
                    HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
                    DataTable dt = new DataTable();
                    if (string.IsNullOrEmpty(txtSearch.Text))
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract no.";
                    }
                    else
                    {
                        HBO.ContractNo = txtSearch.Text.Trim();
                        dt = objHearingUpdateBal.GetHearingDetails(HBO, ref Err);
                        if (dt.Rows.Count > 0)
                        {
                            trDate.Visible = true;
                            btnAdd.Visible = true;
                            SetMenuBarButtons(false, false, true, true, false, false, true);
                            trCaseStage.Visible = true;
                            txtPreHearing.Text = Convert.ToString(dt.Rows[0]["Previous_Hearing_Date"]);
                        }
                        else
                        {
                            trDate.Visible = false;
                            btnAdd.Visible = false;
                            trCaseStage.Visible = false;
                            SetMenuBarButtons(false, false, false, true, false, false, true);
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Previous Hearing";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        protected void ddlhuJuridic_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlhuJuridic_Branch.SelectedValue != "0")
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

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                pDetail.Visible = false;
                BindCaseNO(txtSearch.Text.ToString().Trim());
            }
            catch (Exception ex)
            {
                 ExceptionLog.LogException(ex, ex.Source);
            }
           
        }

        public void BindCaseNO(string ContractNo)
        {
            try
            {
                string Err = string.Empty;
                DataTable dTable = new DataTable();
                objHearingUpdateBal = new HearingUpdateBal();

                dTable = objHearingUpdateBal.GetCaseTranSeq(ContractNo, ref Err);
                ddlCaseTraansactionSeq.Items.Clear();
                ddlCaseTraansactionSeq.Items.Add(new ListItem("Please select", "0"));
                ddlCaseTraansactionSeq.DataSource = dTable;
                ddlCaseTraansactionSeq.DataValueField = "CaseTransaction_Seq";
                ddlCaseTraansactionSeq.DataTextField = "CaseTransaction_Seq";
                ddlCaseTraansactionSeq.DataBind();

            }

            catch (Exception Ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Ex.ToString().Trim();
                ExceptionLog.LogException(Ex, Ex.Source);
            }


        }

        //protected void GetNatureProceedingID()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        DataTable dt = new DataTable();
        //        objHearingUpdateBal = new HearingUpdateBal();
        //        dt = objHearingUpdateBal.GetNaturePreceding(ref Err);
        //        ddlNatureProceeding.DataSource = dt;
        //        ddlNatureProceeding.DataValueField = "NP_Code";
        //        ddlNatureProceeding.DataTextField = "NP_Name";
        //        ddlNatureProceeding.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }
        //}
        //private void GetCaseDescription()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objCommon = new Common();
        //        objHearingUpdateBal = new HearingUpdateBal();
        //        HBO = new HearingUpdate();
        //        DataTable dtC = new DataTable();
        //        if (ddlNatureProceeding.SelectedValue != "0")
        //        {
        //            HBO.NatureProceedingCode = ddlNatureProceeding.SelectedValue;
        //            dtC = objHearingUpdateBal.GetCaseDescriptionCode(HBO, ref Err);
        //            ddlCaseDescription.DataSource = dtC;
        //            ddlCaseDescription.DataTextField = "CD_Name";
        //            ddlCaseDescription.DataValueField = "CD_Code";
        //            ddlCaseDescription.ToolTip = "Select Case Description";
        //            ddlCaseDescription.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }

        //}
        //protected void ddlNatureProceeding_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ddlCaseDescription.Items.Clear();
        //    ddlCaseDescription.Items.Insert(0, "Please Select");
        //    GetCaseDescription();
        //}
        //protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ddlhuCotcasstg.Items.Clear();
        //    ddlhuCotcasstg.Items.Insert(0, "Please Select");
        //    FillCase();
        //}
    }
}