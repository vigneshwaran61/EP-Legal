using System.Configuration;
using System.Data.SqlClient;
using System;


/// <summary>
/// created by Ravindra
/// Summary description for Connection
/// </summary>
public class Connection
{
    private static SqlConnection sqlconn; 
	public Connection()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static SqlConnection Conn_MMFSL_APP_LEGAL_PROCESS
    {
        
        get
        {
            try
            {
            sqlconn = new SqlConnection();
            sqlconn.ConnectionString = ConfigurationManager.ConnectionStrings["Conn_223_MMFSL_APP_LEGAL_PROCESS"].ToString();
            return sqlconn;
            }
            catch(Exception ex)
            {
             ExceptionLog.LogException(ex, ex.Source);
             return null;
            }
        }
    }
       
    
    public static SqlConnection Conn_144_BussTarget
    {
        get
        {
            try
            {
                sqlconn = new SqlConnection();
                sqlconn.ConnectionString = ConfigurationManager.ConnectionStrings["Conn_144_BussTarget"].ToString();
                return sqlconn;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
    public static SqlConnection Conn_70_BussTarget
    {
        get
        {
            try
            {
                sqlconn = new SqlConnection();
                sqlconn.ConnectionString = ConfigurationManager.ConnectionStrings["Conn_70_BussTarget"].ToString();
                return sqlconn;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
    public static SqlConnection Conn_30_3_BussTarget
    {
        get
        {
            try
            {
                sqlconn = new SqlConnection();
                sqlconn.ConnectionString = ConfigurationManager.ConnectionStrings["Conn_30_3_BussTarget"].ToString();
                return sqlconn;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}