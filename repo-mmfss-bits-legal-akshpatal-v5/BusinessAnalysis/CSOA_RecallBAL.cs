using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for CSOA_RecallBAL
/// </summary>
public class CSOA_RecallBAL
{
    public CSOA_RecallBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetStateByEmpCode(string empCode, ref string Err)
    {
        try
        {
            return new CSOA_RecallDAL().GetStateByEmpCode(empCode, ref Err);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetPeriodFromLegalReminder(ref string Err)
    {
        try
        {
            return new CSOA_RecallDAL().GetPeriodFromLegalReminder(ref Err);
        }
        catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
    }

    public DataTable GetBranchesByState(string stateCode, string stateName, ref string Err)
    {
        try
        {
            return new CSOA_RecallDAL().GetBranchesByState(stateCode, stateName, ref Err);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

}