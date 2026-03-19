using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

/// <summary>
/// Summary description for ContractAllocationExceptionV2DAL
/// </summary>
public class ContractAllocationExceptionV2DAL
{
    string ConnCommon;
    string ConnLegalLive;

	public ContractAllocationExceptionV2DAL()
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
    public DataTable GeMonth()
    {

        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConnCommon, CommandType.StoredProcedure, "usp_Get_Month"); // usp_Get_MonthForV2
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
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
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetState(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@year", objbo.Year);
            param[1] = new SqlParameter("@monthId", objbo.Month);
            param[2] = new SqlParameter("@EntityId", objbo.EntityId1);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedStatesV2", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetBranch(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@year", objbo.Year);
            param[1] = new SqlParameter("@monthId", objbo.Month);
            param[2] = new SqlParameter("@StateCode", objbo.StateCode);
            param[3] = new SqlParameter("@EntityId", objbo.EntityId1);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedBranchV2", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetUnAllocatedContactNo(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Year", objbo.Year);
            param[1] = new SqlParameter("@MonthId", objbo.Month);
            param[2] = new SqlParameter("@StateSNCd", objbo.StateCode);
            param[3] = new SqlParameter("@BranchCode", objbo.Branchcode);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedContractNo", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public int InesrtContractAllocationExceptionData(ContractAllocationExceptionV2BO objCAExce)
    {
        int res = 0;
        try
        {

            SqlParameter[] sqlParam = new SqlParameter[10];
            sqlParam[0] = new SqlParameter("@f_MonthID", objCAExce.Month);
            sqlParam[1] = new SqlParameter("@f_Year", objCAExce.YEAR1);
            sqlParam[2] = new SqlParameter("@f_sapcd", objCAExce.SapCode1);
            sqlParam[3] = new SqlParameter("@f_contractcd", objCAExce.Contractcd);
            sqlParam[4] = new SqlParameter("@f_BranchCd", objCAExce.Branchcode);
            sqlParam[5] = new SqlParameter("@CreatedIp", objCAExce.CreatedIP1);
            sqlParam[6] = new SqlParameter("@CreatedBy", objCAExce.CreatedBy1);
            if (!string.IsNullOrEmpty(objCAExce.FormCode1))
            {
                sqlParam[7] = new SqlParameter("@FormCode", objCAExce.FormCode1);
            }
            else
            {
                sqlParam[7] = sqlParam[7] = new SqlParameter("@FormCode", "0");
            }
            
            sqlParam[8] = new SqlParameter("@SessionId", objCAExce.Sessionid1);
            if (!string.IsNullOrEmpty(objCAExce.FormId1))
            {
                sqlParam[9] = new SqlParameter("@FormID", objCAExce.FormId1);
            }
            else
            {
                sqlParam[9] = sqlParam[9] = new SqlParameter("@FormID", "0");
            }
            res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Add_UnAllocatedContractsV2", sqlParam);

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw;
        }
        return res;
    }
    public DataTable GetUnAllocatedResource(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Year", objbo.Year);
            param[1] = new SqlParameter("@MonthId", objbo.Month);
            param[2] = new SqlParameter("@StateSNCd", objbo.StateCode);
            param[3] = new SqlParameter("@BranchCode", objbo.Branchcode);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedResourceV2", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
}