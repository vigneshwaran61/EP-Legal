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
using System.Net.NetworkInformation;
using System.IO;
using System.Data.OleDb;
using System.Data.SqlClient;
using DataAccessLayer;
using AkshPatal.Transfer;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class NewCaseStageBulkCreation : System.Web.UI.Page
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

            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {

                //CHANGES - 28-11-2022
                Response.Redirect("~/Error/ErrorPage.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }

            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Case Stage Bulk Creation - Add";

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblErrormsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblErrormsg.Text = "";
            txtArbitratorCode.Attributes.Add("readonly", "readonly");
            txtArbitratorName.Attributes.Add("readonly", "readonly");

            MaserEventDefination();

            if (!IsPostBack)
            {
                try
                {
                    ClearData();
                    //pHeader.Visible = true;
                    //tdDetails.Visible = false;
                    //tdAddNewEntry.Visible = false;
                    setDateToReadOnly();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    SetMenuBarButtons(false, false, false, true, false, false, false);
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
        //private void FillJuricBranch()
        //{
        //    string Err = string.Empty;
        //    objsession = HttpContext.Current.Session;
        //    objUserLogin = (UserLogin)Session["objUserLogin"];
        //    objHearingUpdateBal = new HearingUpdateBal();
        //    DataTable dTable = new DataTable();
        //    string strUserName = string.Empty;
        //    // strUserName = objUserLogin.UserName;
        //    strUserName = objUserLogin.EntityID;
        //    try
        //    {
        //        dTable = objHearingUpdateBal.GetJuricdictionBranch(strUserName, ref  Err);
        //        if (Err == "")
        //        {
        //            if (dTable.Rows.Count > 0)
        //            {
        //                ddlhuJuridic_Branch.DataTextField = "BRNDES";
        //                ddlhuJuridic_Branch.DataValueField = "branch";
        //                ddlhuJuridic_Branch.ToolTip = "Select Jurisdiction";
        //                ddlhuJuridic_Branch.DataSource = dTable;
        //                ddlhuJuridic_Branch.DataBind();
        //            }
        //        }
        //        else
        //        {
        //            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
        //    }
        //    finally
        //    {
        //        objHearingUpdateBal = null;
        //    }

        //}
        private void setDateToReadOnly()
        {
            //txthufrom.Attributes.Add("ReadOnly", "true");
            //txthufrom.Attributes.Add("ReadOnly", "true");
            //txthuto.Attributes.Add("ReadOnly", "true");
            //txthuto.Attributes.Add("ReadOnly", "true");
            //txthunexthdate.Attributes.Add("ReadOnly", "true");
            //txtPreHearing.Attributes.Add("ReadOnly", "true");
        }

        private void FillCase()
        {
            objHearingUpdateBal = new HearingUpdateBal();
            DataTable dTable = new DataTable();
            DataTable dt = new DataTable();
            HBO = new HearingUpdate();
            string Err = string.Empty;

            HBO.AdvocateSeq = hdnAbrSeq.Value;

            //dTable = objHearingUpdateBal.GetCasedtl(HBO, ref Err);
            dTable = objHearingUpdateBal.GetCasedtlByAdvCd(HBO, ref Err);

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
                DataTable dt = new DataTable();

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
                    //HBO.CustomerClusterId = lblCustomerClusterId.Text;
                    //HBO.RecallCode = lblRecallCode.Text;
                    //HBO.RecallDate = Convert.ToDateTime(lblRecallDate.Text);
                    //HBO.LotSeqNo = lblLotSeqNo.Text.ToString().Trim();
                    //HBO.Lotcode = lblLotCode.Text.ToString().Trim();
                    //HBO.Lotdate = Convert.ToDateTime(lblLotdate.Text);
                    //HBO.BatchSeq = lblBatchSeqNo.Text.ToString().Trim();
                    //HBO.Batchcode = lblBatchCode.Text.ToString().Trim();
                    //HBO.BatchDate = Convert.ToDateTime(lblBatchDate.Text);
                    //HBO.AllocationHdrSeq = lblAllocationHeaderSeq.Text.ToString().Trim();
                    //HBO.AllocationHdrCode = lblAllocationHeaderCode.Text.ToString().Trim();
                    //HBO.AllocationDtlCode = lblAllocationDetailCode.Text.ToString().Trim();

                    //HBO.AllocationDate = Convert.ToDateTime(lblAllocationDate.Text);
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
        public DataSet Insert_CaseStage(string ContractNo)
        {
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            lblmsg.ForeColor = System.Drawing.Color.Red;
            string Err = string.Empty;
            string case_seq = string.Empty;
            DataSet dsCaseStageDtl = new DataSet();
            DataTable dt_CaseStage = new DataTable();
            DataTable dtExists = new DataTable();

            DataTable dt_Dtl = new DataTable();
            DataTable dt_SubCaseStage = new DataTable();
            objCommon = new Common();

            dt_CaseStage.Columns.Add("SEQ", typeof(String));
            dt_CaseStage.Columns.Add("SEQCODE", typeof(String));
            dt_CaseStage.Columns.Add("NAME", typeof(String));
            dt_CaseStage.Columns.Add("CaseStage_Mst", typeof(String));
            DataRow dr = null;

            dt_SubCaseStage.Columns.Add("SEQ", typeof(String));
            dt_SubCaseStage.Columns.Add("SEQCODE", typeof(String));
            dt_SubCaseStage.Columns.Add("NAME", typeof(String));
            dt_SubCaseStage.Columns.Add("DTLSEQ", typeof(String));
            dt_SubCaseStage.Columns.Add("CaseStage_Seq", typeof(String));
            dt_SubCaseStage.Columns.Add("SubCaseStage_Mst", typeof(String));
            DataRow drow = null;

            try
            {
                if (ViewState["MaserTable"] != null)
                {
                    HBO.ContractNo = ContractNo.ToString().Trim();
                    dt_Dtl = (DataTable)ViewState["MaserTable"];

                    foreach (DataRow dr2 in dt_Dtl.Rows)
                    {
                        string CaseStageSeq = dr2["CaseStageSeq"].ToString();
                        string CaseStageName = dr2["CaseStage"].ToString();

                        //DataTable dtCaseStageExists = new DataTable();
                        //dtCaseStageExists = objHearingUpdateBal.CheckCaseStageExists(HBO, CaseStageSeq, ref Err);

                        dtExists = objHearingUpdateBal.CheckCaseStg_Exists(HBO, CaseStageSeq, ref Err);

                        if (dt_CaseStage.Rows.Count > 0)
                        {
                            DataRow[] row = dt_CaseStage.Select("NAME = '" + CaseStageName + "'");
                            int i = row.Count();
                            if (i > 0)
                            {

                            }
                            else
                            {
                                if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                                {
                                    ViewState["CaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_CASESTAGENDTL_SEQ();
                                    HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                    HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq; //Abbrevation Required.
                                }
                                else
                                {
                                    case_seq = Convert.ToString(dtExists.Rows[0]["f_CaseStage_Dtl_Sequence"]);
                                    ViewState["CaseStageSequenceNo"] = case_seq.Substring(3);
                                    HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                    HBO.CaseStage_Sequence = case_seq;//"CSD" + HBO.CaseStage_seq; //Abbrevation Required.
                                }

                                dr = dt_CaseStage.NewRow();
                                dr[0] = HBO.CaseStage_Sequence;
                                dr[1] = HBO.CaseStage_seq;// dr2["CaseStageSeq"];
                                dr[2] = dr2["CaseStage"];
                                dr[3] = CaseStageSeq;

                                dt_CaseStage.Rows.Add(dr);
                            }
                        }
                        else
                        {
                            if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                            {
                                ViewState["CaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_CASESTAGENDTL_SEQ();
                                HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                HBO.CaseStage_Sequence = "CSD" + HBO.CaseStage_seq; //Abbrevation Required.
                            }
                            else
                            {
                                case_seq = Convert.ToString(dtExists.Rows[0]["f_CaseStage_Dtl_Sequence"]);
                                ViewState["CaseStageSequenceNo"] = case_seq.Substring(3);
                                HBO.CaseStage_seq = Convert.ToInt32(ViewState["CaseStageSequenceNo"]);
                                HBO.CaseStage_Sequence = case_seq;//"CSD" + HBO.CaseStage_seq; //Abbrevation Required.
                            }

                            dr = dt_CaseStage.NewRow();
                            dr[0] = HBO.CaseStage_Sequence;
                            dr[1] = HBO.CaseStage_seq;// dr2["CaseStageSeq"];
                            dr[2] = dr2["CaseStage"];
                            dr[3] = CaseStageSeq;
                            dt_CaseStage.Rows.Add(dr);
                        }

                        ViewState["SubCaseStageSequenceNo"] = objMFEKA_Seq.GET_LGL_SUBCASESTAGENDTL_SEQ();
                        HBO.SubCaseStage_seq = Convert.ToInt32(ViewState["SubCaseStageSequenceNo"]);
                        HBO.SubCaseStage_Sequence = "SCSD" + HBO.SubCaseStage_seq; //Abbrevation Required.

                        drow = dt_SubCaseStage.NewRow();
                        drow[0] = HBO.SubCaseStage_Sequence;
                        drow[1] = HBO.SubCaseStage_seq;// dr2["SubCaseStageSeq"];
                        drow[2] = dr2["SubCaseStage"];

                        if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                        {
                            drow[3] = HBO.CaseStage_Sequence;
                        }
                        else
                        {
                            drow[3] = Convert.ToString(dtExists.Rows[0]["f_CaseStage_Dtl_Sequence"]);
                        }

                        drow[4] = CaseStageSeq;
                        drow[5] = dr2["SubCaseStageSeq"].ToString();

                        dt_SubCaseStage.Rows.Add(drow);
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
        private int Insert_CaseStagedtl(string ContractNo, string CaseTransactionSeq, DataSet ds_CaseStageDtl, string Flag, SqlTransaction SqlTran)// DataTable dt_CaseStage, DataTable dt_SubCaseStage)
        {
            objHearingUpdateBal = new HearingUpdateBal();
            HBO = new HearingUpdate();
            int intRes = 0;
            string Err = "";
            try
            {
                HBO.ContractNo = ContractNo;
                HBO.CaseTransaction_seq = CaseTransactionSeq;
                HBO.AdvocateSeq = hdnAbrSeq.Value;
                HBO = (HearingUpdate)SetInsertValue(HBO, Flag);
                intRes = objHearingUpdateBal.InsertCaseStagedtl_ArbBulk(HBO, ds_CaseStageDtl.Tables[0], ds_CaseStageDtl.Tables[1], SqlTran, ref Err);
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
                tblCaseStageDtl.Visible = false;
                PnlCaseStageUpload.Visible = false;

                txtArbitratorName.Text = string.Empty;
                txtArbitratorCode.Text = string.Empty;
                hdnAbrSeq.Value = string.Empty;
                hdn_ArbSeq.Value = string.Empty;
                txtUserCode.Text = string.Empty;
                txtProceedingRemark.Text = string.Empty;

                ViewState["dtSuccess"] = null;
                gvException.DataSource = null;
                gvException.DataBind();
                gvSuccess.DataSource = null;
                gvSuccess.DataBind();

                ddlhuCotcasstg.ClearSelection();
                ddlSubCaseStage.ClearSelection();
                ViewState["MaserTable"] = null;
                gvAdd.DataSource = null;
                gvAdd.DataBind();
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
                //tdDateSelection.Visible = true;
                //rdbDateSelection.SelectedValue = "1";
                //btnhusearch.Visible = true;
                //TRtransactioSeq.Visible = true;
                //ddlCaseTraansactionSeq.Items.Clear();
                //ddlCaseTraansactionSeq.Items.Add(new ListItem("Please select", "0"));
                ////pDetail.Visible = true;
                //// BindContractDetails();
                //TBbContractDetails.Visible = true;
                //PnlUpContractDetails.Visible = true;
                //tdDetails.Visible = false;
                //tdAddNewEntry.Visible = true;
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
            SqlTransaction sqltrn = null;
            string strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            SqlConnection conn = new SqlConnection(strConn);
            try
            {
                string Flag = string.Empty;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                if (ddlhuCotcasstg.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Case Stage.";
                }
                else if (string.IsNullOrEmpty(txtArbitratorName.Text))
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Arbitrator.";
                }
                //else if (string.IsNullOrEmpty(txtUserCode.Text))
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please enter Case Stage User Code.";
                //}
                else
                {
                    int Res = 0;
                    DataTable dtSuccess = (DataTable)ViewState["dtSuccess"];
                    DataTable dtFail = new DataTable();
                    dtFail.Columns.Add("contract");
                    dtFail.Columns.Add("casetransactionno");
                    dtFail.Columns.Add("Reason");

                    conn.Open();
                    sqltrn = conn.BeginTransaction();
                    int valid = 1;

                    if (dtSuccess != null && dtSuccess.Rows.Count > 0)
                    {
                        foreach (DataRow drSuccess in dtSuccess.Rows)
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

                            HBO.ContractNo = Convert.ToString(drSuccess["contract"]);
                            HBO.CaseTransaction_seq = Convert.ToString(drSuccess["casetransactionno"]);
                            HBO.AdvocateSeq = hdnAbrSeq.Value;
                            DataTable dt_Dtl = null;
                            if (ViewState["MaserTable"] != null)
                            {
                                dt_Dtl = (DataTable)ViewState["MaserTable"];
                            }
                            foreach (DataRow dr in dt_Dtl.Rows)
                            {
                                DataTable dtExists = new DataTable();
                                dtExists = objHearingUpdateBal.CheckCaseStageExists(HBO, Convert.ToString(dr["CaseStageSeq"]), Convert.ToString(dr["SubCaseStageSeq"]), ref Err);
                                if (dtExists != null && dtExists.Rows.Count > 0)
                                {
                                    if (dtExists.Rows[0]["Exists"].ToString() != "0")
                                    {
                                        valid = 0;
                                        dtFail.Rows.Add(Convert.ToString(drSuccess["contract"]), Convert.ToString(drSuccess["casetransactionno"]), "Selected Case Stage already exists.");
                                    }
                                }
                                dtExists = objHearingUpdateBal.CheckContractAssignToArb(HBO, ref Err);
                                if (dtExists != null && dtExists.Rows.Count > 0)
                                {
                                    if (dtExists.Rows[0]["Exists"].ToString() == "0")
                                    {
                                        valid = 0;
                                        dtFail.Rows.Add(Convert.ToString(drSuccess["contract"]), Convert.ToString(drSuccess["casetransactionno"]), "Not assigned to selected Arbitrator.");
                                    }
                                }
                                CaseStageList = CaseStageList + dr["CaseStage"].ToString() + ",";
                                SubCaseStageList = SubCaseStageList + dr["SubCaseStage"].ToString() + ",";
                            }
                            if (valid == 1)
                            {
                                if (!string.IsNullOrEmpty(CaseStageList))
                                {
                                    CaseStageList = CaseStageList.Substring(0, CaseStageList.Length - 1);
                                }
                                if (!string.IsNullOrEmpty(SubCaseStageList))
                                {
                                    SubCaseStageList = SubCaseStageList.Substring(0, SubCaseStageList.Length - 1);
                                }

                                //HBO.CaseStage_UserCd = txtUserCode.Text;

                                ds = Insert_CaseStage(HBO.ContractNo);
                                Res = Insert_CaseStagedtl(HBO.ContractNo, HBO.CaseTransaction_seq, ds, "1", sqltrn);
                            }
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "No Successfull Contracts Found to Save.";
                    }

                    if (dtFail.Rows.Count > 0)
                    {
                        sqltrn.Rollback();
                        conn.Close();
                        pnlException.Visible = true;
                        pnlSuccess.Visible = false;
                        gvException.DataSource = dtFail;
                        gvException.DataBind();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Upload Legal Contracts.";
                    }
                    else
                    {
                        sqltrn.Commit();
                        conn.Close();
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage Saved Successfully.";
                        ClearData();
                        gvAdd.Visible = false;
                        gvAdd = null;
                        ddlhuCotcasstg.ClearSelection();
                        ddlSubCaseStage.ClearSelection();
                        rdbCaseStageSelection.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                sqltrn.Rollback();
                conn.Close();
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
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
                //SetMenuBarButtons(false, false, false, true, false, true, true);
                //pHeader.Visible = true;
                //pDetail.Visible = false;
                //tdDetails.Visible = false;
                //TBbContractDetails.Visible = false;
                //PnlUpContractDetails.Visible = false;
                //tdAddNewEntry.Visible = false;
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
            //((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            //((Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;
            //Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            //lblFormName.Text = "LANew Case Stage Entry - Search";

            //if (string.IsNullOrEmpty(txtSearch.Text))
            //{
            //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Contract No.";
            //}
            //else
            //{
            //    string Err = string.Empty;
            //    string ContractNo = txtSearch.Text.Trim();
            //    LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();
            //    DataTable dTable = objLAHearingUpdateBal.GetCaseStageByContractNo_LA(ContractNo, ref Err);
            //    if (dTable.Rows.Count > 0 && dTable != null)
            //    {
            //        pDetail.Visible = true;
            //        TBbContractDetails.Visible = false;
            //        PnlUpContractDetails.Visible = false;
            //        tdDetails.Visible = true;
            //        gvAdd.Visible = false;
            //        tdDateSelection.Visible = false;
            //        trDate.Visible = false;
            //        gvEdit.DataSource = dTable;
            //        gvEdit.DataBind();
            //    }
            //    else
            //    {
            //        tdDetails.Visible = false;
            //        ClearData();
            //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            //        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Data Not Found.";
            //    }
            //}
        }
        #endregion

        protected void btnhusearch_Click(object sender, EventArgs e)
        {
            try
            {
                string Err = string.Empty;
                DataTable dt = new DataTable();
                LAHearingUpdateBal objLAHearingUpdateBal = new LAHearingUpdateBal();

                //if (txtSearch.Text == "")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please enter contract no.";
                //}
                //else if (ddlCaseTraansactionSeq.SelectedValue == "0")
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select CaseNo";
                //}
                if (1 != 2)
                { }
                else
                {
                    //string ContractNo = txtSearch.Text.Trim();
                    //string CaseTransaction_Seq = ddlCaseTraansactionSeq.SelectedValue;

                    //dt = objLAHearingUpdateBal.CheckContractType(ContractNo, ref Err);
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
                                //DataTable dTable = objLAHearingUpdateBal.Get_CaseStageDtl_CSTSeq_LA(ContractNo, CaseTransaction_Seq, ref Err);
                                //DataTable dTable = objHearingUpdateBal.GetCaseStageByContractNo(ContractNo, ref Err);
                                //if (dTable.Rows.Count > 0 && dTable != null)
                                //{
                                //    //pDetail.Visible = true;
                                //    //tdDetails.Visible = true;
                                //    //gvEdit.DataSource = dTable;
                                //    //gvEdit.DataBind();
                                //}
                                //else
                                //{
                                //    //gvEdit.DataSource = null;
                                //    //tdDetails.Visible = false;
                                //}
                                //BindContractDetails();
                                FillCase();
                                //pDetail.Visible = true;
                            }
                        }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        //private void BindContractDetails()
        //{
        //    DataTable dtContract = new DataTable();
        //    LACaseRecordingBal objLACaseRecordingBal = new LACaseRecordingBal();

        //    objHearingUpdateBal = new HearingUpdateBal();
        //    string Err = string.Empty;
        //    //dtContractNo = SearchHearingUpdate();
        //    CaseRecordings CRO = new CaseRecordings();
        //    CRO.ContractNo = txtSearch.Text.ToString().Trim();
        //    dtContract = objLACaseRecordingBal.GetContractDetails_LA(CRO, ref Err);

        //    if (dtContract.Rows.Count != 0)
        //    {
        //        lblCustomerClusterId.Text = "123456";
        //        lblRecallCode.Text = "Recall Code";
        //        lblRecallDate.Text = "21/01/2014";
        //        lblLotSeqNo.Text = "LALHD307";
        //        lblLotCode.Text = "Test Lotcode 123";
        //        lblLotdate.Text = "21/01/2014";
        //        lblBatchSeqNo.Text = "LABHD307";
        //        lblBatchCode.Text = "TestBacth Code 123";
        //        lblBatchDate.Text = "21/01/2014";
        //        lblAllocationHeaderSeq.Text = "LAAHD6";
        //        lblAllocationHeaderCode.Text = "Test All Hdr Code";
        //        lblAllocationDetailCode.Text = "Test All Dtl Code";
        //        lblAllocationDate.Text = "21/01/2014";
        //        //lblCustomerClusterId.Text = Convert.ToString(dtContract.Rows[0]["CUSTOMERCLUSTERID"]);
        //        //lblRecallCode.Text = "";
        //        //lblRecallDate.Text = Convert.ToString(dtContract.Rows[0]["RECALLDATE"]);
        //        //lblLotSeqNo.Text = Convert.ToString(dtContract.Rows[0]["LOTSEQ"]);
        //        //lblLotCode.Text = Convert.ToString(dtContract.Rows[0]["LOTCODE"]);
        //        //lblLotdate.Text = Convert.ToString(dtContract.Rows[0]["LOTDATE"]);
        //        // lblBatchSeqNo.Text = Convert.ToString(dtContract.Rows[0]["BATCHSEQ"]);

        //        //lblBatchCode.Text = Convert.ToString(dtContract.Rows[0]["BATCHCODE"]);
        //        //lblBatchDate.Text = Convert.ToString(dtContract.Rows[0]["BATCHDATE"]);
        //        //lblAllocationHeaderSeq.Text = Convert.ToString(dtContract.Rows[0]["Alloc_HdrSeq"]);
        //        //lblAllocationHeaderCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationHDRCode"]);
        //        //lblAllocationDetailCode.Text = Convert.ToString(dtContract.Rows[0]["AllocationDTLCode"]);
        //        //lblAllocationDate.Text = Convert.ToString(dtContract.Rows[0]["ALLOCATIONDATE"]);

        //    }
        //    else
        //    {
        //        lblCustomerClusterId.Text = "";
        //        lblRecallCode.Text = "";
        //        lblRecallDate.Text = "";
        //        lblLotSeqNo.Text = "";
        //        lblLotCode.Text = "";
        //        lblLotdate.Text = "";
        //        lblBatchSeqNo.Text = "";
        //        lblBatchCode.Text = "";
        //        lblBatchDate.Text = "";
        //        lblAllocationHeaderSeq.Text = "";
        //        lblAllocationHeaderCode.Text = "";
        //        lblAllocationDetailCode.Text = "";
        //        lblAllocationDate.Text = "";

        //    }

        //}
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

        //protected void rdbDateSelection_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (rdbDateSelection.SelectedValue == "1")
        //    {
        //        gvAdd.Visible = false;
        //        gvAdd = null;
        //        ViewState["MaserTable"] = null;
        //        pDetail.Visible = true;
        //        TBbContractDetails.Visible = true;
        //        PnlUpContractDetails.Visible = true;
        //        tdDetails.Visible = true;
        //        tdAddNewEntry.Visible = true;
        //        trDate.Visible = false;
        //        btnAdd.Visible = true;
        //        SetMenuBarButtons(false, false, true, true, false, false, true);
        //        trCaseStage.Visible = true;
        //        FillCase();
        //        //GetNatureProceedingID();
        //        FillSubCaseStage(string.Empty, string.Empty);
        //    }
        //    else if (rdbDateSelection.SelectedValue == "2")
        //    {
        //        gvAdd.Visible = false;
        //        gvAdd = null;
        //        ViewState["MaserTable"] = null;
        //        string Err = string.Empty;
        //        pDetail.Visible = true;
        //        TBbContractDetails.Visible = true;
        //        PnlUpContractDetails.Visible = true;
        //        tdDetails.Visible = true;
        //        tdAddNewEntry.Visible = true;
        //        //trDate.Visible = true;
        //        FillCase();
        //        //GetNatureProceedingID();
        //        FillSubCaseStage(string.Empty, string.Empty);
        //        HearingUpdate HBO = new HearingUpdate();
        //        HearingUpdateBal objHearingUpdateBal = new HearingUpdateBal();
        //        DataTable dt = new DataTable();
        //        if (string.IsNullOrEmpty(txtSearch.Text))
        //        {
        //            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Enter Contract no.";
        //        }
        //        else
        //        {
        //            HBO.ContractNo = txtSearch.Text.Trim();
        //            dt = objHearingUpdateBal.GetHearingDetails(HBO, ref Err);
        //            if (dt.Rows.Count > 0)
        //            {
        //                trDate.Visible = true;
        //                btnAdd.Visible = true;
        //                SetMenuBarButtons(false, false, true, true, false, false, true);
        //                trCaseStage.Visible = true;
        //                txtPreHearing.Text = Convert.ToString(dt.Rows[0]["Previous_Hearing_Date"]);
        //            }
        //            else
        //            {
        //                trDate.Visible = false;
        //                btnAdd.Visible = false;
        //                trCaseStage.Visible = false;
        //                SetMenuBarButtons(false, false, false, true, false, false, true);
        //                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Previous Hearing";
        //            }
        //        }
        //    }
        //}
        //protected void ddlhuJuridic_Branch_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlhuJuridic_Branch.SelectedValue != "0")
        //    {
        //        txtSearch.Enabled = true;
        //        txtSearch.Focus();
        //    }
        //}

        //protected void txtSearch_TextChanged(object sender, EventArgs e)
        //{
        //    pDetail.Visible = false;
        //    BindCaseNO(txtSearch.Text.ToString().Trim());
        //}

        //public void BindCaseNO(string ContractNo)
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        DataTable dTable = new DataTable();
        //        objHearingUpdateBal = new HearingUpdateBal();

        //        dTable = objHearingUpdateBal.GetCaseTranSeq(ContractNo, ref Err);
        //        ddlCaseTraansactionSeq.Items.Clear();
        //        ddlCaseTraansactionSeq.Items.Add(new ListItem("Please select", "0"));
        //        ddlCaseTraansactionSeq.DataSource = dTable;
        //        ddlCaseTraansactionSeq.DataValueField = "CaseTransaction_Seq";
        //        ddlCaseTraansactionSeq.DataTextField = "CaseTransaction_Seq";
        //        ddlCaseTraansactionSeq.DataBind();

        //    }

        //    catch (Exception Ex)
        //    {
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = Ex.ToString().Trim();
        //    }


        //}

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

        protected void rdbCaseStageSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ClearData();
                if (rdbCaseStageSelection.SelectedValue == "DL")
                {
                    PnlCaseStageDownload.Visible = true;
                    PnlCaseStageUpload.Visible = false;

                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
                else if (rdbCaseStageSelection.SelectedValue == "UP")
                {
                    PnlCaseStageDownload.Visible = false;
                    PnlCaseStageUpload.Visible = true;

                    SetMenuBarButtons(false, false, true, false, false, false, false);
                }
                else
                {
                    PnlCaseStageDownload.Visible = false;
                    PnlCaseStageUpload.Visible = false;

                    SetMenuBarButtons(false, false, false, false, false, false, false);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dt = new DataTable();
            Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
            LANewCaseStageBulkCreationBAL objBAL = new LANewCaseStageBulkCreationBAL();
            LAHearingUpdateBulkCreationBAL objLAHearingUpdateBulkCreationBAL = new LAHearingUpdateBulkCreationBAL();
            HBO = new HearingUpdate();
            string Err = string.Empty;

            try
            {
                if (string.IsNullOrEmpty(txtArbitratorCode.Text))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Please select Arbitrator.";
                }
                else
                {
                    string FileName = hdn_ArbSeq.Value + "_" + DateTime.Now.ToString("ddMMyyyyhhmmss");
                    HBO.AdvocateSeq = hdn_ArbSeq.Value;
                    dt = objBAL.GetContractsToDownload(HBO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        HBO.CreatedID = objUserLogin.EntityID;
                        HBO.CreatedIP = objUserLogin.LoginIP;
                        HBO.CreatedMac = GetMacAddress(Request.UserHostAddress);
                        HBO.MenuCode = Convert.ToString(Session["ParentMenuID"]);
                        HBO.FormIDCode = objUserLogin.FormIDCode;
                        HBO.Note = "CaseStage download";
                        HBO.RowCount = dt.Rows.Count.ToString();

                        objLAHearingUpdateBulkCreationBAL.InsertExcelUpDownloadLog(HBO, ref Err);
                        AkshPatal.ExcelExport.ExportToExcel.DataTableToExcel(dt, FileName, "Sheet1", Page.Response);
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        lblmsg.Text = "Records not found.";
                    }
                }
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                lblmsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        [System.Runtime.InteropServices.DllImport("iphlpapi.dll", ExactSpelling = true)]
        static extern int SendARP(int DestIP, int SrcIP, byte[] pMacAddr, ref int PhyAddrLen);
        public string GetMacAddress(string IP)
        {
            try
            {
                System.Net.IPAddress ipn = System.Net.IPAddress.Parse(IP);
                const int MacAddressLength = 6;
                int length = MacAddressLength;
                var macBytes = new byte[MacAddressLength];
                SendARP(BitConverter.ToInt32(ipn.GetAddressBytes(), 0), 0, macBytes, ref length);
                PhysicalAddress actual = new PhysicalAddress(macBytes);
                string s = actual.ToString();
                return s.Insert(2, "-").Insert(5, "-").Insert(8, "-").Insert(11, "-").Insert(14, "-");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            DataTable dt_BulkData = new DataTable();
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string nasUserId = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string nasPassword = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string IDM_DOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                Impersonate.ImpersonateUser(IDM_DOMAIN, nasUserId, nasPassword);

                Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
                imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });

                if (FUpOption.HasFile)
                {
                    string ContentType = System.IO.Path.GetExtension(FUpOption.FileName);
                    string filename = Path.GetFileNameWithoutExtension(FUpOption.FileName) + DateTime.Now.Ticks + ContentType;
                    Label lblmsg = ((Label)this.Master.FindControl("lblErrormsg"));
                    if (ContentType.ToLower() == ".xls" || ContentType.ToLower() == ".xlsx")
                    {

                        byte[] header;

                        string fileExt;
                        fileExt = FUpOption.FileName.Substring(FUpOption.FileName.LastIndexOf('.') + 1).ToUpper();

                        byte[] tmp = imageHeader[fileExt];
                        header = new byte[tmp.Length];

                        FUpOption.FileContent.Read(header, 0, header.Length);

                        if (CompareArray(tmp, header))
                        {

                            string strPath = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString();
                            string path = Path.Combine(strPath, filename);
                            ViewState["Path"] = strPath;
                            ViewState["FileName"] = filename;

                            using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                            {
                                FUpOption.SaveAs(path);
                            }
                            //FUpOption.SaveAs(path);
                            dt_BulkData = ecl(path);
                            if (dt_BulkData != null)
                            {
                                //if (dt_BulkData.Columns.Count == 2)
                                //{
                                if (dt_BulkData.Columns[0].Caption == "contract" && dt_BulkData.Columns[1].Caption == "casetransactionno")
                                {
                                    if (dt_BulkData.Rows.Count > 0)
                                    {
                                        RemoveBlankRow(ref dt_BulkData);
                                        //DataTable dtContracts = dt_BulkData;
                                        string[] Contracts = new string[dt_BulkData.Rows.Count];
                                        int AllContracts = dt_BulkData.Rows.Count;
                                        for (int i = 0; i < dt_BulkData.Rows.Count; i++)
                                        {
                                            Contracts[i] = Convert.ToString(dt_BulkData.Rows[i]["contract"]);
                                        }
                                        BindContractsOnUpload(dt_BulkData, ref Err);
                                    }
                                }
                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            lblmsg.Text = "Invalid ." + fileExt + " file.";
                        }

                    }
                }

                Impersonate.UndoImpersonation();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }




        private bool CompareArray(byte[] a1, byte[] a2)
        {
            if (a1.Length != a2.Length)
                return false;

            for (int i = 0; i < a1.Length; i++)
            {
                if (a1[i] != a2[i])
                    return false;
            }

            return true;
        }
        public DataTable ecl(string path)
        {
            // Create new OleDbDataAdapter that is used to build a DataSet
            DataSet objDataset1 = new DataSet();
            try
            {
                String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";";
                //String sConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";";

                // Create connection object by using the preceding connection string.
                OleDbConnection objConn = new OleDbConnection(sConnectionString);

                // Open connection with the database.
                objConn.Open();

                // The code to follow uses a SQL SELECT command to display the data from the worksheet.
                DataTable dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                string excelSheetname = dt.Rows[0][2].ToString();
                // Create new OleDbCommand to return data from worksheet.
                OleDbCommand objCmdSelect = new OleDbCommand("SELECT * FROM [" + excelSheetname + "]", objConn);

                // based on the preceding SQL SELECT statement.
                OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();

                // Pass the Select command to the adapter.
                objAdapter1.SelectCommand = objCmdSelect;

                // Create new DataSet to hold information from the worksheet.
                //DataSet objDataset1 = new DataSet();

                // Fill the DataSet with the information from the worksheet.
                objAdapter1.Fill(objDataset1, "XLData");

                // Clean up objects.
                objConn.Close();
                return objDataset1.Tables[0];
            }
            catch (Exception ex)
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString(); //"File you are trying to upload is not in correct format or corrupted.Save as your file as .xls Format then try to upload.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public void RemoveBlankRow(ref DataTable dt)
        {
            try
            {
                bool isRowEmpty = false;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    isRowEmpty = false;
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[i][j])))
                        {
                            isRowEmpty = true;
                        }
                        else
                        {
                            isRowEmpty = false;
                            break;
                        }
                    }
                    if (isRowEmpty)
                    {
                        dt.Rows[i].Delete();
                        dt.AcceptChanges();
                        i--;
                    }
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        void BindContractsOnUpload(DataTable dtGrpMember, ref string Err)
        {
            try
            {
                gvSuccess.DataSource = null;
                gvSuccess.DataBind();

                gvException.DataSource = null;
                gvException.DataBind();

                objLAHearingUpdateBal = new LAHearingUpdateBal();
                //bool AllContractsAdded = true;

                DataSet dsMem = new DataSet();
                DataTable dtException = dsMem.Tables.Add();
                DataTable dtSuccess = new DataTable();
                dtSuccess = dsMem.Tables.Add();
                dtException.Columns.Add("contract", typeof(string));
                dtException.Columns.Add("casetransactionno", typeof(string));
                //dtException.Columns.Add("usercode", typeof(string));
                dtException.Columns.Add("Reason", typeof(string));

                dtSuccess.Columns.Add("contract", typeof(string));
                dtSuccess.Columns.Add("casetransactionno", typeof(string));
                //dtSuccess.Columns.Add("usercode", typeof(string));

                for (int i = 0; i < dtGrpMember.Rows.Count; i++)
                {
                    string ContractNo = Convert.ToString(dtGrpMember.Rows[i]["contract"]);
                    string CaseTransaction_Seq = Convert.ToString(dtGrpMember.Rows[i]["casetransactionno"]);

                    DataTable dt = objLAHearingUpdateBal.CheckContractType(ContractNo, ref Err);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["Type"].ToString().Trim() == "N")
                        {
                            string ErrorMsg = "Invalid Contract";
                            dtException.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]), ErrorMsg);//Convert.ToString(dtGrpMember.Rows[i][2])
                        }
                        else
                        {
                            dtSuccess.Rows.Add(Convert.ToString(dtGrpMember.Rows[i][0]), Convert.ToString(dtGrpMember.Rows[i][1]));//Convert.ToString(dtGrpMember.Rows[i][2])
                        }
                    }
                }

                gvException.DataSource = dtException;
                gvException.DataBind();

                gvSuccess.DataSource = dtSuccess;
                gvSuccess.DataBind();

                pnlException.GroupingText = "Exception Contracts";
                pnlSuccess.GroupingText = "Legal Contracts";

                if (dtSuccess != null && dtSuccess.Rows.Count > 0)
                {
                    tblCaseStageDtl.Visible = true;
                    FillCase();
                    ViewState["dtSuccess"] = dtSuccess;
                }
                else
                    ViewState["dtSuccess"] = null;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }


}