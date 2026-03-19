using BusinessObject;
//using ErrorLogwithPage;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using BusinessAnalysis;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Collections;
using System.Net;
using Newtonsoft.Json;
using AkshPatal.Transaction.CaseTracking;
using Label = System.Web.UI.WebControls.Label;
using DataTable = System.Data.DataTable;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using TextBox = System.Web.UI.WebControls.TextBox;
using System.Globalization;
using System.Data.OleDb;
//using Microsoft.Office.Interop.Excel;
using OfficeOpenXml;
using System.Diagnostics;

namespace AkshPatal.Transfer
{
    public partial class TransferCourtName : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        TransferCourtNameBO objTransferCourtName = null;
        TransferCourtNameBAL objTransferCourtNameBAL = null;
        Common objCommon = null;

        string strFileName = string.Empty;
        string gblFileName;
        string strFilePath = string.Empty;
        string gblFileType;
        string ContentType = String.Empty;
        bool fromAdv, toAdv, natuProc, tranDate, radioInp, fileInp, gridInp;
        String gblError = String.Empty;
        Boolean gblFlag = false;
        String transconseq = String.Empty;
        DataTable dfinal = new DataTable();



        DataTable dtxml = new DataTable();
        DataTable validContract1 = new DataTable();
        DataTable validContract = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.Label lblFormName = Page.Master.FindControl("lblFormName") as System.Web.UI.WebControls.Label;
            MaserEventDefination();
            Panel1.Visible = false;
            uploadContractTR.Attributes["onchange"] = "UploadFile(this)";
            if (!IsPostBack)
            {
                GetNatureProcessing();
                objUserLogin = (UserLogin)Session["objUserLogin"];
            }
            if (Request.QueryString["SeqCode"] != null && Request.QueryString["Appr"] != null)
            {
                Panel1.Visible = true;
                pnl_LotUpload.Visible = false;
                Head.Visible = true;
                String transconseq = Convert.ToString(Request.QueryString["SeqCode"]);
                BindTransCon(transconseq);
                ApprDetails(transconseq);
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
            }
            if (Request.QueryString["SeqCode"] != null)
            {
                Panel1.Visible = true;
                pnl_LotUpload.Visible = false;
                String transconseq = Convert.ToString(Request.QueryString["SeqCode"]);
                BindTransCon(transconseq);
                ApprDetails(transconseq);
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
            }
        }

        protected void ddlCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCourtName();
            BindCourtNameTo();
        }


        public bool validatefunc1()
        {
            System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
            if (ddlNatureProceeding.SelectedIndex == 0)
            {
                gblError = "Please select nature of proceeding";
                return false;
            }
            if (ddlCaseDescription.SelectedIndex == 0)
            {
                gblError = "Please Select Case Description";
                return false;
            }
            if (ddlJurisdictionBranch.SelectedIndex == 0)
            {
                gblError = "Please Select Juridiction Branch";
                return false;
            }
            if (ddlCourtType.SelectedIndex == 0)
            {
                gblError = "Please Select Court Type";
                return false;
            }
            if (ddlCourtName.SelectedIndex == 0 && ddlCourtName.SelectedItem.Text.ToLower().Contains("select") )
            {
                gblError = "Please Select Court Name";
                return false;
            }
            return true;
        }

        public bool validatefunc2()
        {
            System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
            if (ddlTrnsfrCourtNm.SelectedItem.Text == "")
            {
                gblError = "Please give input for Court name";
                return false;
            }
            if (txtTrnsfrdate.Text == "DD/MM/YYYY")
            {
                gblError = "Please give input for transfer date";
                return false;
            }
            var now = DateTime.Now;
            DateTime NOWdate = DateTime.ParseExact(txtTrnsfrdate.Text.Split(' ')[0], "dd/MM/yyyy", null);
            DateTime transdate = DateTime.ParseExact(txtTrnsfrdate.Text.Split(' ')[0], "dd/MM/yyyy", null);
            if (transdate > now)
            {
                gblError = "Transfer Date cannot be greater than today's date";
                return false;
            }
            if (rdbDateSelection.SelectedValue == "")
            {
                gblError = "Please select mode";
                return false;
            }
            if (rdbDateSelection.SelectedValue == "1")
            {
                int filect = FileGridView.Rows.Count;
                if (filect <= 0)
                {
                    gblError = "Please upload file";
                    return false;
                }
            }
            if (rdbDateSelection.SelectedValue == "2")
            {
                if (ViewState["SelectedRecords"] == null)
                {
                    gblError = "Please check record from the grid";
                    return false;
                }
            }
            //if (ddlCourtName.SelectedItem.Text.Equals(ddlTrnsfrCourtNm.SelectedItem.Text))
            //{
            //    gblError = "From and To Court Name cannot be same";
            //    return false;
            //}
            return true;
        }

        protected void btnSearchCase_Click(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
            string Err = string.Empty;
            string NatureProc = ddlNatureProceeding.SelectedValue.ToString();
            string CaseDesc = ddlCaseDescription.SelectedValue.ToString();
            string JuridictionBranch = ddlJurisdictionBranch.SelectedValue.ToString();
            string CourtType = ddlCourtType.SelectedValue.ToString();
            string CourtName = ddlCourtName.SelectedValue.ToString();
            objTransferCourtName = new TransferCourtNameBO();
            objTransferCourtNameBAL = new TransferCourtNameBAL();

            DataTable dt = new DataTable();
            if (validatefunc1())
            {
                dt = objTransferCourtNameBAL.GetCaseList(NatureProc, CaseDesc, JuridictionBranch, CourtType, CourtName, ref Err);
                if (dt != null && dt.Rows.Count > 0)
                {
                    grdEmp.DataSource = dt;
                    grdEmp.DataBind();
                    gridcmn.Visible = true;
                    gridcmn.Attributes.Add("style", "margin-top:103px;width:900px;overflow-x:auto;");
                    otherpart.Visible = true;
                    trAdv2.Visible = true;
                    trAdv2.Attributes.Add("style", "margin-top:80px;");
                    transferdate.Visible = true;
                    mode.Visible = true;
                    mode.Attributes.Add("style", "margin-top:50px;");

                    //finalbtn.Visible = true;
                    rdbDateSelection.Visible = true;
                    ViewState["datatable"] = dt;
                    expToEx.Visible = true;
                    expToEx.Attributes.Add("style", "margin-top:15px;float:right;");
                    if (ViewState["SelectedRecords"] != null)
                    {
                        ViewState["SelectedRecords"] = null;
                        BindSecondaryGrid();
                    }
                }
                else
                {
                    lblMsg.Text = "Data Not Found for your input.";
                    grdEmp.DataSource = null;
                    grdEmp.Visible = false;
                }
            }
            else
            {
                lblMsg.Text = gblError;
            }
        }

        protected void ddlNatureProceeding_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCaseDesc();
        }

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindJurisdiction();
        }

        protected void ddlJurisdictionBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCourtType(ddlNatureProceeding.SelectedValue, ddlCaseDescription.SelectedValue);
        }

        public void MaserEventDefination()
        {
            try
            {
                AkshPatal.MasterPage.AkshPatal master = (AkshPatal.MasterPage.AkshPatal)this.Master;
                //((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);

                //((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "vgSave";
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
                ((AkshPatal.MasterPage.AkshPatal)this.Master).SaveBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SaveBtnClicked);
                ((AkshPatal.MasterPage.AkshPatal)this.Master).CancelBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_CancelBtnClicked);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        private DataTable AddRow(GridViewRow gvRow, DataTable dt)
        {
            DataRow[] dr = dt.Select("CaseTransactionID = '" + gvRow.Cells[1].Text + "'");
            if (dr.Length <= 0)
            {

                dt.Rows.Add();

                dt.Rows[dt.Rows.Count - 1]["CaseTransactionID"] = gvRow.Cells[1].Text;

                dt.Rows[dt.Rows.Count - 1]["CompanyName"] = gvRow.Cells[2].Text;
                dt.Rows[dt.Rows.Count - 1]["DateFiling"] = gvRow.Cells[3].Text;
                dt.Rows[dt.Rows.Count - 1]["PreceedingSeq"] = gvRow.Cells[4].Text;
                dt.Rows[dt.Rows.Count - 1]["ProceedingName"] = gvRow.Cells[5].Text;
                dt.Rows[dt.Rows.Count - 1]["CaseDescriptionSeq"] = gvRow.Cells[6].Text;
                dt.Rows[dt.Rows.Count - 1]["CaseDescriptName"] = gvRow.Cells[7].Text;
                dt.Rows[dt.Rows.Count - 1]["JurisdictionCode"] = gvRow.Cells[8].Text;
                dt.Rows[dt.Rows.Count - 1]["JurisdictionName"] = gvRow.Cells[9].Text;
                dt.Rows[dt.Rows.Count - 1]["CourtTypeSeq"] = gvRow.Cells[10].Text;
                dt.Rows[dt.Rows.Count - 1]["CourtTypeName"] = gvRow.Cells[11].Text;
                dt.Rows[dt.Rows.Count - 1]["CourtNameSeq"] = gvRow.Cells[12].Text;
                dt.Rows[dt.Rows.Count - 1]["CourtName"] = gvRow.Cells[13].Text;
                dt.Rows[dt.Rows.Count - 1]["ContractNo"] = gvRow.Cells[14].Text;
                dt.Rows[dt.Rows.Count - 1]["CourtCaseNo"] = gvRow.Cells[15].Text;
                dt.Rows[dt.Rows.Count - 1]["SysCaseNo"] = gvRow.Cells[16].Text;

                dt.AcceptChanges();
            }
            return dt;
        }

        private DataTable RemoveRow(GridViewRow gvRow, DataTable dt)
        {
            DataRow[] dr = dt.Select("CaseTransactionID = '" + gvRow.Cells[1].Text + "'");
            if (dr.Length > 0)
            {

                dt.Rows.Remove(dr[0]);

                dt.AcceptChanges();

            }
            return dt;
        }

        private void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            AfterClearData();
        }

        protected void Checkbox1_CheckedChanged(object sender, EventArgs e)
        {
            ArrayList categoryIDList = new ArrayList();
            long index = -1;
            foreach (GridViewRow row in grdEmp.Rows)
            {
                index = (long)grdEmp.DataKeys[row.RowIndex].Value;
                bool result = ((CheckBox)row.FindControl("CheckBox1")).Checked;

                // Check in the Session
                if (Session["CHECKED_ITEMS"] != null)
                    categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
                if (result)
                {

                    if (!categoryIDList.Contains(index))
                        categoryIDList.Add(index);
                }
                else
                {
                    categoryIDList.Remove(index);
                }

            }
            if (categoryIDList != null && categoryIDList.Count > 0)
                Session["CHECKED_ITEMS"] = categoryIDList;
            if (ViewState["datatable"] != null)
            {
                DataTable dt = (DataTable)ViewState["datatable"];
                grdEmp.DataSource = dt;
                grdEmp.DataBind();
            }
            RePopulateValues();
            GetData();
            //SetData();
            BindSecondaryGrid();
        }
        private void BindSecondaryGrid()
        {
            DataTable dt = (DataTable)ViewState["SelectedRecords"];
            HdnGrid.DataSource = dt;
            HdnGrid.DataBind();
        }

        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("CaseTransactionID");
            dt.Columns.Add("CompanyName");
            dt.Columns.Add("PreceedingSeq");
            dt.Columns.Add("ProceedingName");
            dt.Columns.Add("CaseDescriptionSeq");
            dt.Columns.Add("CaseDescriptName");
            dt.Columns.Add("JurisdictionCode");
            dt.Columns.Add("JurisdictionName");
            dt.Columns.Add("CourtTypeSeq");
            dt.Columns.Add("CourtTypeName");
            dt.Columns.Add("CourtNameSeq");
            dt.Columns.Add("CourtName");
            dt.Columns.Add("DateFiling");
            dt.Columns.Add("ContractNo");
            dt.Columns.Add("CourtCaseNo");
            dt.Columns.Add("SysCaseNo");
            dt.AcceptChanges();

            return dt;
        }

        protected void grdEmp_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (rdbDateSelection.SelectedValue == "1")
            {
                Session["CHECKED_ITEMS"] = null;
                DataTable dt = (DataTable)ViewState["datatable"];
                grdEmp.DataSource = dt;
                grdEmp.PageIndex = e.NewPageIndex;
                grdEmp.DataBind();
                foreach (GridViewRow row in grdEmp.Rows)
                {
                    CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
                    chkrow.Enabled = false;
                }
            }
            else if (rdbDateSelection.SelectedValue == "2")
            {
                DataTable dt = (DataTable)ViewState["datatable"];
                grdEmp.DataSource = dt;
                grdEmp.PageIndex = e.NewPageIndex;
                grdEmp.DataBind();
                RePopulateValues();
                //SetData();
            }
            else
            {
                DataTable dt = (DataTable)ViewState["datatable"];
                grdEmp.DataSource = dt;
                grdEmp.PageIndex = e.NewPageIndex;
                grdEmp.DataBind();
                RePopulateValues();
            }
        }
        private void RePopulateValues()
        {
            ArrayList categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
            if (categoryIDList != null && categoryIDList.Count > 0)
            {
                foreach (GridViewRow row in grdEmp.Rows)
                {
                    long index = (long)grdEmp.DataKeys[row.RowIndex].Value;
                    if (categoryIDList.Contains(index))
                    {
                        CheckBox myCheckBox = (CheckBox)row.FindControl("CheckBox1");
                        myCheckBox.Checked = true;
                    }
                }
            }
        }
        protected void btnExp_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)ViewState["datatable"];
            DataTable dtt = dt.DefaultView.ToTable(false, "CompanyName", "DateFiling", "PreceedingSeq", "ProceedingName", "CaseDescriptionSeq", "CaseDescriptName", "JurisdictionCode", "JurisdictionName", "CourtTypeSeq", "CourtTypeName", "CourtNameSeq", "CourtName", "ContractNo", "CourtCaseNo", "SysCaseNo");
            if (dtt != null)
            {

                Response.Clear();
                Response.ClearContent();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("content-disposition", "attachment; filename=CourtName_" + ddlCourtName.SelectedItem.Text + ".xls");

                GridView excel = new GridView();
                excel.DataSource = dtt;
                excel.DataBind();
                excel.RenderControl(new HtmlTextWriter(Response.Output));

                //grdEmp.AllowPaging = false;
                //grdEmp.DataSource = dt; //Data Source
                //grdEmp.DataBind();
                //grdEmp.RenderControl(htmlWrite);

                //Response.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select data";
            }
        }
        protected void DeleteFile(object sender, EventArgs e)
        {
            var fileName = Convert.ToString(((sender as LinkButton).CommandArgument));
            var dt = (DataTable)ViewState["dt"];

            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dt.Rows[i];
                if (dr["FileName"].Equals(fileName))
                    dr.Delete();
            }
            dt.AcceptChanges();

            ViewState["dt"] = dt;
            bindGrid(dt);
            FileGridView.Visible = false;
            trCaseStage.Visible = true;
            grdEmp.DataSource = (DataTable)ViewState["datatable"];
            grdEmp.DataBind();
            RememberOldValues();
        }

        protected void AfterClearData()
        {
            ddlNatureProceeding.SelectedValue = null;
            ddlCaseDescription.SelectedValue = null;
            ddlJurisdictionBranch.SelectedValue = null;
            ddlCourtType.SelectedValue = null;
            ddlCourtName.SelectedValue = null;
            gridcmn.Visible = false;
            trAdv2.Visible = false;
            transferdate.Visible = false;
            txtTrnsfrdate.Text = "";
            mode.Visible = false;
            rdbDateSelection.Visible = false;
            expToEx.Visible = false;
            FileGridView.Visible = false;
            grdEmp.DataSource = null;
            grdEmp.DataBind();
            gridcmn.Visible = false;
            HdnGrid.Visible = false;
            otherpart.Attributes.Add("style", "margin-top:0px");
            rdbDateSelection.ClearSelection();
        }

        public void GetDMSfile(string DocID)
        {
            try
            {

                //DocID = "4352342";
                WebClient client = new WebClient();
                client.Headers.Add("Content-Type:application/json"); //Content-Type  
                client.Headers.Add("Accept:application/json");
                string result = client.DownloadString("http://172.30.21.230:5004/WA_EP_CORE_LEGAL_DMS_API/api/LegalDocDMS/GenerateLegalDoc?DocID=" + DocID);


                //string result = client.DownloadString("http://localhost:60954/api/LegalDocDMS/GenerateLegalDoc?DocID=4352342");


                var result1 = JsonConvert.DeserializeObject<string>(result);

                RootObject obj = JsonConvert.DeserializeObject<RootObject>(result1);
                if (obj.message.Contains("File downloaded"))
                {
                    string fileName = obj.documentName;
                    var bytes = Convert.FromBase64String(obj.docContent);
                    string[] stringParts = obj.documentName.Split(new char[] { '.' });
                    string strType = stringParts[1];
                    Response.Clear();
                    Response.ClearContent();
                    Response.ClearHeaders();
                    Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                    //Set the content type as file extension type  
                    Response.ContentType = strType;
                    //Write the file content  
                    this.Response.BinaryWrite(bytes);
                    this.Response.End();


                }



            }
            catch (WebException ex)
            {
                throw ex;
            }
        }


        protected void btn_download_sample_Click(object sender, EventArgs e)
        {
            try
            {
                string fileLocation = ConfigurationManager.AppSettings["TransferCourtName_Template_FilePath"].ToString();
                string filename = "TransferCourtName_Template_01.xlsx";
                string Extinction = ".xlsx";
                string ContentType = System.IO.Path.GetExtension(fileLocation);
                Response.ContentType = Extinction;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.WriteFile(fileLocation);
                Response.End();

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int RowId = row.RowIndex;
            HiddenField FilePath = (HiddenField)row.FindControl("DocFilePath");
            HiddenField DocDMSID = (HiddenField)row.FindControl("DocDMSID");
            if (DocDMSID.Value != "")
            {
                GetDMSfile(Convert.ToString(DocDMSID.Value));
            }
            else
            {
                string filename = Convert.ToString(FilePath.Value);
                string Extinction = ConfigurationManager.AppSettings["FileExtention"].ToString();
                string ContentType = System.IO.Path.GetExtension(filename);
                Response.ContentType = Extinction;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filename));
                Response.WriteFile(filename);
                Response.End();
            }
        }

        protected void HdnGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        

       

        //public void clearValMsg1(Object sender, EventArgs e)
        //{
        //    System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
        //    if (ddlNatureProceeding.SelectedIndex != 0)
        //    {
        //        lblMsg.Text = "";
        //    }
        //}

        //public void clearValMsg2(Object sender, EventArgs e)
        //{
        //    //System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
        //    //if (txtEntityID.Text != "")
        //    //{
        //    //    lblMsg.Text = "";
        //    //}
        //}

        //DONE
        public void GetNatureProcessing()
        {
            try
            {
                //string Err = string.Empty;
                objTransferCourtNameBAL = new TransferCourtNameBAL();
                DataTable dt = new DataTable();
                dt = objTransferCourtNameBAL.GetNaturePreceding();
                ddlNatureProceeding.DataSource = dt;
                ddlNatureProceeding.DataValueField = "NP_Code";
                ddlNatureProceeding.DataTextField = "NP_Name";
                ddlNatureProceeding.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        private void BindCaseDesc()
        {
            objCommon = new Common();
            try
            {

                objTransferCourtNameBAL = new TransferCourtNameBAL();
                if (ddlNatureProceeding.SelectedValue != "0")
                {
                    string Err = string.Empty;
                    objTransferCourtName = new TransferCourtNameBO();
                    // CRO.NatureProceedingSEQCode = Convert.ToString(objCommon.GetSEQCode(ddldNP.SelectedValue.ToString(),ref Err));
                    objTransferCourtName.nature_proc_seq = ddlNatureProceeding.SelectedValue.ToString();
                    DataTable dTable = objTransferCourtNameBAL.GetCaseDescriptionByNPCode(objTransferCourtName, ref Err);
                    if (Err == "")
                    {
                        if (dTable.Rows.Count > 0)
                        {
                            ddlCaseDescription.DataTextField = "CD_NAME";
                            ddlCaseDescription.DataValueField = "CD_CODE";
                            ddlCaseDescription.Items.Clear();

                            if (dTable.Rows.Count != 1)
                                ddlCaseDescription.Items.Add(new ListItem("Please Select", "0"));
                            ddlCaseDescription.DataSource = dTable;
                            ddlCaseDescription.ToolTip = "Select Case Description";
                            ddlCaseDescription.DataBind();
                            ddlCaseDescription.SelectedIndex = 0;

                            //if (dTable.Rows.Count == 1)
                            //{
                            //    ddlAllegation.Items.Clear();
                            //    BindAllegation();
                            //    string NatureProceeding_Seq = ddldNP.SelectedValue.ToString();
                            //    string CaseDescription_Seq = ddldCD.SelectedValue.ToString();
                            //    BindCourtType(NatureProceeding_Seq, CaseDescription_Seq);
                            //}
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
                        return;
                    }
                }
                else
                {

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
                objTransferCourtNameBAL = null;
            }
        }

        protected void expReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["excepReport"];
            expReport.DataSource = dt;
            expReport.PageIndex = e.NewPageIndex;
            expReport.DataBind();
        }

        private void BindJurisdiction()
        {

            string Err = string.Empty;
            objTransferCourtNameBAL = new TransferCourtNameBAL();
            objTransferCourtName = new TransferCourtNameBO();
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                objTransferCourtName.EntityID = objUserLogin.EntityID;
                objTransferCourtName.UserName = objUserLogin.UserName;
                // CRO.UserName = objUserLogin.EntityID;
                dt = objTransferCourtNameBAL.GetJurisdictionByUser(objTransferCourtName, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlJurisdictionBranch.Items.Clear();
                        if (dt.Rows.Count != 1)
                        {
                            ddlJurisdictionBranch.Items.Add(new ListItem("Please Select", "0"));
                            ddlJurisdictionBranch.DataTextField = "BRNDES";
                            ddlJurisdictionBranch.DataValueField = "branch";
                            ddlJurisdictionBranch.ToolTip = "Select Jurisdiction";
                            ddlJurisdictionBranch.DataSource = dt;
                            ddlJurisdictionBranch.DataBind();
                        }
                        else
                        {
                            ddlJurisdictionBranch.DataTextField = "BRNDES";
                            ddlJurisdictionBranch.DataValueField = "branch";
                            ddlJurisdictionBranch.ToolTip = "Select Jurisdiction";
                            ddlJurisdictionBranch.DataSource = dt;
                            ddlJurisdictionBranch.DataBind();
                            ddlJurisdictionBranch.SelectedIndex = 0;
                            BindCourtName();
                        }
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
                objTransferCourtNameBAL = null;
            }

        }
        private void BindCourtName()
        {
            //txtdAddress.Text = "";
            string Err = string.Empty;
            objCommon = new Common();
            objTransferCourtNameBAL = new TransferCourtNameBAL();
            objTransferCourtName = new TransferCourtNameBO();
            DataTable dt = new DataTable();
            try
            {
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err);
                objTransferCourtName.CourtTypeSEQCode = ddlCourtType.SelectedValue;
                objTransferCourtName.JurisdicationCode = ddlJurisdictionBranch.SelectedValue.ToString();
                dt = objTransferCourtNameBAL.GetCourtName(objTransferCourtName, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCourtName.Items.Clear();
                        ddlCourtName.DataTextField = "NAME";
                        ddlCourtName.DataValueField = "CODE";
                        ddlCourtName.ToolTip = "Select Court Name";
                        if (dt.Rows.Count != 1)
                            ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtName.DataSource = dt;
                        ddlCourtName.DataBind();
                        ddlCourtName.SelectedIndex = 0;

                        //if (dt.Rows.Count == 1)
                        //{
                        //    //txtdAddress.Enabled = true;
                        //    GetCourtName(ddlCourtName.SelectedItem.Text.Trim());
                        //}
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
        private void BindCourtNameTo()
        {
            //txtdAddress.Text = "";
            string Err = string.Empty;
            objCommon = new Common();
            objTransferCourtNameBAL = new TransferCourtNameBAL();
            objTransferCourtName = new TransferCourtNameBO();
            DataTable dt = new DataTable();
            try
            {
                //CRO.CourtTypeSEQCode = objCommon.GetSEQCode(ddldCourtType.SelectedValue, ref Err);
                objTransferCourtName.CourtTypeSEQCode = ddlCourtType.SelectedValue;
                objTransferCourtName.JurisdicationCode = ddlJurisdictionBranch.SelectedValue.ToString();
                dt = objTransferCourtNameBAL.GetCourtName(objTransferCourtName, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlTrnsfrCourtNm.Items.Clear();
                        ddlTrnsfrCourtNm.DataTextField = "NAME";
                        ddlTrnsfrCourtNm.DataValueField = "CODE";
                        ddlTrnsfrCourtNm.ToolTip = "Select Court Name";
                        if (dt.Rows.Count != 1)
                            ddlTrnsfrCourtNm.Items.Add(new ListItem("Please Select", "0"));
                        ddlTrnsfrCourtNm.DataSource = dt;
                        ddlTrnsfrCourtNm.DataBind();
                        ddlTrnsfrCourtNm.SelectedIndex = 0;
                    }
                    else
                    {
                        ddlTrnsfrCourtNm.Items.Clear();
                        ddlTrnsfrCourtNm.Items.Add(new ListItem("Please Select", "0"));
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
        
        private void BindCourtType(string NatureProceeding_Seq, string CaseDescription_Seq)
        {
            string Err = string.Empty;
            objTransferCourtNameBAL = new TransferCourtNameBAL();
            objTransferCourtName = new TransferCourtNameBO();
            DataTable dt = new DataTable();
            try
            {
                objTransferCourtName.nature_proc_seq = NatureProceeding_Seq;
                objTransferCourtName.CaseDescription = CaseDescription_Seq;
                dt = objTransferCourtNameBAL.GetCourtType(objTransferCourtName, ref Err);
                if (Err == "")
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCourtType.Items.Clear();
                        ddlCourtType.DataTextField = "NAME";
                        ddlCourtType.DataValueField = "CODE";
                        if (dt.Rows.Count != 1)
                            ddlCourtType.Items.Add(new ListItem("Please Select", "0"));
                        ddlCourtType.DataSource = dt;
                        ddlCourtType.ToolTip = "Select Court Type";
                        ddlCourtType.DataBind();
                        ddlCourtType.SelectedIndex = 0;

                        if (dt.Rows.Count == 1)
                            BindCourtName();
                        else
                        {
                            ddlCourtName.Items.Clear();
                            ddlCourtName.Items.Add(new ListItem("Please Select", "0"));
                        }
                    }
                    else
                    {
                        ddlCourtType.Items.Clear();
                        ddlCourtType.Items.Add(new ListItem("Please Select", "0"));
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
                objTransferCourtNameBAL = null;
            }
        }
        private void GetData()
        {
            DataTable dt;
            if (ViewState["SelectedRecords"] != null)
                dt = (DataTable)ViewState["SelectedRecords"];
            else
                dt = CreateDataTable();
            //CheckBox chkAll = (CheckBox)grdEmp.HeaderRow.Cells[0].FindControl("ChkHeader");
            for (int i = 0; i < grdEmp.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)grdEmp.Rows[i].Cells[0].FindControl("Checkbox1");
                if (chk.Checked)
                {
                    dt = AddRow(grdEmp.Rows[i], dt);
                }
                else
                {
                    dt = RemoveRow(grdEmp.Rows[i], dt);
                }
            }
            ViewState["SelectedRecords"] = dt;
        }

        private void bindGrid(DataTable dt)
        {
            FileGridView.DataSource = dt;
            FileGridView.DataBind();
        }

        private void RememberOldValues()
        {
            ArrayList categoryIDList = new ArrayList();
            long index = -1;
            foreach (GridViewRow row in grdEmp.Rows)
            {
                index = (long)grdEmp.DataKeys[row.RowIndex].Value;
                bool result = ((CheckBox)row.FindControl("CheckBox1")).Checked;

                // Check in the Session
                if (Session["CHECKED_ITEMS"] != null)
                    categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
                if (result)
                {
                    if (!categoryIDList.Contains(index))
                        categoryIDList.Add(index);
                }
                else
                    categoryIDList.Remove(index);
            }
            if (categoryIDList != null && categoryIDList.Count > 0)
                Session["CHECKED_ITEMS"] = categoryIDList;
        }

        protected void rdbDateSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)ViewState["datatable"];
                ((System.Web.UI.WebControls.Label)Page.Master.FindControl("lblErrormsg")).Text = string.Empty;

                if (rdbDateSelection.SelectedValue == "1")
                {
                    if (ddlCourtName.SelectedItem.Text != "")
                    {
                        Session["CHECKED_ITEMS"] = null;
                        HdnGrid.Visible = false;
                        trCaseStage.Visible = true;
                        trCaseStage.Attributes.Add("style", "margin-top:130px");
                        grdEmp.DataSource = dt;
                        grdEmp.DataBind();
                        ClearData();
                        RememberOldValues();
                        foreach (GridViewRow row in grdEmp.Rows)
                        {
                            CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
                            chkrow.Enabled = false;
                        }
                        FileGridView.Visible = false;
                    }
                    else
                    {
                        rdbDateSelection.SelectedValue = null;
                        grdEmp.DataSource = dt;
                        grdEmp.DataBind();
                        ((System.Web.UI.WebControls.Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Advocate";
                    }

                }
                else if (rdbDateSelection.SelectedValue == "2")
                {
                    Div2.Visible = true;
                    trCaseStage.Visible = false;
                    grdEmp.DataSource = dt;
                    grdEmp.DataBind();
                    //grdEmp.DataSource = dt;
                    //grdEmp.DataBind();
                    Div2.Attributes.Add("style", "width:900px;overflow-x:auto;");
                    BindSecondaryGrid();
                    DataTable ds = (DataTable)ViewState["SelectedRecords"];
                    HdnGrid.Visible = true;
                    HdnGrid.DataSource = ds;
                    HdnGrid.DataBind();
                    grdEmp.Columns[0].Visible = true;
                    FileGridView.Visible = false;
                    //RememberOldValues();
                    RePopulateValues();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        //public bool validatefunc1()
        //{
        //    System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
        //    if (ddlNatureProceeding.SelectedIndex == 0)
        //    {
        //        gblError = "Please select nature of proceeding";
        //        return false;
        //    }
        //    //if (txtEntityID.Text == "")
        //    //{
        //    //    gblError = "Please fill required fields";
        //    //    return false;
        //    //}
        //    return true;
        //}\

        //public bool validatefunc2()
        //{
        //    System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
        //    if (txtEntityID1.Text == "")
        //    {
        //        gblError = "Please give input for Advocate name";
        //        return false;
        //    }
        //    if (txthunexthdate.Text == "DD/MM/YYYY")
        //    {
        //        gblError = "Please give input for transfer date";
        //        return false;
        //    }
        //    var now = DateTime.Now;
        //    //DateTime NOWdate = DateTime.ParseExact(txthunexthdate.Text.Split(' ')[0], "dd/MM/yyyy", null);
        //    DateTime transdate = DateTime.ParseExact(txthunexthdate.Text.Split(' ')[0], "dd/MM/yyyy", null);
        //    if (transdate > now)
        //    {
        //        gblError = "Transfer Date cannot be greater than today's date";
        //        return false;
        //    }
        //    if (rdbDateSelection.SelectedValue == "")
        //    {
        //        gblError = "Please select mode";
        //        return false;
        //    }
        //    if (rdbDateSelection.SelectedValue == "1")
        //    {
        //        int filect = FileGridView.Rows.Count;
        //        if (filect <= 0)
        //        {
        //            gblError = "Please upload file";
        //            return false;
        //        }
        //    }
        //    if (rdbDateSelection.SelectedValue == "2")
        //    {
        //        if (ViewState["SelectedRecords"] == null)
        //        {
        //            gblError = "Please check record from the grid";
        //            return false;
        //        }
        //    }

        //    return true;
        //}

        //public void caseSearch_Click(object sender, EventArgs e)
        //{
        //    System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
        //    string Err = string.Empty;
        //    string strnatureproc = ddlNatureProceeding.SelectedItem.ToString();
        //    //string strAdvocateSeq = hdn_Code.Value;
        //    string nature_Seq = ddlNatureProceeding.SelectedValue.ToString();
        //    objTransferCourtName = new TransferCourtName();
        //    objTransferCourtNameBAL = new TransferCourtNameBAL();

        //    DataTable dt = new DataTable();
        //    if (validatefunc1())
        //    {
        //        dt = objTransferCourtNameBAL.GetCaseList(strnatureproc, strAdvocateSeq, nature_Seq, ref Err);
        //        if (dt.Rows.Count > 0)
        //        {
        //            grdEmp.DataSource = dt;
        //            grdEmp.DataBind();
        //            gridcmn.Visible = true;
        //            gridcmn.Attributes.Add("style", "margin-top:103px;width:900px;overflow-x:auto;");
        //            otherpart.Visible = true;
        //            trAdv2.Visible = true;
        //            trAdv2.Attributes.Add("style", "margin-top:80px;");
        //            transferdate.Visible = true;
        //            mode.Visible = true;
        //            mode.Attributes.Add("style", "margin-top:50px;");

        //            //finalbtn.Visible = true;
        //            rdbDateSelection.Visible = true;
        //            ViewState["datatable"] = dt;
        //            expToEx.Visible = true;
        //            expToEx.Attributes.Add("style", "margin-top:15px;float:right;");
        //            if (ViewState["SelectedRecords"] != null)
        //            {
        //                ViewState["SelectedRecords"] = null;
        //                BindSecondaryGrid();
        //            }
        //        }
        //        else
        //        {
        //            lblMsg.Text = "Data Not Found for your input.";
        //            grdEmp.DataSource = null;
        //            grdEmp.Visible = false;
        //        }
        //    }
        //    else
        //    {
        //        lblMsg.Text = gblError;
        //    }
        //}

        //protected void grdEmp_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    if (rdbDateSelection.SelectedValue == "1")
        //    {
        //        Session["CHECKED_ITEMS"] = null;
        //        DataTable dt = (DataTable)ViewState["datatable"];
        //        grdEmp.DataSource = dt;
        //        grdEmp.PageIndex = e.NewPageIndex;
        //        grdEmp.DataBind();
        //        foreach (GridViewRow row in grdEmp.Rows)
        //        {
        //            CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
        //            chkrow.Enabled = false;
        //        }
        //    }
        //    else if (rdbDateSelection.SelectedValue == "2")
        //    {
        //        DataTable dt = (DataTable)ViewState["datatable"];
        //        grdEmp.DataSource = dt;
        //        grdEmp.PageIndex = e.NewPageIndex;
        //        grdEmp.DataBind();
        //        RePopulateValues();
        //        //SetData();
        //    }
        //    else
        //    {
        //        DataTable dt = (DataTable)ViewState["datatable"];
        //        grdEmp.DataSource = dt;
        //        grdEmp.PageIndex = e.NewPageIndex;
        //        grdEmp.DataBind();
        //        RePopulateValues();
        //    }

        //}

        //protected void OnDataBound(object sender, EventArgs e)
        //{
        //    GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

        //    for (int i = 0; i < grdEmp.Columns.Count; i++)
        //    {
        //        TableHeaderCell cell = new TableHeaderCell();
        //        TextBox txtSearch = new TextBox();
        //        txtSearch.Attributes["placeholder"] = grdEmp.Columns[i].HeaderText;
        //        txtSearch.Attributes["id"] = grdEmp.Columns[i].HeaderText;
        //        txtSearch.CssClass = "search_textbox";
        //        cell.Controls.Add(txtSearch);

        //        if (txtSearch.Attributes["id"].Equals("Select"))
        //        {
        //            txtSearch.Attributes.Add("style", "display:none");
        //        }
        //        else
        //        {


        //        }

        //        row.Controls.Add(cell);
        //    }
        //    grdEmp.HeaderRow.Parent.Controls.AddAt(1, row);
        //}


        protected void dtl_OnDataBound(object sender, EventArgs e)
        {
            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

            for (int i = 0; i < gvDataContract.Columns.Count; i++)
            {
                TableHeaderCell cell = new TableHeaderCell();
                TextBox txtSearch = new TextBox();
                txtSearch.Attributes["placeholder"] = gvDataContract.Columns[i].HeaderText;
                txtSearch.Attributes["id"] = gvDataContract.Columns[i].HeaderText;
                txtSearch.CssClass = "search_textbox1";
                cell.Controls.Add(txtSearch);
                row.Controls.Add(cell);
            }
            gvDataContract.HeaderRow.Parent.Controls.AddAt(1, row);
        }


        //////protected void Checkbox1_CheckedChanged(object sender, EventArgs e)
        //////{
        //////    ArrayList categoryIDList = new ArrayList();
        //////    long index = -1;
        //////    foreach (GridViewRow row in grdEmp.Rows)
        //////    {
        //////        index = (long)grdEmp.DataKeys[row.RowIndex].Value;
        //////        bool result = ((CheckBox)row.FindControl("CheckBox1")).Checked;

        //////        // Check in the Session
        //////        if (Session["CHECKED_ITEMS"] != null)
        //////            categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
        //////        if (result)
        //////        {

        //////            if (!categoryIDList.Contains(index))
        //////                categoryIDList.Add(index);
        //////        }
        //////        else
        //////        {
        //////            CheckBox chkheader = (CheckBox)grdEmp.HeaderRow.FindControl("ChkHeader");
        //////            if (chkheader.Checked == true)
        //////            {
        //////                chkheader.Checked = false;
        //////            }
        //////            categoryIDList.Remove(index);
        //////        }

        //////    }
        //////    if (categoryIDList != null && categoryIDList.Count > 0)
        //////        Session["CHECKED_ITEMS"] = categoryIDList;
        //////    if (ViewState["datatable"] != null)
        //////    {
        //////        DataTable dt = (DataTable)ViewState["datatable"];
        //////        grdEmp.DataSource = dt;
        //////        grdEmp.DataBind();
        //////    }
        //////    RePopulateValues();
        //////    GetData();
        //////    SetData();
        //////    BindSecondaryGrid();


        //////}

        //protected void Checkbox1_CheckedChanged(object sender, EventArgs e)
        //{
        //    ArrayList categoryIDList = new ArrayList();
        //    long index = -1;
        //    foreach (GridViewRow row in grdEmp.Rows)
        //    {
        //        index = (long)grdEmp.DataKeys[row.RowIndex].Value;
        //        bool result = ((CheckBox)row.FindControl("CheckBox1")).Checked;

        //        // Check in the Session
        //        if (Session["CHECKED_ITEMS"] != null)
        //            categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
        //        if (result)
        //        {

        //            if (!categoryIDList.Contains(index))
        //                categoryIDList.Add(index);
        //        }
        //        else
        //        {
        //            categoryIDList.Remove(index);
        //        }

        //    }
        //    if (categoryIDList != null && categoryIDList.Count > 0)
        //        Session["CHECKED_ITEMS"] = categoryIDList;
        //    if (ViewState["datatable"] != null)
        //    {
        //        DataTable dt = (DataTable)ViewState["datatable"];
        //        grdEmp.DataSource = dt;
        //        grdEmp.DataBind();
        //    }
        //    RePopulateValues();
        //    GetData();
        //    //SetData();
        //    BindSecondaryGrid();
        //}



        //protected void chkHeader_CheckedChanged(object sender, EventArgs e)
        //{

        //    CheckBox chkheader = (CheckBox)grdEmp.HeaderRow.FindControl("ChkHeader");
        //    foreach (GridViewRow row in grdEmp.Rows)
        //    {
        //        CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
        //        if (chkheader.Checked == true)
        //        {
        //            chkrow.Checked = true;
        //            RememberOldValues();
        //        }
        //        else
        //        {
        //            chkrow.Checked = false;
        //            RememberOldValues();
        //        }

        //    }

        //    RePopulateValues();
        //    GetData();
        //    BindSecondaryGrid();
        //}




        //private void RePopulateValues()
        //{
        //    ArrayList categoryIDList = (ArrayList)Session["CHECKED_ITEMS"];
        //    if (categoryIDList != null && categoryIDList.Count > 0)
        //    {
        //        foreach (GridViewRow row in grdEmp.Rows)
        //        {
        //            long index = (long)grdEmp.DataKeys[row.RowIndex].Value;
        //            if (categoryIDList.Contains(index))
        //            {
        //                CheckBox myCheckBox = (CheckBox)row.FindControl("CheckBox1");
        //                myCheckBox.Checked = true;
        //            }
        //        }
        //    }
        //}

        //protected void SetData()
        //{
        //    CheckBox chkheader = (CheckBox)grdEmp.HeaderRow.FindControl("ChkHeader");
        //    int count = 0;
        //    foreach (GridViewRow row in grdEmp.Rows)
        //    {
        //        CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
        //        if (chkrow.Checked == true)
        //        {
        //            count++;
        //        }
        //    }
        //    if (count >= 5)
        //    {
        //        chkheader.Checked = true;
        //    }
        //}



        //protected void HdnGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    DataTable dt = (DataTable)ViewState["SelectedRecords"];
        //    HdnGrid.DataSource = dt;
        //    HdnGrid.PageIndex = e.NewPageIndex;

        //    HdnGrid.DataBind();
        //}







        //protected void BtnExp_Click(object sender, EventArgs e)
        //{
        //    DataTable dt = (DataTable)ViewState["datatable"];
        //    DataTable dtt = dt.DefaultView.ToTable(false, "CompanyName", "ProceedingName", "DateFiling", "CourtTypeName", "ContractNo", "JurisdictionCode", "JurisdictionName", "CourtCaseNo", "SysCaseNo");
        //    if (dtt != null)
        //    {

        //        Response.Clear();
        //        Response.ClearContent();
        //        Response.ContentType = "application/octet-stream";
        //        //Response.AddHeader("content-disposition", "attachment; filename=" + txtEntityID.Text + "Contracts.xls");

        //        GridView excel = new GridView();
        //        excel.DataSource = dtt;
        //        excel.DataBind();
        //        excel.RenderControl(new HtmlTextWriter(Response.Output));

        //        //grdEmp.AllowPaging = false;
        //        //grdEmp.DataSource = dt; //Data Source
        //        //grdEmp.DataBind();
        //        //grdEmp.RenderControl(htmlWrite);

        //        //Response.Write(stringWrite.ToString());
        //        Response.Flush();
        //        Response.End();
        //    }
        //    else
        //    {
        //        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select data";
        //    }

        //}

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
               server control at run time. */
        }

        protected void btnUpload_Click(object sender, EventArgs e)

        {
            var validFile = false;
            //if (docUpload.HasFile)
            //{
            HttpFileCollection uploadedFiles = Request.Files;

            for (int i = 0; i < uploadedFiles.Count; i++)
            {
                HttpPostedFile hpf = uploadedFiles[i];
                validFile = GetValidatedFile(hpf);
            }
            if (validFile)
            {
                var data = BinbFile(uploadedFiles);
                bindGrid(data);
                FileGridView.Visible = true;
                trCaseStage.Visible = false;
                grdEmp.DataSource = (DataTable)ViewState["datatable"];
                grdEmp.DataBind();
                foreach (GridViewRow row in grdEmp.Rows)
                {
                    CheckBox chkrow = (CheckBox)row.FindControl("Checkbox1");
                    chkrow.Enabled = false;
                }
            }
            //}
        }


        public bool GetValidatedFile(HttpPostedFile hpf)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            string Err = "";
            bool isValidFile = false;
            int sizeKB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeKB"]);
            int sizeMB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeMB"]);
            string OrderNo = DateTime.Now.Ticks.ToString();
            //string FileName = Path.GetFileName(hpf.FileName);
            //FileName = OrderNo + FileName;
            string FilePath = string.Empty;
            FilePath = ConfigurationManager.AppSettings["ExcelUploadPath1"].ToString();
            string Extinction = ConfigurationManager.AppSettings["FileExtentionTrans"].ToString();
            ContentType = System.IO.Path.GetExtension(hpf.FileName.ToLower());
            gblFileType = ContentType;
            strFileName = ddlCourtName.SelectedItem.Text + DateTime.Now.Ticks.ToString() + ContentType;
            hdn_filename.Text = strFileName;
            gblFileName = strFileName;
            string[] st = Extinction.ToLower().Split(',');
            // FilePath = ConfigurationManager.AppSettings["POATerminationFilePath"].ToString();
            //string Extinction = ConfigurationManager.AppSettings["POATermination_ext"].ToString();
            //string FileNm = "Lgl_POA_Term_" + DateTime.Now.Ticks.ToString();
            //string[] st = Extinction.Split(',');
            Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
            imageHeader.Add("XLSX", new byte[] { 0X50, 0X4B, 0X03, 0X04 });
            imageHeader.Add("XLS", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 });
            // string ContentType = System.IO.Path.GetExtension(hpf.FileName.ToLower());

            for (int i = 0; i <= st.Length - 1; i++)
            {
                if (st[i] == ContentType)
                {
                    isValidFile = true;
                    break;
                }
            }

            if (hpf.ContentLength > 0)
            {
                //hpf.SaveAs(Server.MapPath("MyFiles") + "\\" +
                //  Path.GetFileName(hpf.FileName));
                //  string FilePath = string.Empty;


                // int filesize = fileupload.PostedFile.ContentLength;
                int filesize = hpf.ContentLength;
                if (sizeMB != 0)
                {
                    if ((hpf.ContentLength) / 1048576 * sizeMB > sizeMB)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeMB + " MB..!!";

                        return false;
                    }
                }
                else
                {
                    if ((hpf.ContentLength) / 1024 > sizeKB)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeKB + " KB..!!";

                        return false;
                    }

                }
                if (isValidFile)
                {
                    byte[] header;

                    string fileExt;
                    fileExt = hpf.FileName.Substring(hpf.FileName.LastIndexOf('.') + 1).ToUpper();

                    byte[] tmp = imageHeader[fileExt];
                    header = new byte[tmp.Length];

                    uploadContractTR.FileContent.Read(header, 0, header.Length);

                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                    {
                        hpf.SaveAs(FilePath + strFileName);
                    }
                    //hpf.SaveAs(FilePath + strFileName);
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Invalid File..!! Please select only" + Extinction + " file..";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                    return false;
                    //((Label)Page.Master.FindControl("lblErrormsg")).Text = "Invalid File..!! Please select only " + Extinction + " file..";
                    //((UpdatePanel)this.Master.FindControl("update")).Update();
                }

                strFilePath = FilePath + strFileName;

            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "File size should be greater than 0 bytes !!!";
                return false;
            }
            return isValidFile;

        }


        private DataTable BinbFile(HttpFileCollection uploadedFiles)
        {
            var dt = new DataTable();
            dt = (DataTable)ViewState["dt"];

            for (int i = 0; i < uploadedFiles.Count; i++)
            {
                HttpPostedFile hpf = uploadedFiles[i];

                if (dt == null)
                {
                    FileGridView.Visible = true;
                    dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("FileName");
                    dt.Columns.Add("f_Doc_Filepath");
                    dt.Columns.Add("FileExten");
                    dt.Columns.Add("f_Pk_Document_ID");
                    dt.Columns.Add("f_Doc_DMS_Id");
                }

                // generate the data you want to insert
                DataRow dr = dt.NewRow();

                // insert in the new place
                dr["FileName"] = strFileName;
                dr["f_Doc_Filepath"] = strFilePath;
                dr["FileExten"] = Path.GetExtension(hpf.FileName);
                dr["f_Pk_Document_ID"] = "0";
                dr["f_Doc_DMS_Id"] = string.Empty;
                dt.Rows.Add(dr);
            }

            ViewState["dt"] = dt;
            return dt;

        }





        //protected void btnYes_Click(object sender, EventArgs e)
        //{
        //    gblFlag = true;
        //}



        //protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //   
        //}





        protected void ClearData()
        {
            if (ViewState["SelectedRecords"] != null)
            {
                ViewState["SelectedRecords"] = null;
            }
            BindSecondaryGrid();
            DataTable dt = (DataTable)ViewState["datatable"];
            HdnGrid.DataSource = dt;
            HdnGrid.DataBind();
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            try
            {
                if (validatefunc1() && validatefunc2() && Validatefunc3())
                {
                    lblUser.Text = "<b> Do You want to continue ? <b>";
                    //lblUser.Text = "<b>If any payment for selected cases to Advocate " + txtEntityID.Text + " is pending. Please initiate transfer after payment to Advocate " + txtEntityID.Text + "</b> <br> Do You still want to continue ? ";
                    ModalPopupExtender1.Show();
                    grdEmp.DataSource = (DataTable)ViewState["datatable"];
                    grdEmp.DataBind();
                    RememberOldValues();
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = gblError;
                    grdEmp.DataSource = (DataTable)ViewState["datatable"];
                    grdEmp.DataBind();
                    RePopulateValues();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected bool Validatefunc3()
        {
            List<string> _data = new List<string>();

            if (rdbDateSelection.SelectedIndex == 1)
            {
                DataTable selecRec = (DataTable)ViewState["SelectedRecords"];
                foreach (DataRow row in selecRec.Rows)
                {
                    _data.Add((string)Convert.ToString(row["DateFiling"]));
                }

            }
            else
            {
                DataTable selecRec = dtxml.Copy();
                foreach (DataRow row in selecRec.Rows)
                {
                    _data.Add((string)Convert.ToString(row["DateFiling"]));
                }
            }
            string day, month, year;
            Array test = _data.ToArray();
            DateTime parameterDate = DateTime.ParseExact(txtTrnsfrdate.Text, "dd/MM/yyyy", null);
            for (int i = 0; i < test.Length; i++)
            {
                string[] sDate = test.GetValue(i).ToString().Split('/');
                if (Int32.Parse(sDate[1]) <= 9)
                {
                    day = "0" + sDate[1];
                }
                else
                {
                    day = sDate[1];
                }

                if (Int32.Parse(sDate[0]) <= 9)
                {
                    month = "0" + sDate[0];
                }
                else
                {
                    month = sDate[0];
                }
                string sDateTime = day + '/' + month + '/' + sDate[2];
                DateTime epDate = DateTime.ParseExact(sDateTime.Split(' ')[0], "dd/MM/yyyy", null);
                if (parameterDate < epDate)
                {
                    gblError = "Date <b>" + txtTrnsfrdate.Text + "</b> cannot be less than Case Filling date <b>" + sDateTime + "</b>";
                    return false;
                }
            }
            return true;
        }

        protected void gvDataContract_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDataContract.DataSource = dfinal;
            gvDataContract.PageIndex = e.NewPageIndex;

            gvDataContract.DataBind();
        }

        protected void grdEmp_DataBound(object sender, EventArgs e)
        {
            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
            for (int i = 0; i < grdEmp.Columns.Count; i++)
            {
                TableHeaderCell cell = new TableHeaderCell();
                TextBox txtSearch = new TextBox();
                txtSearch.Attributes["placeholder"] = grdEmp.Columns[i].HeaderText;
                txtSearch.Attributes["id"] = grdEmp.Columns[i].HeaderText;
                txtSearch.CssClass = "search_textbox";
                cell.Controls.Add(txtSearch);

                if (txtSearch.Attributes["id"].Equals("Select"))
                {
                    txtSearch.Attributes.Add("style", "display:none");
                }
                else
                {

                }
                row.Controls.Add(cell);
            }
            grdEmp.HeaderRow.Parent.Controls.AddAt(1, row);
        }

        protected void BindTransCon(String transconSeq)
        {
            TransferCourtNameBAL objTransferCourtNameBAL = new TransferCourtNameBAL();
            TransferCourtNameBO objTransferCourtNameBO = new TransferCourtNameBO();
            objTransferCourtNameBO.CreatedBy = ((UserLogin)Session["objUserLogin"]).EntityID;
            objTransferCourtNameBO.HdrId = Request.QueryString["SeqCode"].ToString();
            objTransferCourtNameBO.CODE = "dtl";
            String Err = String.Empty;
            dfinal = objTransferCourtNameBAL.GetTransCourtName(objTransferCourtNameBO, ref Err);
            if (dfinal.Rows.Count > 0)
            {
                gvDataContract.DataSource = dfinal;
                gvDataContract.DataBind();
                fromCrnNmtxt.Text = dfinal.Rows[0]["f_transformfrom"].ToString();
                toCrtNmtxt.Text = dfinal.Rows[0]["f_transformto"].ToString();
                transDate.Text = dfinal.Rows[0]["f_transdate"].ToString();
                fromCrtNmtxtCode.Value = dfinal.Rows[0]["f_FrmCourtNm_seq"].ToString();
                toCrtNmtxtCode.Value = dfinal.Rows[0]["f_ToCourtNm_seq"].ToString();
                natureproctxt.Value = dfinal.Rows[0]["f_ProceedingName"].ToString();
            }
            else
            {
                gvDataContract.EmptyDataText = "No data found";
            }
        }

        //protected void btn_download_sample_Click(object sender, EventArgs e)
        //{
        //  
        //}

        protected void ApprDetails(String transconSeq)
        {
            TransferCourtNameStatusBAL objTransferCourtNameStatusBAL = new TransferCourtNameStatusBAL();
            TransferCourtNameStatusBO objTransferCourtNameBO = new TransferCourtNameStatusBO();
            objTransferCourtNameBO.CreatedBy = ((UserLogin)Session["objUserLogin"]).EntityID;
            objTransferCourtNameBO.HdrId = Request.QueryString["SeqCode"].ToString();
            //objTransferCourtNameBO.CODE = "dtl";
            String Err = String.Empty;
            DataTable dt = objTransferCourtNameStatusBAL.GetApprDetails(objTransferCourtNameBO, ref Err);
            if (dt.Rows.Count > 0)
            {
                appr_grid.Attributes.Add("style", "margin-top:30px");
                appr_grid.DataSource = dt;
                appr_grid.DataBind();
            }
            else
            {
                appr_grid.EmptyDataText = "No data found";
            }
        }


        protected void btnYes_Click1(object sender, EventArgs e)
        {
            string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
            string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
            string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
            grdEmp.DataSource = (DataTable)ViewState["datatable"];
            grdEmp.DataBind();
            RememberOldValues();
            string err = string.Empty;
            int result = 0;
            string Err = string.Empty;
            TransferCourtNameBAL obj = new TransferCourtNameBAL();
            string XmlContType = "<TransferCourtName>";
            string XmlBranType = "<root>";
            bool isValidFile = false;
            DataSet ds;
            objUserLogin = (UserLogin)Session["objUserLogin"];
            TransferCourtNameBO objTransCont = new TransferCourtNameBO();
            objTransCont.CreatedBy = objUserLogin.EntityID;
            objTransCont.CreatedByUName = objUserLogin.EntityName;
            objTransCont.CreatedID = objUserLogin.EntityID;
            objTransCont.CreatedIP = objUserLogin.LoginIP;
            objTransCont.CreatedType = objUserLogin.EntityType;
            objTransCont.FormCode = objUserLogin.FormIDCode;
            objTransCont.SessionID = Convert.ToInt32(objUserLogin.SessionID);
            objTransCont.nature_proc = ddlNatureProceeding.SelectedItem.ToString();
            objTransCont.nature_proc_seq = ddlNatureProceeding.SelectedValue.ToString();
            objTransCont.TransformFrom = ddlCourtName.SelectedItem.Text;
            objTransCont.TransformTo = ddlTrnsfrCourtNm.SelectedItem.Text;
            objTransCont.FromCourtNmSeq = ddlCourtName.SelectedValue;
            objTransCont.ToCourtNmSeq = ddlTrnsfrCourtNm.SelectedValue;
            objTransCont.TransferDate = DateTime.ParseExact(txtTrnsfrdate.Text, "dd/MM/yyyy", null);
            Label lblMsg = ((Label)this.Master.FindControl("lblErrormsg"));
            objTransCont.CaseDescription = ddlCaseDescription.SelectedValue;
            objTransCont.JurisdicationCode = ddlJurisdictionBranch.SelectedValue;
            objTransCont.CourtType = ddlCourtType.SelectedValue;

            XmlContType += "<TransferCourtNameHdr>";
            XmlContType += "<TransfromFrom>" + objTransCont.TransformFrom.Split('(')[0].Replace("&", "&amp;") + "</TransfromFrom>";
            XmlContType += "<TransfromTo>" + objTransCont.TransformTo.Split('(')[0].Replace("&", "&amp;") + "</TransfromTo>";
            XmlContType += "<TransfromFromSeq>" + objTransCont.FromCourtNmSeq + "</TransfromFromSeq>";
            XmlContType += "<TransfromToSeq>" + objTransCont.ToCourtNmSeq + "</TransfromToSeq>";
            XmlContType += "<ProceedingName>" + objTransCont.nature_proc + "</ProceedingName>";
            XmlContType += "<ProceedingSeq>" + objTransCont.nature_proc_seq + "</ProceedingSeq>";
            XmlContType += "<TransferDate>" + objTransCont.TransferDate + "</TransferDate>";
            XmlContType += "<contrans_hdr_State>" + "REQ" + "</contrans_hdr_State>";
            XmlContType += "<contrans_hdr_Status>" + "PEN" + "</contrans_hdr_Status>";
            XmlContType += "</TransferCourtNameHdr>";

            TransferCourtNameBO obj1 = new TransferCourtNameBO();
            validContract1.Columns.Add("ContractNo", typeof(String));
            validContract1.Columns.Add("SysCaseNo", typeof(String));
            validContract1.Columns.Add("ProceedingName", typeof(String));
            validContract1.Columns.Add("FromCourtNmSeq", typeof(String));
            validContract1.Columns.Add("ToCourtNmSeq", typeof(String));
            validContract1.Columns.Add("Remark", typeof(String));
            if (rdbDateSelection.SelectedValue == "2")
            {
                var dtt = (DataTable)ViewState["SelectedRecords"];
                DataTable dt = new DataTable();
                //  string Err = string.Empty;

                if (ViewState["SelectedRecords"] != null)
                {
                    var count = 1;
                    for (int i = 0; i < dtt.Rows.Count; i++)
                    {
                        XmlContType += "<TransferCourtNameDtl>";
                        XmlContType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                        XmlContType += "<TransfromFrom>" + objTransCont.TransformFrom.Split('(')[0].Replace("&", "&amp;") + "</TransfromFrom>";
                        XmlContType += "<TransfromTo>" + objTransCont.TransformTo.Split('(')[0].Replace("&", "&amp;") + "</TransfromTo>";
                        XmlContType += "<TransfromFromSeq>" + objTransCont.FromCourtNmSeq + "</TransfromFromSeq>";
                        XmlContType += "<TransfromToSeq>" + objTransCont.ToCourtNmSeq + "</TransfromToSeq>";
                        XmlContType += "<ProceedingName>" + objTransCont.nature_proc + "</ProceedingName>";
                        XmlContType += "<ProceedingSeq>" + objTransCont.nature_proc_seq + "</ProceedingSeq>";
                        XmlContType += "<TransferDate>" + objTransCont.TransferDate + "</TransferDate>";
                        XmlContType += "<contrans_dtl_State>" + "REQ" + "</contrans_dtl_State>";
                        XmlContType += "<contrans_dtl_Status>" + "PEN" + "</contrans_dtl_Status>";
                        XmlContType += "<CaseDescription>" + objTransCont.CaseDescription + "</CaseDescription>";
                        XmlContType += "<JurisdicationCode>" + objTransCont.JurisdicationCode + "</JurisdicationCode>";
                        XmlContType += "<CourtType>" + objTransCont.CourtType + "</CourtType>";
                        XmlContType += "<CompanyName>" + dtt.Rows[i]["CompanyName"].ToString() + "</CompanyName>";
                        XmlContType += "<ContractNo>" + dtt.Rows[i]["ContractNo"].ToString() + "</ContractNo>";
                        XmlContType += "<SysCaseNo>" + dtt.Rows[i]["SysCaseNo"].ToString() + "</SysCaseNo>";
                        XmlContType += "<CourtCaseNo>" + dtt.Rows[i]["CourtCaseNo"].ToString() + "</CourtCaseNo>";
                        XmlContType += "<DateFiling>" + dtt.Rows[i]["DateFiling"].ToString() + "</DateFiling>";
                        XmlContType += "</TransferCourtNameDtl>";
                        count++;
                    }
                }

                if (ViewState["SelectedRecords"] != null)
                {
                    var count = 1;
                    for (int i = 0; i < dtt.Rows.Count; i++)
                    {
                        XmlContType += "<TransferCourtNameBranchDtl>";
                        XmlContType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";

                        XmlContType += "<JurisdictionCode>" + dtt.Rows[i]["JurisdictionCode"].ToString() + "</JurisdictionCode>";
                        XmlContType += "<JurisdictionName>" + dtt.Rows[i]["JurisdictionName"].ToString().Replace("&", "&amp;") + "</JurisdictionName>";
                        XmlContType += "</TransferCourtNameBranchDtl>";
                        count++;
                    }
                    XmlContType += "</TransferCourtName>";
                }


                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    obj1.nature_proc = ddlNatureProceeding.SelectedItem.ToString();
                    obj1.FromCourtNmSeq = ddlCourtName.SelectedValue;
                    obj1.FromCourtName = ddlCourtName.SelectedItem.Text;
                    obj1.ToCourtNmSeq = ddlTrnsfrCourtNm.SelectedValue;
                    obj1.ToCourtName = ddlTrnsfrCourtNm.SelectedItem.Text;
                    obj1.ContractNo = dtt.Rows[i]["ContractNo"].ToString();
                    obj1.SysCaseNo = dtt.Rows[i]["SysCaseNo"].ToString();
                    obj1.code = "M";
                    validContract = obj.GetValidContracts(obj1, ref Err);
                    if (validContract != null)
                    {
                        ViewState["excepReport"] = validContract;
                    }

                    if (validContract != null)
                    {
                        DataRow dr = validContract1.NewRow();
                        if (validContract.Rows.Count > 0)
                        {
                            dr["ContractNo"] = validContract.Rows[0]["ContractNo"].ToString();
                            dr["SysCaseNo"] = validContract.Rows[0]["SysCaseNo"].ToString();
                            dr["ProceedingName"] = validContract.Rows[0]["ProceedingName"].ToString();
                            dr["FromCourtNmSeq"] = validContract.Rows[0]["FromCourtNmSeq"].ToString();
                            dr["ToCourtNmSeq"] = validContract.Rows[0]["ToCourtNmSeq"].ToString();
                            dr["Remark"] = validContract.Rows[0]["Remark"].ToString();
                            validContract1.Rows.Add(dr);
                        }
                    }
                }
                if (validContract != null && validContract.Rows.Count > 0)
                {
                    gridcmn.Visible = false;
                    otherpart.Visible = false;
                    trAdv2.Visible = false;
                    transferdate.Visible = false;
                    mode.Visible = false;
                    rdbDateSelection.Visible = false;
                    expToEx.Visible = false;
                    expReport.Visible = true;
                    HdnGrid.Visible = false;
                    expReport.DataSource = validContract1;
                    expReport.DataBind();
                    ViewState["excepReport"] = validContract1;
                    lblMsg.Text = "Invalid Contracts";
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    ds = obj.InsertTransferCourtName(objTransCont, ref Err, XmlContType);
                    if (ds.Tables.Count > 0)
                    {
                        String msg = ds.Tables[0].Rows[0][2].ToString();
                        lblMsg.Text = msg;
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Green;
                        AfterClearData();
                    }
                }
            }
            else
            {
                string fileName = "AKSH_TRANS_CRTNM_" + DateTime.Now.ToString("ddMMyyyyhhss");
                string fileLocation = ConfigurationManager.AppSettings["ExcelUploadPath1"].ToString();
                gblFileName = hdn_filename.Text;

                int lastIndex = gblFileName.LastIndexOf('.');
                gblFileType = gblFileName.Substring(lastIndex + 1);

                if (!Directory.Exists(fileLocation))
                    Directory.CreateDirectory(fileLocation);

                fileLocation = fileLocation + "\\" + gblFileName;

                Session["LotExcelName"] = gblFileName + gblFileType;

                using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                {
                    uploadContractTR.SaveAs(fileLocation);
                }
                //uploadContractTR.SaveAs(fileLocation);

                objTransCont.LotFileName1 = gblFileName + gblFileType;
                objTransCont.LotFileFullPath1 = fileLocation;

                //String fileLocation1 = @"F:\WorkingDrive\100003862\ExcelUploadTRANSFER_LOT_UPLOAD\TransferCourtName_Template_01.xlsx";
                FileInfo existingFile = new FileInfo(fileLocation);
                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    //get the first worksheet in the workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                    int colCount = worksheet.Dimension.End.Column;  //get Column Count
                    int rowCount = worksheet.Dimension.End.Row;     //get row count
                    String[] colNames = { "CompanyName", "DateFiling", "PreceedingSeq", "ProceedingName", "CaseDescriptionSeq", "CaseDescriptName", "JurisdictionCode", "JurisdictionName", "CourtTypeSeq", "CourtTypeName", "CourtNameSeq", "CourtName", "ContractNo", "CourtCaseNo", "SysCaseNo" };
                    if (colCount < 15 || colCount > 15)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Number of Columns does not match";
                    }
                    bool isValidCol = true;
                    String ColName = String.Empty;
                    for (int i = 0; i < 9; i++)
                    {
                        if (colNames[i].Equals(worksheet.Cells[1, i + 1].Value.ToString().Trim()))
                        {
                            continue;
                        }
                        else
                        {
                            isValidCol = false;
                            ColName = worksheet.Cells[1, i + 1].Value.ToString().Trim();
                            break;
                        }
                    }

                    if (isValidCol)
                    {
                        dtxml.Columns.Add("CompanyName", typeof(String));
                        dtxml.Columns.Add("DateFiling", typeof(String));
                        dtxml.Columns.Add("ProceedingSeq", typeof(String));
                        dtxml.Columns.Add("ProceedingName", typeof(String));
                        dtxml.Columns.Add("CaseDescriptionName", typeof(String));
                        dtxml.Columns.Add("JurisdictionCode", typeof(String));
                        dtxml.Columns.Add("JurisdictionName", typeof(String));
                        dtxml.Columns.Add("CourtTypeSeq", typeof(String));
                        dtxml.Columns.Add("CourtTypeName", typeof(String));
                        dtxml.Columns.Add("CourtNameSeq", typeof(String));
                        dtxml.Columns.Add("CourtName", typeof(String));
                        dtxml.Columns.Add("ContractNo", typeof(String));
                        dtxml.Columns.Add("CourtCaseNo", typeof(String));
                        dtxml.Columns.Add("SysCaseNo", typeof(String));

                        for (int row = 2; row < rowCount; row++)
                        {
                            DataRow dr = dtxml.NewRow();
                            for (int col = 1; col < colCount; col++)
                            {
                                dr[col - 1] = worksheet.Cells[row, col].Value.ToString().Trim();
                            }
                            dtxml.Rows.Add(dr);
                        }
                        var count = 1;
                        for (int i = 0; i < dtxml.Rows.Count; i++)
                        {
                            XmlContType += "<TransferCourtNameDtl>";
                            XmlContType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                            XmlContType += "<TransfromFrom>" + objTransCont.TransformFrom.Split('(')[0].Replace("&", "&amp;") + "</TransfromFrom>";
                            XmlContType += "<TransfromTo>" + objTransCont.TransformTo.Split('(')[0].Replace("&", "&amp;") + "</TransfromTo>";
                            XmlContType += "<TransfromFromSeq>" + objTransCont.FromCourtNmSeq + "</TransfromFromSeq>";
                            XmlContType += "<TransfromToSeq>" + objTransCont.ToCourtNmSeq + "</TransfromToSeq>";
                            XmlContType += "<ProceedingName>" + objTransCont.nature_proc + "</ProceedingName>";
                            XmlContType += "<ProceedingSeq>" + objTransCont.nature_proc_seq + "</ProceedingSeq>";
                            XmlContType += "<TransferDate>" + objTransCont.TransferDate + "</TransferDate>";
                            XmlContType += "<contrans_dtl_State>" + "REQ" + "</contrans_dtl_State>";
                            XmlContType += "<contrans_dtl_Status>" + "PEN" + "</contrans_dtl_Status>";
                            XmlContType += "<CaseDescription>" + objTransCont.CaseDescription + "</CaseDescription>";
                            XmlContType += "<JurisdicationCode>" + objTransCont.JurisdicationCode + "</JurisdicationCode>";
                            XmlContType += "<CourtType>" + objTransCont.CourtType + "</CourtType>";
                            XmlContType += "<CompanyName>" + dtxml.Rows[i]["CompanyName"].ToString() + "</CompanyName>";
                            XmlContType += "<ContractNo>" + dtxml.Rows[i]["ContractNo"].ToString() + "</ContractNo>";
                            XmlContType += "<SysCaseNo>" + dtxml.Rows[i]["SysCaseNo"].ToString() + "</SysCaseNo>";
                            XmlContType += "<CourtCaseNo>" + dtxml.Rows[i]["CourtCaseNo"].ToString() + "</CourtCaseNo>";
                            XmlContType += "<DateFiling>" + dtxml.Rows[i]["DateFiling"].ToString() + "</DateFiling>";
                            XmlContType += "</TransferCourtNameDtl>";

                            count++;
                        }

                        XmlContType += "</TransferCourtName>";

                        if (ViewState["SelectedRecords"] != null)
                        {
                            var count1 = 1;
                            for (int i = 0; i < dtxml.Rows.Count; i++)
                            {
                                XmlBranType += "<TransferCourtNameBranchDtl>";
                                XmlBranType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";

                                XmlBranType += "<JurisdictionCode>" + dtxml.Rows[i]["JurisdictionCode"].ToString() + "</JurisdictionCode>";
                                XmlBranType += "<JurisdictionName>" + dtxml.Rows[i]["JurisdictionName"].ToString().Replace("&", "&amp;") + "</JurisdictionName>";
                                XmlBranType += "</TransferCourtNameBranchDtl>";
                                count1++;
                            }
                            XmlBranType += "</root>";
                        }
                        for (int i = 0; i < dtxml.Rows.Count; i++)
                        {
                            obj1.nature_proc = ddlNatureProceeding.SelectedItem.ToString();
                            obj1.FromCourtNmSeq = ddlCourtName.SelectedValue;
                            obj1.ToCourtNmSeq = ddlTrnsfrCourtNm.SelectedValue;
                            obj1.ContractNo = dtxml.Rows[i]["ContractNo"].ToString();
                            obj1.SysCaseNo = dtxml.Rows[i]["SysCaseNo"].ToString();
                            obj1.code = "B";
                            obj1.TransferDate = objTransCont.TransferDate;
                            validContract = obj.GetValidContracts(obj1, ref Err);

                            DataRow dr = validContract1.NewRow();
                            if (validContract != null)
                            {
                                if (validContract.Rows.Count > 0)
                                {
                                    dr["ContractNo"] = validContract.Rows[0]["ContractNo"].ToString();
                                    dr["SysCaseNo"] = validContract.Rows[0]["SysCaseNo"].ToString();
                                    dr["ProceedingName"] = validContract.Rows[0]["ProceedingName"].ToString();
                                    dr["FromCourtNmSeq"] = validContract.Rows[0]["FromCourtNmSeq"].ToString();
                                    dr["ToCourtNmSeq"] = validContract.Rows[0]["ToCourtNmSeq"].ToString();
                                    dr["Remark"] = validContract.Rows[0]["Remark"].ToString();
                                    validContract1.Rows.Add(dr);
                                }
                            }
                        }
                        if (validContract != null && validContract.Rows.Count > 0)
                        {
                            gridcmn.Visible = false;
                            otherpart.Visible = false;
                            trAdv2.Visible = false;
                            transferdate.Visible = false;
                            mode.Visible = false;
                            rdbDateSelection.Visible = false;
                            expToEx.Visible = false;
                            expReport.Visible = true;
                            HdnGrid.Visible = false;
                            FileGridView.Visible = false;
                            expReport.DataSource = validContract1;
                            expReport.DataBind();
                            ViewState["excepReport"] = validContract1;
                            lblMsg.Text = "Invalid Contracts";
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            ds = obj.InsertTransferCourtName(objTransCont, ref Err, XmlContType);

                            if (ds.Tables.Count > 0)
                            {
                                String msg = ds.Tables[0].Rows[0][2].ToString();
                                lblMsg.Text = msg;
                                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Green;
                                AfterClearData();
                            }
                        }
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Column name " + ColName + "does not match with template Column name";
                    }

                }
            }

        }

        protected void Actionbtn_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                TransferCourtNameBAL obj = new TransferCourtNameBAL();
                String XmlContType = String.Empty;
                String XmlBranType = String.Empty;
                String Xml = "<TransferCourtName>";
                TransferCourtNameBO objTransCont = new TransferCourtNameBO();
                objTransCont.CreatedBy = ((UserLogin)Session["objUserLogin"]).EntityID;
                objTransCont.CreatedByUName = ((UserLogin)Session["objUserLogin"]).EntityName;
                objTransCont.CreatedID = ((UserLogin)Session["objUserLogin"]).EntityID;
                objTransCont.CreatedIP = ((UserLogin)Session["objUserLogin"]).LoginIP;
                objTransCont.CreatedType = ((UserLogin)Session["objUserLogin"]).EntityType;
                objTransCont.FormCode = ((UserLogin)Session["objUserLogin"]).FormIDCode;
                objTransCont.SessionID = Convert.ToInt32(((UserLogin)Session["objUserLogin"]).SessionID);
                objTransCont.TransformFrom = fromCrnNmtxt.Text;
                objTransCont.TransformTo = toCrtNmtxt.Text;
                string[] sDate = transDate.Text.Split('/');
                String day, month;
                if (Int32.Parse(sDate[1]) <= 9)
                {
                    day = "0" + sDate[1];
                }
                else
                {
                    day = sDate[1];
                }

                if (Int32.Parse(sDate[0]) <= 9)
                {
                    month = "0" + sDate[0];
                }
                else
                {
                    month = sDate[0];
                }
                string sDateTime = day + '/' + month + '/' + sDate[2];
                objTransCont.TransferDate = DateTime.ParseExact(sDateTime.ToString().Split(' ')[0], "dd/MM/yyyy", null);
                Label lblMsg = ((Label)this.Master.FindControl("lblErrormsg"));
                objTransCont.FromCourtNmSeq = fromCrtNmtxtCode .Value;
                objTransCont.ToCourtNmSeq = toCrtNmtxtCode.Value;
                objTransCont.Status = ddlStatus.SelectedItem.Text;
                objTransCont.HdrSeq = Convert.ToString(Request.QueryString["SeqCode"]);
                objTransCont.nature_proc = natureproctxt.Value;
                objTransCont.Remark = txtRemark.Text;
                var count = 1;

                for (int i = 0; i < dfinal.Rows.Count; i++)
                {
                    XmlContType += "<TransferCourtNameDtl>";
                    XmlContType += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    XmlContType += "<TransfromFrom>" + objTransCont.TransformFrom.Split('(')[0].Replace("&", "&amp;") + "</TransfromFrom>";
                    XmlContType += "<TransfromTo>" + objTransCont.TransformTo.Split('(')[0].Replace("&", "&amp;") + "</TransfromTo>";
                    XmlContType += "<TransfromFromSeq>" + objTransCont.FromCourtNmSeq + "</TransfromFromSeq>";
                    XmlContType += "<TransfromToSeq>" + objTransCont.ToCourtNmSeq + "</TransfromToSeq>";
                    XmlContType += "<ProceedingName>" + objTransCont.nature_proc + "</ProceedingName>";
                    XmlContType += "<ProceedingSeq>" + objTransCont.nature_proc_seq + "</ProceedingSeq>";
                    XmlContType += "<TransferDate>" + objTransCont.TransferDate + "</TransferDate>";
                    XmlContType += "<contrans_dtl_State>" + "REQ" + "</contrans_dtl_State>";
                    XmlContType += "<contrans_dtl_Status>" + "PEN" + "</contrans_dtl_Status>";
                    XmlContType += "<CaseDescription>" + objTransCont.CaseDescription + "</CaseDescription>";
                    XmlContType += "<JurisdicationCode>" + objTransCont.JurisdicationCode + "</JurisdicationCode>";
                    XmlContType += "<CourtType>" + objTransCont.CourtType + "</CourtType>";
                    XmlContType += "<CompanyName>" + dfinal.Rows[i]["f_companyName"].ToString() + "</CompanyName>";
                    XmlContType += "<ContractNo>" + dfinal.Rows[i]["f_contractno"].ToString() + "</ContractNo>";
                    XmlContType += "<SysCaseNo>" + dfinal.Rows[i]["f_syscaseno"].ToString() + "</SysCaseNo>";
                    XmlContType += "<CourtCaseNo>" + dfinal.Rows[i]["f_courtcaseno"].ToString() + "</CourtCaseNo>";
                    XmlContType += "<DateFiling>" + dfinal.Rows[i]["f_datefiling"].ToString() + "</DateFiling>";
                    XmlContType += "</TransferCourtNameDtl>";
                    //Xml += "<TransferCourtNameDtl>";
                    //Xml += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    //Xml += "<ProceedingName>" + objTransCont.nature_proc.Replace("&", "&amp;") + "</ProceedingName>";
                    //Xml += "<TransferDate>" + objTransCont.TransferDate + "</TransferDate>";
                    //Xml += "<CourtTypeName>" + dfinal.Rows[i]["f_CourtTypeName"].ToString().Replace("&", "&amp;") + "</CourtTypeName>";
                    //Xml += "<ContractNo>" + dfinal.Rows[i]["f_contractno"].ToString() + "</ContractNo>";
                    //Xml += "<SysCaseNo>" + dfinal.Rows[i]["f_syscaseno"].ToString() + "</SysCaseNo>";
                    //Xml += "<CourtCaseNo>" + dfinal.Rows[i]["f_courtcaseno"].ToString() + "</CourtCaseNo>";
                    //Xml += "<DateFiling>" + dfinal.Rows[i]["f_datefiling"].ToString() + "</DateFiling>";
                    //Xml += "</TransferCourtNameDtl>";
                    //count++;
                }


                var count1 = 1;

                for (int i = 0; i < dfinal.Rows.Count; i++)
                {
                    Xml += "<TransferCourtNameBranchDtl>";
                    Xml += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    Xml += "<JurisdictionCode>" + dfinal.Rows[i]["f_JuridictionSeq"].ToString() + "</JurisdictionCode>";
                    //Xml += "<JurisdictionName>" + dfinal.Rows[i]["f_JD_Name"].ToString().Replace("&", "&amp;") + "</JurisdictionName>";
                    Xml += "</TransferCourtNameBranchDtl>";
                    count1++;
                }
                Xml += "</TransferCourtName>";
                String Err = String.Empty;
                int ds = obj.InsertTransferCourtNameStatus(objTransCont, ref Err, Xml);
                if (ds > 0)
                {
                    //string PageName = HttpContext.Current.Session["PageName"].ToString();

                    //if (Debugger.IsAttached)
                    //    PageName = PageName.Replace("/AkshPatal/", "/");
                    String msg = "Status Updated Successfully for Transfer Court Name Request " + Convert.ToString(Request.QueryString["SeqCode"]);
                    lblMsg.Text = msg;
                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Green;

                    Response.Redirect("TransferCourtNameApproval.aspx?msg=" + msg);
                    //Response.Redirect(PageName + "?msg=" + msg);
                }
            }
        }


        protected bool validate()
        {
            Label lblMsg = ((Label)this.Master.FindControl("lblErrormsg"));
            if (ddlStatus.SelectedIndex.ToString() == "0")
            {
                lblMsg.Text = "Please select a status type";
                return false;
            }
            else if (txtRemark.Text == "")
            {
                lblMsg.Text = "Please Enter Remark";
                return false;
            }
            else
            {
                return true;
            }
        }

        protected void btnNo_Click1(object sender, EventArgs e)
        {
            pnlpopup.Attributes.Add("css", "display:none");
            DataTable dt = (DataTable)ViewState["datatable"];
            grdEmp.DataSource = dt;
            grdEmp.DataBind();
            RePopulateValues();
        }

        //protected void expReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //   

        //}


    }
}
