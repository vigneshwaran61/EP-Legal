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
using System.Drawing;
using System.Net.NetworkInformation;
using System.IO;
using AkshPatal.ExcelExport;
using System.Data.OleDb;
using System.Globalization;
using System.Data.SqlClient;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class Search : System.Web.UI.Page
    {
        HearingUpdate HBO = null;
        HearingUpdateBal objHearingUpdateBal = null;
        LAHearingUpdateBal objLAHearingUpdateBal = null;
        HttpSessionState objsession = null;
        OrderUpdatesBal objOrderUpdatesBal = null;
        CaseRecordings CRO = null;
        CaseRecordingBal objCaseRecordingBal = null;
        LACaseRecordingBal objLACaseRecordingBal = null;
        BusinessObject.OrderUpdates objOrderUpdates = null;
        UserLogin objUserLogin = new UserLogin();
        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022
                Response.Redirect("~/Error/ErrorPage.aspx", false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }
            objUserLogin = (UserLogin)Session["objUserLogin"];
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
            MaserEventDefination();
            GetTittle();
            if (!IsPostBack)
            {
                try
                {
                    setDateToReadOnly();
                    SetMenuBarButtons(false, false, false, true, false, true, true);
                    FillJuricBranch();
                    if (Request.QueryString["msg"] != null)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = Convert.ToString(Request.QueryString["msg"]);
                    }
                }
                catch (Exception ex)
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                    ExceptionLog.LogException(ex, ex.Source);
                }

            }
        }
        protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string Err = string.Empty;
                objHearingUpdateBal = new HearingUpdateBal();
                string Code = Convert.ToString(e.CommandArgument);
                string CaseTran = string.Empty;
                this.Session["Event"] = " : Edit";
                if (ViewState["Hearing"] != null)
                {
                    DataTable dt = (DataTable)ViewState["Hearing"];
                    DataRow[] dr = null;
                    dr = dt.Select("SysCaseNo='" + Code + "'");
                    if ((dr != null) && (dr.Length > 0))
                    {
                        CaseTran = Convert.ToString(dr[0]["System Case No."]);
                        DataTable dtCount = objHearingUpdateBal.SearchCountForHearing(CaseTran, ref Err);
                        if (Code == Convert.ToString(dtCount.Rows[0]["f_Hearing_Seq"]))
                        {
                            Response.Redirect(HttpContext.Current.Session["PageName"].ToString() + "?Code=" + Code);
                        }
                        else
                        {
                            //Response.Write("<script language='javascript'>alert('You Can not Update This Hearing.')</script>");           

                            ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "Alert", "<script language='javascript'>alert('You Can Update Only Last Hearing.')</script>", false);

                            //ClientScript.RegisterStartupScript(this.GetType(), "KEY","<script language='javascript'>alert('You Can not Update This Hearing.')</script>");

                            ///ClientScript.RegisterStartupScript(this.GetType(), "<script language='javascript'>alert('You Can not Update This Hearing.')</script>", true);
                            //((Label)Page.Master.FindControl("lblErrormsg")).Visible = true;
                            //((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                            //((Label)Page.Master.FindControl("lblErrormsg")).Text = "You Can not Update This Hearing.";                    

                        }

                    }
                }
                else
                {
                    Response.Redirect(HttpContext.Current.Session["PageName"].ToString() + "?Code=" + Code);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void lnkBtn_Click(object sender, EventArgs e)
        {

        }
        protected void ddlSearchBY_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (ddlSearchBY.SelectedValue != "0")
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
        protected void chkSearch_CheckedChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (chkSearch.Checked)
                {
                    ddlSearchBY.Enabled = true;
                }
                else
                {
                    ddlSearchBY.SelectedValue = "0";
                    ddlSearchBY.Enabled = false;
                    txtSearch.Text = "";
                    txtSearch.Enabled = false;
                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        protected void chkDate_CheckedChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (chkDate.Checked)
                {
                    Image1.Enabled = true;
                    Image3.Enabled = true;
                }
                else
                {
                    Image1.Enabled = true;
                    Image3.Enabled = true;
                    txtfrom.Text = "DD/MM/YYYY";
                    txtto.Text = "DD/MM/YYYY";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        #endregion
        #region Function
        public void GetTittle()
        {
            try
            {
                if (objUserLogin.FormIDCode == "MBPSBM00188")//Hearing Updates. LIVE - "MBPSBM00188"  TEST - "MBPSBM00144"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " Hearing Update- Search";
                    tr_JruBranch.Visible = false;
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00702_NIU")//Hearing Updates LA. LIVE - "MBPSBM00188"  TEST - "MBPSBM00144"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "LAHearing Update- Search";
                    tr_JruBranch.Visible = false;
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00189")//Order Updates. LIVE - "MBPSBM00189"  TEST - "MBPSBM00145"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " Order Update- Search";
                    tr_JruBranch.Visible = false;
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00701_NIU")//LACase Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00699"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "LAOrder Update- Search";
                    tr_JruBranch.Visible = false;
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00187")//Case Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00143"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = " Case Recording- Search";
                    tr_JruBranch.Visible = true;
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00699_NIU")//LACase Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00699"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "LACase Recording- Search";
                    tr_JruBranch.Visible = true;
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public bool Validate()
        {
            bool Res = true;
            try
            {
                if ((ddlhuJuridic_Branch.Visible == true) && (ddlhuJuridic_Branch.SelectedValue == "0"))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select Jurisdiction Branch.";
                    Res = false;
                }
                else if ((chkSearch.Checked == false) && (chkDate.Checked == false))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "please select atleast one search Criteria.";
                    Res = false;
                }
                else if ((chkSearch.Checked == true) && (ddlSearchBY.SelectedValue != "") && (txtSearch.Text == ""))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a serach Criteria.";
                    Res = false;
                }
                else if (((txtfrom.Text == "DD/MM/YYYY") || (txtfrom.Text == "")) && ((txtto.Text != "DD/MM/YYYY") && (txtto.Text != "")))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a both Date.";
                    Res = false;
                }
                else if (((txtfrom.Text != "DD/MM/YYYY") && (txtfrom.Text != "")) && ((txtto.Text == "DD/MM/YYYY") || (txtto.Text == "")))
                {
                    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Plesae enter a both Date.";
                    Res = false;
                }
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
        }

        public Object SetValueOrder(OrderUpdates objOrderUpdate)
        {
            DataTable dt = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {

                if (ddlSearchBY.SelectedValue == "1")
                {
                    objOrderUpdate.ContractNumber = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "2")
                {
                    objOrderUpdate.CourtNumber = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "3")
                {
                    objOrderUpdate.CaseNo = txtSearch.Text.Trim();
                }
                if (txtfrom.Text == "DD/MM/YYYY")
                {
                    objOrderUpdate.SFromDate = "1-12-1999";

                }
                else
                {
                    objOrderUpdate.SFromDate = txtfrom.Text.Trim();
                }
                if (txtto.Text == "DD/MM/YYYY")
                {
                    objOrderUpdate.SToDate = "30-12-1999";
                }
                else
                {
                    objOrderUpdate.SToDate = txtto.Text.Trim();
                }

            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
            return objOrderUpdate;
        }

        public Object SetValue(HearingUpdate HBO)
        {
            DataTable dt = new DataTable();
            DataTable dt_Prev_Hearingdtl = new DataTable();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                if (ddlSearchBY.SelectedValue == "1")
                {
                    HBO.ContractNo = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "2")
                {
                    HBO.CourtCaseNumber = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "3")
                {
                    HBO.CaseNo = txtSearch.Text.Trim();
                }


                if (txtfrom.Text == "DD/MM/YYYY")
                {
                    HBO.SFromDate = "1-12-1999";

                }
                else
                {
                    HBO.SFromDate = txtfrom.Text.Trim();
                }
                if (txtto.Text == "DD/MM/YYYY")
                {
                    HBO.SToDate = "30-12-1999";
                }
                else
                {
                    HBO.SToDate = txtto.Text.Trim();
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
        public Object SetValueCaseOrdering(CaseRecordings CRO)
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            try
            {
                if (ddlhuJuridic_Branch.SelectedValue == "0")
                {
                    CRO.JurisdicationCode = "0";
                }

                else
                {
                    CRO.JurisdicationCode = ddlhuJuridic_Branch.SelectedValue.Trim();
                }

                if (ddlSearchBY.SelectedValue == "1")
                {
                    CRO.ContractNo = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "2")
                {
                    CRO.CourtCaseNo = txtSearch.Text.Trim();
                }
                else if (ddlSearchBY.SelectedValue == "3")
                {
                    CRO.CaseNo = txtSearch.Text.Trim();
                }


                if (txtfrom.Text == "DD/MM/YYYY")
                {
                    CRO.SFromDate = "1-12-1999";

                }
                else
                {
                    CRO.SFromDate = txtfrom.Text.Trim();
                }
                if (txtto.Text == "DD/MM/YYYY")
                {
                    CRO.SToDate = "30-12-1999";
                }
                else
                {
                    CRO.SToDate = txtto.Text.Trim();
                }

            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return CRO;
        }
        public void BindGrid()
        {
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (objUserLogin.FormIDCode == "MBPSBM00188")//Hearing Updates. LIVE - "MBPSBM00188"  TEST - "MBPSBM00144"
                {
                    objHearingUpdateBal = new HearingUpdateBal();
                    HBO = new HearingUpdate();
                    HBO = (HearingUpdate)SetValue(HBO);
                    dt = objHearingUpdateBal.SearchCaseHearing(HBO, ref Err);
                    ViewState["Hearing"] = dt;
                    if (dt.Rows.Count > 0)
                    {
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();
                                if (i != 2)
                                {
                                    bF.DataField = dt.Columns[i].ColumnName;
                                    bF.HeaderText = dt.Columns[i].ColumnName;

                                    bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                    bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                    gvData.Columns.Add(bF);
                                }
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        //if (dt.Rows.Count > 0)
                        //{
                        //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                        //    gvData.Visible = true;
                        //    gvData.DataSource = dt;
                        //    gvData.DataBind();
                        Session["DATA"] = objHearingUpdateBal.SearchCaseHearing(HBO, ref Err);
                        lblRecordmsg.Visible = true;
                        lblRecordmsg.Text = "This is Top Ten Case Hearing Information.";
                        //}
                        //else
                        //{
                        //    lblRecordmsg.Visible = false;
                        //    gvData.Visible = false;
                        //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                        //}
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }

                }
                if (objUserLogin.FormIDCode == "MBPSBM00188_NIU")//Hearing Updates LA. LIVE - "MBPSBM00188"  TEST - "MBPSBM00702"
                {
                    objLAHearingUpdateBal = new LAHearingUpdateBal();
                    HBO = new HearingUpdate();
                    HBO = (HearingUpdate)SetValue(HBO);
                    //dt = objLAHearingUpdateBal.SearchCaseHearing_LA(HBO, ref Err); --NVK
                    dt = objHearingUpdateBal.SearchCaseHearing(HBO, ref Err);
                    ViewState["Hearing"] = dt;
                    if (dt.Rows.Count > 0)
                    {
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();
                                if (i != 2)
                                {
                                    bF.DataField = dt.Columns[i].ColumnName;
                                    bF.HeaderText = dt.Columns[i].ColumnName;

                                    bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                    bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                    gvData.Columns.Add(bF);
                                }
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        //if (dt.Rows.Count > 0)
                        //{
                        //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                        //    gvData.Visible = true;
                        //    gvData.DataSource = dt;
                        //    gvData.DataBind();
                        //Session["DATA"] = objLAHearingUpdateBal.SearchCaseHearing_LA(HBO, ref Err); --NVK
                        Session["DATA"] = objHearingUpdateBal.SearchCaseHearing(HBO, ref Err);

                        lblRecordmsg.Visible = true;
                        lblRecordmsg.Text = "This is Top Ten LACase Hearing Information.";
                        //}
                        //else
                        //{
                        //    lblRecordmsg.Visible = false;
                        //    gvData.Visible = false;
                        //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                        //}
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }

                }
                else if (objUserLogin.FormIDCode == "MBPSBM00189")//Order Updates. LIVE - "MBPSBM00189"  TEST - "MBPSBM00145"
                {
                    //lblFormName.Text = "Order Updates - Search";
                    objOrderUpdatesBal = new OrderUpdatesBal();
                    objOrderUpdates = new OrderUpdates();
                    objOrderUpdates = (OrderUpdates)SetValueOrder(objOrderUpdates);
                    dt = objOrderUpdatesBal.GetHearingOrderForUpdate(objOrderUpdates, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();

                                bF.DataField = dt.Columns[i].ColumnName;
                                bF.HeaderText = dt.Columns[i].ColumnName;

                                bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                gvData.Columns.Add(bF);
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        gvData.DataBind();
                        Session["DATA"] = objOrderUpdatesBal.GetHearingOrderForUpdate(objOrderUpdates, ref Err);
                        lblRecordmsg.Text = "This is Top Ten Case Order Information.";
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }
                    //if (dt.Rows.Count > 0)
                    //{
                    //    lblRecordmsg.Visible = true;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    //    gvData.Visible = true;
                    //    gvData.DataSource = dt;
                    //    gvData.DataBind();
                    //    Session["DATA"] = objOrderUpdatesBal.GetHearingOrderForUpdate(objOrderUpdates, ref Err);
                    //    lblRecordmsg.Text = "This is Top Ten Case Order Information.";
                    //}
                    //else
                    //{
                    //    lblRecordmsg.Visible = false;
                    //    gvData.Visible = false;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    //}
                }

                else if (objUserLogin.FormIDCode == "MBPSBM00701_NIU") //Order Updates LA. LIVE - "MBPSBM00189"  TEST - "MBPSBM00145"
                {
                    //lblFormName.Text = "Order Updates - Search";
                    LAOrderUpdatesBal objLAOrderUpdatesBal = new LAOrderUpdatesBal();
                    objOrderUpdates = new OrderUpdates();
                    objOrderUpdates = (OrderUpdates)SetValueOrder(objOrderUpdates);
                    dt = objLAOrderUpdatesBal.GetHearingOrderForUpdate_LA(objOrderUpdates, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();

                                bF.DataField = dt.Columns[i].ColumnName;
                                bF.HeaderText = dt.Columns[i].ColumnName;

                                bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                gvData.Columns.Add(bF);
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        gvData.DataBind();
                        Session["DATA"] = objLAOrderUpdatesBal.GetHearingOrderForUpdate_LA(objOrderUpdates, ref Err);
                        lblRecordmsg.Text = "This is Top Ten LACase Order Information.";
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }
                    //if (dt.Rows.Count > 0)
                    //{
                    //    lblRecordmsg.Visible = true;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    //    gvData.Visible = true;
                    //    gvData.DataSource = dt;
                    //    gvData.DataBind();
                    //    Session["DATA"] = objOrderUpdatesBal.GetHearingOrderForUpdate(objOrderUpdates, ref Err);
                    //    lblRecordmsg.Text = "This is Top Ten Case Order Information.";
                    //}
                    //else
                    //{
                    //    lblRecordmsg.Visible = false;
                    //    gvData.Visible = false;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    //}
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00187")//Case Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00143"
                {
                    objCaseRecordingBal = new CaseRecordingBal();
                    CRO = new CaseRecordings();
                    CRO = (CaseRecordings)SetValueCaseOrdering(CRO);
                    dt = objCaseRecordingBal.SearchCaseFiling(CRO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();

                                bF.DataField = dt.Columns[i].ColumnName;
                                bF.HeaderText = dt.Columns[i].ColumnName;

                                bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                gvData.Columns.Add(bF);
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        Session["DATA"] = dt;
                        lblRecordmsg.Visible = true;
                        lblRecordmsg.Text = "This is Top Ten Case Recording Information.";
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }

                    //if (dt.Rows.Count > 0)
                    //{
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                    //    gvData.Visible = true;
                    //    gvData.DataSource = dt;
                    //    gvData.DataBind();
                    //    Session["DATA"] = dt;
                    //    lblRecordmsg.Visible = true;
                    //    lblRecordmsg.Text = "This is Top Ten Case Recording Information.";
                    //}
                    //else
                    //{
                    //    lblRecordmsg.Visible = false;
                    //    gvData.Visible = false;
                    //    ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    //}
                }

                else if (objUserLogin.FormIDCode == "MBPSBM00699_NIU") //LA CASE...NOT IN USE //LACase Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00699"
                {
                    objLACaseRecordingBal = new LACaseRecordingBal();
                    CRO = new CaseRecordings();
                    CRO = (CaseRecordings)SetValueCaseOrdering(CRO);
                    dt = objLACaseRecordingBal.SearchCaseFiling_LA(CRO, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "";
                        gvData.Visible = true;
                        if (gvData.Columns.Count != dt.Columns.Count)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                BoundField bF = new BoundField();

                                bF.DataField = dt.Columns[i].ColumnName;
                                bF.HeaderText = dt.Columns[i].ColumnName;

                                bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                                bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                                gvData.Columns.Add(bF);
                            }
                        }
                        gvData.DataSource = dt;
                        gvData.DataBind();
                        Session["DATA"] = dt;
                        lblRecordmsg.Visible = true;
                        lblRecordmsg.Text = "This is Top Ten LACase Recording Information.";
                    }
                    else
                    {
                        lblRecordmsg.Visible = false;
                        gvData.Visible = false;
                        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case not Found";
                    }
                }

                #region Commented.(Not in Use)
                //else if (objUserLogin.FormIDCode == "MBPSBM00650")//New Case Entry. LIVE - "MBPSBM00650"  TEST - "MBPSBM00677"
                //{
                //    objHearingUpdateBal = new HearingUpdateBal();
                //    HBO = new HearingUpdate();
                //    HBO = (HearingUpdate)SetValue(HBO);
                //    string ContractNo = txtSearch.Text.Trim();
                //    dt = objHearingUpdateBal.GetCaseStageByContractNo(ContractNo, ref Err);
                //    ViewState["Hearing"] = dt;
                //    if (dt.Rows.Count > 0 && dt != null)
                //    {
                //        gvData.Visible = true;
                //        if (gvData.Columns.Count != dt.Columns.Count)
                //        {
                //            for (int i = 0; i < dt.Columns.Count; i++)
                //            {
                //                BoundField bF = new BoundField();
                //                if (i != 2)
                //                {
                //                    bF.DataField = dt.Columns[i].ColumnName;
                //                    bF.HeaderText = dt.Columns[i].ColumnName;

                //                    bF.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                //                    bF.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                //                    gvData.Columns.Add(bF);
                //                }
                //            }
                //        }
                //        gvData.DataSource = dt;
                //        gvData.DataBind();
                //        Session["DATA"] = objHearingUpdateBal.SearchCaseHearing(HBO, ref Err);
                //        lblRecordmsg.Visible = true;
                //        lblRecordmsg.Text = "This is Top Ten Case Stage Information.";
                //    }
                //    else
                //    {
                //        lblRecordmsg.Visible = false;
                //        gvData.Visible = false;
                //        ((Label)this.Master.FindControl("lblErrormsg")).Text = "Case Stage not Found.";
                //    }
                //}
                #endregion
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        private string convertTo_MMDDYYYY(string sDate)
        {
            try
            {
                string sMMDDYYYY = sDate;

                return sMMDDYYYY;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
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
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }


        }
        public void BindGrid_Col(DataTable dt)
        {

            try
            {

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    BoundField bfield = new BoundField();
                    bfield.DataField = dt.Columns[i].ColumnName;
                    bfield.HeaderText = dt.Columns[i].ColumnName;
                    gvData.Columns.Add(bfield);
                    if ((i == 6) || (i == 7))
                    {
                        bfield.DataFormatString = "{0:dd-MM-yyyy}";

                    }
                }
                gvData.DataBind();
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        private void setDateToReadOnly()
        {
            try
            {
                txtfrom.Attributes.Add("ReadOnly", "true");
                txtfrom.Attributes.Add("ReadOnly", "true");
                txtto.Attributes.Add("ReadOnly", "true");
                txtto.Attributes.Add("ReadOnly", "true");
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
            strUserName = objUserLogin.EntityID;
            try
            {
                dTable = objHearingUpdateBal.GetJuricdictionBranch(strUserName, ref Err);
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
        #endregion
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
            objUserLogin = (UserLogin)Session["objUserLogin"];
            string Err = string.Empty;
            try
            {
                if (objUserLogin.FormIDCode == "MBPSBM00188")//Hearing Updates. LIVE - "MBPSBM00188"  TEST - "MBPSBM00144"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add Hearing Update - Add";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00189")//Order Updates. LIVE - "MBPSBM00189"  TEST - "MBPSBM00145"
                {
                    Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                    lblFormName.Text = "Add Order Update - Add";
                }
                string page = HttpContext.Current.Session["PageName"].ToString();
                //Response.Redirect(page);
                //Response.RedirectToRoute(ExceptionLog.RegisterRoutes(page));
            }

            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void Master_SaveBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_EditBtnClicked(object sender, EventArgs e)
        {

        }

        protected void Master_CancelBtnClicked(object sender, EventArgs e)
        {
            //Response.Redirect("~/Transaction/CaseTracking/Search.aspx");
            //CHANGES - 28-11-2022
            //ExceptionLog.DefaultRoutes();
            //Response.RedirectToRoute("MasterSearch");
            Response.Redirect("~/Master/CommonSearch/MasterSearch.aspx", false);
        }

        protected void Master_QueryBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Hearing Updates - Search";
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

                if (objUserLogin.FormIDCode == "MBPSBM00189")//Order Updates. LIVE - "MBPSBM00189"  TEST - "MBPSBM00145"
                {
                    lblFormName.Text = "Order Update - Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00188")//Hearing Updates. LIVE - "MBPSBM00188"  TEST - "MBPSBM00144"
                {
                    lblFormName.Text = "Hearing Updates - Search";
                }
                else if (objUserLogin.FormIDCode == "MBPSBM00187")//Case Recording. LIVE - "MBPSBM00187"  TEST - "MBPSBM00143"
                {
                    lblFormName.Text = "Case Recording - Search";
                }
                if (Validate())
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        #endregion
    }
}