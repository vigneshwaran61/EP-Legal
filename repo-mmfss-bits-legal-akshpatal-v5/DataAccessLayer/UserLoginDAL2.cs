using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

/// <summary>
/// Summary description for UserLoginDAL
/// </summary>
public class UserLoginDAL2
{
    string connStr;
    public UserLoginDAL2()
    {
        try
        {
            connStr = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        //
        // TODO: Add constructor logic here
        //
    }


    public DataSet Get_UnamePass(int session)
    {
        SqlConnection conn = new SqlConnection(connStr);

        try
        {
            DataSet ds;
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@session", session);

            ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_get_Uname_Pass", sqlparam);
            return ds;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            conn.Close();
            conn.Dispose();                                                                    
        }


    }

    public DataTable Check(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);

        try
        {
            DataSet ds;
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@username", UBO.username);
            sqlparam[1] = new SqlParameter("@password", UBO.password);
            //string con = ConfigurationManager.AppSettings["ConnectionString"].ToString();
            ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "UserMaster_Check", sqlparam);
            if (ds.Tables[0].Rows.Count != 0)
            {
                UBO.userid = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"].ToString());
                UBO.username = ds.Tables[0].Rows[0]["UserName"].ToString();
                UBO.logged = Convert.ToBoolean(ds.Tables[0].Rows[0]["Logged"].ToString());
                UBO.EntityType  = ds.Tables[0].Rows[0]["Entity_Type_Code"].ToString();
                //UBO.SRNO = Convert.ToInt32(ds.Tables[0].Rows[0]["SRNO"].ToString());
                //UBO.active = ds.Tables[0].Rows[0]["active"].ToString();
                //UBO.branch = ds.Tables[0].Rows[0]["branch"].ToString();
            
            }

            return ds.Tables[0];
        }

        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }
    //Below Fn Used in 3 Pages UserLogin.aspx,SignOut.aspx and ForcefullySignOut.aspx
    public int UpdateLoginStatus(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);

        try
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@Userid", UBO.userid);
            sqlparam[1] = new SqlParameter("@Logged", UBO.logged);
            //string con = ConfigurationManager.AppSettings["ConnectionString"].ToString();
            result = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "sp_UpdateLoginStatus", sqlparam);

            return result;

        }

        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }

    }

    public DataTable Fill_UserMst_LoggedRecords(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        DataSet dSet = new DataSet();
        SqlParameter[] sqlparam = new SqlParameter[2];
        sqlparam[0] = new SqlParameter("@txtSearch", UBO.username);
        sqlparam[1] = new SqlParameter("@SearchFieldindex", UBO.userid);
        dSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "Sp_Get_UserMst_LoggedRecords", sqlparam);
        try
        {
            return dSet.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }

    }
    // For UnlockUser
    public DataTable fn_GetUserEmailId(UserLoginBO BO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        DataSet dSet = new DataSet();
        dSet = SqlHelper.ExecuteDataset(conn, CommandType.Text, "Select dbo.fn_GetUserEmailId('" + BO.username + "')");
        try
        {
            return dSet.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }
    }
    public int Insert_UserUnlockCode(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        // DataSet dSet = new DataSet();
        int result;
        SqlParameter[] sqlparam = new SqlParameter[1];
        sqlparam[0] = new SqlParameter("@Sys_UserName", UBO.username);
        result = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "Sp_Insert_UserUnlockCode", sqlparam);
        try
        {
            return result;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
        finally
        {
            //dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }

    }
    public DataTable fn_Get_UserUnlockCodeValid(UserLoginBO BO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        DataSet dSet = new DataSet();
        dSet = SqlHelper.ExecuteDataset(conn, CommandType.Text, "Select dbo.fn_Get_UserUnlockCodeValid ('" + BO.username + "','" + BO.Sys_RandomNo + "')");
        try
        {
            return dSet.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
        finally
        {
            conn.Close();
            conn.Dispose();
        }
    }
    public int Update_UserUnlockCode(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        //DataSet dSet = new DataSet();
        int result;
        SqlParameter[] sqlparam = new SqlParameter[2];
        sqlparam[0] = new SqlParameter("@Sys_UserName", UBO.username);
        sqlparam[1] = new SqlParameter("@Sys_RandomNo", UBO.Sys_RandomNo);
        result = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "Sp_Update_UserUnlockCode", sqlparam);
        try
        {
            return result;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
            //throw;
        }
        finally
        {
            //dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }

    }
    public DataTable GetUserDetails(UserLoginBO UBO)
    {
        SqlConnection conn = new SqlConnection(connStr);
        DataSet dSet = new DataSet();
        SqlParameter[] sqlparam = new SqlParameter[1];
        sqlparam[0] = new SqlParameter("@UserName", UBO.username);
        
        dSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_GetUserDetails", sqlparam);
        try
        {
            return dSet.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw;
        }
        finally
        {
            dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }
    }

    public DataTable GetWorkingBaseCompany(string UserCode)
    {
        try
        {
            SqlConnection conn = new SqlConnection(connStr);
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@EmpCode", UserCode);
            ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_umg_GetWorkingBaseCompanyForEmployee", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            
        }
    }
}