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
using System.Configuration;
//using ErrorLogwithPage;
using System.IO;
using System.Text.RegularExpressions;
using System.Drawing;
using AkshPatal.Transfer;

namespace AkshPatal.Master.Legal
{
    public partial class AdvocateMaster : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        AdvocateMasters objAdvocateMaster = null;
        AdvocateMasterBal objAdvocateMasterBal = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");

                Response.Redirect("~/Error/ErrorPage.aspx");
                return;
            }


            try
            {
                Page.Form.Attributes.Add("enctype", "multipart/form-data");
                ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).ValidationGroup = "UAD";

                if (Session["FileUpload1"] == null && fuPassPort.HasFile)
                {
                    Session["FileUpload1"] = fuPassPort;
                    lblPPImg.Text = fuPassPort.FileName;
                }
                else if (Session["FileUpload1"] != null && (!fuPassPort.HasFile))
                {
                    fuPassPort = (FileUpload)Session["FileUpload1"];
                    lblPPImg.Text = fuPassPort.FileName;
                }
                else if (fuPassPort.HasFile)
                {
                    Session["FileUpload1"] = fuPassPort;
                    lblPPImg.Text = fuPassPort.FileName;
                }


                objsession = HttpContext.Current.Session;
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;

                MaserEventDefination();
                // txtStartDate.Attributes.Add("ReadOnly", "True");
                // txtEndDate.Attributes.Add("ReadOnly", "True");

                if (!IsPostBack)
                {
                    GetState();
                    GetConstitution();
                    GetAdvocateType();
                    GetFirmType();
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = true;
                        lblFormName.Text = "Advocate - Edit";
                        chlDisable.Visible = true;
                        trPassportUpload.Visible = false;
                        Fieldset1.Visible = false;
                        //lnkAdvocateAccount.Visible = true;
                        AdvocateDetailEdit();
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Advocate - Add";
                        lblCode.Visible = false;
                        Label4.Visible = false;
                        txtcode.Visible = false;
                        Fieldset2.Visible = false;
                        trPassportUpload.Visible = true;
                        //lnkAdvocateAccount.Visible = false;
                        trPassportDownload.Visible = false;
                        LoadVendorSearch();
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //CHANGES - 28-11-2022
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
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

        /// <summary>
        /// Date : 08-Jun-2017
        /// It is used to get common validation details
        /// </summary>
        /// <param name="Action">to pass action type is INSERT or UPDATE.</param>
        /// <returns>will get result in boolean</returns>
        private bool ValidateFields(string Action)
        {

            switch (Action.ToUpper())
            {
                case "INSERT":
                    //if (txtcode.Text == "")
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
                    //}
                    if (txtFirstName.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
                        return false;
                    }
                    else if (txtPanNo.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter PAN Number";
                        return false;
                    }
                    else if (ddlConstitution.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
                        return false;
                    }
                    else if (ddlState.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
                        return false;
                    }
                    else if (txtMobileNo.Text != "" && (!(Regex.IsMatch(txtMobileNo.Text, @"(\d*-)?\d{10}", RegexOptions.IgnoreCase))))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid Mobile No";
                        return false;
                    }
                    else if (txtEmailId.Text != "" && (!(Regex.IsMatch(txtEmailId.Text, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", RegexOptions.IgnoreCase))))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid Email";
                        return false;
                    }
                    else if (ddlAdvocateType.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
                        return false;
                    }
                    else if (ddlFirmType.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Firm Type";
                        return false;
                    }
                    else if (!string.IsNullOrEmpty(txtCounsilNo.Text))
                    {
                        if (ddlRegState.SelectedIndex == 0)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Registration State.";
                            return false;
                        }
                    }
                    else if (ddlRegState.SelectedIndex > 0)
                    {
                        if (string.IsNullOrEmpty(txtCounsilNo.Text))
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please enter Bar Council No.";
                            return false;
                        }
                    }
                    else if (txtCounsilNo.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Bar Council No";
                        return false;
                    }
                    break;

                case "UPDATE":

                    if (txtcode.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter Code";
                        return false;
                    }
                    else if (txtFirstName.Text == "")
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Enter First Name";
                        return false;
                    }

                    else if (ddlConstitution.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Constitution";
                        return false;
                    }
                    else if (ddlState.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select State";
                        return false;
                    }
                    else if (txtMobileNo.Text != "" && (!(Regex.IsMatch(txtMobileNo.Text, @"(\d*-)?\d{10}", RegexOptions.IgnoreCase))))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid Mobile No";
                        return false;
                    }
                    else if (txtEmailId.Text != "" && (!(Regex.IsMatch(txtEmailId.Text, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", RegexOptions.IgnoreCase))))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid Email";
                        return false;
                    }
                    else if (ddlAdvocateType.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Advocate Type";
                        return false;
                    }
                    else if (ddlFirmType.SelectedIndex == 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Select Firm Type";
                        return false;
                    }
                    else if (!string.IsNullOrEmpty(txtCounsilNo.Text))
                    {
                        if (ddlRegState.SelectedIndex == 0)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please select Registration State.";
                            return false;
                        }
                    }
                    else if (ddlRegState.SelectedIndex > 0)
                    {
                        if (string.IsNullOrEmpty(txtCounsilNo.Text))
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please enter Bar Council No.";
                            return false;
                        }
                    }
                    //else if (chlDisable.Checked)
                    //{
                    //    if (txtDate.Text == "")
                    //    {
                    //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    //        return false;
                    //    }
                    //}
                    break;
            }


            return true;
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
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Advocate - Add";
                AdvocateDetails();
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

                if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
                {
                    if (ValidateFields("INSERT"))
                    {
                        Insert();
                    }
                }
                else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
                {
                    if (ValidateFields("UPDATE"))
                    {
                        Update();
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

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx", false);
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch");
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
                lblFormName.Text = "Advocate - Search";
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
                lblFormName.Text = "Advocate -Search";
                Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("MasterSearch", new { ((Label)Page.Master.FindControl("lblErrormsg")).Text });
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        #endregion

        protected void GetState()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "S";
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlState.Items.Clear();
                        ddlState.DataSource = dt;
                        ddlState.DataValueField = "Code";
                        ddlState.DataTextField = "Desc";
                        ddlState.DataMember = "Code";
                        ddlState.DataBind();
                        ddlState.Items.Insert(0, new ListItem("---Please Select---", "0"));


                        ddlRegState.Items.Clear();
                        ddlRegState.DataSource = dt;
                        ddlRegState.DataValueField = "Code";
                        ddlRegState.DataTextField = "Desc";
                        ddlRegState.DataMember = "Code";
                        ddlRegState.DataBind();
                        ddlRegState.Items.Insert(0, new ListItem("---Please Select---", "0"));


                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "State Not Found!!";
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

        protected void GetConstitution()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                dt = objAdvocateMasterBal.GetConstitution(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlConstitution.Items.Clear();
                        ddlConstitution.DataSource = dt;
                        ddlConstitution.DataValueField = "Code";
                        ddlConstitution.DataTextField = "Description";
                        ddlConstitution.DataBind();
                        ddlConstitution.Items.Insert(0, "--Please Select--");
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Constitution Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void GetAdvocateType()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                dt = objAdvocateMasterBal.GetAdvocateType(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlAdvocateType.Items.Clear();
                        ddlAdvocateType.DataSource = dt;
                        ddlAdvocateType.DataValueField = "Advocate_Type";
                        ddlAdvocateType.DataTextField = "Advocate_Desc";
                        ddlAdvocateType.DataBind();
                        ddlAdvocateType.Items.Insert(0, new ListItem("Select Type", "0"));
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void GetFirmType()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                dt = objAdvocateMasterBal.GetFirmType(ref Err);
                if (Err != "")
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            ddlFirmType.Items.Clear();
                            ddlFirmType.DataSource = dt;
                            ddlFirmType.DataValueField = "SEQ";
                            ddlFirmType.DataTextField = "FirmType_DESC";
                            ddlFirmType.DataBind();
                            ddlFirmType.Items.Insert(0, new ListItem("Select Type", "0"));
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Firm Not Found!!";
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Firm Not Found!!";
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }


        protected void fnDisable(bool Val)
        {
            txtcode.Enabled = Val;
            txtStNo.Enabled = Val;
            txtContactPerson.Enabled = Val;
            txtFirstName.Enabled = Val;
            txtMiddleName.Enabled = Val;
            txtLastName.Enabled = Val;
            ddlConstitution.Enabled = Val;
            ddlAdvocateType.Enabled = Val;
            txtCounsilNo.Enabled = Val;
            ddlFirmType.Enabled = Val;
            txtPremises.Enabled = Val;
            txtPostOfficeName.Enabled = Val;
            txtRoadName.Enabled = Val;
            txtLandMark.Enabled = Val;
            txtPinCode.Enabled = Val;
            txtResidencePhoneNo.Enabled = Val;
            ddlState.Enabled = Val;
            ddlDistrict.Enabled = Val;
            ddlTaluka.Enabled = Val;
            ddlVillage.Enabled = Val;
            ddlRegState.Enabled = Val;
            txtPassPortNo.Enabled = Val;
            txtAadharNo.Enabled = Val;
            fuPassPort.Enabled = Val;
            // chlDisable.Enabled = Val;
            //21/05/21
            txtCstNo.Enabled = Val;
            txtPanNo.Enabled = Val;

        }

        protected void GetDistrict()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "D";
                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                if (dt.Rows.Count > 0)
                {
                    ddlDistrict.Items.Clear();
                    ddlDistrict.DataSource = dt;
                    ddlDistrict.DataValueField = "Code";
                    ddlDistrict.DataTextField = "Desc";
                    ddlDistrict.DataBind();
                    ddlDistrict.Items.Insert(0, new ListItem("--Please Select--", "0"));
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "District Not Found!!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        //protected void GetJurisdiction()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objAdvocateMaster = new AdvocateMasters();
        //        objAdvocateMasterBal = new AdvocateMasterBal();
        //        DataTable dt = new DataTable();
        //        objAdvocateMaster.Var = "J";
        //        objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
        //        objAdvocateMaster.DistrictCode = "";

        //        dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);

        //        this.ddlJurisdiction.DataSource = null;
        //        this.ddlJurisdiction.DataBind();
        //        //this.ddlJurisdiction.Update();
        //        ddlJurisdiction.DataSource = dt;
        //        ddlJurisdiction.DataTextField = "Desc";
        //        ddlJurisdiction.DataValueField = "Code";
        //        ddlJurisdiction.ToolTip = "Select Jurisdiction";
        //        ddlJurisdiction.DataBind();

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }

        //}

        //protected void GetHiddenJurisdiction()
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objAdvocateMaster = new AdvocateMasters();
        //        objAdvocateMasterBal = new AdvocateMasterBal();
        //        DataTable dt = new DataTable();
        //        objAdvocateMaster.Var = "J";

        //        objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
        //        objAdvocateMaster.DistrictCode = "";

        //        dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);

        //        this.ChkListJurisdictionFormData.DataSource = null;
        //        this.ChkListJurisdictionFormData.DataBind();
        //        ChkListJurisdictionFormData.DataSource = dt;
        //        ChkListJurisdictionFormData.DataTextField = "Desc";
        //        ChkListJurisdictionFormData.DataValueField = "Code";
        //        ChkListJurisdictionFormData.ToolTip = "Select Jurisdiction";
        //        ChkListJurisdictionFormData.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }

        //}

        protected void GetTaluka()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "T";
                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                objAdvocateMaster.DistrictCode = ddlDistrict.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                ddlTaluka.Items.Clear();
                ddlTaluka.DataSource = dt;
                ddlTaluka.DataValueField = "Code";
                ddlTaluka.DataTextField = "Desc";
                ddlTaluka.DataBind();
                ddlTaluka.Items.Insert(0, new ListItem("---Please Select---", "0"));
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void GetVillage()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.Var = "V";

                objAdvocateMaster.StateCode = ddlState.SelectedValue.ToString();
                objAdvocateMaster.DistrictCode = ddlDistrict.SelectedValue.ToString();
                objAdvocateMaster.TalukaCode = ddlTaluka.SelectedValue.ToString();
                dt = objAdvocateMasterBal.GetGeography(objAdvocateMaster, ref Err);
                ddlVillage.Items.Clear();
                ddlVillage.DataSource = dt;
                ddlVillage.DataValueField = "Code";
                ddlVillage.DataTextField = "Desc";
                ddlVillage.DataBind();
                ddlVillage.Items.Insert(0, new ListItem("---Please Select---", "0"));
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetDistrict();
                ddlDistrict.Enabled = true;
                //GetJurisdiction();
                ddlDistrict.Focus();
                //if (ddlJurisdiction.Items.Count > 0)
                //{
                //    chkSelectAll.Visible = true;
                //}
                //else
                //{
                //    chkSelectAll.Visible = false;
                //}
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetTaluka();
                ddlTaluka.Enabled = true;
                // BO.District_ID = DropDownDistrict.SelectedValue.ToString();
                ddlTaluka.Focus();
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ddlTaluka_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetVillage();
                ddlVillage.Enabled = true;
                // UpdropVillage.Update();
                // BO.Village_ID = DropDownVillage.SelectedValue.ToString();
                ddlVillage.Focus();
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        //protected void ddlJurisdiction_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        CheckBoxList target = (CheckBoxList)sender;
        //        HttpCookie cookie = new HttpCookie("CheckBoxList1_SelectedItems");
        //        cookie.Expires = DateTime.Now.AddYears(100);

        //        foreach (ListItem item in target.Items)
        //        {
        //            if (item.Selected)
        //            {
        //                cookie.Values.Add(item.Value, item.Text);
        //            }
        //        }

        //        Response.Cookies.Add(cookie);
        //    }

        //    catch (Exception ex)
        //    {
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }
        //}

        //protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (chkSelectAll.Checked == true)
        //        {
        //            for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
        //            {
        //                if (ddlJurisdiction.Items[i].Selected == false)
        //                {
        //                    ddlJurisdiction.Items[i].Selected = true;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            for (int i = 0; i < ddlJurisdiction.Items.Count; i++)
        //            {
        //                if (ddlJurisdiction.Items[i].Selected == true)
        //                {
        //                    ddlJurisdiction.Items[i].Selected = false;
        //                }
        //            }
        //        }
        //    }

        //    catch (Exception ex)
        //    {
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }
        //}


        //protected void lnkAdvocateAccount_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        if ((txtFirstName.Text == "") && (txtMiddleName.Text == "") && (txtLastName.Text == ""))
        //        {
        //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "key", "alert('Please enter name.');", true);
        //        }

        //        else
        //        {
        //            ModalPopupAcc.Show();

        //            // objUserLogin = (UserLogin)Session["objUserLogin"];
        //            objAdvocateMaster = new AdvocateMasters();
        //            objAdvocateMasterBal = new AdvocateMasterBal();
        //            objAdvocateMaster.Name = txtFirstName.Text + ' ' + txtMiddleName.Text + ' ' + txtLastName.Text;
        //            //string Name = txtFirstName.Text + ' ' + txtMiddleName.Text + ' ' + txtLastName.Text;
        //            //string LoginEntityId = objUserLogin.EntityID;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }

        //}

        //protected void lnkProcess_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string Err = string.Empty;
        //        objUserLogin = (UserLogin)Session["objUserLogin"];
        //        objAdvocateMaster = new AdvocateMasters();
        //        objAdvocateMasterBal = new AdvocateMasterBal();
        //        objAdvocateMaster.Name = txtSearch.Text;
        //        DataTable dt = new DataTable();
        //        string Name = txtSearch.Text;
        //        string LoginEntityId = objUserLogin.EntityID;
        //        string AD_Code = txtcode.Text.Trim();

        //        dt = objAdvocateMasterBal.GetGLCodeList_UpdateAdvocate(Name, AD_Code, LoginEntityId, ref Err);
        //        gvGlData.DataSource = dt;
        //        gvGlData.DataBind();
        //        //ModalPopupAcc.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }
        //}

        //protected void hyper_click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        //        int RowId = row.RowIndex;
        //        LinkButton lk = (LinkButton)gvGlData.Rows[RowId].FindControl("hyper");
        //        DataTable dt = new DataTable();
        //        ViewState["GLCODE"] = lk.Text;
        //        //lblName.Text = gvGlData.Rows[RowId].Cells[3].Text;
        //        txtSubGLCode.Text = gvGlData.Rows[RowId].Cells[2].Text;
        //        txtGLCode.Text = Convert.ToString(ViewState["GLCODE"]);
        //        txtPartyCode.Text = gvGlData.Rows[RowId].Cells[1].Text;
        //        //lblName.Text = gvGlData.Rows[RowId].Cells[3].Text;
        //        //lblCertificateName.Text = gvGlData.Rows[RowId].Cells[4].Text;
        //        //lblPhone.Text = gvGlData.Rows[RowId].Cells[5].Text;
        //        //lblPremises.Text = ((Label)gvGlData.Rows[RowId].FindControl("PREMESIS")).Text;//gvGlData.Rows[RowId].Cells[6].Text;
        //        //lblPostBoxNo.Text = ((Label)gvGlData.Rows[RowId].FindControl("POSTBOX_NO")).Text; //gvGlData.Rows[RowId].Cells[7].Text;

        //        //lblRoadName.Text = ((Label)gvGlData.Rows[RowId].FindControl("ROAD_NAME")).Text; //gvGlData.Rows[RowId].Cells[8].Text;
        //        //lblPlaceLandMark.Text = ((Label)gvGlData.Rows[RowId].FindControl("PLACE_LANDMARK")).Text; //gvGlData.Rows[RowId].Cells[9].Text;
        //        //lblCITY_VILLAGE.Text = ((Label)gvGlData.Rows[RowId].FindControl("CITY_VILLAGE")).Text; //gvGlData.Rows[RowId].Cells[10].Text;
        //        //lblTALUK.Text = ((Label)gvGlData.Rows[RowId].FindControl("TALUK")).Text; //gvGlData.Rows[RowId].Cells[11].Text;
        //        //lblDISTRICT.Text = ((Label)gvGlData.Rows[RowId].FindControl("DISTRICT")).Text; //gvGlData.Rows[RowId].Cells[12].Text;
        //        //lblSTATE.Text = ((Label)gvGlData.Rows[RowId].FindControl("STATE")).Text; //gvGlData.Rows[RowId].Cells[13].Text;
        //        //lblPINCODE.Text = ((Label)gvGlData.Rows[RowId].FindControl("PINCODE")).Text; //gvGlData.Rows[RowId].Cells[14].Text;
        //        //lblCST.Text = ((Label)gvGlData.Rows[RowId].FindControl("CST")).Text; //gvGlData.Rows[RowId].Cells[15].Text;
        //        //lblST.Text = ((Label)gvGlData.Rows[RowId].FindControl("ST")).Text;//gvGlData.Rows[RowId].Cells[16].Text;
        //        //lblCONTACT.Text = ((Label)gvGlData.Rows[RowId].FindControl("CONTACT")).Text; //gvGlData.Rows[RowId].Cells[17].Text;
        //        //lblITAX_PAN.Text = ((Label)gvGlData.Rows[RowId].FindControl("ITAX_PAN")).Text; //gvGlData.Rows[RowId].Cells[18].Text;
        //        //ModalPopupAcc.Hide();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
        //        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
        //        ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
        //    }


        //}


        //protected void btnCancel_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        //{
        //    try
        //    {
        //        ModalPopupAcc.Hide();
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }
        //}

        protected void Insert()
        {

            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                bool isValidFile = false;
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                //objAdvocateMaster.Code = txtcode.Text;
                //dt = objAdvocateMasterBal.CheckAdvocateCodeExist(objAdvocateMaster, ref Err);
                //if (Convert.ToBoolean(dt.Rows[0][0]) == false)
                //{
                ViewState["SequenceNo"] = "0";// objServices.GetLegalSequenceForAdvocateMaster();
                txtcode.Text = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
                objAdvocateMaster.Code = txtcode.Text;
                objAdvocateMaster.Abr = "ADV";
                objAdvocateMaster.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                objAdvocateMaster.SequenceNo = "ADV" + Convert.ToInt32(ViewState["SequenceNo"]);
                objAdvocateMaster.CreatedBy = objUserLogin.UserName;
                objAdvocateMaster.CreatedByUname = objUserLogin.EntityName;
                objAdvocateMaster.AdvocateFirstName = txtFirstName.Text;
                objAdvocateMaster.AdvocateLastName = txtLastName.Text;
                objAdvocateMaster.AdvocateMiddleName = txtMiddleName.Text;
                if (ddlConstitution.SelectedIndex != 0)
                {
                    objAdvocateMaster.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
                    objAdvocateMaster.Constitution = ddlConstitution.SelectedItem.Text;
                }
                objAdvocateMaster.LandMark = txtLandMark.Text;
                objAdvocateMaster.PostOfficeName = txtPostOfficeName.Text;
                objAdvocateMaster.Premises = txtPremises.Text;
                objAdvocateMaster.RoadName = txtRoadName.Text;
                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
                objAdvocateMaster.MobileNo = txtMobileNo.Text;
                objAdvocateMaster.EmailId = txtEmailId.Text;
                objAdvocateMaster.ResidencePhone = txtResidencePhoneNo.Text;
                objAdvocateMaster.PinCode = txtPinCode.Text;

                objAdvocateMaster.PanNo = txtPanNo.Text;
                objAdvocateMaster.CstNo = txtCstNo.Text;
                objAdvocateMaster.StNo = txtStNo.Text;
                objAdvocateMaster.CompanyContactPerson = txtContactPerson.Text;

                if (ddlState.SelectedIndex == 0)
                {
                    objAdvocateMaster.StateGeoID = "0";
                    objAdvocateMaster.SateMapCode = "0";
                    objAdvocateMaster.StateDescription = "";
                }
                else
                {
                    objAdvocateMaster.SateMapCode = ddlState.SelectedValue.ToString();
                    objAdvocateMaster.StateDescription = ddlState.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = objAdvocateMaster.SateMapCode;
                    objAdvocateMaster.StateGeoCode = "";
                    objAdvocateMaster.DistrictGeoCode = "";
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 1;
                    objAdvocateMaster.Sell2 = 1;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.StateGeoID = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.StateGeoID = "0";
                    }
                }
                if (ddlDistrict.SelectedIndex == 0)
                {
                    objAdvocateMaster.DistrictMapCode = "0";
                    objAdvocateMaster.DistrictGeoID = "0";
                    objAdvocateMaster.DistrictDescription = "";
                }
                else
                {
                    objAdvocateMaster.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                    objAdvocateMaster.DistrictDescription = ddlDistrict.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 2;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.DistrictMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.DistrictMapCode = "0";
                    }
                }
                if (ddlTaluka.SelectedIndex == 0)
                {
                    objAdvocateMaster.TalukaGeoID = "0";
                    objAdvocateMaster.TalukaMapCode = "0";
                    objAdvocateMaster.TalukaDescription = "";
                }
                else
                {
                    objAdvocateMaster.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                    objAdvocateMaster.TalukaDescription = ddlTaluka.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 3;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.TalukaMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.TalukaMapCode = "0";
                    }
                }

                if (ddlVillage.SelectedIndex == 0)
                {
                    objAdvocateMaster.VillageMapCode = "0";
                    objAdvocateMaster.VillageGeoID = "0";
                    objAdvocateMaster.VillageDescription = "";
                }
                else
                {
                    objAdvocateMaster.VillageGeoID = ddlVillage.SelectedValue.ToString();
                    objAdvocateMaster.VillageDescription = ddlVillage.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = objAdvocateMaster.VillageGeoID;
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 4;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count >= 1)
                        {
                            objAdvocateMaster.VillageMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objAdvocateMaster.VillageMapCode = "0";
                        }
                    }
                    else
                    {
                        objAdvocateMaster.VillageMapCode = "0";
                    }
                }

                if (ddlAdvocateType.SelectedIndex != 0)
                {
                    objAdvocateMaster.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
                    objAdvocateMaster.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
                }
                if (ddlFirmType.SelectedIndex != 0)
                {
                    objAdvocateMaster.FirmSeq = ddlFirmType.SelectedValue.ToString();
                    objAdvocateMaster.FirmDesc = ddlFirmType.SelectedItem.Text;
                }
                objAdvocateMaster.EndDate = DateTime.ParseExact("31/12/2099", "dd/MM/yyyy", null);
                objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;
                if (chlDisable.Checked == false)
                {
                    objAdvocateMaster.Active = true;
                }
                else
                {
                    objAdvocateMaster.Active = false;
                }
                objAdvocateMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                //objAdvocateMaster.FormID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("HFormID")).Value);
                objAdvocateMaster.FormCode = objUserLogin.FormIDCode;
                objAdvocateMaster.CreatedID = Convert.ToString(objUserLogin.EntityID);
                objAdvocateMaster.CreatedType = Convert.ToString(objUserLogin.EntityType);
                //objAdvocateMaster.GLCode = lblGlCode.Text;
                // objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                //Start ::===We have added new fields============//
                objAdvocateMaster.RegState = (ddlRegState.SelectedIndex > 0 ? ddlRegState.SelectedValue.Trim() : "");
                objAdvocateMaster.BarCounsilNo = txtCounsilNo.Text.Trim();
                objAdvocateMaster.AadharNo = txtAadharNo.Text.Trim();
                //End ::======================================//

                if (fuPassPort.HasFile)
                {

                    string Extinction = ConfigurationManager.AppSettings["AdvocateMaster"].ToString();
                    int sizeKB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeKB"]);
                    int sizeMB = Convert.ToInt32(ConfigurationManager.AppSettings["FileSizeMB"]);
                    string[] st = Extinction.Split(',');


                    if (sizeMB != 0)
                    {
                        if (fuPassPort.PostedFile.ContentLength > 0 && fuPassPort.PostedFile.ContentLength / 1048576 * sizeMB > sizeMB)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeMB + " MB..!!";
                            return;
                        }
                    }
                    else
                    {
                        if (fuPassPort.PostedFile.ContentLength / 1024 > 0 && fuPassPort.PostedFile.ContentLength / 1024 > sizeKB)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "File Size Exceed More than " + sizeKB + " KB..!!";
                            return;
                        }
                    }
                    string ContentType = System.IO.Path.GetExtension(fuPassPort.FileName);
                    for (int i = 0; i <= st.Length - 1; i++)
                    {
                        if (st[i] == ContentType)
                        {
                            isValidFile = true;
                            break;
                        }

                    }
                    if (isValidFile)
                    {
                        Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
                        imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
                        imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });

                        byte[] header;
                        string fileExt;

                        fileExt = fuPassPort.FileName.Substring(fuPassPort.FileName.LastIndexOf('.') + 1).ToUpper();
                        byte[] tmp = imageHeader[fileExt];
                        header = new byte[tmp.Length];
                        fuPassPort.FileContent.Read(header, 0, header.Length);
                        if (CompareArray(tmp, header) == false)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Invalid file.";
                            return;
                        }
                    }

                    string FileExtension = string.Empty;
                    FileExtension = Path.GetExtension(fuPassPort.FileName).ToLower();

                    if (FileExtension == ".jpg" || FileExtension == ".jpeg" || FileExtension == ".png")
                    {
                        Int64 ImgMaxSize = Convert.ToInt64(ConfigurationManager.AppSettings["ImgMaxSize"].ToString());
                        int FileSize = fuPassPort.PostedFile.ContentLength;
                        if (FileSize > ImgMaxSize)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only file with " + (ImgMaxSize / 1024).ToString() + "kb size can be uploaded.";
                            return;
                        }


                        string FileName = objAdvocateMaster.SequenceNo + "_Passport_Img_" + DateTime.Now.ToString("ddMMyyyyhhss");
                        string UploadedFileName = fuPassPort.PostedFile.FileName;
                        string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority);
                        string FileLocation = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + FileName + FileExtension;

                        String FilePath;
                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            FilePath = Server.MapPath(FileLocation);
                        }
                        //String FilePath = Server.MapPath(FileLocation);


                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            fuPassPort.SaveAs(FilePath);
                        }
                        //fuPassPort.SaveAs(FilePath);

                        objAdvocateMaster.FilePath = FileLocation;
                        objAdvocateMaster.FileName = FileName;
                        objAdvocateMaster.FileExtension = FileExtension;
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only [.jpg/.img] file can be Uploaded.";
                        return;
                    }
                }

                //nilesh 26-8-2014
                objAdvocateMaster.PassPortNo = txtPassPortNo.Text.Trim();
                //
                string outMsg = string.Empty;
                objAdvocateMaster.GLCode = ViewState["GLCODE"].ToString();
                objAdvocateMaster.SubGLCode = ViewState["SUBGLCODE"].ToString();
                objAdvocateMaster.Vendor_Code = ViewState["PartyCode"].ToString();
                dt = objAdvocateMasterBal.Insert(objAdvocateMaster, out outMsg, ref Err);

                Session["FileUpload1"] = null;
                dvPImg.Visible = false;
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++**
                if (string.IsNullOrEmpty(Err))
                {
                    if (dt.Rows.Count > 0 && outMsg.Contains("Record inserted successfully"))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Added Succesfully with Code : " + dt.Rows[0][0];
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);


                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = outMsg;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
                }

                //}

                //else
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Code Already Exist!!";

                //}
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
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
        protected void Update()
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string Err = string.Empty;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                objAdvocateMaster.GLCode = txtGLCode.Text;
                objAdvocateMaster.SubGLCode = txtSubGLCode.Text;
                objAdvocateMaster.Vendor_Code = txtPartyCode.Text;
                objAdvocateMaster.Code = txtcode.Text;
                objAdvocateMaster.SequenceNo = Request.QueryString["SeqCode"];
                // objAdvocateMaster.AdvocateID = Convert.ToInt32(((HiddenField)ContentPlaceHolder1.FindControl("hdfadID")).Value);
                objAdvocateMaster.AdvocateFirstName = txtFirstName.Text;
                objAdvocateMaster.AdvocateLastName = txtLastName.Text;
                objAdvocateMaster.AdvocateMiddleName = txtMiddleName.Text;
                objAdvocateMaster.AadharNo = txtAadharNo.Text;
                if (ddlConstitution.SelectedIndex != 0)
                {
                    objAdvocateMaster.ConstitutionCode = ddlConstitution.SelectedValue.ToString();
                    objAdvocateMaster.Constitution = ddlConstitution.SelectedItem.Text;
                }

                if (ddlRegState.SelectedIndex != 0)
                {
                    objAdvocateMaster.RegState = ddlRegState.SelectedValue.ToString();
                }
                objAdvocateMaster.LandMark = txtLandMark.Text;
                objAdvocateMaster.PostOfficeName = txtPostOfficeName.Text;
                objAdvocateMaster.Premises = txtPremises.Text;
                objAdvocateMaster.RoadName = txtRoadName.Text;
                //ABO.AD_Title = ((TextBox)ContentPlaceHolder1.FindControl("txttitle")).Text;
                objAdvocateMaster.MobileNo = txtMobileNo.Text;
                objAdvocateMaster.EmailId = txtEmailId.Text;
                objAdvocateMaster.ResidencePhone = txtResidencePhoneNo.Text;
                objAdvocateMaster.PinCode = txtPinCode.Text;
                objAdvocateMaster.PanNo = txtPanNo.Text;
                objAdvocateMaster.CstNo = txtCstNo.Text;
                objAdvocateMaster.StNo = txtStNo.Text;
                objAdvocateMaster.CompanyContactPerson = txtContactPerson.Text;

                if (ddlState.SelectedIndex == 0)
                {
                    objAdvocateMaster.StateGeoID = "0";
                    objAdvocateMaster.SateMapCode = "0";
                    objAdvocateMaster.StateDescription = "";
                }
                else
                {
                    objAdvocateMaster.SateMapCode = ddlState.SelectedValue.ToString();
                    objAdvocateMaster.StateDescription = ddlState.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = objAdvocateMaster.SateMapCode;
                    objAdvocateMaster.StateGeoCode = "";
                    objAdvocateMaster.DistrictGeoCode = "";
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 1;
                    objAdvocateMaster.Sell2 = 1;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.StateGeoID = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.StateGeoID = "0";
                    }
                }

                if (ddlDistrict.SelectedIndex == 0)
                {
                    objAdvocateMaster.DistrictMapCode = "0";
                    objAdvocateMaster.DistrictGeoID = "0";
                    objAdvocateMaster.DistrictDescription = "";
                }
                else
                {
                    objAdvocateMaster.DistrictGeoID = ddlDistrict.SelectedValue.ToString();
                    objAdvocateMaster.DistrictDescription = ddlDistrict.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = "";
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 2;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.DistrictMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.DistrictMapCode = "0";
                    }

                }
                if (ddlTaluka.SelectedIndex == 0)
                {
                    objAdvocateMaster.TalukaGeoID = "0";
                    objAdvocateMaster.TalukaMapCode = "0";
                    objAdvocateMaster.TalukaDescription = "";
                }
                else
                {
                    objAdvocateMaster.TalukaGeoID = ddlTaluka.SelectedValue.ToString();
                    objAdvocateMaster.TalukaDescription = ddlTaluka.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = "";
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 3;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt.Rows.Count >= 1)
                    {
                        objAdvocateMaster.TalukaMapCode = dt.Rows[0][0].ToString();
                    }
                    else
                    {
                        objAdvocateMaster.TalukaMapCode = "0";
                    }
                }

                if (ddlVillage.SelectedIndex == 0)
                {
                    objAdvocateMaster.VillageMapCode = "0";
                    objAdvocateMaster.VillageGeoID = "0";
                    objAdvocateMaster.VillageDescription = "";
                }
                else
                {
                    objAdvocateMaster.VillageGeoID = ddlVillage.SelectedValue.ToString();
                    objAdvocateMaster.VillageDescription = ddlVillage.SelectedItem.Text;

                    objAdvocateMaster.StatemmflCode = "";
                    objAdvocateMaster.StateGeoCode = objAdvocateMaster.StateGeoID;
                    objAdvocateMaster.DistrictGeoCode = objAdvocateMaster.DistrictGeoID;
                    objAdvocateMaster.TalukaGeoCode = objAdvocateMaster.TalukaGeoID;
                    objAdvocateMaster.VillageGeoCode = objAdvocateMaster.VillageGeoID;
                    objAdvocateMaster.Sell1 = 2;
                    objAdvocateMaster.Sell2 = 4;
                    //ABO.
                    dt = objAdvocateMasterBal.GetGeoMapCodes(objAdvocateMaster, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count >= 1)
                        {
                            objAdvocateMaster.VillageMapCode = dt.Rows[0][0].ToString();
                        }
                        else
                        {
                            objAdvocateMaster.VillageMapCode = "0";
                        }
                    }
                    else
                    {
                        objAdvocateMaster.VillageMapCode = "0";
                    }
                }

                if (ddlAdvocateType.SelectedIndex != 0)
                {
                    objAdvocateMaster.AdvocateType = ddlAdvocateType.SelectedValue.ToString();
                    objAdvocateMaster.AdvocateDesc = ddlAdvocateType.SelectedItem.Text;
                }
                if (ddlFirmType.SelectedIndex != 0)
                {
                    objAdvocateMaster.FirmSeq = ddlFirmType.SelectedValue.ToString();
                    objAdvocateMaster.FirmDesc = ddlFirmType.SelectedItem.Text;
                }
                //objAdvocateMaster.StartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", null);
                // objAdvocateMaster.EndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", null);
                objAdvocateMaster.UpdateBy = objUserLogin.UserName;
                objAdvocateMaster.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                objAdvocateMaster.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                objAdvocateMaster.UpdatedIP = objUserLogin.LoginIP;
                objAdvocateMaster.UpdatedByUname = objUserLogin.EntityName;

                if (chlDisable.Checked == false)
                {
                    objAdvocateMaster.Active = true;
                    objAdvocateMaster.EndDate = DateTime.ParseExact("01/01/2999", "dd/MM/yyyy", null);
                }
                else
                {
                    objAdvocateMaster.Active = false;
                    objAdvocateMaster.EndDate = System.DateTime.Now;
                }
                objAdvocateMaster.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objAdvocateMaster.FormCode = objUserLogin.FormIDCode;
                //objAdvocateMaster.GLCode = lblGlCode.Text;
                //objAdvocateMaster.SubGLCode = lblSubGlCode.Text;

                objAdvocateMaster.BarCounsilNo = txtCounsilNo.Text;
                if (fuPassPort.HasFile)
                {
                    string FileExtension = string.Empty;
                    FileExtension = Path.GetExtension(fuPassPort.FileName).ToLower();

                    if (FileExtension == ".jpg" || FileExtension == ".jpeg" || FileExtension == ".png")
                    {
                        Int64 ImgMaxSize = Convert.ToInt64(ConfigurationManager.AppSettings["ImgMaxSize"].ToString());
                        int FileSize = fuPassPort.PostedFile.ContentLength;
                        if (FileSize > ImgMaxSize)
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only file with " + (ImgMaxSize / 1024).ToString() + "kb size can be uploaded.";
                            return;
                        }

                        string FileName = objAdvocateMaster.SequenceNo + "_Passport_Img_" + DateTime.Now.ToString("ddMMyyyyhhss");
                        string UploadedFileName = fuPassPort.PostedFile.FileName;

                        string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";

                        string FileLocation = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + FileName + FileExtension;

                        //string FileLocation = ConfigurationManager.AppSettings["ExcelUploadPath"].ToString() + FileName + FileExtension;

                        String FilePath;
                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            FilePath = Server.MapPath(FileLocation);
                        }
                        //String FilePath = Server.MapPath(FileLocation);

                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            fuPassPort.SaveAs(FilePath);
                        }
                        //fuPassPort.SaveAs(FilePath);

                        objAdvocateMaster.FilePath = FileLocation;
                        objAdvocateMaster.FileName = FileName;
                        objAdvocateMaster.FileExtension = FileExtension;
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Only [.jpg/.img] file can be Uploaded.";
                        return;
                    }
                }
                //nilesh 26-8-2014
                objAdvocateMaster.PassPortNo = txtPassPortNo.Text.Trim();
                //
                string outMsg = string.Empty;
                int result = objAdvocateMasterBal.Update(objAdvocateMaster, out outMsg, ref Err);
                if (string.IsNullOrEmpty(Err))
                {
                    if (result == 1 && outMsg.Contains("Record Updated successfully"))
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Advocate Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        //CHANGES - 28-11-2022    
                        //ExceptionLog.DefaultRoutes();
                        //Response.RedirectToRoute("MasterSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = outMsg;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err;
                }

            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        //protected void chlDisable_CheckedChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (chlDisable.Checked)
        //        {

        //            lblDate.Visible = true;
        //            txtDate.Visible = true;
        //            imgDate.Visible = true;
        //            Label3.Visible = true;

        //        }
        //        else
        //        {
        //            lblDate.Visible = false;
        //            txtDate.Visible = false;
        //            imgDate.Visible = false;
        //            Label3.Visible = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }

        //}

        protected void lnkPassportView_Click(object sender, EventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                if (!string.IsNullOrEmpty(Convert.ToString(ViewState["FileFullPath"])))
                {

                    if (ViewState["ImgPassport"] != null)
                    {
                        string ImageUrl = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + ViewState["ImgPassport"].ToString().Trim();

                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            if (File.Exists(Server.MapPath(ImageUrl)))
                            {
                                imgView.Visible = true;
                                imgView.Src = ImageUrl;
                                dvPImg.Visible = true;
                            }
                            else
                            {
                                lblimgmsg.Visible = true; lblimgmsg.Text = "Image Not Available";
                            }
                            lnkUploadNew.Visible = true;
                        }
                        //if (File.Exists(Server.MapPath(ImageUrl)))
                        //{
                        //    imgView.Visible = true;
                        //    imgView.Src = ImageUrl;
                        //    dvPImg.Visible = true;
                        //}
                        //else
                        //{
                        //    lblimgmsg.Visible = true; lblimgmsg.Text = "Image Not Available";
                        //}
                        //lnkUploadNew.Visible = true;
                    }

                    //if (ViewState["ImgPassport"] != null)
                    //{
                    //    imgView.Src = Convert.ToString(ViewState["FileFullPath"]);//"https://eptest.mfeka.com:1443//MediclaimTracker//Images//headerLogo.gif";
                    //    imgView.Visible = true;
                    //    lnkUploadNew.Visible = true;

                    //    string ImageUrl = ConfigurationManager.AppSettings["Passport_Upload_Path"].ToString() + ViewState["ImgPassport"].ToString().Trim();

                    //    dvPImg.Visible = true;
                    //    imgView.Src = ImageUrl;
                    //}
                    //imgVw_P.ImageUrl = Convert.ToString(ViewState["FileFullPath"]);
                    //imgVw_P.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void lnkPassportView0_Click(object sender, EventArgs e)
        {
            try
            {
                dvPImg.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }


        protected void lnkUploadNew_Click(object sender, EventArgs e)
        {
            try
            {
                imgView.Visible = false;
                trPassportDownload.Visible = false;
                trPassportUpload.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ddpPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadVendordetail(1);
        }

        protected void AdvocateDetails()
        {
            try
            {
                string Err = string.Empty;
                AdvocateMasters objAdvocateMaster = new AdvocateMasters();
                AdvocateMasterBal objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                int TotalRecord = 0;
                int StartPageIndex = 1;
                int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
                string Msg = "";


                PageSize.InnerText = pageSize_.ToString();

                dt = objAdvocateMasterBal.GetAdvocateDetails(objAdvocateMaster, ref Err);

                if (dt.Rows[0][0].ToString() != "")
                {
                    //lblGlCode.Text = dt.Rows[0]["GLCode"].ToString();
                    //lblSubGlCode.Text = dt.Rows[0]["SubGLCode"].ToString();
                    //objAdvocateMaster.GLCode = lblGlCode.Text;
                    //objAdvocateMaster.SubGLCode = lblSubGlCode.Text;
                    DataTable dtgl = objAdvocateMasterBal.GetGLAdvocateDetails(objAdvocateMaster, ref Err);

                    DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, "", ref TotalRecord, pageSize_, StartPageIndex, ref Msg);
                    if (dtVndor != null)
                    {
                        if (dtVndor.Rows.Count > 0)
                        {
                            gdVendorDtl.DataSource = dtVndor;
                            gdVendorDtl.DataBind();

                            PopulatePager(TotalRecord, 1);
                            TotalCount.InnerText = TotalRecord.ToString();
                            lblTotRec_1.InnerText = TotalRecord.ToString();



                        }
                        else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
                    }
                    else ShowMessage("Vendor Detail Not avaialable", Color.Blue);

                    //----------------------
                    if (dtgl.Rows.Count > 0)
                    {
                        //lblPartyCode.Text = lblSubGlCode.Text;
                        //lblName.Text = dtgl.Rows[0]["NAME"].ToString();
                        //lblCertificateName.Text = dtgl.Rows[0]["CERT_NAME"].ToString();
                        //lblPhone.Text = dtgl.Rows[0]["PHONE"].ToString();
                        //lblPremises.Text = dtgl.Rows[0]["PREMESIS"].ToString();
                        //lblPostBoxNo.Text = dtgl.Rows[0]["POSTBOX_NO"].ToString();
                        //lblRoadName.Text = dtgl.Rows[0]["ROAD_NAME"].ToString(); 
                        //lblPlaceLandMark.Text = dtgl.Rows[0]["PLACE_LANDMARK"].ToString();
                        //lblCITY_VILLAGE.Text = dtgl.Rows[0]["CITY_VILLAGE"].ToString();
                        //lblTALUK.Text = dtgl.Rows[0]["TALUK"].ToString(); 
                        //lblDISTRICT.Text = dtgl.Rows[0]["DISTRICT"].ToString();  //gvGlData.Rows[RowId].Cells[12].Text;
                        //lblSTATE.Text = dtgl.Rows[0]["STATE"].ToString();  //gvGlData.Rows[RowId].Cells[13].Text;
                        //lblPINCODE.Text = dtgl.Rows[0]["PINCODE"].ToString(); //gvGlData.Rows[RowId].Cells[14].Text;
                        //lblCST.Text = dtgl.Rows[0]["CST"].ToString(); //gvGlData.Rows[RowId].Cells[15].Text;
                        //lblST.Text = dtgl.Rows[0]["ST"].ToString(); //gvGlData.Rows[RowId].Cells[16].Text;
                        //lblCONTACT.Text = dtgl.Rows[0]["CONTACT"].ToString(); //gvGlData.Rows[RowId].Cells[17].Text;
                        //lblITAX_PAN.Text = dtgl.Rows[0]["ITAX_PAN"].ToString();
                    }
                    else if (dt.Rows.Count > 0)
                    {

                        //lblPartyCode.Text = lblSubGlCode.Text;//dtgl.Rows[0]["GL_CODE"].ToString();
                        //lblName.Text = dt.Rows[0]["FullName"].ToString();
                        //lblCertificateName.Text = "";// dt.Rows[0]["CERT_NAME"].ToString();
                        //lblPhone.Text = dt.Rows[0]["Mobileno"].ToString();
                        //lblPremises.Text = dt.Rows[0]["AD_Premise"].ToString();//gvGlData.Rows[RowId].Cells[6].Text;
                        //lblPostBoxNo.Text = dt.Rows[0]["AD_PostOfficeName"].ToString(); //gvGlData.Rows[RowId].Cells[7].Text;
                        //lblRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString(); //gvGlData.Rows[RowId].Cells[8].Text;
                        //lblPlaceLandMark.Text = dt.Rows[0]["AD_LandMark"].ToString(); //gvGlData.Rows[RowId].Cells[9].Text;
                        //lblCITY_VILLAGE.Text = dt.Rows[0]["City_Desc"].ToString(); //gvGlData.Rows[RowId].Cells[10].Text;
                        //lblTALUK.Text = dt.Rows[0]["Taluka_Desc"].ToString(); //gvGlData.Rows[RowId].Cells[11].Text;
                        //lblDISTRICT.Text = dt.Rows[0]["District_Desc"].ToString();  //gvGlData.Rows[RowId].Cells[12].Text;
                        //lblSTATE.Text = dt.Rows[0]["State_Desc"].ToString();  //gvGlData.Rows[RowId].Cells[13].Text;
                        //lblPINCODE.Text = dt.Rows[0]["Pincode"].ToString(); //gvGlData.Rows[RowId].Cells[14].Text;
                        //lblCST.Text = dt.Rows[0]["AD_CstNo"].ToString(); //gvGlData.Rows[RowId].Cells[15].Text;
                        //lblST.Text = dt.Rows[0]["AD_StNo"].ToString(); //gvGlData.Rows[RowId].Cells[16].Text;
                        //lblCONTACT.Text = dt.Rows[0]["Mobileno"].ToString(); //gvGlData.Rows[RowId].Cells[17].Text;
                        //lblITAX_PAN.Text = dt.Rows[0]["AD_PanNo"].ToString();
                    }
                    //--------------------------                   

                    string ImgPassport = dt.Rows[0]["f_FileName"].ToString() + dt.Rows[0]["f_FileExtnsion"].ToString();
                    ViewState["ImgPassport"] = ImgPassport;


                    ViewState["ADID"] = dt.Rows[0]["AD_ID"].ToString();
                    ViewState["StateID"] = dt.Rows[0]["State_Map_Code"].ToString();
                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();

                    objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();

                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void Page_Changed(object sender, EventArgs e)
        {
            int pageIndex = int.Parse((sender as LinkButton).CommandArgument);
            (sender as LinkButton).BackColor = System.Drawing.Color.Gray;
            // ViewState["CurrentPage"] = pageIndex;
            PageNumber.InnerText = pageIndex.ToString();

            LoadVendordetail(pageIndex);

        }
        private void LoadVendordetail(int pageIndex)
        {
            int TotalRecord = 0;
            int StartPageIndex = pageIndex;
            PageSize.InnerText = ddpPageSize.SelectedValue.Trim().ToString();
            int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
            string Msg = "";
            objAdvocateMaster = new AdvocateMasters();
            objAdvocateMasterBal = new AdvocateMasterBal();
            DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, "", ref TotalRecord, pageSize_, StartPageIndex, ref Msg);
            gdVendorDtl.DataSource = dtVndor;
            gdVendorDtl.DataBind();

            TotalCount.InnerText = TotalRecord.ToString();
            lblTotRec_1.InnerText = TotalRecord.ToString();
            PopulatePager(TotalRecord, StartPageIndex);
        }

        private void PopulatePager(int recordCount, int currentPage)
        {
            try
            {
                double dblPageCount = (double)((decimal)recordCount / decimal.Parse(ddpPageSize.SelectedValue.Trim()));
                int pageCount = (int)Math.Ceiling(dblPageCount);
                List<ListItem> pages = new List<ListItem>();
                if (pageCount > 0)
                {
                    PageNumber.InnerText = "1 of " + pageCount.ToString();
                    lblPageNo_1.InnerText = "1 of " + pageCount.ToString();

                    int cou = 0;
                    if (dblPageCount > 1)
                        cou = currentPage + 1;
                    else
                        cou = currentPage;

                    for (int i = currentPage; i <= cou; i++)
                    {

                        pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
                        if (i < pageCount)
                            pages.Add(new ListItem("|", "1", false));
                    }
                    pages.Add(new ListItem(pageCount.ToString(), pageCount.ToString(), true));

                    pages.Add(new ListItem("</br>", "1", false));

                    pages.Add(new ListItem("First", "1", currentPage != 1));
                    pages.Add(new ListItem("|", "1", false));


                    pages.Add(new ListItem("Next >>", (currentPage + 1).ToString(), currentPage < pageCount));
                    pages.Add(new ListItem("|", "1", false));



                    pages.Add(new ListItem("<< Previous", (currentPage - 1).ToString(), currentPage > 1));
                    pages.Add(new ListItem("|", "1", false));
                    pages.Add(new ListItem("Last", pageCount.ToString(), currentPage < pageCount));

                    PageNumber.InnerText = currentPage.ToString() + " of " + pageCount.ToString();
                    lblPageNo_1.InnerText = currentPage.ToString() + " of " + pageCount.ToString();
                }
                else
                {

                    PageNumber.InnerText = "0 of 0";
                    lblPageNo_1.InnerText = "0 of 0";
                    TotalCount.InnerText = "0";

                }
                rptPager.DataSource = pages;
                rptPager.DataBind();

                rptPager_1.DataSource = pages;
                rptPager_1.DataBind();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                ShowMessage(ex.Message, Color.Red);
            }
        }

        private void ShowMessage(string Msg, Color color)
        {
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = color;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Msg;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Fieldset1.Visible = true;
            if (string.IsNullOrEmpty(txtSearchVendor.Text))
            {
                ShowMessage("Please enter text for search Vendor Detail", Color.Blue);
                return;
            }
            LoadVendorSearch();
        }

        protected void LoadVendorSearch()
        {
            Fieldset1.Visible = true;
            string strSearchText = "";
            try
            {
                if (!string.IsNullOrEmpty(txtSearchVendor.Text))
                {
                    strSearchText = txtSearchVendor.Text;
                }
                string Err = string.Empty;
                AdvocateMasters objAdvocateMaster = new AdvocateMasters();
                AdvocateMasterBal objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                int TotalRecord = 0;
                int StartPageIndex = 1;
                int pageSize_ = Convert.ToInt32(ddpPageSize.SelectedValue.Trim());
                string Msg = "";

                PageSize.InnerText = pageSize_.ToString();

                DataTable dtVndor = objAdvocateMasterBal.GetVendorDetails(objAdvocateMaster, strSearchText, ref TotalRecord, pageSize_, StartPageIndex, ref Msg);

                if (dtVndor != null)
                {
                    if (dtVndor.Rows.Count > 0)
                    {
                        gdVendorDtl.DataSource = dtVndor;
                        gdVendorDtl.DataBind();

                        PopulatePager(TotalRecord, 1);
                        TotalCount.InnerText = TotalRecord.ToString();
                        lblTotRec_1.InnerText = TotalRecord.ToString();



                    }
                    else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
                }
                else ShowMessage("Vendor Detail Not avaialable", Color.Blue);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchVendor.Text = "";
            LoadVendorSearch();
        }

        protected void gdVendorDtl_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int iRow = Convert.ToInt32(e.CommandArgument.ToString().Trim());
                if (e.CommandName == "lnk")
                {
                    objAdvocateMaster = new AdvocateMasters();
                    AdvocateMasterBal bal = new AdvocateMasterBal();
                    string Msg = "";
                    string gdlbl_PartyCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_PartyCode")).Text.Trim();
                    string gdlbl_GlCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_GlCode")).Text.Trim();
                    string gdlbl_SubGLCode = ((Label)gdVendorDtl.Rows[iRow].FindControl("gdlbl_SubGLCode")).Text.Trim();
                    txtFirstName.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnNAME")).Value.Trim();
                    txtRoadName.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnROAD_NAME")).Value.Trim();
                    txtResidencePhoneNo.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnPHONE")).Value.Trim();
                    txtPinCode.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnPINCODE")).Value.Trim();
                    txtPremises.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnPREMESIS")).Value.Trim();
                    txtPanNo.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnITAX_PAN")).Value.Trim();
                    txtLandMark.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnPLACE_LANDMARK")).Value.Trim();
                    txtCstNo.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnCST")).Value.Trim();
                    txtStNo.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnST")).Value.Trim();
                    txtPostOfficeName.Text = ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnPOSTBOX_NO")).Value.Trim();
                    if (ddlState.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnSTATE")).Value.Trim()) != null && ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnSTATE")).Value.Trim() != "")
                    {
                        ddlState.ClearSelection();
                        ddlState.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnSTATE")).Value.Trim()).Selected = true;
                        ddlState.Enabled = false;
                    }
                    else
                    {
                        ddlState.Enabled = true;
                    }
                    GetDistrict();
                    if (ddlDistrict.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnDISTRICT")).Value.Trim()) != null && ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnDISTRICT")).Value.Trim() != "")
                    {
                        ddlDistrict.ClearSelection();
                        ddlDistrict.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnDISTRICT")).Value.Trim()).Selected = true;
                    }

                    GetTaluka();
                    if (ddlTaluka.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnTALUK")).Value.Trim()) != null && ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnTALUK")).Value.Trim() != "")
                    {
                        ddlTaluka.ClearSelection();
                        ddlTaluka.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnTALUK")).Value.Trim()).Selected = true;
                    }


                    GetVillage();
                    if (ddlVillage.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnCITY_VILLAGE")).Value.Trim()) != null && ((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnCITY_VILLAGE")).Value.Trim() != "")
                    {
                        ddlVillage.ClearSelection();
                        ddlVillage.Items.FindByText(((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnCITY_VILLAGE")).Value.Trim()).Selected = true;
                    }

                    if (((HiddenField)gdVendorDtl.Rows[iRow].FindControl("HdnSTATE")).Value.Trim() != "")
                    {
                        ddlDistrict.Enabled = false;
                        ddlTaluka.Enabled = false;
                        ddlVillage.Enabled = false;
                    }
                    else
                    {
                        ddlDistrict.Enabled = true;
                        ddlTaluka.Enabled = true;
                        ddlVillage.Enabled = true;
                    }
                    txtFirstName.Enabled = false;
                    txtRoadName.Enabled = false;
                    txtResidencePhoneNo.Enabled = false;
                    txtPinCode.Enabled = false;
                    txtPremises.Enabled = false;
                    txtPanNo.Enabled = false;
                    txtLandMark.Enabled = false;
                    txtCstNo.Enabled = false;
                    txtStNo.Enabled = false;
                    txtPostOfficeName.Enabled = false;

                    txtGLCode.Text = gdlbl_GlCode;
                    txtPartyCode.Text = gdlbl_PartyCode;
                    txtSubGLCode.Text = gdlbl_SubGLCode;
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    ViewState["GLCODE"] = gdlbl_GlCode;
                    ViewState["SUBGLCODE"] = gdlbl_SubGLCode;
                    ViewState["PartyCode"] = gdlbl_PartyCode;
                    objAdvocateMaster.Code = gdlbl_PartyCode;
                    objAdvocateMaster.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    objAdvocateMaster.CreatedIP = objUserLogin.LoginIP;
                    Fieldset1.Visible = false;
                    Fieldset2.Visible = true;
                }
            }
            catch (Exception EX)
            {

            }
        }


        protected void AdvocateDetailEdit()
        {
            try
            {
                string Err = string.Empty;
                objAdvocateMaster = new AdvocateMasters();
                objAdvocateMasterBal = new AdvocateMasterBal();
                DataTable dt = new DataTable();
                txtcode.Enabled = false;
                objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
                dt = objAdvocateMasterBal.GetAdvocateDetails(objAdvocateMaster, ref Err);
                fnDisable(false);
                if (dt.Rows[0][0].ToString() != "")
                {
                    objAdvocateMaster.GLCode = dt.Rows[0]["GLCode"].ToString();
                    objAdvocateMaster.SubGLCode = dt.Rows[0]["SubGLCode"].ToString();
                    DataTable dtgl = objAdvocateMasterBal.GetGLAdvocateDetails(objAdvocateMaster, ref Err);
                    //nilesh 26-8-2014
                    txtPassPortNo.Text = dt.Rows[0]["f_PassportNo"].ToString();

                    string ImgPassport = dt.Rows[0]["f_FileName"].ToString() + dt.Rows[0]["f_FileExtnsion"].ToString();
                    ViewState["ImgPassport"] = ImgPassport;
                    //

                    txtPanNo.Text = dt.Rows[0]["AD_PanNo"].ToString();
                    txtCstNo.Text = dt.Rows[0]["AD_CstNo"].ToString();
                    txtStNo.Text = dt.Rows[0]["AD_StNo"].ToString();
                    txtContactPerson.Text = dt.Rows[0]["AD_CompanyContactPerson"].ToString();
                    txtFirstName.Text = dt.Rows[0]["AD_FName"].ToString();
                    txtMiddleName.Text = dt.Rows[0]["AD_MName"].ToString();
                    txtLastName.Text = dt.Rows[0]["AD_LName"].ToString();
                    txtAadharNo.Text = dt.Rows[0]["f_AadharNo"].ToString();
                    txtGLCode.Text = dt.Rows[0]["GLCode"].ToString();
                    txtSubGLCode.Text = dt.Rows[0]["SubGLCode"].ToString();
                    txtPartyCode.Text = dt.Rows[0]["Vendor_Code"].ToString();
                    ViewState["ADID"] = dt.Rows[0]["AD_ID"].ToString();
                    ddlConstitution.ClearSelection();
                    ddlAdvocateType.ClearSelection();
                    ddlRegState.ClearSelection();
                    ddlFirmType.ClearSelection();
                    ddlConstitution.SelectedValue = dt.Rows[0]["AD_ConstitutionCd"].ToString();
                    ddlAdvocateType.SelectedValue = dt.Rows[0]["AD_Type"].ToString();
                    ddlRegState.SelectedValue = dt.Rows[0]["f_RegStateCd"].ToString();
                    ddlFirmType.SelectedValue = dt.Rows[0]["f_Firm_Type"].ToString();

                    txtCounsilNo.Text = dt.Rows[0]["f_BarCounsilNo"].ToString();
                    ViewState["FileFullPath"] = dt.Rows[0]["f_FileFullPath"].ToString();
                    if (!string.IsNullOrEmpty(dt.Rows[0]["f_FileFullPath"].ToString()))
                    {
                        ddlFirmType.ClearSelection();
                        ddlFirmType.SelectedValue = dt.Rows[0]["f_FileFullPath"].ToString();
                        trPassportUpload.Visible = false;
                        trPassportDownload.Visible = true;
                    }
                    else
                    {
                        trPassportUpload.Visible = true;
                        trPassportDownload.Visible = false;
                    }

                    txtPremises.Text = dt.Rows[0]["AD_Premise"].ToString();
                    txtPostOfficeName.Text = dt.Rows[0]["AD_PostOfficeName"].ToString();
                    txtRoadName.Text = dt.Rows[0]["AD_RoadName"].ToString();
                    txtLandMark.Text = dt.Rows[0]["AD_LandMark"].ToString();
                    txtPinCode.Text = dt.Rows[0]["Pincode"].ToString();
                    txtResidencePhoneNo.Text = dt.Rows[0]["ResidencePhno"].ToString();
                    txtMobileNo.Text = dt.Rows[0]["Mobileno"].ToString();
                    txtEmailId.Text = dt.Rows[0]["EmailId"].ToString();

                    ddlState.ClearSelection();
                    ddlState.SelectedValue = dt.Rows[0]["State_Map_Code"].ToString();
                    ViewState["StateID"] = dt.Rows[0]["State_Map_Code"].ToString();
                    GetDistrict();
                    ddlDistrict.ClearSelection();
                    ddlDistrict.SelectedValue = dt.Rows[0]["District_Geo_ID"].ToString();
                    GetTaluka();
                    ViewState["TalukaID"] = dt.Rows[0]["Taluka_Geo_ID"].ToString();
                    ddlTaluka.ClearSelection();
                    ddlTaluka.SelectedValue = Convert.ToString(ViewState["TalukaID"]);

                    GetVillage();
                    ViewState["VillageID"] = dt.Rows[0]["Village_Geo_ID"].ToString();
                    ddlVillage.ClearSelection();
                    ddlVillage.SelectedValue = Convert.ToString(ViewState["VillageID"]);

                    //txtStartDate.Text = Convert.ToDateTime(dt.Rows[0]["Start_Date"].ToString()).ToString("dd/MM/yyyy");
                    //txtEndDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    txtcode.Text = dt.Rows[0]["f_Advocate_Seq"].ToString();
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chlDisable.Checked = true;
                        chlDisable.Enabled = false;
                    }
                    else
                    {
                        chlDisable.Checked = false;
                    }
                    objAdvocateMaster.Code = Request.QueryString["SeqCode"].ToString();
                    dt = objAdvocateMasterBal.GetJuriAdvocateLink(objAdvocateMaster, ref Err);
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}