using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class ConfirmContract : System.Web.UI.Page
    {
        UserLoginBal UBAL = new UserLoginBal();
        UserLoginBO objuserlogin = new UserLoginBO();
        UploadContractDetailBO upload_contract_dtl = null;
        UploadContractDetailBAL upload_contract_dtl_BAL = null;

        Label lblError = new Label();
        MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient SQN = new MFEKA_SEQ_Service.MFEKA_SEQ_ServiceSoapClient();
        //MFEKA_SEQ_Service SQN = new MFEKA_SEQ_Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    //below line is to prevent duplicate entry on page load - Step.1
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                    //end Step.1

                    lblError = (Label)Master.FindControl("lblErrormsg");
                    lblError.Text = "";
                    tr_ValidInvalid.Visible = false;
                    BindDropDown();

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
        //end Step.4
        protected void btn_Upload_Click(object sender, EventArgs e)
        {
            if (hdnConfirm.Value == "1")
            {

                lblError = (Label)Master.FindControl("lblErrormsg");
                lblError.Text = "";

                string Err = string.Empty;
                try
                {
                    //below line is to prevent duplicate entry on page load - Step.2
                    if (Session["update"].ToString() == ViewState["update"].ToString())
                    {
                        if (Validation())
                        {

                            UpdateHdr();
                            UpdateFlag();
                            SendMail();

                            ddlyyyymm.Items.Clear();
                            ddlyyyymm.Items.Insert(0, "---Select an option---");

                            BindDropDown();

                            ddlRefNo.Items.Clear();
                            ddlRefNo.Items.Insert(0, "---Select an option---");

                            Reset();
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Confirmed Successfully!!";
                            ((UpdatePanel)this.Master.FindControl("update")).Update();
                        }

                    }

                }
                catch (Exception ex)
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ((UpdatePanel)this.Master.FindControl("update")).Update();

                    ExceptionLog.LogException(ex, ex.Source);
                }

                ShowPopup.Hide();
            }
        }

        #region UpdateRecords
        protected void UpdateFlag()
        {
            try
            {
                int res;
                string Err = string.Empty;

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                upload_contract_dtl.CreatedID = objuserlogin.EntityID;
                upload_contract_dtl.CreatedType = objuserlogin.EntityType;
                upload_contract_dtl.CreatedBy = objuserlogin.CreatedBy;
                upload_contract_dtl.CreatedIP = objuserlogin.CreatedIp;
                upload_contract_dtl.SessionID = objuserlogin.SessionId;
                upload_contract_dtl.FormIDCode = objuserlogin.FormCode;
                upload_contract_dtl.CreatedByUName = objuserlogin.CreatedByUname;
                res = upload_contract_dtl_BAL.UpdateYYYYMMFlag(upload_contract_dtl, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }
        protected void UpdateHdr()
        {
            try
            {
                int res;
                string Err = string.Empty;

                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                objuserlogin = new UserLoginBO();
                objuserlogin = (UserLoginBO)Session["UserLogin"];

                upload_contract_dtl.ConfirmedBy = objuserlogin.EntityID;
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
                res = upload_contract_dtl_BAL.UpdateHdr(upload_contract_dtl, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }



        }
        #endregion
        #region BindDropDown
        protected void BindDropDown()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.GetyyyymmForConfirm();

                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymm.DataSource = dtType;
                    ddlyyyymm.DataTextField = "F_YYYYMM";
                    ddlyyyymm.DataValueField = "F_ID";
                    ddlyyyymm.DataBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }
        protected void BindDropDownRefNo()
        {
            try
            {

                string Err = String.Empty;

                ddlRefNo.Items.Clear();
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                DataTable dtType = upload_contract_dtl_BAL.GetRefNoForConfirm(upload_contract_dtl, ref Err);
                if (dtType.Rows.Count > 0)
                {
                    ddlRefNo.DataSource = dtType;
                    ddlRefNo.DataTextField = "f_Reference_No";
                    ddlRefNo.DataValueField = "f_Reference_No";
                    ddlRefNo.DataBind();
                    ddlRefNo.Items.Insert(0, "---Select an option---");
                }
                else
                {
                    ddlRefNo.Items.Insert(0, "---Select an option---");
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Reference No Found For Selected Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    ddlRefNo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        #endregion

        protected void SendMail()
        {
            int res;
            string Err = string.Empty;

            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            objuserlogin = new UserLoginBO();
            objuserlogin = (UserLoginBO)Session["UserLogin"];
            try
            {
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;

                res = upload_contract_dtl_BAL.SendMail(upload_contract_dtl, ref Err);

            }
            catch (Exception ex)
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ((UpdatePanel)this.Master.FindControl("update")).Update();

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void GetValidInvalidCnt()
        {
            try
            {

                lblValid.Text = "0";
                lblInvalid.Text = "0";
                lblDuplicate.Text = "0";
                string Err = String.Empty;
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text.Trim();
                upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text.Trim();

                DataTable dt = upload_contract_dtl_BAL.GetValidInvalidCnt(upload_contract_dtl, ref Err);
                if (dt.Rows.Count > 0)
                {
                    lblValid.Text = dt.Rows[0].ItemArray[0].ToString();
                    lblInvalid.Text = dt.Rows[0].ItemArray[1].ToString();
                    lblDuplicate.Text = dt.Rows[0].ItemArray[2].ToString();
                }
                else
                {
                    lblValid.Text = "0";
                    lblInvalid.Text = "0";
                    lblDuplicate.Text = "0";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }
        private void Reset()
        {
            try
            {
                hdnConfirm.Value = "0";
                lblInvalid.Text = "0";
                lblValid.Text = "0";
                ddlRefNo.SelectedIndex = 0;
                ddlyyyymm.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private bool Validation()
        {
            try
            {
                bool bl = true;
                if (ddlyyyymm.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Period.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    bl = false;
                }
                else if (ddlRefNo.SelectedIndex == 0)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Reference No.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                    bl = false;
                }

                return bl;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;

            }

        }
        protected void ddlyyyymm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlyyyymm.SelectedIndex != 0)
                {
                    BindDropDownRefNo();
                }
                else
                {

                    ddlRefNo.Items.Clear();
                    ddlRefNo.Items.Insert(0, "---Select an option---");
                    tr_ValidInvalid.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }


        }
        protected void ddlRefNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                if (ddlRefNo.SelectedIndex != 0)
                {
                    tr_ValidInvalid.Visible = true;
                    GetValidInvalidCnt();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
    }
}