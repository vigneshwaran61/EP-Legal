using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

/// <summary>
/// Summary description for CSOA_RecallDAL
/// </summary>
public class CSOA_RecallDAL
{
    string ConnLegalLive;
	public CSOA_RecallDAL()
	{
        try
        {
            ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
	}


    public DataTable GetStateByEmpCode(string empCode, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@EmpCode", empCode);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_lgl_GetStatesByEmpCode", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetPeriodFromLegalReminder(ref string Err)
    {
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_lgl_GetPeriodFromLglReminder");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetBranchesByState(string stateCode, string stateName, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[2];
            if(string.IsNullOrEmpty(stateCode))
            param[0] = new SqlParameter("@StateCode", DBNull.Value);
            else 
                param[0] = new SqlParameter("@StateCode", stateCode);
            if(string.IsNullOrEmpty(stateName))
                param[1] = new SqlParameter("@StateName", DBNull.Value);
            else
                param[1] = new SqlParameter("@StateName", stateName);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_lgl_GetBranchByStateCode", param);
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