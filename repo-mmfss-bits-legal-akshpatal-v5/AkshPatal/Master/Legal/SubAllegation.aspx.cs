using System;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using System.Configuration;
//using ErrorLogwithPage;


namespace AkshPatal.Master.Legal
{
    public partial class SubAllegation : System.Web.UI.Page
    {
        Alligations AGO = null;
        AllegationBal objAllegationBal = null;
        UserLogin objUserLogin = new UserLogin();
        HttpSessionState objsession = null;
        Common objCommon = null;
        //MFEKA_Sequence.MFEKA_SEQ_Service objMFEKA_Seq = new MFEKA_Sequence.MFEKA_SEQ_Service();
        // Sequence.WebService objsequence = new Sequence.WebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {
                try
                {
                    BindNP();
                    //BindAllegationMst();
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        Get_sub_Alligationtl(Convert.ToString(Request.QueryString["SeqCode"]));
                        lblFormName.Text = "SubAllegation - Edit";
                        tr1.Visible = true;
                        lblActive.Visible = true;
                        Label1.Visible = true;
                        cbActive.Visible = true;
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "SubAllegation - Add";
                        lblCode.Visible = false;
                        Label2.Visible = false;
                        txtcode.Visible = false;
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
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                }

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

        public void BindAllegationMst()
        {
            string Err = string.Empty;
            objAllegationBal = new AllegationBal();
            DataTable dTable = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            AGO = new Alligations();
            AGO.NP_Seq = ddlNatureProceeding.SelectedValue.ToString();
            AGO.CD_Seq = ddlCaseDescription.SelectedValue.ToString();
            try
            {
                dTable = objAllegationBal.GetAllegation_Details(AGO, ref Err);
                ddlAllegationName.DataSource = dTable;
                ddlAllegationName.DataTextField = "ALL_Name";
                ddlAllegationName.DataValueField = "Allegation_Seq";
                ddlAllegationName.DataBind();
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.ToString();
            }
        }

        private DataTable GetNaturePreceding()
        {
            string Err = string.Empty;
            objAllegationBal = new AllegationBal();
            DataTable dTable = new DataTable();
            try
            {
                dTable = objAllegationBal.GetNaturePreceding(ref Err);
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

        private void BindNP()
        {
            ddlNatureProceeding.DataSource = GetNaturePreceding();
            ddlNatureProceeding.DataValueField = "NP_Code";
            ddlNatureProceeding.DataTextField = "NP_Name";
            ddlNatureProceeding.DataBind();
        }

        private DataTable GetCaseDesc()
        {
            objCommon = new Common();
            if (ddlNatureProceeding.SelectedValue != "")
            {
                string Err = string.Empty;
                objAllegationBal = new AllegationBal();
                AGO = new Alligations();
                DataTable dTable = new DataTable();
                AGO.NatureProceedingCode = ddlNatureProceeding.SelectedValue;
                try
                {
                    dTable = objAllegationBal.GetCaseDescription(AGO, ref Err);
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
                    objAllegationBal = null;
                }

                return dTable;
            }
            else
                return null;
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

        protected void ddlCaseDescription_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ddlAllegationName.Items.Clear();
            ddlAllegationName.Items.Insert(0, "Please Select");
            BindAllegationMst();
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
            lblFormName.Text = "Sub Allegation - Add";
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

            if (Request.QueryString["SeqCode"] == null || Request.QueryString["seqCode"] == "")
            {
                //if (txtcode.Text == "")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Alligation Code.";

                //}
                if (ddlAllegationName.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Alligation Name.";

                }
                else if (txtName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter SubAlligation Name.";

                }
                else if (validEndDate())
                {
                    int Res = Insert();
                    if (Res == 3)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Name already exits..";
                    }
                    else if (Res == 2)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Code already exits..";
                    }
                    else if (Res > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Added Successfully With Code : " + ViewState["SequenceNo"].ToString();
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {
                if (txtcode.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter SubAlligation Code.";

                }
                else if (txtName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter SubAlligation Name.";

                }
                else if (ddlAllegationName.SelectedValue == "0")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Alligation Name.";

                }
                else if (cbActive.Checked)
                {
                    if (txtDate.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {
                        int Res = Update();
                        if (Res > 0)
                        {
                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        }
                    }
                }
                else if (validEndDate())
                {
                    int Res = Update();
                    if (Res > 0)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Updated Successfully with Code : " + Request.QueryString["SeqCode"];
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }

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
            lblFormName.Text = "SubAllegation - Search";
        }
        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }
        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "SubAllegation - Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }
        #endregion

        public int Insert()
        {
            AGO = new Alligations();
            objAllegationBal = new AllegationBal();
            objCommon = new Common();
            DataTable dt = new DataTable();
            DataTable dtable = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            int Res = 0;
            try
            {
                AGO.SubAllegationName = txtName.Text;
                AGO.Code = "2";
                AGO.AllSequenceNo = ddlAllegationName.SelectedValue.ToString();
                dtable = objAllegationBal.IsExist_sub_Allegation(AGO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                {
                    //AGO.AllegationName = txtName.Text.Trim();
                    //AGO.Code = "1";
                    //dtable = objAllegationBal.IsExistAllegation(AGO, ref Err);
                    //((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    //if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                    //{
                    ViewState["SequenceNo"] = 0;// objMFEKA_Seq.GET_LGL_SUBALLEGATION_SEQ();
                    txtcode.Text = "SAL" + ViewState["SequenceNo"].ToString();
                    AGO.AllSequenceNo = ddlAllegationName.SelectedValue;
                    AGO.SubAllegationName = txtName.Text;
                    AGO.Code = txtcode.Text;//string.Empty;
                    AGO.AllAbr = "SAL";
                    AGO.SubAllSequenceNo = "SAL" + ViewState["SequenceNo"].ToString();
                    AGO.Seq = Convert.ToInt32(ViewState["SequenceNo"]);
                    AGO.SubAllegationDesc = txtDetails.Text;

                    if (cbActive.Checked)
                    {
                        AGO.Active = false;
                    }
                    else
                    {
                        AGO.Active = true;
                    }
                    AGO.CreatedIP = objUserLogin.LoginIP;
                    AGO.CreatedBy = objUserLogin.UserName;
                    AGO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    AGO.FormCode = objUserLogin.FormIDCode;
                    AGO.CreatedByUName = objUserLogin.EntityName;
                    AGO.CreatedID = Convert.ToString(objUserLogin.EntityID);
                    AGO.CreatedType = Convert.ToString(objUserLogin.EntityType);
                    AGO.EndDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                    string strSEQ = string.Empty;
                    int result = objAllegationBal.Save_SubAllegation(AGO, ref Err, ref strSEQ);
                    ViewState["SequenceNo"] = strSEQ;
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (result > 0)
                    {
                        Res = 1;
                    }
                    //}
                    //else
                    //{
                    //    Res = 2;
                    //}
                }
                else
                {
                    Res = 3;
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }

            return Res;
        }

        public int Update()
        {
            objCommon = new Common();
            AGO = new Alligations();
            objAllegationBal = new AllegationBal();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            DataTable dtable = new DataTable();
            string Err = string.Empty;
            int Res = 0;
            try
            {
                AGO.SubAllSequenceNo = Request.QueryString["SeqCode"];
                AGO.SubAllegationName = txtName.Text;
                AGO.Code = txtcode.Text;

                dtable = objAllegationBal.Check_Update_sub_Allegation_dtl(AGO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                {
                    AGO.AllSequenceNo = ddlAllegationName.SelectedValue;
                    AGO.SubAllSequenceNo = Request.QueryString["SeqCode"];
                    AGO.SubAllegationDesc = txtDetails.Text;

                    if (cbActive.Checked)
                    {
                        AGO.Active = false;
                    }
                    else
                    {
                        AGO.Active = true;
                    }
                    AGO.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                    AGO.UpdatedIP = objUserLogin.LoginIP;
                    AGO.UpdatedBy = objUserLogin.UserName;
                    AGO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    AGO.FormCode = objUserLogin.FormIDCode;
                    AGO.UpdatedByUName = objUserLogin.EntityName;

                    AGO.UpdatedID = Convert.ToString(objUserLogin.EntityID);
                    AGO.UpdatedType = Convert.ToString(objUserLogin.EntityType);

                    Res = objAllegationBal.Modified_SubAllegation(AGO, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "SubAllegation Name already exits..";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }

            return Res;
        }

        public void Get_sub_Alligationtl(string strCode)
        {
            string Err = string.Empty;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            //txtName.Enabled = false;
            txtcode.Enabled = false;
            objAllegationBal = new AllegationBal();
            AGO = new Alligations();
            DataTable dt = new DataTable();
            ViewState["SeqCode"] = Request.QueryString["SeqCode"].ToString();
            AGO.SubAllSequenceNo = Convert.ToString(ViewState["SeqCode"]);
            dt = objAllegationBal.Get_Sub_AllegationByCode(AGO, ref Err);
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            try
            {
                if (dt.Rows[0][0].ToString() != "")
                {
                    txtName.Text = dt.Rows[0]["ALL_Name"].ToString();
                    txtDetails.Text = dt.Rows[0]["ALL_Desc"].ToString();
                    txtcode.Text = dt.Rows[0]["Code"].ToString();
                    DataTable dtNPCD = new DataTable();
                    AGO.AllSequenceNo = dt.Rows[0]["f_Mst_Allegation_Seq"].ToString();
                    dtNPCD = objAllegationBal.Get_NPCD_SubAllegation(AGO, ref Err);
                    if (dtNPCD.Rows.Count > 0)
                    {
                        ddlNatureProceeding.SelectedValue = dtNPCD.Rows[0]["f_NatureProceeding_Seq"].ToString();
                        BindCaseDesc();
                        ddlCaseDescription.SelectedValue = dtNPCD.Rows[0]["f_CaseDescription_Seq"].ToString();
                        BindAllegationMst();
                        ddlAllegationName.SelectedValue = dt.Rows[0]["f_Mst_Allegation_Seq"].ToString();
                    }
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == true)
                    {
                        cbActive.Checked = false;
                    }
                    else
                    {
                        cbActive.Checked = true;
                        cbActive.Enabled = false;
                        txtcode.Enabled = false;
                        txtName.Enabled = false;
                    }
                }
                else
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
                }
            }
            catch (Exception ee)
            {
                ErrorLog.ErrorDesc(objUserLogin.EntityName, ee.Message.ToString(), objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
        }

        protected void cbActive_CheckedChanged(object sender, System.EventArgs e)
        {
            //try
            //{
            //    if (cbActive.Checked)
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
            //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            //    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();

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
    }
}