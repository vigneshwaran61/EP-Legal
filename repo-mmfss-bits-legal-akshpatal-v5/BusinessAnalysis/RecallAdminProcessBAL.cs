using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for RecallAdminProcessBAL
/// </summary>
public class RecallAdminProcessBAL
{
	public RecallAdminProcessBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetRefNoProcess(ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().GetRefNoProcess(ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public int step4()
    {
        try
        {
            return new RecallAdminProcessDAL().step4();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetContractProcess(string refno,ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().GetContractProcess(refno,ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public int Step6_InsertContractXML(string xml, ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().Step6_InsertContractXML(xml, ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int UpdateIsprocComplete(string refno, ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().UpdateIsprocComplete(refno, ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetREMAINDER_autoCount_70(ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().GetREMAINDER_autoCount_70(ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetREMAINDER_autoCount(ref string err)
    {
        try
        {
            return new RecallAdminProcessDAL().GetREMAINDER_autoCount(ref err);
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}