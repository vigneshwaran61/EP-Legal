using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAccessLayer;

/// <summary>
/// Summary description for CompanyLevelReportBal
/// </summary>
public class CompanyLevelReportBal
{
	public CompanyLevelReportBal()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable Get_LotWiseRecall_Summary(ref string Err)
    {
        try
        {
            return new CompanyLevelReportDal().Get_LotWiseRecall_Summary(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable Get_LotWiseRecall_Dtl(string LotNo, ref string Err)
    {
        try
        {
            return new CompanyLevelReportDal().Get_LotWiseRecall_Dtl(LotNo,ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}