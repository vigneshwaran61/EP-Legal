using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;
/// <summary>
/// Summary description for MonthlyProcessDAL
/// </summary>
public class MonthlyProcessDAL
{
    string ConnLegalLive;

    public MonthlyProcessDAL()
    {
        try
        {
            ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();
            //
            // TODO: Add constructor logic here
            //
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }

    public void ProcessTransferRecords(int Month, string Year, string CreatedBy, ref string Err)
    {
        SqlConnection SqlCon = new SqlConnection(ConnLegalLive);
        SqlCon.Open();

        SqlTransaction tran = SqlCon.BeginTransaction();

        try
        {
            SqlParameter[] param = new SqlParameter[3];


            param[0] = new SqlParameter("@f_MonthID", SqlDbType.Int);
            param[0].Value = Month;

            param[1] = new SqlParameter("@f_Year", SqlDbType.NVarChar);
            param[1].Value = Year;

            param[2] = new SqlParameter("@CreatedBy", SqlDbType.NVarChar);
            param[2].Value = CreatedBy;

            int res = SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Usp_Lgl_Bulk_ProcessTransferRecords", param);
            tran.Commit();

        }
        catch (Exception ex)
        {
            tran.Rollback();
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            SqlCon.Close();
        }

    }

    public DataTable Check_MonthlyProcessHistory(string Month, string Year, string SpCode, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@SPCode", SqlDbType.NVarChar);
            param[0].Value = SpCode;

            param[1] = new SqlParameter("@Month", SqlDbType.NVarChar);
            param[1].Value = Month;

            param[2] = new SqlParameter("@Year", SqlDbType.NVarChar);
            param[2].Value = Year;

            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Check_MonthlyProcessHistory", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }

    public DataTable CheckProcessAuth(string Code, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@ProcessCode", SqlDbType.NVarChar);
            param[0].Value = Code;

            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Check_ProcessAuth", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }


    public void ProcessLegalContractsOne(int Month, string Year, string CreatedBy, string ProcessElement, ref string Err)
    {
        SqlConnection SqlCon = new SqlConnection(ConnLegalLive);
        SqlCon.Open();

        SqlTransaction tran = SqlCon.BeginTransaction();


        try
        {
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@f_MonthID", SqlDbType.Int);
            param[0].Value = Month;

            param[1] = new SqlParameter("@f_Year", SqlDbType.NVarChar);
            param[1].Value = Year;

            param[2] = new SqlParameter("@CreatedBy", SqlDbType.NVarChar);
            param[2].Value = CreatedBy;

            param[3] = new SqlParameter("@ProcessElement", SqlDbType.NVarChar);
            param[3].Value = ProcessElement;

            int res = SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Usp_Lgl_Bulk_Manual_ProcessLegalContracts", param);
            tran.Commit();

        }
        catch (Exception ex)
        {
            tran.Rollback();
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            SqlCon.Close();
        }

    }

    public void LegalDataProcessOne(int Month, string MonthName, string Year, string ProcCode, string Reason, ref string Err)
    {
        SqlConnection SqlCon = new SqlConnection(ConnLegalLive);
        SqlCon.Open();

        SqlTransaction tran = SqlCon.BeginTransaction();

        try
        {
            SqlParameter[] param = new SqlParameter[5];

            param[0] = new SqlParameter("@f_MonthId", SqlDbType.Int);
            param[0].Value = Month;

            param[1] = new SqlParameter("@f_Month", SqlDbType.NVarChar);
            param[1].Value = MonthName;

            param[2] = new SqlParameter("@f_Year", SqlDbType.NVarChar);
            param[2].Value = Year;

            param[3] = new SqlParameter("@f_ProcCode", SqlDbType.NVarChar);
            param[3].Value = ProcCode;

            param[4] = new SqlParameter("@f_Reason", SqlDbType.NVarChar);
            param[4].Value = Reason;

            int res = SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Usp_Lgl_Bulk_Manual_LegalDataProcess", param);
            tran.Commit();

        }
        catch (Exception ex)
        {
            tran.Rollback();
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            SqlCon.Close();
        }

    }

    public void UnAllocatedContracts(int Month, string Year, ref string Err)
    {
        SqlConnection SqlCon = new SqlConnection(ConnLegalLive);
        SqlCon.Open();
        SqlTransaction tran = SqlCon.BeginTransaction();

        try
        {
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@f_MonthID", SqlDbType.Int);
            param[0].Value = Month;

            param[1] = new SqlParameter("@f_Year", SqlDbType.NVarChar);
            param[1].Value = Year;

            int res = SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Usp_Lgl_Bulk_Process_UnAllocatedContracts", param);
            tran.Commit();

        }
        catch (Exception ex)
        {
            tran.Rollback();
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);

        }
        finally
        {
            SqlCon.Close();
        }

    }

    public void BackupLegalProcess(ref string Err)
    {
        SqlConnection SqlCon = new SqlConnection(ConnLegalLive);
        SqlCon.Open();
        SqlTransaction tran = SqlCon.BeginTransaction();


        try
        {

            int res = SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Usp_Lgl_Bulk_BackupLegalProcess");
            tran.Commit();

        }
        catch (Exception ex)
        {
            tran.Rollback();
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            SqlCon.Close();
        }

    }

    public int Insert_MonthlyProcessHistory(string SPCode, string SPName, string Month, string Year, string CreatedBy, string CreatedIP, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@SPCode", SqlDbType.NVarChar);
            param[0].Value = SPCode;

            param[1] = new SqlParameter("@SPName", SqlDbType.NVarChar);
            param[1].Value = SPName;

            param[2] = new SqlParameter("@Month", SqlDbType.NVarChar);
            param[2].Value = Month;

            param[3] = new SqlParameter("@Year", SqlDbType.NVarChar);
            param[3].Value = Year;

            param[4] = new SqlParameter("@CreatedBy", SqlDbType.NVarChar);
            param[4].Value = CreatedBy;

            param[5] = new SqlParameter("@CreatedIP", SqlDbType.NVarChar);
            param[5].Value = CreatedIP;

            int res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Insert_MonthlyProcessHistory", param);
            return res;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }

    }


}