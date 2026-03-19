using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.SessionState;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using System.Configuration;
using System.Diagnostics;

namespace AkshPatal.MasterPage
{
    public partial class AkshPatal : System.Web.UI.MasterPage
    {
        MenuBal objMenuBal = null;
        string Err = string.Empty;
        HttpSessionState objsession = HttpContext.Current.Session;
        UserLogin objUserLogin = new UserLogin();
        public delegate void MstActionBtnClick(Object sender, EventArgs e);
        public event MstActionBtnClick AddBtnClicked;
        public event MstActionBtnClick SaveBtnClicked;
        public event MstActionBtnClick EditBtnClicked;
        public event MstActionBtnClick CancelBtnClicked;
        public event MstActionBtnClick QueryBtnClicked;
        public event MstActionBtnClick ReportBtnClicked;
        public event MstActionBtnClick SearchBtnClicked;
        public string strJqueryURL = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strJqueryURL = ResolveClientUrl("~/j/jquery-1.4.1.min.js");
                objUserLogin = (UserLogin)Session["objUserLogin"];
                if (objUserLogin != null)
                {
                    imgProfile.ImageUrl = "~/UI/UserImage.ashx?ID=" + objUserLogin.EntityID.Trim() + "|4";

                    lblUserName.Text = objUserLogin.EntityName;
                    llblEntityname1.Text = objUserLogin.UserName;
                    lblcode.Text = objUserLogin.EntityID;
                    lblEtype.Text = objUserLogin.EntityType;
                    if (objUserLogin.EntityCompanyDesc == "EMP")
                    {
                        lblCompany1.Text = "Employee";
                    }
                    else if (objUserLogin.EntityCompanyDesc == "")
                    {
                        lblCompany1.Text = "NA";
                    }
                    else
                    {
                        lblCompany1.Text = objUserLogin.EntityCompanyDesc;
                    }
                    if (ContentPlaceHolder1.Page.Title == "Default")
                    {
                        ucButton1.Visible = false;
                    }
                    lblCompNm.Text = objUserLogin.WorkingBaseCompName;
                    if (!IsPostBack)
                    {
                        if (ContentPlaceHolder1.Page.Title == "Default")
                        {
                            ucButton1.Visible = false;
                        }
                        PopulateRootLevel();

                    }

                    if (!Page.IsCallback)
                    {
                        BindMenu();
                        //PopulateRootLevel();
                    }
                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public bool EnableDisable(string strform, int NoOfControls, bool FEnable)
        {
            try
            {
                Control ct = new Control();
                HtmlForm frm = new HtmlForm();
                return false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }

        protected void ucButton1_AddClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.AddBtnClicked != null)
                {
                    this.Session["Event"] = " : Add";
                    this.AddBtnClicked(this, e);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_CancelClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.CancelBtnClicked != null)
                    this.CancelBtnClicked(this, e);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_EditClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.EditBtnClicked != null)
                {
                    this.Session["Event"] = " : Edit";
                    this.EditBtnClicked(this, e);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_QueryClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.QueryBtnClicked != null)
                    this.QueryBtnClicked(this, e);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_SaveClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.SaveBtnClicked != null)
                    this.SaveBtnClicked(this, e);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_ReportClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.ReportBtnClicked != null)
                    this.ReportBtnClicked(this, e);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ucButton1_SearchClicked(object sender, EventArgs e)
        {
            try
            {
                if (this.SearchBtnClicked != null)
                {
                    this.Session["Event"] = " : Search";
                    this.SearchBtnClicked(this, e);
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void PopulateRootLevel()
        {
            try
            {
                objMenuBal = new MenuBal();
                DataSet dsMainModule = objMenuBal.GetParentMenu("M", Session["SysCode"].ToString(), objUserLogin.EntityID, ref Err);
                if (Err != "")
                {
                    lblErrormsg.Text = Err;
                    return;
                }
                else
                {
                    if (dsMainModule.Tables[0].Rows.Count > 0)
                    {
                        ddlParentMenu.DataSource = dsMainModule.Tables[0];
                        ddlParentMenu.DataValueField = "MainModCode";
                        ddlParentMenu.DataTextField = "MainModName";
                        ddlParentMenu.DataBind();

                        if (Session["ParentMenuID"] != null)
                        {
                            ddlParentMenu.SelectedValue = Session["ParentMenuID"].ToString();
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                lblErrormsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void ddlParentMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Session["ParentMenuID"] = null;

                BindMenu();
                //CHANGES - 28-11-2022
                Response.Redirect("~/Home/Default.aspx", false);
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Default");
                //Response.Redirect("Default.aspx", false);

            }
            catch (Exception ex)
            {
                lblErrormsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        protected void CMen_MenuItemClick(object sender, MenuEventArgs e)
        {
            try
            {
                objMenuBal = new MenuBal();
                string sysCode = "PWDAPP00003";
                string NoticeUrl = ConfigurationManager.AppSettings["LinkProcessURL"].ToString();
                DataTable dt = new DataTable();
                if (e.Item.Value != "")
                {
                    string code = e.Item.Value;
                    //DataSet ds = objMenuBal.GetHomeLink(code, "S", ref Err);
                    string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                    DataSet ds = objMenuBal.GetHomeLink_Test(code, "S", ServerIp, ref Err);
                    if (Err != "")
                    {
                        lblErrormsg.Text = Err;
                        return;
                    }
                    else
                    {
                        string url = ds.Tables[0].Rows[0][0].ToString();
                        //string suburl = url.Substring(34, url.Length - 34);
                        //url = "~" + suburl;
                        objsession["SubModName"] = e.Item.Text;
                        objsession["FormIDCode"] = e.Item.Value;
                        objUserLogin.FormIDCode = e.Item.Value;
                        Session["Event"] = "";
                        objsession["PageName"] = url;
                        Session["objUserLogin"] = objUserLogin;
                        DataSet dtSystemActivation = objMenuBal.GetSystemActivation(code, "A", ref Err);
                        if (Err != "")
                        {
                            lblErrormsg.Text = Err;
                            return;
                        }
                        else
                        {
                            if (dtSystemActivation.Tables[0].Rows[0][0].ToString() == "")
                            {
                                insertInSession_Log(); //  /*keep session log of each link visit.*/

                                if (code == "MBPSBM00680")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=NoticeRequest";
                                if (code == "MBPSBM00681")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=ConfirmContract";
                                if (code == "MBPSBM00682")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=frmNoticeDownload";
                                if (code == "MBPSBM00683")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=DownloadContractsNo";
                                if (code == "MBPSBM00693")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=UploadContractDetail";
                                if (code == "MBPSBM00694")
                                    url = NoticeUrl + "?UserId=" + Session["UId"].ToString() + "&SysCode=" + sysCode + "&PageName=CheckValidContractForRecall";
                                //CHANGES - 28-11-2022
                                if (Debugger.IsAttached)
                                    url = url.Replace("/Akshpatal/", "/");
                                Response.Redirect(url, false);
                                //Response.RedirectToRoute(ExceptionLog.RegisterRoutes(url));

                            }
                            else
                            {
                                ClientScriptManager CSM = Page.ClientScript;
                                string strconfirm = "<script>alert('This functionality of EP has been temporarily deactivated. Contact Your Local Bits for more information.')</script>";
                                CSM.RegisterClientScriptBlock(this.GetType(), "Confirm", strconfirm, false);
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                lblErrormsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        /*keep session log of each link visit.*/
        private void insertInSession_Log()
        {
            try
            {
                string ClientIP = Context.Request.ServerVariables["REMOTE_ADDR"];
                string ApplicationName = Session["SysCode"].ToString();
                string MainModule = Session["ParentMenuID"].ToString();
                string SubModule = Session["SubModName"].ToString();
                SubModule = SubModule.Replace(">", "");
                string SubModuleCode = Session["FormIDCode"].ToString(); // need to check in database.
                UserLoginBal objCommonUtilBal = new UserLoginBal();
                int result = objCommonUtilBal.InsertInSessionLog(ApplicationName, MainModule, SubModule, SubModuleCode, ClientIP);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        /*keep session log of each link visit.*/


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
                objMenuBal = new MenuBal();
                string MainModCode = string.Empty;


                DataSet dsSubModule = objMenuBal.GetParentMenu("S", ParentMenuId, objUserLogin.EntityID, ref Err);
                if (Err != "")
                {
                    lblErrormsg.Text = Err;
                    return;
                }
                else
                {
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
            }
            catch (Exception ex)
            {
                lblErrormsg.Text = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
            }


        }

        private void CheckSubModCode(DataTable dataTable)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void lbHome_Click(object sender, EventArgs e)
        {
            try
            {
                string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                string pagename = ServerIp + ConfigurationManager.AppSettings["Home"].ToString();
                ///Label2.Text = pagename;
                string session_value = Session["UId"].ToString();
                string query = "?UserID=" + session_value;
                //string query = QueryStringModule.EncryptQueryStringModule.Encrypt("UserID=" + session_value);
                Response.Redirect(pagename + query, false);
                //Response.Redirect(ConfigurationManager.AppSettings["Home"].ToString() + "?UserID=" + Session["UId"].ToString(), false);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            try
            {
                string ServerIp = Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                string pagename = ServerIp + ConfigurationManager.AppSettings["Logout"].ToString();
                ///Label2.Text = pagename;
                Response.Redirect(pagename, false);
                //Response.Redirect(ConfigurationManager.AppSettings["Logout"].ToString());
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

    }
}