using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

namespace DatabaseAccess
{
    public class DBConnect
    {
        string ConnCommon;
        string ConnLegalLive;
        public DBConnect()
        {
            try
            {
                 ConnCommon = ConfigurationManager.AppSettings["CommonDBConnectionString"].ToString();
                 ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();
            }
            catch (Exception ex)
            {
        
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
            }
            
        }
        

        // public string GetConnectionString_CommonDev()
        // {


        //     string ServerName = obj.ServerName("0");
        //     string DataBaseName = obj.DBName("0");
        //     string UID = obj.Userid("0");
        //     string PWD = obj.Password("0");

        ////     string StrConn = "Data Source=" + ServerName + ";Initial Catalog=" + DataBaseName + ";User ID=" + UID + ";Password=" + PWD;


        //     return StrConn;
        // }
        // public string GetConnectionString_legal_Live()
        // {
        //     obj.Credentials = System.Net.CredentialCache.DefaultCredentials;
        //     string ServerName = obj.ServerName("1");
        //     string DataBaseName = obj.DBName("1");
        //     string UID = obj.Userid("1");
        //     string PWD = obj.Password("1");

        //    // string StrConn = "Data Source=" + ServerName + ";Initial Catalog=" + DataBaseName + ";User ID=" + UID + ";Password=" + PWD;

        //     return StrConn;
        // }

        public DataTable GetBranchData(string searchcode, string searchname, string empCode)
        {

            try
            {
                /// string conn = GetConnectionString_legal_Live();
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[3];

                sqlparam[0] = new SqlParameter("@ParentKey", searchcode);
                sqlparam[1] = new SqlParameter("@SearchCode", searchname);
                sqlparam[2] = new SqlParameter("@EmpCode", empCode);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Get_GetBranchforGrid", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
        }


        public DataTable GetBranchDetails(string EmpCode, string BranchCode, string MonthID, ref string Err)
        {

            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[3];

                sqlparam[0] = new SqlParameter("@EmpCode", EmpCode);
                sqlparam[1] = new SqlParameter("@BranchCode", BranchCode);
                sqlparam[2] = new SqlParameter("@MonthID", MonthID);

                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Get_GetAllBranchDetails", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }



        public DataTable GetBrancheByStateID(string statecode)
        {

            try
            {
                /// string conn = GetConnectionString_legal_Live();
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[1];
                if (!string.IsNullOrEmpty(statecode))
                    sqlparam[0] = new SqlParameter("@StateID", statecode);
                else
                    sqlparam[0] = new SqlParameter("@StateID", DBNull.Value);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Get_GetBrancheByStateID", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetData(int top, string searchtext, string searchcode)
        {

            try
            {

                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[3];
                sqlparam[0] = new SqlParameter("@topValue", top);
                sqlparam[1] = new SqlParameter("@searchText", searchtext);
                sqlparam[2] = new SqlParameter("@searchTag", searchcode);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Get_LookuppTopState", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GeMonth()
        {

            try
            {

                DataSet ds = new DataSet();

                ds = SqlHelper.ExecuteDataset(ConnCommon, CommandType.StoredProcedure, "usp_Get_Month");

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GeYear()
        {

            try
            {

                DataSet ds = new DataSet();

                ds = SqlHelper.ExecuteDataset(ConnCommon, CommandType.StoredProcedure, "usp_Get_Year");

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetLegalEmployeeDtl(clsLegal objclsLegal)
        {

            try
            {

                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@StateCode", objclsLegal.StateCd);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "sp_Get_LegalEmployeeDetails", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public bool InsertLegalEmployeeLnkBranch(clsLegal objclsLegal, ref string Err)
        {
            int result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;
                SqlConnection conn = new SqlConnection(strConn);
                conn.Open();
                System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
                cmDB.CommandType = System.Data.CommandType.StoredProcedure;
                cmDB.CommandText = "Sp_Insert_LegalEmployeeLinkBranch";
                cmDB.Connection = conn;

                System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
                p1.ParameterName = "@f_HrisCd";
                p1.SqlDbType = System.Data.SqlDbType.VarChar;
                p1.Direction = System.Data.ParameterDirection.Input;
                p1.Value = objclsLegal.HrisCd;
                cmDB.Parameters.Add(p1);

                System.Data.SqlClient.SqlParameter p2 = new System.Data.SqlClient.SqlParameter();
                p2.ParameterName = "@f_SAPCd";
                p2.SqlDbType = System.Data.SqlDbType.VarChar;
                p2.Direction = System.Data.ParameterDirection.Input;
                p2.Value = objclsLegal.SAPCd;
                cmDB.Parameters.Add(p2);

                System.Data.SqlClient.SqlParameter p3 = new System.Data.SqlClient.SqlParameter();
                p3.ParameterName = "@f_EmpNM";
                p3.SqlDbType = System.Data.SqlDbType.VarChar;
                p3.Direction = System.Data.ParameterDirection.Input;
                p3.Value = objclsLegal.EmpName;
                cmDB.Parameters.Add(p3);


                System.Data.SqlClient.SqlParameter p4 = new System.Data.SqlClient.SqlParameter();
                p4.ParameterName = "@f_BrnCd";
                p4.SqlDbType = System.Data.SqlDbType.VarChar;
                p4.Direction = System.Data.ParameterDirection.Input;
                p4.Value = objclsLegal.BrnCd;
                cmDB.Parameters.Add(p4);

                System.Data.SqlClient.SqlParameter p5 = new System.Data.SqlClient.SqlParameter();
                p5.ParameterName = "@f_BrnNm";
                p5.SqlDbType = System.Data.SqlDbType.VarChar;
                p5.Direction = System.Data.ParameterDirection.Input;
                p5.Value = objclsLegal.BrnNm;
                cmDB.Parameters.Add(p5);

                System.Data.SqlClient.SqlParameter p6 = new System.Data.SqlClient.SqlParameter();
                p6.ParameterName = "@f_StateSNCd";
                p6.SqlDbType = System.Data.SqlDbType.VarChar;
                p6.Direction = System.Data.ParameterDirection.Input;
                p6.Value = objclsLegal.StateSNCd;
                cmDB.Parameters.Add(p6);

                System.Data.SqlClient.SqlParameter p7 = new System.Data.SqlClient.SqlParameter();
                p7.ParameterName = "@f_StateGeoCd";
                p7.SqlDbType = System.Data.SqlDbType.VarChar;
                p7.Direction = System.Data.ParameterDirection.Input;
                p7.Value = objclsLegal.StateCd;
                cmDB.Parameters.Add(p7);

                System.Data.SqlClient.SqlParameter p8 = new System.Data.SqlClient.SqlParameter();
                p8.ParameterName = "@f_StateNm";
                p8.SqlDbType = System.Data.SqlDbType.VarChar;
                p8.Direction = System.Data.ParameterDirection.Input;
                p8.Value = objclsLegal.StateNm.Trim();
                cmDB.Parameters.Add(p8);

                System.Data.SqlClient.SqlParameter p9 = new System.Data.SqlClient.SqlParameter();
                p9.ParameterName = "@f_Month";
                p9.SqlDbType = System.Data.SqlDbType.VarChar;
                p9.Direction = System.Data.ParameterDirection.Input;
                p9.Value = objclsLegal.Month;
                cmDB.Parameters.Add(p9);

                System.Data.SqlClient.SqlParameter p10 = new System.Data.SqlClient.SqlParameter();
                p10.ParameterName = "@f_MonthID";
                p10.SqlDbType = System.Data.SqlDbType.Int;
                p10.Direction = System.Data.ParameterDirection.Input;
                p10.Value = objclsLegal.MonthId;
                cmDB.Parameters.Add(p10);

                System.Data.SqlClient.SqlParameter p11 = new System.Data.SqlClient.SqlParameter();
                p11.ParameterName = "@f_Year";
                p11.SqlDbType = System.Data.SqlDbType.BigInt;
                p11.Direction = System.Data.ParameterDirection.Input;
                p11.Value = objclsLegal.Year;
                cmDB.Parameters.Add(p11);

                System.Data.SqlClient.SqlParameter p12 = new System.Data.SqlClient.SqlParameter();
                p12.ParameterName = "@CreatedBy";
                p12.SqlDbType = System.Data.SqlDbType.VarChar;
                p12.Direction = System.Data.ParameterDirection.Input;
                p12.Value = objclsLegal.Createdby;
                cmDB.Parameters.Add(p12);

                System.Data.SqlClient.SqlParameter p13 = new System.Data.SqlClient.SqlParameter();
                p13.ParameterName = "@CreatedID";
                p13.SqlDbType = System.Data.SqlDbType.VarChar;
                p13.Direction = System.Data.ParameterDirection.Input;
                p13.Value = objclsLegal.CreatediD;
                cmDB.Parameters.Add(p13);


                System.Data.SqlClient.SqlParameter p14 = new System.Data.SqlClient.SqlParameter();
                p14.ParameterName = "@SessionID";
                p14.SqlDbType = System.Data.SqlDbType.BigInt;
                p14.Value = objclsLegal.SessionID;
                cmDB.Parameters.Add(p14);

                if (objclsLegal.FormID == 0)
                {
                    System.Data.SqlClient.SqlParameter p15 = new System.Data.SqlClient.SqlParameter();
                    p15.ParameterName = "@FormID";
                    p15.SqlDbType = System.Data.SqlDbType.BigInt;
                    p15.Direction = System.Data.ParameterDirection.Input;
                    p15.Value = DBNull.Value;
                    cmDB.Parameters.Add(p15);
                }
                else
                {
                    System.Data.SqlClient.SqlParameter p15 = new System.Data.SqlClient.SqlParameter();
                    p15.ParameterName = "@FormID";
                    p15.SqlDbType = System.Data.SqlDbType.BigInt;
                    p15.Direction = System.Data.ParameterDirection.Input;
                    p15.Value = objclsLegal.FormID;
                    cmDB.Parameters.Add(p15);

                }
                if (!string.IsNullOrEmpty(objclsLegal.FormIDCode))
                {
                    System.Data.SqlClient.SqlParameter p16 = new System.Data.SqlClient.SqlParameter();
                    p16.ParameterName = "@FormCode";
                    p16.SqlDbType = System.Data.SqlDbType.VarChar;
                    p16.Direction = System.Data.ParameterDirection.Input;
                    p16.Value = objclsLegal.FormIDCode;
                    cmDB.Parameters.Add(p16);
                }
                else
                {
                    System.Data.SqlClient.SqlParameter p16 = new System.Data.SqlClient.SqlParameter();
                    p16.ParameterName = "@FormCode";
                    p16.SqlDbType = System.Data.SqlDbType.VarChar;
                    p16.Direction = System.Data.ParameterDirection.Input;
                    p16.Value = DBNull.Value;
                    cmDB.Parameters.Add(p16);
                }
                System.Data.SqlClient.SqlParameter p17 = new System.Data.SqlClient.SqlParameter();
                p17.ParameterName = "@CreatedIP";
                p17.SqlDbType = System.Data.SqlDbType.VarChar;
                p17.Direction = System.Data.ParameterDirection.Input;
                p17.Value = objclsLegal.Createdip;
                cmDB.Parameters.Add(p17);

                System.Data.SqlClient.SqlParameter p18 = new System.Data.SqlClient.SqlParameter();
                p18.ParameterName = "@CreatedType";
                p18.SqlDbType = System.Data.SqlDbType.VarChar;
                p18.Direction = System.Data.ParameterDirection.Input;
                p18.Value = objclsLegal.CreatedType;
                cmDB.Parameters.Add(p18);

                System.Data.SqlClient.SqlParameter p19 = new System.Data.SqlClient.SqlParameter();
                p19.ParameterName = "@CreatedByUName";
                p19.SqlDbType = System.Data.SqlDbType.VarChar;
                p19.Direction = System.Data.ParameterDirection.Input;
                p19.Value = objclsLegal.CreatedbyUname;
                cmDB.Parameters.Add(p19);
                //  result = Convert.ToBoolean(cmDB.ExecuteNonQuery());
                result = cmDB.ExecuteNonQuery();
                conn.Close();
                return Convert.ToBoolean(result);


            } //try block end 
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
            finally
            {

            }
        }

        public bool UpdateLegalEmployeeLnkBranchAuth1(clsLegal objclsLegal)
        {
            int result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;
                SqlConnection conn = new SqlConnection(strConn);
                conn.Open();
                System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
                cmDB.CommandType = System.Data.CommandType.StoredProcedure;
                cmDB.CommandText = "Sp_Update_LegalEmployeeLinkBranchAuth1";
                cmDB.Connection = conn;

                System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
                p1.ParameterName = "@ID";
                p1.SqlDbType = System.Data.SqlDbType.BigInt;
                p1.Direction = System.Data.ParameterDirection.Input;
                p1.Value = objclsLegal.ID;
                cmDB.Parameters.Add(p1);



                System.Data.SqlClient.SqlParameter p2 = new System.Data.SqlClient.SqlParameter();
                p2.ParameterName = "@UpdatedBy";
                p2.SqlDbType = System.Data.SqlDbType.VarChar;
                p2.Direction = System.Data.ParameterDirection.Input;
                p2.Value = objclsLegal.Updatedby;
                cmDB.Parameters.Add(p2);

                System.Data.SqlClient.SqlParameter p3 = new System.Data.SqlClient.SqlParameter();
                p3.ParameterName = "@UpdatedIP";
                p3.SqlDbType = System.Data.SqlDbType.VarChar;
                p3.Direction = System.Data.ParameterDirection.Input;
                p3.Value = objclsLegal.Updatedip;
                cmDB.Parameters.Add(p3);

                //  result = Convert.ToBoolean(cmDB.ExecuteNonQuery());
                result = cmDB.ExecuteNonQuery();
                conn.Close();
                return Convert.ToBoolean(result);


            } //try block end 
            catch (Exception ex)
            {
                // throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
            finally
            {

            }
        }

        public bool UpdateLegalEmployeeLnkBranch(clsLegal objclsLegal)
        {
            int result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;
                SqlConnection conn = new SqlConnection(strConn);
                conn.Open();
                System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
                cmDB.CommandType = System.Data.CommandType.StoredProcedure;
                cmDB.CommandText = "Sp_Update_LegalEmployeeLinkBranch";
                cmDB.Connection = conn;

                System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
                p1.ParameterName = "@ID";
                p1.SqlDbType = System.Data.SqlDbType.BigInt;
                p1.Direction = System.Data.ParameterDirection.Input;
                p1.Value = objclsLegal.ID;
                cmDB.Parameters.Add(p1);



                System.Data.SqlClient.SqlParameter p2 = new System.Data.SqlClient.SqlParameter();
                p2.ParameterName = "@UpdatedBy";
                p2.SqlDbType = System.Data.SqlDbType.VarChar;
                p2.Direction = System.Data.ParameterDirection.Input;
                p2.Value = objclsLegal.Updatedby;
                cmDB.Parameters.Add(p2);

                System.Data.SqlClient.SqlParameter p3 = new System.Data.SqlClient.SqlParameter();
                p3.ParameterName = "@UpdatedIP";
                p3.SqlDbType = System.Data.SqlDbType.VarChar;
                p3.Direction = System.Data.ParameterDirection.Input;
                p3.Value = objclsLegal.Updatedip;
                cmDB.Parameters.Add(p3);

                //  result = Convert.ToBoolean(cmDB.ExecuteNonQuery());
                result = cmDB.ExecuteNonQuery();
                conn.Close();
                return Convert.ToBoolean(result);


            } //try block end 
            catch (Exception ex)
            {
                // throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
            finally
            {

            }
        }

        public DataTable GetlnkLegalEmployee(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[3];
                sqlparam[0] = new SqlParameter("@BranchCode", objclsLegal.BrnCd);
                sqlparam[1] = new SqlParameter("@Month", objclsLegal.Month);
                sqlparam[2] = new SqlParameter("@Year", objclsLegal.Year);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_LnkLegalEmployee", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetlnkLegalEmployeeValidation(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@BranchCode", objclsLegal.BrnCd);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_LnkLegalEmployeeForValidation", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable Get_PreviousMonth_LnkLegalEmployeeByState(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[3];
                sqlparam[0] = new SqlParameter("@StateCode", objclsLegal.StateCd);
                sqlparam[1] = new SqlParameter("@Month", objclsLegal.Month);
                sqlparam[2] = new SqlParameter("@Year", objclsLegal.Year);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_PreviousMonth_LnkLegalEmployeeByState", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetlnkLegalEmployeeForState(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[4];
                sqlparam[0] = new SqlParameter("@EmpCode", objclsLegal.HrisCd);
                sqlparam[1] = new SqlParameter("@StateCode", objclsLegal.StateSNCd);
                sqlparam[2] = new SqlParameter("@Month", objclsLegal.Month);
                sqlparam[3] = new SqlParameter("@Year", objclsLegal.Year);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_LnkLegalEmployeeByState", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetlnkLegalEmployeeForAuth1(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[4];
                //sqlparam[0] = new SqlParameter("@EmpCode", objclsLegal.HrisCd);
                sqlparam[0] = new SqlParameter("@StateCode", objclsLegal.StateCd);
                sqlparam[1] = new SqlParameter("@BranchCode", objclsLegal.BrnCd);
                sqlparam[2] = new SqlParameter("@Month", objclsLegal.Month);
                sqlparam[3] = new SqlParameter("@Year", objclsLegal.Year);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_BranchwiseEmployeeLnkForAuth1", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetlnkLegalEmployeeForAuth(clsLegal objclsLegal)
        {

            try
            { //try catch block started	


                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[4];
                //sqlparam[0] = new SqlParameter("@EmpCode", objclsLegal.HrisCd);
                sqlparam[0] = new SqlParameter("@StateCode", objclsLegal.StateCd);
                sqlparam[1] = new SqlParameter("@BranchCode", objclsLegal.BrnCd);
                sqlparam[2] = new SqlParameter("@Month", objclsLegal.Month);
                sqlparam[3] = new SqlParameter("@Year", objclsLegal.Year);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_BranchwiseEmployeeLnk", sqlparam);

                return ds.Tables[0];

                // conn.Close();

            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public int DeleteLegalEmployeeLnkBranch(clsLegal objclsLegal)
        {
            string strConn = ConnLegalLive;
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqlTran = null;
            // Connection Open
            conn.Open();

            //Transaction Begin
            sqlTran = conn.BeginTransaction();

            try
            { //try catch block started	


                int result = insert_t_Lgl_DeletedBranchEmp_Lnk(objclsLegal, sqlTran, conn);
                if (result != 0)
                {
                    System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
                    cmDB.CommandType = System.Data.CommandType.StoredProcedure;
                    cmDB.CommandText = "sp_Get_Delete_t_Lgl_BranchEmp_Lnk";
                    cmDB.Transaction = sqlTran;
                    cmDB.Connection = conn;

                    System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
                    p1.ParameterName = "@ID";
                    p1.SqlDbType = System.Data.SqlDbType.Int;
                    p1.Direction = System.Data.ParameterDirection.Input;
                    p1.Value = objclsLegal.ID;
                    cmDB.Parameters.Add(p1);
                    result = cmDB.ExecuteNonQuery();
                    sqlTran.Commit();
                }
                else
                {
                    sqlTran.Rollback();
                }
                conn.Close();
                return Convert.ToInt32(result);


            } //try block end 
            catch (Exception ex)
            {
                sqlTran.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //throw ex;
            }
            finally
            {

            }
        }
        public int insert_t_Lgl_DeletedBranchEmp_Lnk(clsLegal objclsLegal, SqlTransaction sqlTran, SqlConnection conn)
        {
            int result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;

                System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
                cmDB.CommandType = System.Data.CommandType.StoredProcedure;
                cmDB.CommandText = "sp_Get_insert_t_Lgl_DeletedBranchEmp_Lnk";
                cmDB.Transaction = sqlTran;
                cmDB.Connection = conn;

                System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
                p1.ParameterName = "@ID";
                p1.SqlDbType = System.Data.SqlDbType.Int;
                p1.Direction = System.Data.ParameterDirection.Input;
                p1.Value = objclsLegal.ID;
                cmDB.Parameters.Add(p1);
                System.Data.SqlClient.SqlParameter p2 = new System.Data.SqlClient.SqlParameter();
                p2.ParameterName = "@UpdatedType";
                p2.SqlDbType = System.Data.SqlDbType.NVarChar;
                p2.Direction = System.Data.ParameterDirection.Input;
                p2.Value = objclsLegal.UpdatedType;
                cmDB.Parameters.Add(p2);
                System.Data.SqlClient.SqlParameter p3 = new System.Data.SqlClient.SqlParameter();
                p3.ParameterName = "@UpdatedID";
                p3.SqlDbType = System.Data.SqlDbType.NVarChar;
                p3.Direction = System.Data.ParameterDirection.Input;
                p3.Value = objclsLegal.UpdatedID;
                cmDB.Parameters.Add(p3);
                System.Data.SqlClient.SqlParameter p4 = new System.Data.SqlClient.SqlParameter();
                p4.ParameterName = "@UpdatedBy";
                p4.SqlDbType = System.Data.SqlDbType.NVarChar;
                p4.Direction = System.Data.ParameterDirection.Input;
                p4.Value = objclsLegal.Updatedby;
                cmDB.Parameters.Add(p4);
                System.Data.SqlClient.SqlParameter p5 = new System.Data.SqlClient.SqlParameter();
                p5.ParameterName = "@UpdatedByUName";
                p5.SqlDbType = System.Data.SqlDbType.NVarChar;
                p5.Direction = System.Data.ParameterDirection.Input;
                p5.Value = objclsLegal.UpdatedByUname;
                cmDB.Parameters.Add(p5);
                System.Data.SqlClient.SqlParameter p6 = new System.Data.SqlClient.SqlParameter();
                p6.ParameterName = "@UpdatedIP";
                p6.SqlDbType = System.Data.SqlDbType.NVarChar;
                p6.Direction = System.Data.ParameterDirection.Input;
                p6.Value = objclsLegal.Updatedip;
                cmDB.Parameters.Add(p6);
                result = cmDB.ExecuteNonQuery();
                return Convert.ToInt32(result);


            } //try block end 
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {

            }
        }

        public DataTable GetValidDate(clsLegal objclsLegal)
        {

            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();
                SqlParameter[] sqlparam = new SqlParameter[4];
                sqlparam[0] = new SqlParameter("@Day", objclsLegal.Day);
                sqlparam[1] = new SqlParameter("@MonthId", objclsLegal.MonthId);
                sqlparam[2] = new SqlParameter("@Year", objclsLegal.Year);
                sqlparam[3] = new SqlParameter("@f_MainModNm", objclsLegal.f_MainModNm);
                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "sp_Get_Get_ValidDate", sqlparam);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetBranchEmpMappingList(string Month, string Year, string StateCode)
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@strMonth", SqlDbType.VarChar);
                param[0].Value = Month;

                param[1] = new SqlParameter("@strYear", SqlDbType.VarChar);
                param[1].Value = Year;

                param[2] = new SqlParameter("@strStateCode", SqlDbType.VarChar);
                param[2].Value = StateCode;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_Legal_BranchEmpList", param);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetStateWiseContractAllocatedEmployeeForAuth2(string Month, string Year, string StateCode)
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@strMonth", SqlDbType.VarChar);
                param[0].Value = Month;

                param[1] = new SqlParameter("@strYear", SqlDbType.VarChar);
                param[1].Value = Year;

                param[2] = new SqlParameter("@strStateCode", SqlDbType.VarChar);
                param[2].Value = StateCode;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_Legal_StateWiseEmployeeForAuth2", param);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetStateWiseContractAllocatedEmployeeForAuth1(string Month, string Year, string StateCode)
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@strMonth", SqlDbType.VarChar);
                param[0].Value = Month;

                param[1] = new SqlParameter("@strYear", SqlDbType.VarChar);
                param[1].Value = Year;

                param[2] = new SqlParameter("@strStateCode", SqlDbType.VarChar);
                param[2].Value = StateCode;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_Legal_StateWiseEmployeeForAuth1", param);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetBranchEmpLegalCount(string StateCode, string StateName, string Branch)
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@strStateCode", SqlDbType.VarChar);
                param[0].Value = StateCode;

                param[1] = new SqlParameter("@strStateName", SqlDbType.VarChar);
                param[1].Value = StateName;

                param[2] = new SqlParameter("@strBranch", SqlDbType.VarChar);
                param[2].Value = Branch;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_LegalContract_Count", param);

                return ds;
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetStateDetails()
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_StateDetails");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
               
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Get_LegalStateHead(string strEntityID, string SearchText)
        {
            try
            {
                string conn = ConnLegalLive;
                SqlParameter[] Param = new SqlParameter[2];
                Param[0] = new SqlParameter("@strentityId", strEntityID);
                Param[1] = new SqlParameter("@SearchText", SearchText);
                DataSet ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_LegalStateHead", Param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int SaveContractAllocation(StateWiseContractAllocationBO objSWCA)
        {
            int Result = 0;
            string strConn = ConnLegalLive;
            try
            {

                SqlParameter[] param = new SqlParameter[18];

                param[0] = new SqlParameter("@f_StateSNCd", SqlDbType.VarChar);
                param[0].Value = objSWCA.StateID;

                param[1] = new SqlParameter("@f_StateGeoCd", SqlDbType.VarChar);
                param[1].Value = objSWCA.StateCode;

                param[2] = new SqlParameter("@f_StateNm", SqlDbType.VarChar);
                param[2].Value = objSWCA.StateName;

                param[3] = new SqlParameter("@f_BrnNm", SqlDbType.VarChar);
                param[3].Value = objSWCA.BranchName;

                param[4] = new SqlParameter("@f_BrnCd", SqlDbType.VarChar);
                param[4].Value = objSWCA.BranchCode;

                param[5] = new SqlParameter("@f_HrisCd", SqlDbType.VarChar);
                param[5].Value = objSWCA.EMPID;

                param[6] = new SqlParameter("@f_SAPCd", SqlDbType.VarChar);
                param[6].Value = objSWCA.EMPCode;

                param[7] = new SqlParameter("@f_EmpNm", SqlDbType.VarChar);
                param[7].Value = objSWCA.EmpName;

                param[8] = new SqlParameter("@f_ContractNm", SqlDbType.VarChar);
                param[8].Value = objSWCA.ContractName;

                param[9] = new SqlParameter("@f_ContractCd", SqlDbType.VarChar);
                param[9].Value = objSWCA.ContractCode;

                param[10] = new SqlParameter("@f_MonthId", SqlDbType.Int);
                param[10].Value = objSWCA.MonthId;

                param[11] = new SqlParameter("@f_Month", SqlDbType.VarChar);
                param[11].Value = objSWCA.Month;

                param[12] = new SqlParameter("@f_Year", SqlDbType.VarChar);
                param[12].Value = objSWCA.Year;

                param[13] = new SqlParameter("@CreatedBy", SqlDbType.VarChar);
                param[13].Value = objSWCA.CreatedBy;

                param[14] = new SqlParameter("@CreatedIP", SqlDbType.VarChar);
                param[14].Value = objSWCA.CreatedIP;

                param[15] = new SqlParameter("@FormID", SqlDbType.VarChar);
                param[15].Value = objSWCA.FormID;

                param[16] = new SqlParameter("@FormCode", SqlDbType.VarChar);
                param[16].Value = objSWCA.FormCode;

                param[17] = new SqlParameter("@SessionID", SqlDbType.VarChar);
                param[17].Value = objSWCA.SessionID;

                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Insert_LegalContractAllocation", param);

                return Result;
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }

        }

        public int UpdateContractAllocationAuth1(clsLegal objclsLegal)
        {
            int Result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;
                SqlConnection conn = new SqlConnection(strConn);
                conn.Open();
                SqlParameter[] param = new SqlParameter[7];

                param[0] = new SqlParameter("@f_StateSNCd", SqlDbType.VarChar);
                param[0].Value = objclsLegal.StateSNCd;



                param[1] = new SqlParameter("@f_BrnCd", SqlDbType.VarChar);
                param[1].Value = objclsLegal.BrnCd;


                param[2] = new SqlParameter("@f_SAPCd", SqlDbType.VarChar);
                param[2].Value = objclsLegal.SAPCd;



                param[3] = new SqlParameter("@f_Month", SqlDbType.VarChar);
                param[3].Value = objclsLegal.Month;

                param[4] = new SqlParameter("@f_Year", SqlDbType.VarChar);
                param[4].Value = objclsLegal.Year;

                param[5] = new SqlParameter("@UpdatedBy", SqlDbType.VarChar);
                param[5].Value = objclsLegal.Updatedby;

                param[6] = new SqlParameter("@UpdatedIP", SqlDbType.VarChar);
                param[6].Value = objclsLegal.Updatedip;


                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Update_LegalContractAllocationAuth1", param);

                return Result;



            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {

            }
        }

        public int UpdateContractAllocation(clsLegal objclsLegal)
        {
            int Result = 0;
            try
            { //try catch block started	
                string strConn = ConnLegalLive;
                SqlConnection conn = new SqlConnection(strConn);
                conn.Open();
                SqlParameter[] param = new SqlParameter[7];

                param[0] = new SqlParameter("@f_StateSNCd", SqlDbType.VarChar);
                param[0].Value = objclsLegal.StateSNCd;



                param[1] = new SqlParameter("@f_BrnCd", SqlDbType.VarChar);
                param[1].Value = objclsLegal.BrnCd;


                param[2] = new SqlParameter("@f_SAPCd", SqlDbType.VarChar);
                param[2].Value = objclsLegal.SAPCd;



                param[3] = new SqlParameter("@f_Month", SqlDbType.VarChar);
                param[3].Value = objclsLegal.Month;

                param[4] = new SqlParameter("@f_Year", SqlDbType.VarChar);
                param[4].Value = objclsLegal.Year;

                param[5] = new SqlParameter("@UpdatedBy", SqlDbType.VarChar);
                param[5].Value = objclsLegal.Updatedby;

                param[6] = new SqlParameter("@UpdatedIP", SqlDbType.VarChar);
                param[6].Value = objclsLegal.Updatedip;


                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Update_LegalContractAllocation", param);

                return Result;



            } //try block end 
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {

            }
        }

        public DataSet GetCountDetails(string strStateCode, string strStateName, string strBranchCode)
        {
            try
            {
                string conn = ConnLegalLive;
                DataSet ds = new DataSet();

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@strStateCode", SqlDbType.VarChar);
                param[0].Value = strStateCode;

                param[1] = new SqlParameter("@strStateName", SqlDbType.VarChar);
                param[1].Value = strStateName;

                param[2] = new SqlParameter("@strBranch", SqlDbType.VarChar);
                param[2].Value = strBranchCode;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_Get_LegalContract_Details", param);

                return ds;
            }
            catch (Exception ex)
            {
                //  throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


    }
}