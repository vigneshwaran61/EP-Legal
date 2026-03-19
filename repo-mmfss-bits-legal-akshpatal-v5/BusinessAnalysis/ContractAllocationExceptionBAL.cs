using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DatabaseAccess;
using DataAccessLayer;

/// <summary>
/// Summary description for ContractAllocationExceptionBAL
/// </summary>
public class ContractAllocationExceptionBAL
{
    ContractAllocationExceptionDAL CAEobj = new ContractAllocationExceptionDAL();

	public ContractAllocationExceptionBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetStateData(string SapCode, int MonthId, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetStateData(SapCode,MonthId,Year);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return dt;
    }

    public DataTable GetBranchData(string StateId, int MonthId, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetBranchData(StateId,MonthId,Year);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return dt;
    }

    public DataTable GetEmployeeData(string BranchId, int MonthId, string Year)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetEmployeeData(BranchId,MonthId,Year);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return dt;
    }

    public DataTable GetTypeData()
    {

        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetTypeData();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return dt;
    }

    public DataTable GetUNAExceptionalContractData(int MonthId, string Year, string empCode, string BranchCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetUNAExceptionalContractData(MonthId, Year, empCode, BranchCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return dt;
    }

    public DataTable GetAExceptionalContractData(int MonthId, string Year, string empCode, string BranchCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = CAEobj.GetAExceptionalContractData(MonthId, Year, empCode, BranchCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return dt;
    }


    public int InesrtContractAllocationExceptionData(ContractAllocationExceptionBO objCAExce)
    {
        int res=0;

        try
        {
            res = new ContractAllocationExceptionDAL().InesrtContractAllocationExceptionData(objCAExce);
        }
        catch (Exception ex)
        {
            
            throw;
        }

        return res;
    }

    public int InesrtContractAllocationExceptionData_07022013(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;

        try
        {
            res = new ContractAllocationExceptionDAL().InesrtContractAllocationExceptionData_07022013(objCAExce);
        }
        catch (Exception ex)
        {

            throw;
        }

        return res;
    }

    public int Remove_UnAllocatedContracts(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;

        try
        {
            res = new ContractAllocationExceptionDAL().Remove_UnAllocatedContracts(objCAExce);
        }
        catch (Exception ex)
        {

            throw;
        }

        return res;

    }


    public int Remove_UnAllocatedContracts_07022013(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;

        try
        {
            res = new ContractAllocationExceptionDAL().Remove_UnAllocatedContracts_07022013(objCAExce);
        }
        catch (Exception ex)
        {

            throw;
        }

        return res;

    }
}