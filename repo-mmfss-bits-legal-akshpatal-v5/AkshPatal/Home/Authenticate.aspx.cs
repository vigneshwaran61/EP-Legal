using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessObject;
using BusinessAnalysis;
using System.Data;
using System.Web.SessionState;
using System.Net.NetworkInformation;
using System.Configuration;
using Microsoft.Win32;
using System.Data.SqlClient;
using DataAccessLayer;

namespace AkshPatal.Home
{
    public partial class Authenticate : System.Web.UI.Page
    {
        UserLoginBal objUserLoginBal = null;
        UserLogin objUserLogin = null;
        UserSession objUserSession = null;
        ////////New///////////
        UserLoginBO ULBO = null;
        UserLoginDal UDAL = null;
        //end////////////////
        DataTable dt = new DataTable();
        string Err = string.Empty;
        string ssoAuthkey = string.Empty;

        //string connString = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objUserLoginBal = new UserLoginBal();
                objUserLogin = new UserLogin();
                UDAL = new UserLoginDal();
                if (Request.QueryString["UserId"] != null)
                {
                    int UinfoSession = Convert.ToInt32(Request.QueryString["UserId"]);
                    Session["UId"] = Request.QueryString["UserId"].ToString();
                    Session["SysCode"] = Request.QueryString["SysCode"].ToString();
                    dt = objUserLoginBal.UserPasswordValidate(UinfoSession, ref Err);

                    objUserLogin.UserName = dt.Rows[0][0].ToString();
                    objUserLogin.UserPassword = dt.Rows[0][1].ToString();

                    //GET THE SSO AUTH KEY 
                    ssoAuthkey = UDAL.Get_SSoAuthKey(UinfoSession);
                    Session["SsoAuthKey"] = ssoAuthkey;
                }
                else
                {
                    //Nilesh 55506741

                    int UinfoSession = 929608; //1240855;// 1293366;// 1293366;// 1274948;//1273372;//1180417;//6082060;
                    Session["UId"] = "929608";// "1293366";// "1273372";//"1180417";//"6082060";
                    Session["SysCode"] = "MBPAPP00022"; //Test : "MBPAPP00022";     Live : "MBPAPP00020";
                    dt = objUserLoginBal.UserPasswordValidate(UinfoSession, ref Err);
                    UDAL = new UserLoginDal();
                    objUserLogin.UserName = dt.Rows[0][0].ToString();
                    objUserLogin.UserPassword = dt.Rows[0][1].ToString();

                    //GET THE SSO AUTH KEY 
                    //ssoAuthkey = UDAL.Get_SSoAuthKey(UinfoSession);
                    //Session["SsoAuthKey"] = "kesfvFRvdDiK557ujufIn0egnode2";
                    //int UinfoSession = 734781;//test -713536  live -2338777;711859
                    //Session["UId"] = "734781";
                    //Session["SysCode"] = "MBPAPP00022"; // TEST "MBPAPP00022"; LIVE "MBPAPP00020";
                    //dt = objUserLoginBal.UserPasswordValidate(UinfoSession, ref Err);

                    //objUserLogin.UserName = dt.Rows[0][0].ToString();
                    //objUserLogin.UserPassword = dt.Rows[0][1].ToString();

                }


                objUserLogin = objUserLoginBal.UserDetails(objUserLogin, ref Err);
                if (objUserLogin != null)
                {
                    SaveSessionDetails(objUserLogin);
                    AssignBo(objUserLogin);
                    //Response.Redirect("Default.aspx", false);
                    ExceptionLog.DefaultRoutes();
                    Response.RedirectToRoute("Default");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw ex;
            }
        }

        private void SaveSessionDetails(UserLogin objUserLogin)
        {
            try
            {
                objUserSession = new UserSession();

                objUserLogin.SessionID = Convert.ToString(Session["UId"].ToString());
                objUserSession.SessionDomainName = Request.Url.Host.ToLower();
                objUserLogin.UserLoggeds = true;

                objUserLogin.UserLoggedDateTime = DateTime.Now;
                objUserLogin.LoginIP = Context.Request.ServerVariables["REMOTE_ADDR"];
                objUserLogin.LoginHost = Request.UserHostName;
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                objUserSession.SessionUserName = objUserLogin.EntityName;
                objUserSession.SignInTime = Convert.ToDateTime(DateTime.Now.ToString());

                objUserSession.SessionIPAddress = Request.ServerVariables["SERVER_NAME"];
                foreach (NetworkInterface nic in nics)
                {
                    objUserSession.SessionMacAddress = nic.GetPhysicalAddress().ToString();
                }
                objUserSession.SessionIPAddress = Request.UserHostAddress;

                UserLoginBal objUserLoginBal1 = new UserLoginBal();
                DataTable dtBaseCompany = objUserLoginBal1.GetWorkingBaseCompany(objUserLogin.EntityCode);
                if (dtBaseCompany != null)
                {
                    if (dtBaseCompany.Rows.Count > 0)
                    {
                        objUserLogin.WorkingBaseCompName = Convert.ToString(dtBaseCompany.Rows[0]["f_BaseComp_Name"]);
                    }
                }

                RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server");
                String[] instances = (String[])rk.GetValue("InstalledInstances");
                if (instances != null)
                {
                    if (instances.Length > 0)
                    {
                        foreach (String element in instances)
                        {
                            if (element == "MSSQLSERVER")
                                objUserSession.SessionInstanceName = System.Environment.MachineName;
                            else
                                objUserSession.SessionInstanceName = System.Environment.MachineName + @"\" + element;
                        }
                    }
                }
                else
                {
                    objUserSession.SessionInstanceName = Request.ServerVariables["INSTANCE_ID"];
                    objUserSession.SessionDatabaseName = ConfigurationManager.AppSettings["DatabaseName"].ToString();
                    objUserSession.SessionUserName = objUserLogin.UserName;
                    objUserSession.SessionUserID = Convert.ToInt32(objUserLogin.UserId);
                    objUserSession.SessionCreatedBy = Request.UserHostName;
                    objUserSession.SessionEntityCode = objUserLogin.EntityCode;
                    objUserSession.SessionCompanyCode = objUserLogin.EntityCompanyCode;
                    objUserSession.SessionCompanyDesc = objUserLogin.EntityCompanyDesc;
                    objUserSession.SessionEntityName = objUserLogin.EntityName;
                    objUserSession.SessionEntityTypeCode = objUserLogin.EntityType;
                    objUserSession.SessionUserMobileNo = objUserLogin.Mobile;
                    objUserSession.SessionUserEmailID = objUserLogin.EmailID;
                    objUserSession.SessionServerIP = Request.UserHostAddress;
                    objUserSession.SessionEntityID = objUserLogin.EntityID;
                    objUserLoginBal = new UserLoginBal();
                    DataTable ds = objUserLoginBal.SaveUserSession(objUserSession, ref Err);

                    if (Err != "")
                    {
                        return;
                    }
                    else
                    {
                        if (ds.Rows.Count > 0)
                        {
                            if (ds.Rows[0][0].ToString() != "")
                            {
                                //objsession["SessionID"] = Convert.ToInt32(ds.Rows[0][0].ToString());
                                objUserLogin.SessionID = ds.Rows[0][0].ToString();
                            }
                        }
                    }
                }
                Session["objUserLogin"] = objUserLogin;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw ex;
            }
        }

        private void AssignBo(UserLogin objUserLogin)
        {
            try
            {
                ULBO = new UserLoginBO();
                ULBO.AppCode = "";
                ULBO.BranchCode = "";
                ULBO.CreatedBy = objUserLogin.EntityID;
                ULBO.CreatedByUname = objUserLogin.EntityName;
                ULBO.CreatedIp = Context.Request.ServerVariables["REMOTE_ADDR"];
                ULBO.EmailID = objUserLogin.EmailID;
                ULBO.EmpCode = objUserLogin.EntityCode;
                ULBO.EntityCode = objUserLogin.EntityCode;
                ULBO.EntityCompanyCode = objUserLogin.EntityCompanyCode;
                ULBO.EntityCompanyDesc = objUserLogin.EntityCompanyDesc;
                ULBO.EntityID = objUserLogin.EntityID;
                ULBO.EntityName = objUserLogin.EntityName;
                ULBO.EntityType = objUserLogin.EntityType;
                ULBO.FormCode = objUserLogin.FormIDCode;
                ULBO.FormID = objUserLogin.FormID;
                //ULBO.logged = "";
                ULBO.LoginIP = objUserLogin.LoginIP;
                ULBO.Mobile = objUserLogin.Mobile;
                ULBO.password = objUserLogin.UserPassword;
                //ULBO.PollId = "";
                //ULBO.PollOption = "";
                //ULBO.PollOptionId = "";
                ULBO.SessionId = objUserLogin.SessionID;
                //ULBO.Sys_RandomNo = "";
                ULBO.userid = objUserLogin.UserId;
                ULBO.username = objUserLogin.UserName;
                Session["UserLogin"] = ULBO;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}