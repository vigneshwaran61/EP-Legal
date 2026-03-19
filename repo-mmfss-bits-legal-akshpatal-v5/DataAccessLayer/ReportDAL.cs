using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ReportDAL
/// </summary>
public class ReportDAL
{
	public ReportDAL()
	{
        try 
        {
            strconn = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch(Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
	}
    string strconn;
    public DataSet GetDetailsForReport(ReportBO rbo,ref string Err)
        {
            try
            {
                DataSet ds  = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@MonthId", rbo.MonthId);
                param[1] = new SqlParameter("@Year", rbo.Year);
                ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure ,"usp_Legal_GetDtlForReport", param);
                return ds;
            }
            catch(Exception ex)
            {
                Err= ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

    public DataSet GetMonthYear(ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_Legal_GetMonthYear");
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