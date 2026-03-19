using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAccessLayer;

/// <summary>
/// Summary description for ReportBAL
/// </summary>
public class ReportBAL
{
	public ReportBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataSet GetDetailsForReport(ReportBO rbo,ref string Err)
    {
        try
        {
            ReportDAL objDAL = new ReportDAL();
            DataSet ds = new DataSet();
            ds = objDAL.GetDetailsForReport(rbo, ref Err);
            return ds;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataSet GetMonthYear(ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            ReportDAL rdal = new ReportDAL();
            ds = rdal.GetMonthYear(ref Err);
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