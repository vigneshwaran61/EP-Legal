using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
//using Microsoft.ApplicationBlocks.Data;
/// <summary>
/// Summary description for ContractDownloadDal
/// </summary>
public class ContractDownloadDal
{
    string strconn;
	public ContractDownloadDal()
	{
        try
        {
            strconn = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
	}
   
    public DataTable GeMonth(ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_Get_Month");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GeYear(ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_Get_Year");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetStateData(ContractDownloadBO objContractDownloadBO,ref string Err)
    {
        try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@VarEntityId", objContractDownloadBO.SapCode);
            sqlparam[1] = new SqlParameter("@VarMonthId",Convert.ToInt32(objContractDownloadBO.MonthCode));
            sqlparam[2] = new SqlParameter("@VarYear", objContractDownloadBO.YearCode);
            ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "Usp_Lgl_GetLegalStateForUser", sqlparam);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetBranchData(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@VarStateId", objContractDownloadBO.StateCode);
            sqlparam[1] = new SqlParameter("@VarMonthId", Convert.ToInt32(objContractDownloadBO.MonthCode));
            sqlparam[2] = new SqlParameter("@VarYear", objContractDownloadBO.Year);
            ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "Usp_Lgl_GetLegalBranchForUser", sqlparam);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


    public int InsertDownload(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        int Result = 0;
        try
        {
            SqlParameter[] sqlparam = new SqlParameter[9];
            sqlparam[0] = new SqlParameter("@f_ContractBatchCode", objContractDownloadBO.BatchCode);
            sqlparam[1] = new SqlParameter("@f_Branch", objContractDownloadBO.BranchCode);
            sqlparam[2] = new SqlParameter("@f_StateCd", objContractDownloadBO.StateCode);
            sqlparam[3] = new SqlParameter("@f_StateName", objContractDownloadBO.StateName);
            sqlparam[4] = new SqlParameter("@f_Month", objContractDownloadBO.MonthName);
            sqlparam[5] = new SqlParameter("@f_Year",Convert.ToInt32(objContractDownloadBO.Year));
            sqlparam[6] = new SqlParameter("@f_CreatedBy",objContractDownloadBO.CreatedBy);
            sqlparam[7] = new SqlParameter("@f_CreatedByUName", objContractDownloadBO.CreatedByUname);
            sqlparam[8] = new SqlParameter("@f_CreatedIP", objContractDownloadBO.CreatedIP);
            Result = SqlHelper.ExecuteNonQuery(strconn, CommandType.StoredProcedure, "usp_Insert_t_ContractDownLoad_Dtl", sqlparam);
            return Result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return Result;
        }
    }

    public int InsertUpload(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        int Result = 0;
        try
        {
            SqlParameter[] sqlparam = new SqlParameter[12];
            sqlparam[0] = new SqlParameter("@f_ContractBatchCode", objContractDownloadBO.BatchCode);
            sqlparam[1] = new SqlParameter("@f_ContractNo", objContractDownloadBO.ContractNo);
            sqlparam[2] = new SqlParameter("@f_Branch", objContractDownloadBO.BranchCode);
            sqlparam[3] = new SqlParameter("@f_StateCode", objContractDownloadBO.StateCode);
            sqlparam[4] = new SqlParameter("@f_StateName", objContractDownloadBO.StateName);
            sqlparam[5] = new SqlParameter("@f_Month", objContractDownloadBO.MonthName);
            sqlparam[6] = new SqlParameter("@f_Year", Convert.ToInt32(objContractDownloadBO.Year));
            sqlparam[7] = new SqlParameter("@f_ProcessFlag", objContractDownloadBO.ProcessFlag);
            sqlparam[8] = new SqlParameter("@f_CreatedBy", objContractDownloadBO.CreatedBy);
            sqlparam[9] = new SqlParameter("@f_CreatedByUName", objContractDownloadBO.CreatedByUname);
            sqlparam[10] = new SqlParameter("@f_CreatedIP", objContractDownloadBO.CreatedIP);
            sqlparam[11] = new SqlParameter("@f_SessionID", objContractDownloadBO.SessionID);
            Result = SqlHelper.ExecuteNonQuery(strconn, CommandType.StoredProcedure, "usp_Insert_t_ContractUpload_Dtl", sqlparam);
            return Result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return Result;
        }
    }
}