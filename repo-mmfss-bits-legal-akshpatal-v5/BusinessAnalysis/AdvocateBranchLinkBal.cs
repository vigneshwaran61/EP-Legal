using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAccessLayer;

/// <summary>
/// Summary description for EmployeeStateLinkBal
/// </summary>
public class AdvocateBranchLinkBal
{
    AdvocateBranchLinkDal objdal = new AdvocateBranchLinkDal();
    public AdvocateBranchLinkBal()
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
    public DataTable GetState(int StateCD)
    {
        try
        {
            objdal = new AdvocateBranchLinkDal();
            DataTable dt = objdal.GetState(StateCD);
            return dt;
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
           return null;
        }
    }
    public DataTable GetStateMapped(string JuriID, int StateCD, ref string Err)
    {
        try
        {
            objdal = new AdvocateBranchLinkDal();
            DataTable dt = objdal.GetStateMapped(JuriID, StateCD, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
           return null;
        }
    }
   
    public int SAVE_STATE_HEAD(AdvocateBranchLinkBO objEmpStateLnkBo, ref string Err)
    {
        int result = 0;
        try
        {
            objdal = new AdvocateBranchLinkDal();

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

    public int UPDATE_STATE_HEAD(AdvocateBranchLinkBO objEmpStateLnkBo, ref string Err)
    {
        int result = 0;
        try
        {
            objdal = new AdvocateBranchLinkDal();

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

    //Added By Kunal on 02052016
    public DataTable BindStateDtl()
    {
        try
        {
            objdal = new AdvocateBranchLinkDal();
            DataTable dt = objdal.BindStateDtl();
            return dt;
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
           return null;
        }
    }
    //Added By Kunal on 02052016
}