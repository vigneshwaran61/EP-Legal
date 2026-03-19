using ExceptionUtility;
using Microsoft.ApplicationBlocks.Data;

//using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Routing;


public class ExceptionLog
{

    static string ConString = null;
    static DataTable dt = null;
    static string conn;
    public ExceptionLog()
    {
        try
        {
            conn = ConfigurationManager.AppSettings["NC_Error_Con"].ToString();
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    public static void LogException(Exception exc, string source)
    {

        string Err = string.Empty;
        string ErrorMsg = string.Empty;
        string Errsource = string.Empty;
        string Errtype = string.Empty;
        try
        {

            dt = (DataTable)HttpContext.Current.Session["UserLoginDtls"];

            UserLogin objUserLogin;
            #region Log Error in log File
            // During error in log generation,deatils pass to database
            ErrorMsg = Convert.ToString(exc);
            if (exc.Source == null)
            {
                string message = System.Web.HttpContext.Current.Application["URL"].ToString();
                Errsource = Convert.ToString(message);
            }
            else
            {
                Errsource = Convert.ToString(exc.Source);
            }
            Errtype = Convert.ToString(exc.GetType());
            ErrorLog(Errtype, ErrorMsg, Errsource);
            #endregion

            #region Log Error in Text File

            string logFile = ConfigurationManager.AppSettings["ErrorLog"].ToString() + System.DateTime.Now.ToString("dd_MM_yyyy") + ".txt";

            StreamWriter sw = new StreamWriter(logFile, true);

            sw.WriteLine("******************");
            if (exc.InnerException != null)
            {
                sw.Write("Exception Date: ");
                sw.WriteLine(DateTime.Now);
                sw.Write("Application Name: ");
                sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["SysCode"]));
                sw.Write("Module Name: ");
                sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["ParentMenuID"]));
                sw.Write("Sub Module Name: ");
                sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["SubModName"]));

                sw.Write("Created ID: ");
                sw.WriteLine(dt.Rows[0]["Entity_Id"].ToString());
                sw.Write("Created Type: ");
                sw.WriteLine(dt.Rows[0]["Entity_Type_Code"].ToString());
                sw.Write("Created IP: ");
                sw.WriteLine(HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString());
                sw.Write("Session ID: ");
                sw.WriteLine(System.Web.HttpContext.Current.Session["UId"]);
                sw.Write("Form Code: ");
                sw.WriteLine(dt.Rows[0]["FormID"].ToString());
                sw.Write("Inner Exception Type: ");
                sw.WriteLine(exc.InnerException.GetType().ToString());
                sw.Write("Inner Exception: ");
                sw.WriteLine(exc.InnerException.Message);
                sw.Write("Inner Source: ");
                sw.WriteLine(exc.InnerException.Source);
                if (exc.InnerException.StackTrace != null)
                {
                    sw.WriteLine("Inner Stack Trace: ");
                    sw.WriteLine(exc.InnerException.StackTrace);
                }
                else
                {
                    string message = System.Web.HttpContext.Current.Application["URL"].ToString();
                    sw.WriteLine(message);
                }
            }
            sw.Write("Exception Date: ");
            sw.WriteLine(DateTime.Now);
            sw.Write("Application Name: ");
            sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["SysCode"]));
            sw.Write("Module Name: ");
            sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["ParentMenuID"]));
            sw.Write("Sub Module Name: ");
            sw.WriteLine(Convert.ToString(System.Web.HttpContext.Current.Session["SubModName"]));

            sw.Write("Created ID: ");
            sw.WriteLine(dt.Rows[0]["Entity_Id"].ToString());
            sw.Write("Created Type: ");
            sw.WriteLine(dt.Rows[0]["Entity_Type_Code"].ToString());
            sw.Write("Created IP: ");
            sw.WriteLine(HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString());
            sw.Write("Session ID: ");
            sw.WriteLine(System.Web.HttpContext.Current.Session["UId"]);
            sw.Write("Form Code: ");
            sw.WriteLine(dt.Rows[0]["FormID"].ToString());
            sw.Write("Exception Type: ");
            sw.WriteLine(exc.GetType().ToString());
            sw.WriteLine("Exception: " + exc.Message);
            sw.WriteLine("Source: " + source);
            sw.WriteLine("Stack Trace: ");
            if (exc.StackTrace != null)
            {
                sw.WriteLine(exc.StackTrace);
                sw.WriteLine();

            }
            else
            {
                string message = System.Web.HttpContext.Current.Application["URL"].ToString();
                sw.WriteLine(message);
            }
            sw.Close();
            #endregion
        }
        catch (Exception ex)
        {
            ErrorLog(ex.GetType().ToString(), ex.Message, ex.Source.ToString());
        }
    }

    public static string Encrypt(string toEncrypt, bool useHashing)
    {
        byte[] keyArray;
        byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

        System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
        string key = (string)settingsReader.GetValue("SecurityKey", typeof(String));

        if (useHashing)
        {
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));

            hashmd5.Clear();
        }
        else
            keyArray = UTF8Encoding.UTF8.GetBytes(key);

        TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

        tdes.Key = keyArray;
        tdes.Mode = CipherMode.ECB;
        tdes.Padding = PaddingMode.PKCS7;

        ICryptoTransform cTransform = tdes.CreateEncryptor();
        byte[] resultArray =
          cTransform.TransformFinalBlock(toEncryptArray, 0,
          toEncryptArray.Length);
        tdes.Clear();
        return Convert.ToBase64String(resultArray, 0, resultArray.Length);
    }

    public static string Decrypt(string cipherString, bool useHashing)
    {


        byte[] keyArray;

        byte[] toEncryptArray = Convert.FromBase64String(cipherString);

        System.Configuration.AppSettingsReader settingsReader =
                                            new AppSettingsReader();

        string key = (string)settingsReader.GetValue("SecurityKey", typeof(String));

        if (useHashing)
        {

            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();
        }
        else
        {
            keyArray = UTF8Encoding.UTF8.GetBytes(key);
        }

        TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
        tdes.Key = keyArray;
        tdes.Mode = CipherMode.ECB;
        tdes.Padding = PaddingMode.PKCS7;

        ICryptoTransform cTransform = tdes.CreateDecryptor();
        byte[] resultArray = cTransform.TransformFinalBlock(
                             toEncryptArray, 0, toEncryptArray.Length);
        tdes.Clear();
        return UTF8Encoding.UTF8.GetString(resultArray);
    }

    //CHANGES - 28-11-2022
    public static string RegisterRoutes(string routes)
    {
        string MainUrl = routes;
        string Url = null;
        string[] Urllast = null;
        string RouteUrl = null;
        try
        {

            RouteTable.Routes.Clear();
            Urllast = MainUrl.Split('/');
            Url = MainUrl.Split('/').Last();
            RouteUrl = Url.Split('.').First();

            if (Urllast.Count() == 7)
            {
                RouteTable.Routes.MapPageRoute(RouteUrl, Urllast[4] + "/" + Urllast[5] + "/" + RouteUrl, "~/" + Urllast[4] + "/" + Urllast[5] + "/" + Url);
                //RouteTable.Routes.MapPageRoute(RouteUrl,  Urllast[5] + "/" + RouteUrl, "~/" + Urllast[5] + "/" + Url);
            }
            else if (Urllast.Count() == 6)
            {
                //RouteTable.Routes.MapPageRoute(RouteUrl, Urllast[3] + "/" + Urllast[4] + "/" + RouteUrl, "~/" + Urllast[3] + "/" + Urllast[4] + "/" + Url);

                RouteTable.Routes.MapPageRoute(RouteUrl, Urllast[4] + "/" + Urllast[5] + "/" + RouteUrl, "~/" + Urllast[4] + "/" + Urllast[5] + "/" + Url);
            }

        }
        catch (Exception ex)
        {

            LogException(ex, ex.Source);
        }


        return RouteUrl;
    }

    //CHANGES - 28-11-2022
    public static void DefaultRoutes()
    {
        try
        {
            var route = RouteTable.Routes.OfType<Route>().Count();
            if (route > 2)
            {

            }
            else
            {
                //RouteTable.Routes.Clear();
                RouteTable.Routes.MapPageRoute("Default", "Home/Default", "~/Home/Default.aspx");
                RouteTable.Routes.MapPageRoute("MasterSearch", "Master/CommonSearch/MasterSearch", "~/Master/CommonSearch/MasterSearch.aspx");
                RouteTable.Routes.MapPageRoute("Lkp_Employee", "Master/CommonSearch/Lkp_Employee", "~/Master/CommonSearch/Lkp_Employee.aspx");
                RouteTable.Routes.MapPageRoute("CommonSearch", "Master/CommonSearchs", "~/Master/CommonSearchs.aspx");
                RouteTable.Routes.MapPageRoute("Error", "Error/ErrorPage", "~/Error/ErrorPage.aspx");
                RouteTable.Routes.MapPageRoute("Search", "Transaction/CaseTracking/Search", "~/Transaction/CaseTracking/Search.aspx");



            }

        }
        catch (Exception ex)
        {
            LogException(ex, ex.Source);
        }
    }
    public static void ErrorLog(string GetType, string Message, string source)
    {
        try
        {
            ExceptionLogBO objBO = new ExceptionLogBO();


            objBO.App_Name = Convert.ToString(System.Web.HttpContext.Current.Session["SysCode"]);
            objBO.MainModule = Convert.ToString(System.Web.HttpContext.Current.Session["ParentMenuID"]);
            objBO.SubModule = Convert.ToString(System.Web.HttpContext.Current.Session["SubModName"]);
            objBO.Err_Type = GetType;
            objBO.Err_Execp = Message;
            objBO.Err_Source = source;
            objBO.Err_Date = DateTime.Now;

            // int Result = objBO.InsertErrorLog(objBO);
            InsertErrorLog(objBO);
            //return Result.ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static void InsertErrorLog(ExceptionLogBO obj)
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["NC_Error_Con"].ToString());

        try
        {

            int result = 0;
            SqlParameter[] sqlparam = new SqlParameter[18];
            sqlparam[0] = new SqlParameter("@F_App_Name", obj.App_Name);
            sqlparam[1] = new SqlParameter("@F_Module", obj.MainModule);
            sqlparam[2] = new SqlParameter("@F_SubModule", obj.SubModule);
            sqlparam[3] = new SqlParameter("@F_Err_Type", obj.Err_Type);
            sqlparam[4] = new SqlParameter("@F_Err_Execp", obj.Err_Execp);

            if (obj.Err_Source == null || obj.Err_Source == "")
            {
                obj.Err_Source = "Page Not found.";
                sqlparam[5] = new SqlParameter("@F_Err_Source", obj.Err_Source);
            }
            else
            {
                sqlparam[5] = new SqlParameter("@F_Err_Source", obj.Err_Source);
            }
            //string a = Context.Request.ServerVariables["REMOTE_ADDR"];
            //string b = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            sqlparam[6] = new SqlParameter("@F_CREATEDID", dt.Rows[0]["Entity_Id"].ToString());
            sqlparam[7] = new SqlParameter("@F_CREATEDTYPE", dt.Rows[0]["Entity_Type_Code"].ToString());
            //sqlparam[8] = new SqlParameter("@F_CREATEDIP", dt.Rows[0]["CreatedIP"].ToString());
            sqlparam[8] = new SqlParameter("@F_CREATEDIP", HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);
            sqlparam[9] = new SqlParameter("@F_CREATEDBY", dt.Rows[0]["Entity_Id"].ToString());
            sqlparam[10] = new SqlParameter("@F_CREATEDBYUNAME", dt.Rows[0]["Entity_Name"].ToString());
            sqlparam[11] = new SqlParameter("@F_UPDATEDID", null);
            sqlparam[12] = new SqlParameter("@F_UPDATEDTYPE", null);
            sqlparam[13] = new SqlParameter("@F_UPDATEDIP", null);
            sqlparam[14] = new SqlParameter("@F_UPDATEDBY", null);
            sqlparam[15] = new SqlParameter("@F_UPDATEDBYUNAME", null);
            sqlparam[16] = new SqlParameter("@F_SESSIONID", System.Web.HttpContext.Current.Session["UId"]);
            sqlparam[17] = new SqlParameter("@F_FORMCODE", dt.Rows[0]["FormID"].ToString());

            result = SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "USP_Insert_ErrorLog", sqlparam);


        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            con.Close();
            con.Dispose();
        }

    }
}

