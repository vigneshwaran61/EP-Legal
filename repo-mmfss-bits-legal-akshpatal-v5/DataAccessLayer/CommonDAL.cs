using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Data;

public class CommonDAL
{
    string connStr;
    string CommonDBConnectionString;

    public CommonDAL()
    {
        try
        {
            connStr = System.Configuration.ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
            CommonDBConnectionString = System.Configuration.ConfigurationManager.AppSettings["CommonDBConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
            //    
        // TODO: Add constructor logic here
        //
    }

    public int InsertIn_SessionLog(string UserName, string Entity_ID, string EntityType, string EntityName, int Session_ID, string Entity_Code, string Client_IPAddress, string Log_Time, string AppCode, string MainModCode, string SubModCode, string SubModName, string ClientMACAddress, string BrowserType, string BrowserVersion, string BrowserMajVersion, string BrowserMinVersion)
    {
        int result;
        SqlConnection conn = new SqlConnection(connStr);
        string AppDatabase = conn.Database.ToString();

        SqlParameter[] param = new SqlParameter[18];
        param[0] = new SqlParameter("@f_UserName", UserName);
        param[1] = new SqlParameter("@f_Entity_ID", Entity_ID);
        param[2] = new SqlParameter("@f_EntityType", EntityType);
        param[3] = new SqlParameter("@f_EntityName", EntityName);
        param[4] = new SqlParameter("@f_Session_ID", Session_ID);
        param[5] = new SqlParameter("@f_Entity_Code", Entity_Code);
        param[6] = new SqlParameter("@f_Client_IPAddress", Client_IPAddress);
        param[7] = new SqlParameter("@f_Log_Time", Log_Time);
        param[8] = new SqlParameter("@f_AppCode", AppCode);
        param[9] = new SqlParameter("@f_MainModCode", MainModCode);
        param[10] = new SqlParameter("@f_SubModCode", SubModCode);
        param[11] = new SqlParameter("@f_SubModName", SubModName);
        param[12] = new SqlParameter("@f_ClientMACAddress", ClientMACAddress);
        param[13] = new SqlParameter("@f_AppDatabase", AppDatabase);
        param[14] = new SqlParameter("@f_BrowserType", BrowserType);
        param[15] = new SqlParameter("@f_BrowserVersion", BrowserVersion);
        param[16] = new SqlParameter("@f_BrowserMajVersion", BrowserMajVersion);
        param[17] = new SqlParameter("@f_BrowserMinVersion", BrowserMinVersion);
        result = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "USP_Insert_Session_Log", param);

        try
        {
            return result;
        }
        catch(Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
            //throw;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }
    }

    public DataTable GetDate(string Date, string DateFormat, ref string Err)
    {
        DataSet ds = new DataSet();
        try
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Date", Date);
            param[1] = new SqlParameter("@DateFormat", DateFormat);

            ds = SqlHelper.ExecuteDataset(CommonDBConnectionString, CommandType.StoredProcedure, "USP_GeFormatedDate", param);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
        }
        return ds.Tables[0];
    }
}