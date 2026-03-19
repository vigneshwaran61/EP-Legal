using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ContractAllocationReportDAL
/// </summary>
public class ContractAllocationReportDAL
{
    string ConnCommon;
    string ConnLegalLive;

    public ContractAllocationReportDAL()
    {
        try
        {
            ConnCommon = ConfigurationManager.AppSettings["CommonDBConnectionString"].ToString();
            ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }

    public DataTable GetMonth(ref string Err)
    {
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Lgl_GetMonthForProcess");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetYear(ref string Err)
    {
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Lgl_GetYearForProcess");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetData(int Month, int year, string EmpCode, string ContractCode, string BranchCode, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@month", Month);
            param[1] = new SqlParameter("@year", year);
            //if (!string.IsNullOrEmpty(EmpCode))
            //    param[2] = new SqlParameter("@EmpCode", EmpCode);
            //else
            //    param[2] = new SqlParameter("@EmpCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(ContractCode))
            //    param[3] = new SqlParameter("@ContractCode", ContractCode);
            //else
            //    param[3] = new SqlParameter("@ContractCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(BranchCode))
            //    param[4] = new SqlParameter("@BranchCode", BranchCode);
            //else
            //    param[4] = new SqlParameter("@BranchCode", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Lgl_GetContractByYearMonth", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetDataforLoginEmp(int Month, int year, string EmpCode, string ContractCode, string BranchCode, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@month", Month);
            param[1] = new SqlParameter("@year", year);
            if (!string.IsNullOrEmpty(EmpCode))
                param[2] = new SqlParameter("@EmpCode", EmpCode);
            else
                param[2] = new SqlParameter("@EmpCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(ContractCode))
            //    param[3] = new SqlParameter("@ContractCode", ContractCode);
            //else
            //    param[3] = new SqlParameter("@ContractCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(BranchCode))
            //    param[4] = new SqlParameter("@BranchCode", BranchCode);
            //else
            //    param[4] = new SqlParameter("@BranchCode", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Lgl_GetContractByYearMonthForEMP", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetDataforLoginForBranch(int Month, int year, string EmpCode, string ContractCode, string BranchCode, ref string Err)
    {

        try
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@month", Month);
            param[1] = new SqlParameter("@year", year);
            if (!string.IsNullOrEmpty(EmpCode))
                param[2] = new SqlParameter("@EmpCode", EmpCode);
            else
                param[2] = new SqlParameter("@EmpCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(ContractCode))
            //    param[3] = new SqlParameter("@ContractCode", ContractCode);
            //else
            //    param[3] = new SqlParameter("@ContractCode", DBNull.Value);
            //if (!string.IsNullOrEmpty(BranchCode))
            //    param[4] = new SqlParameter("@BranchCode", BranchCode);
            //else
            //    param[4] = new SqlParameter("@BranchCode", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Lgl_GetContractByYearMonthForBranch", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


}