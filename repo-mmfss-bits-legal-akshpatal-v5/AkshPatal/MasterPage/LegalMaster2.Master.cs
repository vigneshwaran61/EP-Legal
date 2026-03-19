using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.SessionState;
using System.Data;
using System.Data.SqlClient;
////using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using DataAccessLayer;
using System.Web.Script.Serialization;

namespace AkshPatal.MasterPage
{
    public partial class LegalMaster2 : System.Web.UI.MasterPage
    {
        public delegate void MstActionBtnClick(Object sender, EventArgs e);
        MenuDal2 objMenuDal = new MenuDal2();
        HttpSessionState objsession = HttpContext.Current.Session;
        clsLegal objclsLegal = null;
        UserLoginBO objUserLogin = null;

        public event MstActionBtnClick AddBtnClicked;
        public event MstActionBtnClick SaveBtnClicked;
        public event MstActionBtnClick EditBtnClicked;
        public event MstActionBtnClick CancelBtnClicked;
        public event MstActionBtnClick QueryBtnClicked;
        public event MstActionBtnClick ReportBtnClicked;
        public event MstActionBtnClick SearchBtnClicked;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objUserLogin = (UserLoginBO)Session["UserLogin"];

                if (objUserLogin != null)
                {
                    lblUserName.Text = HttpContext.Current.Session["EntityName"].ToString();
                    lblcode.Text = HttpContext.Current.Session["SapCode"].ToString();
                    lblEtype.Text = HttpContext.Current.Session["EntityTypeCode"].ToString();
                    // lblEntityname1.Text = HttpContext.Current.Session["UserName"].ToString();
                    if (Convert.ToString(HttpContext.Current.Session["Entity_Company_Desc"]) != "")
                    {
                        lbCompany.Text = HttpContext.Current.Session["Entity_Company_Desc"].ToString();
                    }
                    else
                    {
                        lbCompany.Text = "N/A";
                    }

                    if (!IsPostBack)
                    {
                        PopulateRootLevel();
                    }
                    lblCompNm.Text = objUserLogin.WorkingBaseCompName;
                    if (!Page.IsCallback)
                    {
                        BindMenu();
                    }
                }
                else
                {
                    string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                    string pagename = ConfigurationManager.AppSettings["Logout"].ToString();

                    Response.Redirect(pagename, false);

                }
            }
        }

        private void insertInSession_Log()
        {
            string ClientIP = Context.Request.ServerVariables["REMOTE_ADDR"];
            string ApplicationName = Session["SysCode"].ToString();
            string MainModule = Session["ParentMenuID"].ToString();
            string SubModule = Session["SubModName"].ToString();
            SubModule = SubModule.Replace(">", "");
            string SubModuleCode = Session["FormIDCode"].ToString(); // need to check in database.
            CommonBAL objCommonUtilBal = new CommonBAL();
            int result = objCommonUtilBal.InsertInSessionLog(ApplicationName, MainModule, SubModule, SubModuleCode, ClientIP);
        }
        /*keep session log of each link visit.*/
        protected void CMen_MenuItemClick(object sender, MenuEventArgs e)
        {
            try
            {
                string SubModID = string.Empty;
                SubModID = e.Item.Value;
                objMenuDal = new MenuDal2();

                BindMenu();
                string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                DataSet ds = objMenuDal.GetHomeLNK(SubModID, "S", ServerIp);
                string url = ds.Tables[0].Rows[0][0].ToString();
                objsession["SubModName"] = e.Item.Text;

                DataSet dtSystemActivation = objMenuDal.GetSystemActivation(SubModID, "A");
                objsession["FormIDCode"] = SubModID;
                objsession["PageName"] = e.Item.Text;
                objsession["FormID"] = e.Item.Value;
                string ValidateProcess = string.Empty;

                if (dtSystemActivation.Tables[0].Rows[0][0].ToString() == "")
                {
                    insertInSession_Log();
                    if (e.Item.Value == "MBPSBM00057")
                    {
                        ValidateProcess = "BranchLocking";
                        DataTable dtValidate = GetValidDate(ValidateProcess);

                        if (dtValidate.Rows.Count > 0)
                        {
                            if ((Convert.ToInt32(dtValidate.Rows[0][1].ToString()) > Convert.ToInt32(DateTime.Now.Day)) && (Convert.ToInt32(dtValidate.Rows[0][0].ToString()) > Convert.ToInt32(DateTime.Now.Day)))
                            {
                                string Msg = "This application will be accessible  Between From " + dtValidate.Rows[0][0].ToString() + "-" + DateTime.Now.Month + "-" + DateTime.Now.Year + " To  " + dtValidate.Rows[0][1].ToString() + "-" + DateTime.Now.Month + "-" + DateTime.Now.Year;

                                var message = new JavaScriptSerializer().Serialize(Msg);
                                var script = string.Format("alert({0});", message);
                                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "", script, true);
                                return;
                            }
                        }
                    }
                    else if (e.Item.Value == "MBPSBM00058")
                    {
                        ValidateProcess = "ContractLocking";
                        DataTable dtValidate = GetValidDate(ValidateProcess);

                        if (dtValidate.Rows.Count > 0)
                        {
                            if ((Convert.ToInt32(dtValidate.Rows[0][1].ToString()) > Convert.ToInt32(DateTime.Now.Day)) && (Convert.ToInt32(dtValidate.Rows[0][0].ToString()) > Convert.ToInt32(DateTime.Now.Day)))
                            {
                                string Msg = "This application will be accessible  Between From " + dtValidate.Rows[0][0].ToString() + "-" + DateTime.Now.Month + "-" + DateTime.Now.Year + " To  " + dtValidate.Rows[0][1].ToString() + "-" + DateTime.Now.Month + "-" + DateTime.Now.Year;

                                var message = new JavaScriptSerializer().Serialize(Msg);
                                var script = string.Format("alert({0});", message);
                                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "", script, true);
                                return;
                            }
                        }
                    }
                    Response.Redirect(url, false);
                }
                else
                {
                    ClientScriptManager CSM = Page.ClientScript;

                    string strconfirm = "<script>alert('This functionality of EP has been temporarily deactivated. Contact Your Local Bits for more information.')</script>";
                    CSM.RegisterClientScriptBlock(this.GetType(), "Confirm", strconfirm, false);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void BindMenu()
        {
            try
            {

                string ParentMenuId = string.Empty;
                CMen.Items.Clear();


                if (Session["ParentMenuID"] != null)
                {
                    ParentMenuId = Session["ParentMenuID"].ToString();
                }
                else
                {
                    ParentMenuId = ddlParentMenu.SelectedValue;
                    if (ParentMenuId != "0")
                    {

                        Session["ParentMenuID"] = ParentMenuId;
                        Session["ParentMenu"] = ddlParentMenu.SelectedItem.Text;
                    }
                }

                DataTable dt = new DataTable();
                objMenuDal = new MenuDal2();
                string MainModCode = string.Empty;
                DataSet dsSubModule = objMenuDal.GetParentMenu("S", ParentMenuId, HttpContext.Current.Session["UserName"].ToString());
                dt = dsSubModule.Tables[0];

                if (dsSubModule.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        MenuItem MItem = new MenuItem();
                        MItem.Text = "> " + dr["SubModName"].ToString();
                        MItem.Value = dr["SubModCode"].ToString();
                        CMen.Items.Add(MItem);

                    }
                }



            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        protected void PopulateRootLevel()
        {
            try
            {
                objMenuDal = new MenuDal2();
                DataSet dsMainModule = objMenuDal.GetParentMenu("M", Session["SysCode"].ToString(), HttpContext.Current.Session["UserName"].ToString());


                if (dsMainModule.Tables[0].Rows.Count > 0)
                {
                    ddlParentMenu.DataSource = dsMainModule.Tables[0];
                    ddlParentMenu.DataValueField = "MainModCode";
                    ddlParentMenu.DataTextField = "MainModName";
                    ddlParentMenu.DataBind();
                }
                if (Session["ParentMenuID"] != null)
                {
                    ddlParentMenu.SelectedValue = Session["ParentMenuID"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void ddlParentMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Session["ParentMenuID"] = null;

                BindMenu();

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void lbHome_Click(object sender, EventArgs e)
        {
            string Home = ConfigurationManager.AppSettings["Home"].ToString();
            Response.Redirect(Home + "?UserID=" + Session["UId"].ToString(), false);


        }
        protected void lbLogOut_Click(object sender, EventArgs e)
        {
            string Logout = ConfigurationManager.AppSettings["Logout"].ToString();
            Response.Redirect(Logout, false);
        }

        public DataTable GetValidDate(string ValidateProcess)
        {
            objclsLegal = new clsLegal();
            objclsLegal.Day = Convert.ToInt32(DateTime.Now.Day);
            objclsLegal.MonthId = Convert.ToInt32(DateTime.Now.Month);
            objclsLegal.Year = Convert.ToInt32(DateTime.Now.Year);
            objclsLegal.f_MainModNm = ValidateProcess;
            DataTable dt_date = objclsLegal.GetValidDate(objclsLegal);
            return dt_date;
        }

        protected void ucButton1_AddClicked(object sender, EventArgs e)
        {
            if (this.AddBtnClicked != null)
            {
                this.Session["Event"] = " : Add";
                this.AddBtnClicked(this, e);
            }

        }

        protected void ucButton1_CancelClicked(object sender, EventArgs e)
        {
            if (this.CancelBtnClicked != null)
                this.CancelBtnClicked(this, e);

        }

        protected void ucButton1_EditClicked(object sender, EventArgs e)
        {

            if (this.EditBtnClicked != null)
            {
                this.Session["Event"] = " : Edit";
                this.EditBtnClicked(this, e);
            }

        }

        protected void ucButton1_QueryClicked(object sender, EventArgs e)
        {

            if (this.QueryBtnClicked != null)
                this.QueryBtnClicked(this, e);

        }

        protected void ucButton1_SaveClicked(object sender, EventArgs e)
        {

            if (this.SaveBtnClicked != null)
                this.SaveBtnClicked(this, e);

        }

        protected void ucButton1_ReportClicked(object sender, EventArgs e)
        {

            if (this.ReportBtnClicked != null)
                this.ReportBtnClicked(this, e);

        }

        protected void ucButton1_SearchClicked(object sender, EventArgs e)
        {

            if (this.SearchBtnClicked != null)
            {
                this.Session["Event"] = " : Search";
                this.SearchBtnClicked(this, e);
            }

        }
    }
}