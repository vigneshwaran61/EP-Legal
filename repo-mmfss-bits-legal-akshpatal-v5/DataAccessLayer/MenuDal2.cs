using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;

namespace DataAccessLayer
{
    public class MenuDal2
    {
        public MenuDal2()
        {
            try
            {
                strConn = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
            }

            catch (Exception ex)
           
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        string strConn;

        //ConnectionStr.Service obj = new ConnectionStr.Service();
        //public string GetConnectionString_User_Live()
        //{
        //    string ServerName = obj.ServerName("2");
        //    string DataBaseName = obj.DBName("2");
        //    string UID = obj.Userid("2");
        //    string PWD = obj.Password("2");

        //   // string StrConn = "Data Source=" + ServerName + ";Initial Catalog=" + DataBaseName + ";User ID=" + UID + ";Password=" + PWD;
        //    string StrConn = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
        //    return StrConn;
        //}
        //string strConn = string.Empty;
        //public DataTable GetParentMenu(int MenuId, int ParentMenuID, int UserId)
        //{
        //    strConn = GetConnectionString_User_Live();
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[3];
        //    sqlparam[0] = new SqlParameter("@getmenu", MenuId);
        //    sqlparam[1] = new SqlParameter("@mainmenu", ParentMenuID);
        //    sqlparam[2] = new SqlParameter("@UserId", UserId);

        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_GetMenuListTemp_ForCallMgmt", sqlparam);
        //    return ds.Tables[0];

        //}

        //public DataTable GetMainModuleDetails(string AppCode)
        //{
        //    strConn = GetConnectionString_User_Live();
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[1];
        //    sqlparam[0] = new SqlParameter("@AppCode", AppCode);

        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_MainModuleList", sqlparam);
        //    return ds.Tables[0];

        //}

        //public DataTable GetSubModuleDetails(string MainModuleCode)
        //{
        //    strConn = GetConnectionString_User_Live();
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[1];
        //    sqlparam[0] = new SqlParameter("@MainModCode", MainModuleCode);

        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SubModuleDetails", sqlparam);
        //    return ds.Tables[0];

        //}


        //public DataTable GetParentSubMenu(int MenuId, int ParentMenuID, int UserId)
        //{
        //    strConn = GetConnectionString_User_Live();
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[3];
        //    sqlparam[0] = new SqlParameter("@getmenu", MenuId);
        //    sqlparam[1] = new SqlParameter("@mainmenu", ParentMenuID);
        //    sqlparam[2] = new SqlParameter("@UserId", UserId);

        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_GetMenuListTemp", sqlparam);
        //    return ds.Tables[0];

        //}

        //public DataTable GetURL(string SubModID)
        //{
        //    strConn = GetConnectionString_User_Live();
        //    DataSet ds = new DataSet();
        //    SqlParameter[] sqlparam = new SqlParameter[1];
        //    sqlparam[0] = new SqlParameter("@SubModID", SubModID);
        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetPageLocationName", sqlparam);
        //    return ds.Tables[0];

        //}


        //public DataTable GetParentMenu(string AppCode)
        //{
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[1];
        //    sqlparam[0] = new SqlParameter("@AppCode", AppCode);
        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_APL_Get_MainModuleList", sqlparam);
        //    return ds.Tables[0];

        //}

        //public DataTable GetParentSubMenu(string MainModuleCode)
        //{
        //    DataSet ds = new DataSet();

        //    SqlParameter[] sqlparam = new SqlParameter[1];
        //    sqlparam[0] = new SqlParameter("@MainModCode", MainModuleCode);

        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_APL_Get_SubModuleDetails", sqlparam);
        //    return ds.Tables[0];

        //}

        public DataSet GetParentMenu(string Type, string AppCode, string UserName)
        {
            DataSet ds = new DataSet();

            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@Type", Type);
            sqlparam[1] = new SqlParameter("@AppCode", AppCode);
            sqlparam[2] = new SqlParameter("@UserName", UserName);

            ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_umg_GetAllUserRights", sqlparam);
            return ds;

        }

        //public DataSet GetHomeLink(string SysCode, string SysType)
        //{
        //    DataSet ds = new DataSet();
        //    SqlParameter[] sqlparam = new SqlParameter[2];
        //    sqlparam[0] = new SqlParameter("@SysCode", SysCode);
        //    sqlparam[1] = new SqlParameter("@SysType", SysType);
        //    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SysHomeLink", sqlparam);
        //    return ds;
        //}


        public DataSet GetHomeLNK(string SysCode, string SysType, string serverip)
        {
            DataSet ds = new DataSet();
            SqlConnection conn = new SqlConnection(strConn);
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@SysCode", SysCode);
            sqlparam[1] = new SqlParameter("@SysType", SysType);
            sqlparam[2] = new SqlParameter("@SysURL", serverip);
            ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SysHomeLNK", sqlparam);
            return ds;
        }

        public DataSet GetSystemActivation(string SysCode, string SysType)
        {

            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@VarSyscode", SysCode);
            sqlparam[1] = new SqlParameter("@SysType", SysType);
            DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_ChkSystemActivation", sqlparam);
            return ds;
        }

    }
}
