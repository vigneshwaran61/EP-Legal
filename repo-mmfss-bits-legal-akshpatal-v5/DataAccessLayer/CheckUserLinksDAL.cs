using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

namespace DataAccessLayer
{
    public class CheckUserLinksDAL
    {
        string strConn;
        public CheckUserLinksDAL()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnUser"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataSet Bind_ApplicationList()
        {
            SqlConnection conn = new SqlConnection(strConn);
            try
            {                
                DataSet result;
                result = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_umg_Get_Application_List");
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

                //throw;
            }
            finally
            {
                //dSet.Dispose();
                conn.Close();
                conn.Dispose();
            }
        }



        public DataSet GetModuleName(string AppCode, string UserName)
        {
            try
            {
                DataSet ds = new DataSet();

                SqlParameter[] sqlparam = new SqlParameter[2];                
                sqlparam[0] = new SqlParameter("@AppCode", AppCode);
                sqlparam[1] = new SqlParameter("@UserName", UserName);

                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_umg_Get_Module_List", sqlparam);                
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }


        public DataSet GetLinkDetails(string AppCode, string UserName)
        {
            try
            {
                DataSet ds = new DataSet();

                SqlParameter[] sqlparam = new SqlParameter[2];
                sqlparam[0] = new SqlParameter("@AppCode", AppCode);
                sqlparam[1] = new SqlParameter("@UserName", UserName);

                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_umg_Get_SubModule_List", sqlparam);                
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }


    }
}
