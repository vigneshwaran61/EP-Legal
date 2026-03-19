using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Collections.Generic;
using AkshPatal.MFEKA_SEQ_Service;
using BusinessObject;
using System.Text.RegularExpressions;

public partial class UI_ValidNoticeRequest : System.Web.UI.Page
{
    ValidNoticeRequestBO objBO = null;
    ValidNoticeRequestBAL objBAL = null;
    UserLoginBal UBAL = new UserLoginBal();
    UserLoginBO objuserlogin = new UserLoginBO();
    string Err = string.Empty;
    string age = string.Empty;
    private string contractno = string.Empty;
    MFEKA_SEQ_ServiceSoapClient SQN = new MFEKA_SEQ_ServiceSoapClient();
    private DataTable _VsVirtualTbl1;
    private DataTable _VsVirtualTbl2;
    DynamicFilterBO ddlObjBo;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ((UserControl)Page.Master.FindControl("ucButton1")).Visible = false;
            MessageUpdate(Color.White, "");
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.btnInvalidDownload);
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.BtnValidDownload);
            if (!IsPostBack)
            {
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];
                Session["UserId"] = objuserlogin.EntityID;// for Dynamic ddl menu
                RdoAction();
                Action(ConstBO.ResetFields);

            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }

    #region Click Event
    protected void btnGetDetails_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidateFields())
            {
                DataSet Dscontract = GetContractData();
                if (Dscontract != null)
                {
                    if (Dscontract.Tables[1].Rows.Count > 0 && Dscontract.Tables[1] != null)
                    {
                        GV_Invalid.DataSource = Dscontract.Tables[1];
                        GV_Invalid.DataBind();
                        Action(ConstBO.GetInValid);
                    }
                    else
                    {
                        GV_Invalid.DataSource = null;
                        GV_Invalid.DataBind();
                        Action(ConstBO.InValidDataNotFound);
                    }
                    if (Dscontract.Tables[0].Rows.Count > 0 && Dscontract.Tables[0] != null)
                    {
                        gvContractDtl.DataSource = Dscontract.Tables[0];
                        gvContractDtl.DataBind();
                        VsVirtualTbl1 = Dscontract.Tables[0]; //assign result to VsVirtualTbl1
                        Action(ConstBO.GetValid);
                    }
                    else
                    {
                        gvContractDtl.DataSource = null;
                        gvContractDtl.DataBind();
                        Action(ConstBO.ValidDataNotFound);
                    }


                }
                else
                {

                    MessageUpdate(Color.Blue, "Record Not Found.");
                }

            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }


    }
    protected void BtnSelectContract_Click(object sender, EventArgs e)
    {
        try
        {
            bool flagForCheck = false;
            DataTable dt = new DataTable();
            if (VsVirtualTbl2 == null)
            {
                CreateTempTbl();
                dt = VsVirtualTbl2;
            }
            else
            {
                dt = VsVirtualTbl2;
            }

            for (int i = 0; i < gvContractDtl.Rows.Count; i++)
            {
                if (((CheckBox)gvContractDtl.Rows[i].FindControl("chk")).Checked)
                {
                    DataRow dtRow;
                    dtRow = dt.NewRow();
                    Label lbl_ContractNo = (Label)gvContractDtl.Rows[i].FindControl("lblContractNo");
                    Label lbl_HpaDate = (Label)gvContractDtl.Rows[i].FindControl("lblhpa_date");
                    Label lbl_Branch = (Label)gvContractDtl.Rows[i].FindControl("lblBranch");
                    Label lbl_BranchName = (Label)gvContractDtl.Rows[i].FindControl("lblBranchName");
                    Label lbl_StateDes = (Label)gvContractDtl.Rows[i].FindControl("lblStateDes");
                    Label lbl_AGE = (Label)gvContractDtl.Rows[i].FindControl("lblAGE");
                    Label lbl_Pincode = (Label)gvContractDtl.Rows[i].FindControl("lblPinCode");
                    Label lbl_guPincode = (Label)gvContractDtl.Rows[i].FindControl("lblguPinCode");
                    Label lbl_engno = (Label)gvContractDtl.Rows[i].FindControl("lblengno");
                    Label lbl_chsno = (Label)gvContractDtl.Rows[i].FindControl("lblchsno");
                    Label lbl_REGNO = (Label)gvContractDtl.Rows[i].FindControl("lblREGNO");
                    Label lbl_status = (Label)gvContractDtl.Rows[i].FindControl("lblstatus");
                    Label lbl_outstand = (Label)gvContractDtl.Rows[i].FindControl("lbloutstand");
                    Label lbl_Product = (Label)gvContractDtl.Rows[i].FindControl("lblProduct");
                    Label lbl_AssetDesc = (Label)gvContractDtl.Rows[i].FindControl("lblAssetDesc");
                    dtRow["NEW_HPANO"] = lbl_ContractNo.Text;
                    dtRow["hpa_date"] = lbl_HpaDate.Text;
                    dtRow["branch"] = lbl_Branch.Text;
                    dtRow["brndes"] = lbl_BranchName.Text;
                    dtRow["state_des"] = lbl_StateDes.Text;
                    dtRow["AGE"] = lbl_AGE.Text;
                    dtRow["pin_code"] = lbl_Pincode.Text;
                    dtRow["gu_Pincode"] = lbl_guPincode.Text;
                    dtRow["engno"] = lbl_engno.Text;
                    dtRow["chsno"] = lbl_chsno.Text;
                    dtRow["REGNO"] = lbl_REGNO.Text;
                    dtRow["status"] = lbl_status.Text;
                    dtRow["outstand"] = lbl_outstand.Text;
                    dtRow["Product"] = lbl_Product.Text;
                    dtRow["Asset_desc"] = lbl_AssetDesc.Text;
                    dt.Rows.Add(dtRow);
                    flagForCheck = true;
                }

            }
            if (flagForCheck == true)
            {
                dt.AcceptChanges();
                VsVirtualTbl2 = dt;
                BindGv1Virtual();
                Action(ConstBO.SelectContract);
            }
            else
            {
                MessageUpdate(Color.Blue, "Please Select Contracts");
            }
        }
        catch (Exception e1)
        {
            MessageUpdate(Color.Red, e1.Message);

            ExceptionLog.LogException(e1, e1.Source);
        }
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtMain = GetNotSelectedData();
            string searchtext = txtSearch.Text.Trim();
            var dtSearch = (from c in dtMain.AsEnumerable()
                            where c.Field<string>("NEW_HPANO").StartsWith(searchtext)
                            select c);
            DataTable dtfound = dtSearch.Any() ? dtSearch.CopyToDataTable() : dtMain.Clone();
            gvContractDtl.DataSource = dtfound;
            gvContractDtl.DataBind();
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }

    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            objBAL = new ValidNoticeRequestBAL();
            objBO = setPropreties();
            DataTable dt = new DataTable();
            objuserlogin = new UserLoginBO();
            objuserlogin = (UserLoginBO)Session["UserLogin"];
            dt.Columns.Add("CONTRACTNO", typeof(string));

            if (VsVirtualTbl2 != null && VsVirtualTbl2.Rows.Count > 0)
            {
                DataTable DtSelected = VsVirtualTbl2;
                for (int i = 0; i < DtSelected.Rows.Count; i++)
                {
                    DataRow dtRow;
                    dtRow = dt.NewRow();
                    contractno = DtSelected.Rows[i]["NEW_HPANO"].ToString();
                    dtRow["CONTRACTNO"] = contractno;
                    dt.Rows.Add(dtRow);
                }

                string RefNo = "RLGLUC"+  SQN.GET_LGL_CONTRUPLD_SEQ();
                DataColumn dc1 = new DataColumn("REFERENCENO", typeof(string));
                dc1.DefaultValue = RefNo;
                dt.Columns.Add(dc1);

                DataColumn dc2 = new DataColumn("YYYYMM", typeof(string));
                dc2.DefaultValue = objBO.YYYYMM;
                dt.Columns.Add(dc2);

                DataColumn dc3 = new DataColumn("Branch", typeof(string));
                dc3.DefaultValue = objBO.branch;
                dt.Columns.Add(dc3);

                DataColumn dc4 = new DataColumn("NoticeType", typeof(string));
                dc4.DefaultValue = objBO.Type;
                dt.Columns.Add(dc4);

                DataColumn dc5 = new DataColumn("CreatedID", typeof(string));
                dc5.DefaultValue = objuserlogin.EntityID;
                dt.Columns.Add(dc5);

                DataColumn dc6 = new DataColumn("CreatedType", typeof(string));
                dc6.DefaultValue = objuserlogin.EntityType;
                dt.Columns.Add(dc6);

                DataColumn dc7 = new DataColumn("CreatedBy", typeof(string));
                dc7.DefaultValue = objuserlogin.CreatedBy;
                dt.Columns.Add(dc7);

                DataColumn dc8 = new DataColumn("CreatedIP", typeof(string));
                dc8.DefaultValue = objuserlogin.CreatedIp;
                dt.Columns.Add(dc8);

                DataColumn dc9 = new DataColumn("SessionID", typeof(string));
                dc9.DefaultValue = objuserlogin.SessionId;
                dt.Columns.Add(dc9);

                DataColumn dc10 = new DataColumn("FormIDCode", typeof(string));
                dc10.DefaultValue = objuserlogin.FormCode;
                dt.Columns.Add(dc10);

                DataColumn dc11 = new DataColumn("CreatedByUName", typeof(string));
                dc11.DefaultValue = objuserlogin.CreatedByUname;
                dt.Columns.Add(dc11);

                DataColumn dc12 = new DataColumn("f_IsRequest", typeof(string));
                dc12.DefaultValue = "1";
                dt.Columns.Add(dc12);

                dt.AcceptChanges();

                string kXML = objBAL.GetContractForUploadXML(dt);
                int result = objBAL.InsertContractXML(kXML, RefNo, ref Err);

                if (result != 0)
                {
                    MessageUpdate(Color.Blue, "Records Processed Successfully, Reference No: " + RefNo);
                    //sendMail(RefNo, objBO.branch, objuserlogin.CreatedBy, objuserlogin.CreatedByUname, dt.Rows.Count.ToString());
                    Action(ConstBO.ResetFields);
                }
            }

            else
            {
                MessageUpdate(Color.Blue, "Please Select Records");
            }
        }
        catch (Exception e1)
        {
            MessageUpdate(Color.Red, e1.Message);

            ExceptionLog.LogException(e1, e1.Source);
        }
    }
    protected void btnInvalidDownload_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = GetContractData();
            if (ds.Tables[1].Rows.Count > 0 && ds.Tables[1] != null)
            {
                Export2Excel.DataTableToExcel(ds.Tables[1], "INValid", Page.Response, ddlInValidExportType.SelectedValue);
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void BtnValidDownload_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = GetContractData();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0] != null)
            {
                Export2Excel.DataTableToExcel(ds.Tables[0], "Valid", Page.Response, ddlValidExportType.SelectedValue);
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        try
        {
            Action(ConstBO.ResetFields);
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }

    }
    #endregion Click Event

    #region Other Events
    protected void chkHead_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox ChkHead = (CheckBox)gvContractDtl.HeaderRow.FindControl("chkHead");

            if (ChkHead.Checked == true)
            {
                for (int i = 0; i < gvContractDtl.Rows.Count; i++)
                {
                    ((CheckBox)gvContractDtl.Rows[i].FindControl("chk")).Checked = true;
                }
                ChkHead.Checked = true;
            }
            else if (ChkHead.Checked == false)
            {
                ChkHead.Checked = false;
                for (int i = 0; i < gvContractDtl.Rows.Count; i++)
                {
                    ((CheckBox)gvContractDtl.Rows[i].FindControl("chk")).Checked = false;
                }
                gvContractDtl.AllowPaging = true;
            }
        }
        catch (Exception ex)
        {
            MessageUpdate(Color.Red, ex.Message.ToString());

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void gvContractDt2_RowCommand(object sender, GridViewCommandEventArgs e)//remove selected contract 
    {
        try
        {
            int index;
            if (e.CommandName == "Remove")
            {
                index = Convert.ToInt32(e.CommandArgument);
                Label ContactNo = (Label)gvContractDt2.Rows[index].FindControl("lblContractNo");
                DataTable dt = VsVirtualTbl2;
                var Data = (from c in dt.AsEnumerable()
                            where !(ContactNo.Text.ToString())
                                    .Contains(c["NEW_HPANO"].ToString())
                            select c);

                dt = Data.Any() ? Data.CopyToDataTable() : dt.Clone();
                VsVirtualTbl2 = dt;
                BindGv1Virtual();
                BindGv2Virtual();
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void SearchBy(object sender, EventArgs e)
    {
        try
        {
            RdoAction();
            Action(ConstBO.ResetFields);
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    #endregion Other Events

    #region Properties
    private DataTable VsVirtualTbl1 // VsVirtualTbl1 property for All data
    {
        
        get
        {
            _VsVirtualTbl1 = (DataTable)ViewState["VsVirtualTbl1"];
            return _VsVirtualTbl1;
        }
        set
        {
            ViewState["VsVirtualTbl1"] = value;
            _VsVirtualTbl1 = value;
        }

    }
    private DataTable VsVirtualTbl2  //VsVirtualTbl2 property for selected  data
    {
        get
        {
            _VsVirtualTbl2 = (DataTable)ViewState["VsVirtualTbl2"];
            return _VsVirtualTbl2;
        }
        set
        {
            ViewState["VsVirtualTbl2"] = value;
            _VsVirtualTbl2 = value;
        }

    }
    #endregion Properties

    #region Functions

    private ValidNoticeRequestBO setPropreties()
    {
        try
        {
            ddlObjBo = new DynamicFilterBO();
            ddlObjBo = GetDDLControlVals();
            objBO = new ValidNoticeRequestBO();
            objBO.Type = ddltype.SelectedItem.Text.Trim();
            //objBO.RegNo = ddlRegion.SelectedValue.Trim();
            objBO.branch = ddlObjBo.Branch;
            objBO.New_hpano = txtcontract.Text.ToString().Trim();
            objBO.YYYYMM = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MM");
            return objBO;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
            return null;


        }
    }

    private DataTable GetNotSelectedData()
    {
        try
        {
            DataTable dtNotSelected = null;
            if (VsVirtualTbl1.Rows.Count > 0 && VsVirtualTbl2 == null)//if any contract not selected by user
            {
                return dtNotSelected = VsVirtualTbl1;
            }
            else if (VsVirtualTbl1.Rows.Count > 0 && VsVirtualTbl2.Rows.Count > 0)//if contract selected by user
            {
                DataTable DtAll = VsVirtualTbl1;
                DataTable DtSelected = VsVirtualTbl2;

                var Data = (from c in DtAll.AsEnumerable()
                            where !(from o in DtSelected.AsEnumerable()
                                    select o["NEW_HPANO"].ToString())
                                    .Contains(c["NEW_HPANO"].ToString())
                            orderby c["NEW_HPANO"].ToString()
                            select c);

                dtNotSelected = Data.Any() ? Data.CopyToDataTable() : DtAll.Clone();
            }
            return dtNotSelected;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }
    private void Action(string action)
    {
        try
        {
            switch (action)
            {
                case ConstBO.GetValid:
                    tr_valid.Visible = true;
                    TabContainer1.ActiveTabIndex = 0;
                    VsVirtualTbl2 = null;
                    break;
                case ConstBO.GetInValid:
                    tr_Invalid.Visible = true;
                    TabContainer1.ActiveTabIndex = 2;
                    break;
                case ConstBO.SelectContract:
                    TabContainer1.ActiveTabIndex = 1;
                    tr_Selected.Visible = true;
                    BindGv2Virtual();
                    break;
                case ConstBO.SubmitContract:
                    TabContainer1.ActiveTabIndex = -1;
                    VsVirtualTbl1 = null;
                    VsVirtualTbl2 = null;
                    // ddlBranch.ClearSelection();
                    //ddlRegion.ClearSelection();
                    ddltype.ClearSelection();
                    break;
                case ConstBO.ValidDataNotFound:
                    tr_valid.Visible = false;
                    VsVirtualTbl2 = null;
                    VsVirtualTbl1 = null;
                    break;
                case ConstBO.InValidDataNotFound:
                    tr_Invalid.Visible = false;
                    break;
                case ConstBO.ResetFields:
                    VsVirtualTbl1 = null;
                    VsVirtualTbl2 = null;
                    ddltype.SelectedIndex = 0;
                    txtcontract.Text = null;
                    txtSearch.Text = null;
                    // txtInvalidSearch.Text = null;
                    gvContractDtl.DataSource = null;
                    gvContractDtl.DataBind();
                    gvContractDt2.DataSource = null;
                    gvContractDt2.DataBind();
                    GV_Invalid.DataSource = null;
                    GV_Invalid.DataBind();
                    TabContainer1.ActiveTabIndex = -1;
                    ResetDDLFilter();
                    break;
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void RdoAction()
    {
        try
        {
            if (rdoBranchWise.Checked == true)
            {
                trBranchWisr.Visible = true;
                trContractWise.Visible = false;
                hfSearchBy.Value = ConstBO.RdoBranchWise;
            }
            else if (rdoContractWise.Checked == true)
            {
                trBranchWisr.Visible = false;
                trContractWise.Visible = true;
                hfSearchBy.Value = ConstBO.RdoContractWise;
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }

    private bool ValidateFields()
    {
        try
        {
            bool flag = true;
            DropDownList ddlZone = (DropDownList)this.DDLFilter.FindControl("ddlZone");
            DropDownList ddlState = (DropDownList)this.DDLFilter.FindControl("ddlState");
            DropDownList ddlRegion = (DropDownList)this.DDLFilter.FindControl("ddlRegion");
            if (hfSearchBy.Value == "BranchWise")
            {
                //if (ddltype.SelectedIndex == 0)
                //{
                //    MessageUpdate(Color.Blue, "Select Notice Type.");
                //    flag = false;
                //}
                if (ddlZone.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Select Zone");
                    flag = false;
                }
                else if (ddlState.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Select State");
                    flag = false;
                }
                else if (ddlRegion.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Select Region");
                    flag = false;
                }

            }
            else if (hfSearchBy.Value == "ContractWise")
            {
                if (txtcontract.Text == "")
                {
                    MessageUpdate(Color.Blue, "Add Contract No");
                    flag = false;
                }
            }
            return flag;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
            return false;

        }
    }
    private void BindGv1Virtual()// Bind data to Grid1 which is not selected 
    {
        try
        {
            DataTable dt = GetNotSelectedData();
            if (dt==null || dt.Rows.Count < 0)
            {
                gvContractDtl.DataSource = _VsVirtualTbl1;
                gvContractDtl.DataBind();
               
            }
           else
            {
                gvContractDtl.DataSource = dt;
                gvContractDtl.DataBind();
               
            }
        }
        catch (Exception e1)
        {
            MessageUpdate(Color.Blue, e1.Message);

            ExceptionLog.LogException(e1, e1.Source);
        }
    }
    private void BindGv2Virtual()// Bind data to Grid2 which is selected
    {
        try
        {
            if (VsVirtualTbl2 == null || VsVirtualTbl2.Rows.Count <= 0)
            {
                gvContractDt2.DataSource = null;
                gvContractDt2.DataBind();
                tr_Selected.Visible = false;
                TabContainer1.ActiveTabIndex = 0;
            }
            else
            {
                gvContractDt2.DataSource = VsVirtualTbl2;
                gvContractDt2.DataBind();
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void CreateTempTbl()
    {
        try
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("NEW_HPANO", typeof(string));
            dt.Columns.Add("hpa_date", typeof(string));
            dt.Columns.Add("branch", typeof(string));
            dt.Columns.Add("brndes", typeof(string));
            dt.Columns.Add("state_des", typeof(string));
            dt.Columns.Add("AGE", typeof(string));
            dt.Columns.Add("pin_code", typeof(string));
            dt.Columns.Add("gu_Pincode", typeof(string));
            dt.Columns.Add("engno", typeof(string));
            dt.Columns.Add("chsno", typeof(string));
            dt.Columns.Add("REGNO", typeof(string));
            dt.Columns.Add("status", typeof(string));
            dt.Columns.Add("outstand", typeof(string));
            dt.Columns.Add("Product", typeof(string));
            dt.Columns.Add("Asset_desc", typeof(string));
            VsVirtualTbl2 = dt;
        }
        catch (Exception e1)
        {
            MessageUpdate(Color.Red, e1.Message);

            ExceptionLog.LogException(e1, e1.Source);
        }
    }

    private void MessageUpdate(Color objColor, string msg)
    {
        try
        {
            lblAppMsg.Text = msg;
            lblAppMsg.ForeColor = objColor;

            //((Label)this.Master.FindControl("lblErrormsg")).ForeColor = objColor;
            // ((Label)this.Master.FindControl("lblErrormsg")).Text = msg;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void sendMail(string RefNo, string Branch, string CreatedBy, string CreatedByName, string ContractTot)
    {
        try
        {
            objBAL = new ValidNoticeRequestBAL();
            List<string> MailIds = new List<string>();
            MailIds = CLS_Common.GetMailIdsForRequest(objuserlogin.EntityID);
            foreach (string mailid in MailIds)
            {
                objBAL.Mailcontaint(mailid, RefNo, Branch, CreatedBy, CreatedByName, ContractTot);
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }

    private DataSet GetContractData()
    {
        try
        {
            ddlObjBo = new DynamicFilterBO();
            ddlObjBo = GetDDLControlVals();
            objBAL = new ValidNoticeRequestBAL();
            objBO = setPropreties();
            string SearchBy = hfSearchBy.Value;
            DataSet Dscontract = objBAL.Get_valid_Invalid_contract(ddlObjBo, objBO.New_hpano, SearchBy, ref Err);
            return Dscontract;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }
    public DynamicFilterBO GetDDLControlVals()
    {
        try
        {
            ddlObjBo = new DynamicFilterBO();
            DropDownList ddlZone = (DropDownList)this.DDLFilter.FindControl("ddlZone");
            DropDownList ddlState = (DropDownList)this.DDLFilter.FindControl("ddlState");
            DropDownList ddlRegion = (DropDownList)this.DDLFilter.FindControl("ddlRegion");
            DropDownList ddlBranch = (DropDownList)this.DDLFilter.FindControl("ddlBranch");
            if (ddlZone.SelectedIndex > 0)
            {
                ddlObjBo.Zone = string.IsNullOrEmpty(ddlZone.SelectedValue.ToString()) ? "" : ddlZone.SelectedValue.ToString();
                ddlObjBo.ZoneDes = string.IsNullOrEmpty(ddlZone.SelectedItem.Text) ? "" : ddlZone.SelectedItem.Text;
            }
            else
            {
                ddlObjBo.Zone = "";
                ddlObjBo.ZoneDes = "";
            }
            if (ddlState.SelectedIndex > 0)
            {
                ddlObjBo.State = string.IsNullOrEmpty(ddlState.SelectedValue.ToString()) ? "" : ddlState.SelectedValue.ToString();
                ddlObjBo.StateDes = string.IsNullOrEmpty(ddlState.SelectedItem.Text) ? "" : ddlState.SelectedItem.Text;
            }
            else
            {
                ddlObjBo.State = "";
                ddlObjBo.StateDes = "";
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                ddlObjBo.Region = string.IsNullOrEmpty(ddlRegion.SelectedValue.ToString()) ? "" : ddlRegion.SelectedValue.ToString();
                ddlObjBo.RegionDes = string.IsNullOrEmpty(ddlRegion.SelectedItem.Text) ? "" : ddlRegion.SelectedItem.Text;
            }
            else
            {
                ddlObjBo.Region = "";
                ddlObjBo.RegionDes = "";
            }
            if (ddlBranch.SelectedIndex > 0)
            {
                ddlObjBo.Branch = string.IsNullOrEmpty(ddlBranch.SelectedValue.ToString()) ? "" : ddlBranch.SelectedValue.ToString();
                ddlObjBo.BranchDes = string.IsNullOrEmpty(ddlBranch.SelectedItem.Text) ? "" : ddlBranch.SelectedItem.Text;
            }
            else
            {
                ddlObjBo.Branch = "";
                ddlObjBo.BranchDes = "";
            }
            return ddlObjBo;
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    private void ResetDDLFilter()
    {
        try
        {
            DropDownList ddlZone = (DropDownList)this.DDLFilter.FindControl("ddlZone");
            DropDownList ddlState = (DropDownList)this.DDLFilter.FindControl("ddlState");
            DropDownList ddlRegion = (DropDownList)this.DDLFilter.FindControl("ddlRegion");
            DropDownList ddlBranch = (DropDownList)this.DDLFilter.FindControl("ddlBranch");
            ddlZone.ClearSelection();
            ddlState.ClearSelection();
            ddlRegion.ClearSelection();
            ddlBranch.ClearSelection();
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    #endregion Function


}