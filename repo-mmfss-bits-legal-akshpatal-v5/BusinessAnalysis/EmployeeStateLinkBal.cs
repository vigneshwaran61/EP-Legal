using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for EmployeeStateLinkBal
/// </summary>
public class EmployeeStateLinkBal
{
    EmployeeStateLinkDal objdal = new EmployeeStateLinkDal();
	public EmployeeStateLinkBal()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable GetEmpList(string EmpCode, string EmpName, ref string Err)
    {
        try
        {
            
            DataTable dt = objdal.GetEmpList(EmpCode, EmpName, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetState(ref string Err)
    {
        try
        {
            objdal = new EmployeeStateLinkDal();
            DataTable dt = objdal.GetState(ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetStateMapped(string EmpCode, ref string Err)
    {
        try
        {
            objdal = new EmployeeStateLinkDal();
            DataTable dt = objdal.GetStateMapped(EmpCode, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public int SAVE_STATE_HEAD(EmployeeStateLinkBO objEmpStateLnkBo, ref string Err)
    {
        int result = 0;
        try
        {
            objdal = new EmployeeStateLinkDal();

            result = objdal.SAVE_STATE_HEAD(objEmpStateLnkBo, ref Err);

            return result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int UPDATE_STATE_HEAD(EmployeeStateLinkBO objEmpStateLnkBo, ref string Err)
    {
        int result = 0;
        try
        {
            objdal = new EmployeeStateLinkDal();

            result = objdal.UPDATE_STATE_HEAD(objEmpStateLnkBo, ref Err);

            return result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
}