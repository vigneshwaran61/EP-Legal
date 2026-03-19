using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using BusinessObject;

namespace DataAccessLayer
{
    public class UserLoginDal
    {
        string strConnAkshPatal;
        string strConn ;
        string MFEKACONN ;

        public UserLoginDal()
        {
            try
            {
                strConnAkshPatal = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
               strConn = ConfigurationManager.ConnectionStrings["ConnUser"].ToString();
                MFEKACONN = ConfigurationManager.ConnectionStrings["MFEKACONN"].ConnectionString.ToString();

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataTable GetUserPassword(int SessionID, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@session", SqlDbType.Int);
                param[0].Value = SessionID;

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_get_Uname_Pass", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        public DataTable UserValidate(UserLogin objUserLogin, ref string Err)
        {
            try
            {

                SqlParameter[] Param = new SqlParameter[2];
                Param[0] = new SqlParameter("@username", objUserLogin.UserName);
                Param[1] = new SqlParameter("@password", objUserLogin.UserPassword);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "UserMaster_Check", Param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        public DataTable SaveUserSessionDetails(UserSession objUserSession, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[15];
                param[0] = new SqlParameter("@SignIn_Time", objUserSession.SignInTime);
                param[1] = new SqlParameter("@User_ID", objUserSession.SessionUserID);
                param[2] = new SqlParameter("@Username", objUserSession.SessionUserName);
                param[3] = new SqlParameter("@DomainName", objUserSession.SessionDomainName);
                param[4] = new SqlParameter("@DatabaseName", objUserSession.SessionDatabaseName);
                param[5] = new SqlParameter("@IPAddress", objUserSession.SessionIPAddress);
                param[6] = new SqlParameter("@MacAddress", objUserSession.SessionMacAddress);
                param[7] = new SqlParameter("@InstanceName", objUserSession.SessionInstanceName);
                param[8] = new SqlParameter("@ServerIP", objUserSession.SessionServerIP);
                param[9] = new SqlParameter("@Entity_Code", objUserSession.SessionEntityCode);
                param[10] = new SqlParameter("@Entity_Name", objUserSession.SessionEntityName);
                param[11] = new SqlParameter("@Entity_Type_Code", objUserSession.SessionEntityTypeCode);
                param[12] = new SqlParameter("@Entity_Company_Code", objUserSession.SessionCompanyCode);
                param[13] = new SqlParameter("@Entity_Company_Desc", objUserSession.SessionCompanyDesc);
                param[14] = new SqlParameter("@Entity_ID", objUserSession.SessionEntityID);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Session_mst_Insert", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        public DataTable GetWorkingBaseCompany(string UserCode)
        {
            try
            {
                SqlConnection conn = new SqlConnection(strConn);
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@EmpCode", UserCode);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_umg_GetWorkingBaseCompanyForEmployee", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int InsertIn_SessionLog(string UserName, string Entity_ID, string EntityType, string EntityName, int Session_ID, string Entity_Code, string Client_IPAddress, string Log_Time, string AppCode, string MainModCode, string SubModCode, string SubModName, string ClientMACAddress, string BrowserType, string BrowserVersion, string BrowserMajVersion, string BrowserMinVersion)
        {
            int result;
            SqlConnection conn = new SqlConnection(strConn);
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
            catch
            {
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        #region Employee Search
        public DataTable GetEmpList(string EmpCode, string EmpName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(EmpCode))
                {
                    param[0] = new SqlParameter("@Code", EmpCode);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(EmpName))
                {
                    param[1] = new SqlParameter("@Name", EmpName);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConnAkshPatal, CommandType.StoredProcedure, "Usp_Get_LegalEmpDataForLkp ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }




        public DataTable GetRights(string EntityID, ref string Err)
        {
            SqlConnection con = new SqlConnection(MFEKACONN);
            try
            {
                SqlParameter[] sqlParam = new SqlParameter[1];
                sqlParam[0] = new SqlParameter("@EntiyCode", EntityID);
                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Usp_GetBranchRightWise", sqlParam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
        }

        public DataTable GetBranches(string EntityID, ref string Err)
        {
            SqlConnection con = new SqlConnection(MFEKACONN);
            try
            {
                SqlParameter[] sqlParam = new SqlParameter[1];
                sqlParam[0] = new SqlParameter("@EntityId", EntityID);
                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Usp_GetBranchCode_Names", sqlParam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

        }

        public DataTable GetResourceBranches(string EntityID, ref string Err)
        {
            SqlConnection con = new SqlConnection(MFEKACONN);
            try
            {
                SqlParameter[] sqlParam = new SqlParameter[1];
                sqlParam[0] = new SqlParameter("@EntityId", EntityID);
                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Usp_MFEKA_GetResourceBranchCode_Names", sqlParam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

        }

        public DataTable GetArbitratorList(string ArbCode, string ArbName, string CodeType, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                if (!string.IsNullOrEmpty(ArbCode))
                {
                    param[0] = new SqlParameter("@Code", ArbCode);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(ArbName))
                {
                    param[1] = new SqlParameter("@Name", ArbName);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", DBNull.Value);
                }
                param[2] = new SqlParameter("@Type", CodeType);
                DataSet ds = SqlHelper.ExecuteDataset(strConnAkshPatal, CommandType.StoredProcedure, "Usp_Get_ArbitratorLkp", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        #endregion

        public DataTable GetAdvocateList(string ArbCode, string ArbName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(ArbCode))
                {
                    param[0] = new SqlParameter("@Code", ArbCode);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(ArbName))
                {
                    param[1] = new SqlParameter("@Name", ArbName);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConnAkshPatal, CommandType.StoredProcedure, "Usp_Get_AdvocateLkp", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }

        public string Get_SSoAuthKey(int session)
        {
            SqlConnection conn = new SqlConnection(strConn);
            object ssoAuthKey;
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@session", session);

                ssoAuthKey = SqlHelper.ExecuteScalar(conn, CommandType.StoredProcedure, "usp_get_Sso_AuthKey", sqlparam);
                return ssoAuthKey.ToString();
            }
            catch
            {
                throw;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
