using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for MonthlyProcessBAL
/// </summary>
public class MonthlyProcessBAL
{
	public MonthlyProcessBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public void LegalDataProcessOne(int Month, string MonthName, string Year, string ProcCode, string Reason, ref string Err)
    {
        try
        {

            new MonthlyProcessDAL().LegalDataProcessOne(Month, MonthName, Year, ProcCode, Reason, ref Err); 

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            
        }

    }

    public void ProcessTransferRecords(int Month, string Year, string CreatedBy, ref string Err)
    {
        try
        {

            new MonthlyProcessDAL().ProcessTransferRecords(Month, Year, CreatedBy, ref Err);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);

        }

    }

    public void ProcessLegalContractsOne(int Month, string Year, string CreatedBy, string ProcessElement, ref string Err)
    {
        try
        {

            new MonthlyProcessDAL().ProcessLegalContractsOne(Month, Year, CreatedBy,ProcessElement, ref Err);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);

        }

    }

    public void UnAllocatedContracts(int Month, string Year, ref string Err)
    {
        try
        {

            new MonthlyProcessDAL().UnAllocatedContracts(Month, Year, ref Err);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);

        }

    }

    public void BackupLegalProcess(ref string Err)
    {
        try
        {

            new MonthlyProcessDAL().BackupLegalProcess(ref Err);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);

        }

    }

    public int Insert_MonthlyProcessHistory(string SPCode, string SPName, string Month, string Year, string CreatedBy, string CreatedIP, ref string Err)
    {
        try
        {

           return new MonthlyProcessDAL().Insert_MonthlyProcessHistory(SPCode, SPName, Month, Year, CreatedBy, CreatedIP, ref Err);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;

        }

    }

    public DataTable Check_MonthlyProcessHistory(string Month, string Year, string SpCode, ref string Err)
    {
        try
        {
            return new MonthlyProcessDAL().Check_MonthlyProcessHistory(Month, Year, SpCode, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }

    public DataTable CheckProcessAuth(string Code, ref string Err)
    {
        try
        {
            return new MonthlyProcessDAL().CheckProcessAuth(Code, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }

    }


}