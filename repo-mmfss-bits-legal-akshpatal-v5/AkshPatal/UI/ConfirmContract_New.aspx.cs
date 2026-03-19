using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Xml.Linq;
using System.Collections.Generic;
using AkshPatal.MFEKA_SEQ_Service;

public partial class ConfirmContract : System.Web.UI.Page
{
    
    UserLoginBal UBAL = new UserLoginBal();
    UserLoginBO objuserlogin = new UserLoginBO();
    ConfirmContractBO_New ObjBO = null;
    ConfirmContractBAL_New ObjBAl = null;
    Label lblError = new Label();
    private DataTable contractdt = null;
    MFEKA_SEQ_ServiceSoapClient SQN = new MFEKA_SEQ_ServiceSoapClient();
    string Err = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ((UserControl)Page.Master.FindControl("ucButton1")).Visible = false;
            UpdateMessage(string.Empty, Color.White);
            if (!IsPostBack)
            {
                //below line is to prevent duplicate entry on page load - Step.1
                Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                //end Step.1
                trBranch.Visible = false;
                BindDDLyyymm();
                BindALLContractSummary();
                TabContainer1.ActiveTabIndex = 0;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    //below line is to prevent duplicate entry on page load - Step.4
    void Page_PreRender(object obj, EventArgs e)
    {
        try
        {
            ViewState["update"] = Session["update"];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }


    #region Events
    protected void btn_GetDetails_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidateFields("Get"))
            {
                BindContractSummary();
                Action("GetSummary");
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidateFields("Approve"))
            {
                DataTable dt = ConfirmedDt();
                if (dt.Rows.Count > 0)
                {
                    ObjBAl = new ConfirmContractBAL_New();
                    string kXML = ObjBAl.GetContractForUploadXML(dt);
                    int status = ObjBAl.UpdateConfirmContractXML(kXML.ToString(), ref Err);
                    if (status != 0)
                    {
                        sendMail(dt);
                        Action("Confirmed");
                        UpdateMessage("Contract Confirmed Successfully..!!", Color.Blue);
                    }
                }
                else
                {

                    UpdateMessage("Please select contract from the list.", Color.Red);
                }
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            BindALLContractSummary();
            //Action("reset");
        }

    }
    protected void lnkContractNo_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            Label PendingCnt = (Label)clickedRow.FindControl("lblPendingCount");
            if (Convert.ToInt32(PendingCnt.Text) != 0)
            {
                Label lblID = (Label)clickedRow.FindControl("lblBranch");
                Label lblNoticeType = (Label)clickedRow.FindControl("lblNoticeType");
                LinkButton lnkRefNo = (LinkButton)clickedRow.FindControl("lnkRefNo");
                BindContractDtl(lblNoticeType.Text, lblID.Text.Trim(), lnkRefNo.Text.Trim());
            }
            else
            {
                UpdateMessage("Already confirmed", Color.Blue);
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void chkHead1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < gvContractDtl.Rows.Count; i++)
            {
                if (((CheckBox)gvContractDtl.HeaderRow.FindControl("chkHead")).Checked)
                {
                    ((CheckBox)gvContractDtl.Rows[i].FindControl("chk1")).Checked = true;
                }
                else
                {
                    ((CheckBox)gvContractDtl.Rows[i].FindControl("chk1")).Checked = false;
                }
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlBranch.SelectedIndex != 0)
            {
                BindDropDownRefNo();
            }
            else
            {
                ddlRefNo.ClearSelection();

            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    #endregion Events

    #region functions
    private void Bind_ddlMMMMYY()
    {
        try
        {
            ObjBAl = new ConfirmContractBAL_New();
            ObjBO = new ConfirmContractBO_New();
            DataTable dtType = ObjBAl.GetBranchForConfirm(ddlYYYYMM.SelectedValue);
            if (dtType.Rows.Count > 0)
            {
                ddlYYYYMM.DataSource = dtType;
                ddlYYYYMM.DataTextField = "";
                ddlYYYYMM.DataValueField = "";
                ddlYYYYMM.DataBind();
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    private void Action(string action)
    {
        try
        {
            switch (action)
            {
                case "reset":
                    ddlBranch.ClearSelection();
                    ddlRefNo.ClearSelection();
                    gvContractDtl.DataSource = null;
                    gvContractDtl.DataBind();
                    TabContainer1.ActiveTabIndex = 0;
                    break;
                case "GetSummary":
                    gvContractDtl.DataSource = null;
                    gvContractDtl.DataBind();
                    TabContainer1.ActiveTabIndex = 0;
                    break;
                case "IsRefDetails":
                    tblRefDtls.Visible = true;
                    TabContainer1.ActiveTabIndex = 1;
                    break;
                case "NotRefDetails":
                    tblRefDtls.Visible = false;
                    TabContainer1.ActiveTabIndex = 1;
                    break;
                case "Confirmed":
                    tblRefDtls.Visible = false;
                    lblRefNo.Text = "";
                    lblReqBy.Text = "";
                    gvContractDtl.DataSource = null;
                    gvContractDtl.DataBind();
                    TabContainer1.ActiveTabIndex = 0;
                    txtRemark.Text = "";
                    ddlApprove.SelectedIndex = 0;
                    break;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void BindALLContractSummary()
    {
        try
        {
            ObjBAl = new ConfirmContractBAL_New();
            ObjBO = new ConfirmContractBO_New();
            DataTable dtType = ObjBAl.GetContractDetails(ConstBO.GetAll,"","","","");
            if (dtType.Rows.Count > 0)
            {
                gvContractSummary.DataSource = dtType;
                gvContractSummary.DataBind();
            }
            else
            {
                gvContractSummary.DataSource = null;
                gvContractSummary.DataBind();
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void BindContractSummary()
    {
        try
        {

           
            ObjBAl = new ConfirmContractBAL_New();
            ObjBO = new  ConfirmContractBO_New();
            string branch = ddlBranch.SelectedValue.Trim();
            string YYYYMM = ddlYYYYMM.SelectedItem.Text;
            string refNo = ddlRefNo.SelectedValue.Trim() == "---Select an option---" ? string.Empty : ddlRefNo.SelectedValue.Trim();
            DataTable dtType = ObjBAl.GetContractDetails(ConstBO.GetSummary, YYYYMM, branch, "Recall", refNo);
            if (dtType.Rows.Count > 0)
            {
                gvContractSummary.DataSource = dtType;
                gvContractSummary.DataBind();
            }
            else
            {
                UpdateMessage("Record Not Found", Color.Blue);
            }

        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void BindContractDtl(string type, string branch, string refNo)
    {
        try
        {
            ObjBAl = new ConfirmContractBAL_New();
            ObjBO = new ConfirmContractBO_New();
            DataTable dtType = ObjBAl.GetContractDetails(ConstBO.GetDetails,"", branch, "Recall", refNo);
            if (dtType.Rows.Count > 0)
            {
                lblRefNo.Text = dtType.Rows[0]["f_Reference_No"].ToString();
                lblReqBy.Text = dtType.Rows[0]["CreatedByUName"].ToString();
                gvContractDtl.DataSource = dtType;
                gvContractDtl.DataBind();
                Action("IsRefDetails");
            }
            else
            {
                lblRefNo.Text = "";
                lblReqBy.Text = "";
                gvContractDtl.DataSource = null;
                gvContractDtl.DataBind();
                Action("NotRefDetails");
                UpdateMessage("Record Not Found", Color.Blue);
            }

        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void BindDDLBranch()
    {
        try
        {
            ObjBAl = new ConfirmContractBAL_New();
            ObjBO = new ConfirmContractBO_New();
            DataTable dtType = ObjBAl.GetBranchForConfirm(ddlYYYYMM.SelectedValue);
            if (dtType.Rows.Count > 0)
            {
                ddlBranch.DataSource = dtType;
                ddlBranch.DataTextField = "Branch";
                ddlBranch.DataValueField = "Branch";
                ddlBranch.DataBind();
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void BindDDLyyymm()
    {
        try
        {
            ObjBAl = new ConfirmContractBAL_New();
            DataTable dtyyyymm = ObjBAl.GetYYYYMM();
            if (dtyyyymm.Rows.Count > 0)
            {
                ddlYYYYMM.DataSource = dtyyyymm;
                ddlYYYYMM.DataTextField = "f_YYYYMM";
                ddlYYYYMM.DataValueField = "f_YYYYMM";
                ddlYYYYMM.DataBind();
            }
            else
            {
                ddlYYYYMM.DataSource = null;
                ddlYYYYMM.DataBind();
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void BindDropDownRefNo()
    {
        string Err = String.Empty;
        ObjBAl = new ConfirmContractBAL_New();
        ObjBO = new ConfirmContractBO_New();
        try
        {
            DataTable dtType = ObjBAl.GetRefNoForConfirm( ddlYYYYMM.SelectedItem.Text.Trim(), ref Err);
            if (dtType.Rows.Count > 0)
            {
                ddlRefNo.Items.Clear();
                ddlRefNo.DataSource = dtType;
                ddlRefNo.DataTextField = "f_Reference_No";
                ddlRefNo.DataValueField = "f_Reference_No";
                ddlRefNo.DataBind();
                ddlRefNo.Items.Insert(0, "Select");
            }
            else
            {
                ddlRefNo.DataSource = null;
                ddlRefNo.DataBind();
                ddlRefNo.Items.Clear();
                ddlRefNo.Items.Insert(0, "Select");
                UpdateMessage("Reference Number Not Found For Selected Branch.", Color.Red);
            }
        }
        catch (Exception ex)
        {
            UpdateMessage(ex.Message.ToString(), Color.Red);

            ExceptionLog.LogException(ex, ex.Source);
        }
    }

    private bool ValidateFields(string Case)
    {
        try
        {
            bool flag = true;
            switch (Case)
            {
                case "Get":
                    //if (ddlBranch.SelectedIndex == 0)
                    //{
                    //    UpdateMessage("Please Select Branch", Color.Blue);
                    //     flag = false;
                    //}
                    if (ddlYYYYMM.SelectedIndex == 0)
                    {
                        UpdateMessage("Please Select YYYYMM", Color.Blue);
                        flag = false;
                    }
                    break;
                case "Approve":
                    if (ddlApprove.SelectedIndex == 0)
                    {
                        UpdateMessage("Please Select Approval Status", Color.Blue);
                        flag = false;
                    }
                    break;
            }
            return flag;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return false;

        }
    }
    private DataTable ConfirmedDt()
    {
        try
        {
            objuserlogin = new UserLoginBO();
            objuserlogin = (UserLoginBO)Session["UserLogin"];
            string ConfirmedBy = objuserlogin.EntityID;
            contractdt = new DataTable();
            contractdt.Columns.Add("f_ContractCd", typeof(string));
            contractdt.Columns.Add("F_REFERENCE_NO", typeof(string));
            contractdt.Columns.Add("BRANCH", typeof(string));
            contractdt.Columns.Add("ConfirmedBy", typeof(string));
            contractdt.Columns.Add("CreatedDate", typeof(string));
            contractdt.Columns.Add("ApprovalStatus", typeof(string));
            contractdt.Columns.Add("ApprovalRemark", typeof(string));
            contractdt.Columns.Add("CreatedBy", typeof(string));
            for (int i = 0; i < gvContractDtl.Rows.Count; i++)
            {
                if (((CheckBox)gvContractDtl.Rows[i].FindControl("chk1")).Checked)
                {
                    DataRow dtRow;
                    dtRow = contractdt.NewRow();
                    dtRow["f_ContractCd"] = ((Label)gvContractDtl.Rows[i].FindControl("lblContractNo")).Text;
                    dtRow["F_REFERENCE_NO"] = ((Label)gvContractDtl.Rows[i].FindControl("lblRefNo")).Text;
                    dtRow["BRANCH"] = ((Label)gvContractDtl.Rows[i].FindControl("lblBranchName")).Text;
                    dtRow["ConfirmedBy"] = ConfirmedBy;
                    dtRow["CreatedDate"] = ((Label)gvContractDtl.Rows[i].FindControl("lblCreatedDate")).Text;
                    dtRow["ApprovalStatus"] = ddlApprove.SelectedValue;
                    dtRow["ApprovalRemark"] = txtRemark.Text;
                    dtRow["CreatedBy"] = ((Label)gvContractDtl.Rows[i].FindControl("lblCreatedBy")).Text;
                    contractdt.Rows.Add(dtRow);
                }
            }
            contractdt.AcceptChanges();
            return contractdt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }
    private void UpdateMessage(string msg, Color col)
    {
        try
        {
            lblAppMsg.Text = msg;
            lblAppMsg.ForeColor = col;


            //((Label)this.Master.FindControl("lblErrormsg")).ForeColor = col;
            //((Label)this.Master.FindControl("lblErrormsg")).Text = msg;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }

   

    private void sendMail(DataTable dt)
    {
        try
        {
            objuserlogin = new UserLoginBO();
            objuserlogin = (UserLoginBO)Session["UserLogin"];
            string RefNo = dt.Rows[0]["F_REFERENCE_NO"].ToString();
            string branch = dt.Rows[0]["BRANCH"].ToString();
            string CreatedDate = dt.Rows[0]["CreatedDate"].ToString();
            string ApprovalStatus = ddlApprove.SelectedValue == "A" ? "approved " : "rejected";
            string CreatedBy = dt.Rows[0]["CreatedBy"].ToString();
            ObjBAl = new ConfirmContractBAL_New();
            List<string> MailIds = new List<string>();
            MailIds = CLS_Common.GetMailIdsForConfirm(objuserlogin.EntityID, CreatedBy);
            foreach (string mailid in MailIds)
            {
                ObjBAl.Mailcontaint(mailid, RefNo, branch, CreatedDate, dt.Rows.Count.ToString(), objuserlogin.EntityID, objuserlogin.EntityName, ApprovalStatus);
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    #endregion functions


 protected void ddlYYYYMM_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //BindDDLBranch();
            BindDropDownRefNo();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
}