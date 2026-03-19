using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;



namespace DataAccessLayer
{
   public class MenuDal
    {


       public MenuDal()
       {
           try
           {
               strConn = ConfigurationManager.ConnectionStrings["ConnUser"].ToString();
           }
           catch(Exception ex)
           {
               ExceptionLog.LogException(ex, ex.Source);
           }
           }

       string strConn;


       public DataSet GetParentMenu(string Type, string AppCode, string UserName ,ref string Err)
       {
           try
           {
               DataSet ds = new DataSet();

               SqlParameter[] sqlparam = new SqlParameter[3];
               sqlparam[0] = new SqlParameter("@Type", Type);
               sqlparam[1] = new SqlParameter("@AppCode", AppCode);
               sqlparam[2] = new SqlParameter("@UserName", UserName);

               ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_umg_GetAllUserRights", sqlparam);
               return ds;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }

       }

       public DataSet GetHomeLink(string SysCode, string SysType, ref string Err)
       {
           try
           {
               DataSet ds = new DataSet();
               SqlParameter[] sqlparam = new SqlParameter[2];
               sqlparam[0] = new SqlParameter("@SysCode", SysCode);
               sqlparam[1] = new SqlParameter("@SysType", SysType);
               ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SysHomeLink", sqlparam);
               return ds;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }
       }

       public DataSet GetHomeLink_Test(string SysCode, string SysType, string serverip)
       {
           DataSet ds = new DataSet();
           SqlConnection conn = new SqlConnection(strConn);
           SqlParameter[] sqlparam = new SqlParameter[3];
           sqlparam[0] = new SqlParameter("@SysCode", SysCode);
           sqlparam[1] = new SqlParameter("@SysType", SysType);
           sqlparam[2] = new SqlParameter("@SysURL", serverip);
           ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SysHomeLink_Test", sqlparam);
           return ds;
       }

       public DataSet GetSystemActivation(string SysCode, string SysType,ref string Err)
       {
           try
           {

               SqlParameter[] sqlparam = new SqlParameter[2];
               sqlparam[0] = new SqlParameter("@VarSyscode", SysCode);
               sqlparam[1] = new SqlParameter("@SysType", SysType);
               DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_ChkSystemActivation", sqlparam);
               return ds;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }
       }
    }
}
