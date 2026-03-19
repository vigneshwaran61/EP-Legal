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
using System.Globalization;

namespace AkshPatal.Master.Legal
{
    public partial class NatureProceeding : System.Web.UI.Page
    {
        NatureProceedings NBO = null;
        NatureProceedingBal objNatureProceedingBal = null;
        HttpSessionState objsession = null;
        UserLogin objUserLogin = new UserLogin();
        Sequence.WebService objSequence = new Sequence.WebService();
        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            objsession = HttpContext.Current.Session;
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            MaserEventDefination();
            if (!IsPostBack)
            {
                objUserLogin = (UserLogin)Session["objUserLogin"];
                try
                {
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    if (Request.QueryString["SeqCode"] != null)
                    {
                        NatureProceedingDetails();
                        lblNPActive.Visible = true;
                        cbNPActive.Visible = true;
                        Label1.Visible = true;
                        lblFormName.Text = "Nature Proceeding - Edit";
                    }
                    else if (Convert.ToString(Session["Event"]) == " : Add")
                    {
                        lblFormName.Text = "Nature Proceeding - Add";
                        lblNPCode.Visible = false;
                        Label2.Visible = false;
                        txtNPCode.Visible = false;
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
        #endregion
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
            lblFormName.Text = "Nature Proceeding - Add";
        }
        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {
            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

            if (Request.QueryString["SeqCode"] == null || Request.QueryString["SeqCode"] == "")
            {
                //if (txtNPCode.Text == "")
                //{
                //    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter Nature Proceeeding Code.";
                //}
                if (txtNPName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Nature Proceeeding Name.";

                }
                else if (validEndDate())
                {
                    int Res = Insert();
                    if (Res == 3)
                    {

                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Proceeding Name already exits..";
                    }
                    else if (Res == 2)
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Proceeding Code already exits..";

                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Nature Proceeding Added Successfully with Code : " + ViewState["Natureseq"].ToString();
                        Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    }
                }
            }
            else if (Request.QueryString["SeqCode"] != null || Request.QueryString["SeqCode"] != "")
            {
                if (txtNPCode.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Nature Proceeeding Code.";

                }
                else if (txtNPName.Text == "")
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Enter  Nature Proceeeding Code.";

                }
                else if (cbNPActive.Checked)
                {
                    if (txtDate.Text == "")
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Please Select Date For Deactivation.";
                    }
                    else if (validEndDate())
                    {

                        int Res = Update();
                        if (Res == 1)
                        {

                            ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Nature Proceeding Updated Successfully with Code :" + Request.QueryString["SeqCode"]; ;
                            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                        }
                    }
                }
                else if (validEndDate())
                {
                    int Res = Update();
                    if (Res == 1)
                    {

                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Nature Proceeding Updated Successfully with Code :" + Request.QueryString["SeqCode"]; ;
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
            lblFormName.Text = "Nature Proceeding - Search";
        }
        protected void Master_ReportBtnClicked(object sender, EventArgs e)
        {

        }
        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            lblFormName.Text = "Nature Proceeding - Search";
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
        }
        #endregion
        #region Function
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
        public int Insert()
        {
            NBO = new NatureProceedings();
            objNatureProceedingBal = new NatureProceedingBal();
            DataTable dt = new DataTable();
            DataTable dtable = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            int Res = 0;
            try
            {
                NBO.Name = txtNPName.Text;
                NBO.Code = "2";
                dtable = objNatureProceedingBal.IsExistNatureProceeding(NBO, ref Err);
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                {
                    //NBO.Name = txtNPCode.Text;
                    //NBO.Code = "1";
                    //dtable = objNatureProceedingBal.IsExistNatureProceeding(NBO, ref Err);
                    //((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    //((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    //if (Convert.ToBoolean(dtable.Rows[0][0]) == false)
                    //{
                    //ViewState["SequenceNo"] = objSequence.GetLegalSequenceForNatureProcedure();
                    txtNPCode.Text = null; ;// "NTP" + Convert.ToString(ViewState["SequenceNo"]);
                    NBO.Name = txtNPName.Text;
                    NBO.Code = txtNPCode.Text;
                    NBO.ABR = "NTP";
                    NBO.SEQ = 0;// Convert.ToInt32(ViewState["SequenceNo"]);
                    NBO.SEQCODE = null;// NBO.ABR + NBO.SEQ.ToString();
                                       //ViewState["Natureseq"] = NBO.SEQCODE.ToString();
                    NBO.Description = txtNPDescription.Text;
                    if (cbNPActive.Checked == true)
                    {
                        NBO.Active = false;
                    }
                    else
                    {
                        NBO.Active = true;
                    }
                    NBO.CreatedIP = objUserLogin.LoginIP;
                    NBO.CreatedBy = objUserLogin.UserName;
                    NBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                    NBO.FormCode = objUserLogin.FormIDCode;
                    NBO.CreatedByUName = objUserLogin.EntityName;

                    // Coded by Vinayak Pevekar 12 mar 12
                    // Start
                    NBO.CreatedID = objUserLogin.EntityID;
                    NBO.CreatedType = objUserLogin.EntityType;
                    NBO.EndDate = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null); //DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", null);
                                                                                                // Finish

                    string strSeq = string.Empty;
                    int result = objNatureProceedingBal.SaveNatureProceeding(NBO, ref Err, ref strSeq);
                    ViewState["Natureseq"] = strSeq;
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                    if (Err != "")
                    {
                        ErrorLog.ErrorDesc(objUserLogin.EntityName, Err, objUserLogin.FormIDCode, Convert.ToString(ConfigurationManager.AppSettings["ErrorLog"]));
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = Err;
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
        public void GetNatureProceedingdtl(string strCode)
        {
            try
            {
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
        }
        private string convertTo_MMDDYYYY(string sDate)
        {
            string sMMDDYYYY = sDate;

            return sMMDDYYYY;
        }
        protected void NatureProceedingDetails()
        {
            string Err = string.Empty;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
            objNatureProceedingBal = new NatureProceedingBal();
            NBO = new NatureProceedings();
            DataTable dt = new DataTable();
            ViewState["SeqCode"] = Request.QueryString["SeqCode"].ToString();
            NBO.SEQCODE = Convert.ToString(ViewState["SeqCode"]);
            dt = objNatureProceedingBal.GetNPBYCode(NBO, ref Err);
            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
            ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
            try
            {
                if (dt.Rows[0][0].ToString() != "")
                {
                    txtDate.Text = Convert.ToDateTime(dt.Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                    txtNPName.Text = dt.Rows[0]["NP_Name"].ToString();
                    txtNPDescription.Text = dt.Rows[0]["NP_Discription"].ToString();
                    txtNPCode.Text = dt.Rows[0]["f_NatureProceeding_Seq"].ToString();

                    if (Convert.ToBoolean(dt.Rows[0]["Active"].ToString()) == false)
                        cbNPActive.Checked = true;
                    else
                        cbNPActive.Checked = false;
                    txtNPCode.Enabled = false;
                    //txtNPName.Enabled = false;
                }
                else
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Record Not Found!";
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
            }
            finally
            {
            }
        }
        public int Update()
        {
            NBO = new NatureProceedings();
            objNatureProceedingBal = new NatureProceedingBal();
            DataTable dt = new DataTable();
            DataTable dtable = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            int Res = 0;
            try
            {

                NBO.Name = txtNPName.Text;
                NBO.Code = txtNPCode.Text;
                NBO.Description = txtNPDescription.Text;
                NBO.SEQCODE = Convert.ToString(ViewState["SeqCode"]);
                if (cbNPActive.Checked == true)
                {
                    NBO.Active = false;
                }
                else
                {
                    NBO.Active = true;
                }
                NBO.EndDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", null);
                NBO.UpdatedIP = objUserLogin.LoginIP;
                NBO.UpdatedBy = objUserLogin.UserName;
                NBO.SessionID = Convert.ToInt32(objUserLogin.SessionID);
                NBO.FormCode = objUserLogin.FormIDCode;
                NBO.UpdatedByUName = objUserLogin.EntityName;

                // Coded by Vinayak Pevekar 12 mar 12
                // Start
                NBO.UpdatedID = objUserLogin.EntityID;
                NBO.UpdatedType = objUserLogin.EntityType;
                // Finish

                if (cbNPActive.Checked == true)
                {
                    NBO.Val = "1";
                    dt = objNatureProceedingBal.CheckDependency(NBO, ref Err);
                    if (dt.Rows.Count == 0)
                    {
                        NBO.Val = "2";
                        dt = objNatureProceedingBal.CheckDependency(NBO, ref Err);
                        if (dt.Rows.Count == 0)
                        {
                            NBO.Val = "3";
                            dt = objNatureProceedingBal.CheckDependency(NBO, ref Err);
                            if (dt.Rows.Count == 0)
                            {
                                Res = objNatureProceedingBal.ModifiedNatureProceeding(NBO, ref Err);
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                            }
                            else
                            {
                                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                                ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Remove This NatureProceeding From Case Stage";
                            }
                        }
                        else
                        {
                            ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Remove This NatureProceeding From Allegation";
                        }
                    }
                    else
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Please Remove This NatureProceeding From Case Description";
                    }

                }
                else
                {
                    Res = objNatureProceedingBal.ModifiedNatureProceeding(NBO, ref Err);
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = Err.ToString();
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
        #endregion

        protected void cbNPActive_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (cbNPActive.Checked)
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
    }
}