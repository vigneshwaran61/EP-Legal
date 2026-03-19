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
namespace AkshPatal.Master.Legal
{
    public partial class CourtType : System.Web.UI.Page
    {
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        CourtTypes objCourtTypes = null;
        CourtTypesBal objCourtTypesBal = null;
        //Sequence.WebService objSequence = new Sequence.WebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            string Err = string.Empty;
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            MaserEventDefination();
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                try
                {
                    BindNP();
                    if (Request.QueryString["SEQCode"] != null)
                    {
                        lblFormName.Text = "CourtType - Edit";
                        lable1.Visible = true;
                        lblDisable.Visible = true;
                        chkctDisable.Visible = true;
                        CourtTypeDetails(ref Err);
                        txtctDetail.Focus();
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "CourtType - Add";
                        lblCode.Visible = false;
                        Label1.Visible = false;
                        txtctCode.Visible = false;
                    }
                    else
                    {
                        Session["Event"] = "";
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                }
            }

        }

        #region MasterEvent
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
            lblFormName.Text = "CourtType - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
            string Err = string.Empty;
            if (Request.QueryString["SEQCODE"] == null || Request.QueryString["SEQCODE"] == "")
            {
                //if (txtctCode.Text == "")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Code.";

                //}
                if (txtctName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Name.";

                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = " Please select Nature of Proceeding.";

                }
                else if (ddlCaseDescription.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Case Descrition.";
                }
                //else if (ddlCourtType.SelectedValue == "0")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Court Type.";
                //}
                //else if (ddlCityType.SelectedValue == "0")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select City Type.";
                //}
                else if (validEndDate())
                {
                    Insert();
                }
            }
            else if (Request.QueryString["SEQCODE"] != null || Request.QueryString["SEQCODE"] != "")
            {
                if (txtctCode.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Code.";

                }
                else if (txtctName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Name.";
                }
                else if (ddlNatureProceeding.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = " Please select Nature of Proceeding.";

                }
                else if (ddlCaseDescription.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please select Case Descrition.";
                }
                else if (chkctDisable.Checked)
                {
                    if (txtDate.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {
                        CourtTypeUpdate();
                    }
                }
                else if (validEndDate())
                {
                    CourtTypeUpdate();
                }
            }
        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx");
        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "CourtType - Search";
        }

        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "CourtType - Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }

        #endregion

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

        protected void Insert()
        {
            try
            {
                string Err = string.Empty;
                objCourtTypes = new CourtTypes();
                objCourtTypesBal = new CourtTypesBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                objCourtTypes.Code = "";
                objCourtTypes.Name = txtctName.Text;
                objCourtTypes.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                objCourtTypes.CaseDescriptionCode = ddlCaseDescription.SelectedValue.ToString();

                //objCourtTypes.CourtTypeCode = ddlCourtType.SelectedValue.ToString();
                //objCourtTypes.CityTypeCode = ddlCityType.SelectedValue.ToString();

                DataTable dtName = objCourtTypesBal.CheckCourtTypeExist(objCourtTypes, ref Err);
                if (Convert.ToBoolean(dtName.Rows[0][0]) == false)
                {
                    //objCourtTypes.Code = txtctCode.Text;
                    //objCourtTypes.Name = "";
                    //DataTable dtCode = objCourtTypesBal.CheckCourtTypeExist(objCourtTypes, ref Err);
                    //if (Convert.ToBoolean(dtCode.Rows[0][0]) == false)
                    //{                       
                    if (Convert.ToString(objUserLogin.UserId) != null)
                    {
                        ViewState["UserID"] = objUserLogin.UserId;
                    }
                    ViewState["SequenceNo"] = 0;// objSequence.GetLegalSequenceForCourtType();
                    txtctCode.Text = "CUT" + ViewState["SequenceNo"];
                    objCourtTypes.Name = txtctName.Text;
                    objCourtTypes.Code = txtctCode.Text;
                    objCourtTypes.ABR = "CUT";
                    objCourtTypes.SEQ = Convert.ToInt32(ViewState["SequenceNo"]);
                    objCourtTypes.SEQCODE = objCourtTypes.ABR + objCourtTypes.SEQ.ToString();
                    objCourtTypes.Description = txtctDetail.Text;
                    objCourtTypes.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();

                    //objCourtTypes.CourtTypeCode = ddlCourtType.SelectedValue.ToString();
                    //objCourtTypes.CourtTypeDesc = ddlCourtType.SelectedItem.ToString();
                    //objCourtTypes.CityTypeCode = ddlCityType.SelectedValue.ToString();
                    //objCourtTypes.CityTypeDesc = ddlCityType.SelectedItem.ToString();


                    objCourtTypes.CaseDescriptionCode = ddlCaseDescription.SelectedValue.ToString();
                    objCourtTypes.StartDate = DateTime.Now;
                    objCourtTypes.EndDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                    objCourtTypes.CreatedBy = Convert.ToString(objUserLogin.UserName);
                    objCourtTypes.CreatedIP = objUserLogin.LoginIP;
                    objCourtTypes.CreatedByUName = objUserLogin.EntityName;
                    objCourtTypes.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    objCourtTypes.CreatedType = Convert.ToString(objUserLogin.EntityType);

                    if (chkctDisable.Checked == false)
                    {
                        objCourtTypes.Active = true;
                    }
                    else
                    {
                        objCourtTypes.Active = chkctDisable.Checked;
                    }
                    objCourtTypes.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    objCourtTypes.FormCode = objUserLogin.FormIDCode;
                    string strSeq = string.Empty;
                    int Result = objCourtTypesBal.SaveCourtType(objCourtTypes, ref Err, ref strSeq);
                    if (Result == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed : " + Err.ToString();
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Type Added Successfully with Code : " + strSeq;
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                    //}
                    //else
                    //{
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Type Code Already Exist";
                    //}
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Type Name Already Exist";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void CourtTypeUpdate()
        {
            try
            {
                string Err = string.Empty;
                objCourtTypes = new CourtTypes();
                objCourtTypesBal = new CourtTypesBal();
                objUserLogin = (UserLogin)Session["objUserLogin"];
                DataTable dt = new DataTable();

                if (Convert.ToString(objUserLogin.UserId) != null)
                {
                    ViewState["UserID"] = objUserLogin.UserId;
                }
                objCourtTypes.StartDate = DateTime.Now;
                objCourtTypes.EndDate = DateTime.ParseExact("01/01/2999", "dd/MM/yyyy", null);
                objCourtTypes.Name = txtctName.Text;
                objCourtTypes.SEQCODE = Request.QueryString["SEQCode"];
                objCourtTypes.Description = txtctDetail.Text;
                objCourtTypes.NatureProceedingCode = ddlNatureProceeding.SelectedValue.ToString();
                objCourtTypes.CaseDescriptionCode = ddlCaseDescription.SelectedValue.ToString();
                objCourtTypes.UpdatedBy = Convert.ToString(objUserLogin.UserName);
                objCourtTypes.UpdatedByUName = objUserLogin.EntityName;

                objCourtTypes.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                objCourtTypes.UpdatedType = Convert.ToString(objUserLogin.EntityType);
                objCourtTypes.UpdatedIP = objUserLogin.LoginIP;

                //objCourtTypes.CourtTypeCode = ddlCourtType.SelectedValue.ToString();
                //objCourtTypes.CourtTypeDesc = ddlCourtType.SelectedItem.ToString();
                //objCourtTypes.CityTypeCode = ddlCityType.SelectedValue.ToString();
                //objCourtTypes.CityTypeDesc = ddlCityType.SelectedItem.ToString();

                if (chkctDisable.Checked == false)
                {
                    objCourtTypes.Active = true;
                }
                else
                {
                    objCourtTypes.Active = false;
                }
                objCourtTypes.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                objCourtTypes.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                objCourtTypes.FormCode = objUserLogin.FormIDCode;
                if (chkctDisable.Checked == true)
                {
                    objCourtTypes.Code = txtctCode.Text;
                    dt = objCourtTypesBal.CheckDependency(objCourtTypes, ref Err);
                    if (dt.Rows.Count == 0)
                    {
                        int result = objCourtTypesBal.CourtTypeUpdate(objCourtTypes, ref Err);
                        if (result == 0)
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed-" + Err;
                        }
                        else
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Type Updated Successfully with Code : " + Request.QueryString["SEQCode"];
                            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        }
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Remove This CourtType from CourtName";
                    }
                }
                else
                {
                    int result = objCourtTypesBal.CourtTypeUpdate(objCourtTypes, ref Err);
                    if (result == 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Failed-" + Err;
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Court Type Updated Successfully with Code : " + Request.QueryString["SEQCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }
        }

        protected void CourtTypeDetails(ref String Err)
        {
            try
            {
                DataTable dt = new DataTable();
                objCourtTypes = new CourtTypes();
                objCourtTypesBal = new CourtTypesBal();
                txtctCode.Enabled = false;
                //txtctName.Enabled = false;
                objUserLogin = (UserLogin)Session["objUserLogin"];
                ViewState["SEQCODE"] = Request.QueryString["SEQCODE"].ToString();
                objCourtTypes.Code = Convert.ToString(ViewState["SEQCODE"]);
                dt = objCourtTypesBal.CourtTypeView(objCourtTypes, ref Err);

                if (dt.Rows[0][0].ToString() != "")
                {
                    txtctName.Text = dt.Rows[0]["CT_Name"].ToString();
                    txtctDetail.Text = dt.Rows[0]["CT_Desc"].ToString();
                    txtctCode.Text = dt.Rows[0]["CT_Code"].ToString();
                    //DropDownBranch.SelectedItem.Text = dt.Rows[0]["Branch_Name"].ToString();
                    ddlNatureProceeding.SelectedValue = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();
                    BindCaseDesc();
                    ddlCaseDescription.SelectedValue = dt.Rows[0]["f_CaseDescription_Seq"].ToString();
                    //BindCourtType();
                    //ddlCourtType.SelectedValue = dt.Rows[0]["f_Court_Type_Code"].ToString();
                    //BindCityType();
                    //ddlCityType.SelectedValue = dt.Rows[0]["f_CityType_Code"].ToString();
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                    {
                        chkctDisable.Checked = true;
                        chkctDisable.Enabled = false;
                    }
                    else
                    {
                        chkctDisable.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ex.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
            }

        }

        protected void chkctDisable_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (chkctDisable.Checked)
            //    {
            //        lblDate.Visible = true;
            //        txtDate.Visible = true;
            //        imgDate.Visible = true;
            //        Label3.Visible = true;
            //    }
            //    else
            //    {
            //        lblDate.Visible = false;
            //        txtDate.Visible = false;
            //        imgDate.Visible = false;
            //        Label3.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{


            //}
        }

        bool validEndDate()
        {
            bool valid = true;
            if (string.IsNullOrEmpty(txtDate.Text.Trim()))
            {
                valid = false;
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please provide active till date.";
            }
            else
            {
                DateTime endDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                if (endDate > DateTime.Now)
                    valid = true;
                else
                {
                    valid = false;
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Active till date should be greater than today's date.";
                }
            }
            return valid;
        }

        private DataTable GetNaturePreceding()
        {
            string Err = string.Empty;
            objCourtTypesBal = new CourtTypesBal();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objCourtTypesBal.GetNaturePreceding(ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
            }
            finally
            {

            }
            return dTable;
        }

        private DataTable GetCaseDesc()
        {
            if (ddlNatureProceeding.SelectedValue != "")
            {
                string Err = string.Empty;
                objCourtTypesBal = new CourtTypesBal();
                objCourtTypes = new CourtTypes();
                DataTable dTable = new DataTable();
                objCourtTypes.NatureProceedingCode = ddlNatureProceeding.SelectedValue;
                try
                {
                    dTable = objCourtTypesBal.GetCaseDescription(objCourtTypes, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                catch (Exception ee)
                {
                    ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
                }
                finally
                {
                    objCourtTypesBal = null;
                }
                return dTable;
            }
            else
                return null;
        }

        private void BindNP()
        {
            ddlNatureProceeding.DataSource = GetNaturePreceding();
            ddlNatureProceeding.DataValueField = "NP_Code";
            ddlNatureProceeding.DataTextField = "NP_Name";
            ddlNatureProceeding.DataBind();
        }

        private void BindCaseDesc()
        {
            ddlCaseDescription.Items.Clear();
            ListItem li = new ListItem();
            li.Value = "0";
            li.Text = "Please select";
            ddlCaseDescription.Items.Add(li);
            ddlCaseDescription.DataSource = GetCaseDesc();
            ddlCaseDescription.DataTextField = "CD_Name";
            ddlCaseDescription.DataValueField = "CD_Code";
            ddlCaseDescription.ToolTip = "Select Case Description";
            ddlCaseDescription.DataBind();
        }

        protected void ddlNatureProceeding_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindCaseDesc();
        }

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BindCourtType();
        }

        protected void ddlCourtType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BindCityType();
        }

        //protected void BindCourtType()
        //{
        //    List<CourtTypeData> CourtTypeData = new List<CourtTypeData>();
        //    CourtTypeData.Add(new CourtTypeData() { Id = "0", Category = "Please Select" });
        //    CourtTypeData.Add(new CourtTypeData() { Id = "CST", Category = "State" });
        //    CourtTypeData.Add(new CourtTypeData() { Id = "CDT", Category = "District" });

        //    ddlCourtType.DataSource = CourtTypeData;
        //    ddlCourtType.Items.Clear();
        //    ddlCourtType.DataTextField = "Category";
        //    ddlCourtType.DataValueField = "Id";
        //    ddlCourtType.DataBind();
        //    ddlCourtType.ToolTip = "Select Court Type";
        //}


        //protected void BindCityType()
        //{
        //    List<CityTypeData> CityTypeData = new List<CityTypeData>();
        //    CityTypeData.Add(new CityTypeData() { Id = "0", Category = "Please Select" });
        //    CityTypeData.Add(new CityTypeData() { Id = "CMT", Category = "Metro" });
        //    CityTypeData.Add(new CityTypeData() { Id = "CNT", Category = "Non Metro" });

        //    ddlCityType.DataSource = CityTypeData;
        //    ddlCityType.Items.Clear();
        //    ddlCityType.DataTextField = "Category";
        //    ddlCityType.DataValueField = "Id";
        //    ddlCityType.DataBind();
        //    ddlCityType.ToolTip = "Select Court Type";
        //}

        public class CourtTypeData
        {
            public string Category { get; set; }
            public string Id { get; set; }
        }

        public class CityTypeData
        {
            public string Category { get; set; }
            public string Id { get; set; }
        }
    }
}