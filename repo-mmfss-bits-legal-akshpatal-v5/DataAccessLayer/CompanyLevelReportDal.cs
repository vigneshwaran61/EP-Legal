using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
/// <summary>
/// Summary description for CompanyLevelReportDal
/// </summary>
public class CompanyLevelReportDal
{
    string ConnLegalProcess;
	public CompanyLevelReportDal()
	{
        try
        {
            ConnLegalProcess = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }

		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable Get_LotWiseRecall_Summary(ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConnLegalProcess, CommandType.StoredProcedure, "usp_Get_LotWiseRecall_Summary");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable Get_LotWiseRecall_Dtl(string LOTNO, ref string Err)
    {
        DataSet ds = new DataSet();
        try
        {
            SqlConnection con = new SqlConnection(ConnLegalProcess);
            using (SqlCommand cmd = new SqlCommand("usp_Get_LotWiseRecall_Dtl", con))
            {
                cmd.Parameters.AddWithValue("@LOTNO", LOTNO);
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
            }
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