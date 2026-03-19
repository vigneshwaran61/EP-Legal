using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAccessLayer;

/// <summary>
/// Summary description for ContractAllocationReportBAL
/// </summary>
public class ContractAllocationReportBAL
{
	public ContractAllocationReportBAL()
	{	
	}

    public DataTable GetMonth(ref string Err)
    {
        try
        {
            return new ContractAllocationReportDAL().GetMonth(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetYear(ref string Err)
    {
        try
        {
            return new ContractAllocationReportDAL().GetYear(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetData(int Month, int year, string EmpCode, string ContractCode, string  BranchCode, ref string Err)
    {
        try
        {
            return new ContractAllocationReportDAL().GetData(Month, year,EmpCode, ContractCode, BranchCode, ref  Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetDataforLoginForBranch(int Month, int year, string EmpCode, string ContractCode, string BranchCode, ref string Err)
    {
        try
        {
            return new ContractAllocationReportDAL().GetDataforLoginForBranch(Month, year, EmpCode, ContractCode, BranchCode, ref  Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


    public DataTable GetDataforLoginEmp(int Month, int year, string EmpCode, string ContractCode, string BranchCode, ref string Err)
    {
        try
        {
            return new ContractAllocationReportDAL().GetDataforLoginEmp(Month, year, EmpCode, ContractCode, BranchCode, ref  Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


}