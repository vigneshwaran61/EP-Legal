using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer;

public class RecallNoticeBal
{
    public RecallNoticeBal()
    {
    }

    RecallNoticeDal objRecallNoticeDal = null;

    public DataTable GetRecallNoticeDetails(int Year, string Month, string State, ref string Err)
    {
        try
        {
            objRecallNoticeDal = new RecallNoticeDal();
            DataTable dt = objRecallNoticeDal.GetNoticeDetails(Year, Month, State, ref Err);
            return dt;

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
            objRecallNoticeDal = new RecallNoticeDal();
            DataTable dt = objRecallNoticeDal.GetCSOADetails(Year, Month, State, ref Err);
            return dt;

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
            objRecallNoticeDal = new RecallNoticeDal();
            DataTable dt = objRecallNoticeDal.GetLegalStateDetails(ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


}