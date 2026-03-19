using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

/// <summary>
/// Summary description for SessionDAL
/// </summary>
public class SessionDAL
{
    //string connStr = string.Empty;
    //ConnectionStr.Service obj = new ConnectionStr.Service();
    string StrConn;
    public SessionDAL()
    {
        try 
        {
            StrConn = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
        }
        catch(Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
   
    //public string GetConnectionString_Mmfsl_User_Master_Live()
    //{
    //    obj.Credentials = System.Net.CredentialCache.DefaultCredentials;
    //    string ServerName = obj.ServerName("2");
    //    string DataBaseName = obj.DBName("2");
    //    string UID = obj.Userid("2");
    //    string PWD = obj.Password("2");

    //    //string StrConn = "Data Source=" + ServerName + ";Initial Catalog=" + DataBaseName + ";User ID=" + UID + ";Password=" + PWD;
       
    //    return StrConn;
    //}

    public DataTable Insert(SessionBO SBO)
    {
      //  connStr = GetConnectionString_Mmfsl_User_Master_Live();
        SqlConnection conn = new SqlConnection(StrConn);
        DataSet result;
        SqlParameter[] sqlparam = new SqlParameter[15];
        sqlparam[0] = new SqlParameter("@SignIn_Time", SBO.SignIn_Time);
        sqlparam[1] = new SqlParameter("@User_ID", SBO.User_ID);
        sqlparam[2] = new SqlParameter("@Username", SBO.Username);
        sqlparam[3] = new SqlParameter("@DomainName", SBO.DomainName);
        sqlparam[4] = new SqlParameter("@DatabaseName", SBO.DatabaseName);
        sqlparam[5] = new SqlParameter("@IPAddress", SBO.IPAddress);
        sqlparam[6] = new SqlParameter("@MacAddress", SBO.MacAddress);
        sqlparam[7] = new SqlParameter("@InstanceName", SBO.InstanceName);
        sqlparam[8] = new SqlParameter("@ServerIP", SBO.ServerIP);
        sqlparam[9] = new SqlParameter("@Entity_Code", SBO.Entity_Code);
        sqlparam[10] = new SqlParameter("@Entity_Name", SBO.Entity_Name);
        sqlparam[11] = new SqlParameter("@Entity_Type_Code", SBO.Entity_Type_Code);
        sqlparam[12] = new SqlParameter("@Entity_Company_Code", SBO.Entity_Company_Code);
        sqlparam[13] = new SqlParameter("@Entity_Company_Desc", SBO.Entity_Company_Desc);
        sqlparam[14] = new SqlParameter("@Entity_Id", SBO.Entity_Code);
        result = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "Session_mst_Insert", sqlparam);
        try
        {
            return result.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
           // throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }

    public DataTable Selectsession(SessionBO SBO)
    {
        //connStr = GetConnectionString_Mmfsl_User_Master_Live();
        SqlConnection conn = new SqlConnection(StrConn);
        DataSet result;
        SqlParameter[] sqlparam = new SqlParameter[2];
        sqlparam[0] = new SqlParameter("@SignIn_Time", SBO.SignIn_Time);
        sqlparam[1] = new SqlParameter("@UserID", SBO.User_ID);
        result = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "Session_mst_Select", sqlparam);
        try
        {
            return result.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
          //  throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }
    public DataTable SelectsessionUserID(SessionBO SBO)
    {
       // connStr = GetConnectionString_Mmfsl_User_Master_Live();
        SqlConnection conn = new SqlConnection(StrConn);
        DataSet result;
        SqlParameter[] sqlparam = new SqlParameter[1];
        sqlparam[0] = new SqlParameter("@UserID", SBO.User_ID);
        result = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Session_mst_SelectDetails", sqlparam);
        try
        {
            return result.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
          //  throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }
    public int Update(SessionBO SBO)
    {
        //connStr = GetConnectionString_Mmfsl_User_Master_Live();
        SqlConnection conn = new SqlConnection(StrConn);
        int result;
        SqlParameter[] sqlparam = new SqlParameter[2];
        sqlparam[0] = new SqlParameter("@SessionID", SBO.Session_ID);
        sqlparam[1] = new SqlParameter("@SignOut_Time", SBO.SignOut_Time);
        result = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "Session_mst_Update", sqlparam);
        try
        {
            return result;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
           // throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }

}
