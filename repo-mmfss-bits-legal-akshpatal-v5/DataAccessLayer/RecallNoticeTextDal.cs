using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
//using Microsoft.ApplicationBlocks.Data;


/// <summary>
/// Summary description for RecallNoticeTextDal
/// </summary>
public class RecallNoticeTextDal
{
    public RecallNoticeTextDal()
    {
        try
        {
            strconn = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        //
        // TODO: Add constructor logic here
        //
    }

    string strconn;

    public DataTable GetDetails(RecallNoticeText objRecallNotice, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@biYear", objRecallNotice.Year);
            param[1] = new SqlParameter("@strMonth", objRecallNotice.Month);
            param[2] = new SqlParameter("@strState", objRecallNotice.State);
            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "usp_PreClosureNotice_Detail", param);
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