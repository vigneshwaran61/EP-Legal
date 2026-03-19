using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.NetworkInformation;
using System.Data;

/// <summary>
/// Summary description for CommonBAL
/// </summary>
public class CommonBAL
{
    public CommonBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int InsertInSessionLog(string ApplicationName, string MainModule, string SubModule, string SubModuleCode, string ClientIP)
    {
        try
        {
            CommonDAL objCommonDal = new CommonDAL();
            int res;
            UserLoginBO objUserLogin = (UserLoginBO)HttpContext.Current.Session["UserLogin"];
            string UserName = objUserLogin.username;
            string Entity_ID = objUserLogin.EntityID;
            string EntityType = objUserLogin.EntityType;
            string EntityName = objUserLogin.EntityName;
            int Session_ID = Convert.ToInt32(objUserLogin.SessionId);
            string Entity_Code = objUserLogin.EntityCode;
            string Client_IPAddress = ClientIP;
            string Log_Time = Convert.ToString(DateTime.Now);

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
            // objCommonDal = new CommonDAL();
            res = objCommonDal.InsertIn_SessionLog(UserName, Entity_ID, EntityType, EntityName, Session_ID, Entity_Code, Client_IPAddress, Log_Time, AppCode, MainModCode, SubModCode, SubModName, ClientMACAddress, BrowserType, BrowserVersion, BrowserMajVersion, BrowserMinVersion);
            return res;
        }
        catch (Exception ee)
        {
            ExceptionLog.LogException(ee, ee.Source);
            return 0;
          //  throw;
        }
    }

    public string GetDate(string Date, string DateFormat, ref string Err)
    {
        try
        {
            string strDate = string.Empty;
            CommonDAL objCommonDAL = new CommonDAL();
            DataTable dt = objCommonDAL.GetDate(Date, DateFormat, ref Err);
            if (dt != null && dt.Rows.Count > 0)
            {
                strDate = dt.Rows[0]["FormatedDate"].ToString();
            }
            return strDate;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}