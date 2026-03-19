using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;
using System.Web;
using System.Net.NetworkInformation;

    public class UserLoginBal
    {
        UserLoginDal objUserDal = null;
        public UserLoginBal()
        { 

        }
       
        public DataTable UserPasswordValidate(int SessionID, ref string Err)
        {
            try
            {

                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.GetUserPassword(SessionID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public UserLogin UserDetails(UserLogin objUserLogin, ref string Err)
        {
            try
            {
                UserLogin objUser = new UserLogin();
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.UserValidate(objUserLogin, ref Err);
                System.Web.HttpContext.Current.Session["UserLoginDtls"] = dt;
                if (dt.Rows.Count > 0)
                {
                    objUser.UserId = Convert.ToInt32(dt.Rows[0]["UserID"].ToString());
                    objUser.UserName = dt.Rows[0]["UserName"].ToString();
                    objUser.UserLoggeds = Convert.ToBoolean(dt.Rows[0]["Logged"].ToString());
                    objUser.EntityType = dt.Rows[0]["Entity_Type_Code"].ToString();
                    objUser.EntityName = dt.Rows[0]["Entity_Name"].ToString();
                    objUser.EntityCode = dt.Rows[0]["Entity_Code"].ToString();
                    objUser.Mobile = dt.Rows[0]["Mobile"].ToString();
                    objUser.EmailID = dt.Rows[0]["Email"].ToString();
                    objUser.EntityCompanyCode = dt.Rows[0]["Entity_Company_Code"].ToString();
                    objUser.EntityCompanyDesc = dt.Rows[0]["Entity_Company_Desc"].ToString();
                    objUser.EntityID = dt.Rows[0]["Entity_Id"].ToString();
                }

                return objUser;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw ex;
            }
        }

        public DataTable SaveUserSession(UserSession objUserSession, ref string Err)
        {
            try
            {
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.SaveUserSessionDetails(objUserSession, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetWorkingBaseCompany(string UserCode)
        {
            UserLoginDal UDAL = new UserLoginDal();
            try
            {
                return UDAL.GetWorkingBaseCompany(UserCode);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
             //   throw;
            }
            finally
            {
                UDAL = null;
            }
        }

        public int InsertInSessionLog(string ApplicationName, string MainModule, string SubModule, string SubModuleCode, string ClientIP)
        {
            try
            {
                int res;
                UserLogin objUserLogin = (UserLogin)HttpContext.Current.Session["objUserLogin"];
                string UserName = objUserLogin.UserName;
                string Entity_ID = objUserLogin.EntityID;
                string EntityType = objUserLogin.EntityType;
                string EntityName = objUserLogin.EntityName;
                int Session_ID = Convert.ToInt32(objUserLogin.SessionID);
                string Entity_Code = objUserLogin.EntityCode;
                string Client_IPAddress = ClientIP;
                string Log_Time = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss tt"); // Convert.ToString(DateTime.Now); 

                string AppCode = ApplicationName;
                string MainModCode = MainModule;
                string SubModCode = SubModuleCode;
                string SubModName = SubModule;

                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                string ClientMACAddress = string.Empty;

                foreach (NetworkInterface nic in nics)
                {
                    ClientMACAddress = nic.GetPhysicalAddress().ToString();
                    break;
                }

                string BrowserType = Convert.ToString(System.Web.HttpContext.Current.Request.Browser.Type);
                string BrowserVersion = Convert.ToString(System.Web.HttpContext.Current.Request.Browser.Version);
                string BrowserMajVersion = Convert.ToString(System.Web.HttpContext.Current.Request.Browser.MajorVersion);
                string BrowserMinVersion = Convert.ToString(System.Web.HttpContext.Current.Request.Browser.MinorVersion);


                objUserDal = new UserLoginDal();
                res = objUserDal.InsertIn_SessionLog(UserName, Entity_ID, EntityType, EntityName, Session_ID, Entity_Code, Client_IPAddress, Log_Time, AppCode, MainModCode, SubModCode, SubModName, ClientMACAddress, BrowserType, BrowserVersion, BrowserMajVersion, BrowserMinVersion);
                return res;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
               // throw;
            }
            finally
            {
                objUserDal = null;
            }
        }

        #region Employee Serach
        public DataTable GetEmpList(string EmpCode, string EmpName, ref string Err)
        {
            try
            {
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.GetEmpList(EmpCode, EmpName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetRights(string EntityID, ref string Err)
        {
            try
            {
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.GetRights(EntityID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetBranches(string EntityID, ref string Err)
        {
            try
            {
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.GetBranches(EntityID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetResourceBranches(string EntityID, ref string Err)
        {
            try
            {
                objUserDal = new UserLoginDal();
                DataTable dt = objUserDal.GetResourceBranches(EntityID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetArbitratorList(string ArbCode, string ArbName, string CodeType, ref string Err)
        {
            objUserDal = new UserLoginDal();
            DataTable dt = objUserDal.GetArbitratorList(ArbCode, ArbName, CodeType, ref Err);
            return dt;
        }


        public DataTable GetAdvocateList(string ArbCode, string ArbName, ref string Err)
        {
            objUserDal = new UserLoginDal();
            DataTable dt = objUserDal.GetAdvocateList(ArbCode, ArbName, ref Err);
            return dt;
        }

    #endregion

}
