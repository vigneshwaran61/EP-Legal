using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
//using Microsoft.ApplicationBlocks.Data;


public class RecallNoticeDal
{
    public RecallNoticeDal()
    {
        try
        {
            strconn = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        { ExceptionLog.LogException(ex, ex.Source); }
    }

    string strconn;

    //public DataTable GetCustData()
    //{
    //    DataSet ds = new DataSet();
    //    SqlConnection sqlConn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnLegal"].ToString());
    //    SqlCommand sqlCmd = new SqlCommand();
    //    sqlCmd.Connection = sqlConn;
    //    sqlCmd.CommandType = CommandType.StoredProcedure;
    //    sqlCmd.CommandText = "usp_Notice_Report_UserDtls";
    //    SqlDataAdapter da = new SqlDataAdapter(sqlCmd);

    //    da.Fill(ds);



    //    return ds.Tables[0];
    //}
    public DataTable GetNoticeDetails(int Year, string Month, string State, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@biYear", SqlDbType.BigInt);
            param[0].Value = Year;

            param[1] = new SqlParameter("@strMonth", SqlDbType.VarChar);
            param[1].Value = Month;

            param[2] = new SqlParameter("@strState", SqlDbType.VarChar);
            param[2].Value = State;

            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_RecallNotice_Detail", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }

    public DataTable GetCSOADetails(int Year, string Month, string State, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@biYear", SqlDbType.BigInt);
            param[0].Value = Year;

            param[1] = new SqlParameter("@strMonth", SqlDbType.VarChar);
            param[1].Value = Month;

            param[2] = new SqlParameter("@strState", SqlDbType.VarChar);
            param[2].Value = State;

            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_SettlementOfAccount_Detail", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }
    public DataTable GetLegalStateDetails(ref string Err)
    {
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_Get_LegalStateDetails");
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