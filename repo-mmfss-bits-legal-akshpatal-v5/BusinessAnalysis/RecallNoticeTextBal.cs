using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer;

/// <summary>
/// Summary description for RecallNoticeTextBal
/// </summary>
public class RecallNoticeTextBal
{
	public RecallNoticeTextBal()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    RecallNoticeTextDal objRecallNoticeDal = null;

    public DataTable GetDetails(RecallNoticeText objRecallNoticeText, ref string Err)
    {
        try
        {
            objRecallNoticeDal=new RecallNoticeTextDal();
            DataTable dt = objRecallNoticeDal.GetDetails(objRecallNoticeText, ref Err);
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