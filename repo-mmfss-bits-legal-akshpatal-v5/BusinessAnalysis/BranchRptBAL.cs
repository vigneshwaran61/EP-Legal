using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DatabaseAccess;
using DataAccessLayer;

/// <summary>
/// Summary description for BranchRptBAL
/// </summary>
public class BranchRptBAL
{
    BranchRptDAL objBranchRptDAL = new BranchRptDAL();
	public BranchRptBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable GetlegalEmpBranchWise(string strSapCode, string strStateCode, string strBranchCode, int monthId, int Year)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objBranchRptDAL.GetLegalEmployeeDtl_Report(strSapCode, strStateCode, strBranchCode, monthId, Year);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
         //  throw ex;
        }
        return dt;
    }
    public DataTable GetUnAllocatedBranch_Report(string strSapCode, string strStateCode, string strBranchCode, int monthId, int Year)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objBranchRptDAL.GetUnAllocatedBranch_Report(strSapCode, strStateCode, strBranchCode, monthId, Year);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
          //  throw ex;
        }
        return dt;
    }
}