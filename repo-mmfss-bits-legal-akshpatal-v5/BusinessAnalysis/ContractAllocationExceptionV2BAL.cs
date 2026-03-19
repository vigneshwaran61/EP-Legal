using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for ContractAllocationExceptionV2BAL
/// </summary>
public class ContractAllocationExceptionV2BAL
{
    ContractAllocationExceptionV2DAL objdal = null;
	public ContractAllocationExceptionV2BAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GeMonth()
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GeMonth();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GeYear()
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GeYear();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetState(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GetState(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetBranch(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GetBranch(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetUnAllocatedContactNo(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GetUnAllocatedContactNo(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public int InesrtContractAllocationExceptionData(ContractAllocationExceptionV2BO objCAExce)
    {
        int res = 0;

        try
        {
            res = new ContractAllocationExceptionV2DAL().InesrtContractAllocationExceptionData(objCAExce);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
          //  throw;
        }

        return res;
    }

    public DataTable GetUnAllocatedResource(ContractAllocationExceptionV2BO objbo, ref string Err)
    {
        try
        {
            objdal = new ContractAllocationExceptionV2DAL();
            DataTable dt = objdal.GetUnAllocatedResource(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}