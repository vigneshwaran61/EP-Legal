using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;


/// <summary>
/// Summary description for BranchRptDAL
/// </summary>
public class BranchRptDAL
{
    string ConnLegalLive; 
	public BranchRptDAL()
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
    public DataTable GetLegalEmployeeDtl_Report(string strSapCode, string strStateCode, string strBranchCode, int monthId, int Year)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[5];
            sqlparam[0] = new SqlParameter("@SapCode", strSapCode);
            if (string.IsNullOrEmpty(strStateCode))
            {
                sqlparam[1] = new SqlParameter("@StateCode", DBNull.Value);
            }
            else
            {
                sqlparam[1] = new SqlParameter("@StateCode", strStateCode);
            }
            if (string.IsNullOrEmpty(strBranchCode))
            {
                sqlparam[2] = new SqlParameter("@BranchCode", DBNull.Value);
            }
            else
            {
                sqlparam[2] = new SqlParameter("@BranchCode", strBranchCode);
            }
            sqlparam[3] = new SqlParameter("@MonthId", monthId);
            sqlparam[4] = new SqlParameter("@Year", Year);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "sp_Get_BranchAllocated_LegalEmployee", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
           
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetUnAllocatedBranch_Report(string strSapCode, string strStateCode, string strBranchCode, int monthId, int Year)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[4];

            sqlparam[0] = new SqlParameter("@StateCode", strStateCode);
            sqlparam[1] = new SqlParameter("@BranchCode", strBranchCode);
            sqlparam[2] = new SqlParameter("@MonthId", monthId);
            sqlparam[3] = new SqlParameter("@Year", Year);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "sp_Get_UnAllocatedBranch_dtl", sqlparam);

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