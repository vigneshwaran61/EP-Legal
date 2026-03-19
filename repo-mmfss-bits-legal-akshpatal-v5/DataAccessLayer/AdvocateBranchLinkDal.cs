using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

public class AdvocateBranchLinkDal
{
    string Conn; 
    public AdvocateBranchLinkDal()
	{
        try
        {
            Conn = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
   
   
    public DataTable GetEmpList(string EmpCode, string EmpName, ref string Err)
    {
        SqlConnection connStr = new SqlConnection(Conn);
        try
        {
            SqlParameter[] param = new SqlParameter[2];
            if (!string.IsNullOrEmpty(EmpCode))
            {
                param[0] = new SqlParameter("@Code", EmpCode);
            }
            else
            {
                param[0] = new SqlParameter("@Code", DBNull.Value);
            }
            if (!string.IsNullOrEmpty(EmpName))
            {

                param[1] = new SqlParameter("@Name", EmpName);
            }
            else
            {
                param[1] = new SqlParameter("@Name", DBNull.Value);
            }

            DataSet ds = SqlHelper.ExecuteDataset(connStr, CommandType.StoredProcedure, "usp_Lgl_Get_AdvocateForLkp", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
            return null;
        }
    }
    public DataTable GetState(int StateCD)
    {
        SqlConnection connStr = new SqlConnection(Conn);
        try
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@stateCd", StateCD);
            DataSet ds = SqlHelper.ExecuteDataset(connStr, CommandType.StoredProcedure, "usp_GetJuriDtl", param);  //usp_Lgl_GetState
            return ds.Tables[0];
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
        SqlConnection connStr = new SqlConnection(Conn);
        try
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@JuriID", JuriID);
            param[1] = new SqlParameter("@StateCd", StateCD);
            DataSet ds = SqlHelper.ExecuteDataset(connStr, CommandType.StoredProcedure, "USP_lgl_GetMappedAdvocates", param);
            return ds.Tables[0];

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
            SqlParameter[] sqlparam = new SqlParameter[12];

            sqlparam[0] = new SqlParameter("@JurisdictionID", objEmpStateLnkBo.StateCode);
            sqlparam[1] = new SqlParameter("@JurisdictionDesc", objEmpStateLnkBo.StateName);
            sqlparam[2] = new SqlParameter("@AD_ID", objEmpStateLnkBo.AD_ID);
            sqlparam[3] = new SqlParameter("@AD_SequenceNo", objEmpStateLnkBo.AD_SequenceNo);           
            sqlparam[4] = new SqlParameter("@f_active", objEmpStateLnkBo.Active);                     
            sqlparam[5] = new SqlParameter("@f_CreatedID", objEmpStateLnkBo.CreatedID);
            sqlparam[6] = new SqlParameter("@f_CreatedType", objEmpStateLnkBo.CreatedType);
            sqlparam[7] = new SqlParameter("@f_CreatedIP", objEmpStateLnkBo.CreatedIP);
            sqlparam[8] = new SqlParameter("@f_CreatedBy", objEmpStateLnkBo.CreatedBy);
            sqlparam[9] = new SqlParameter("@f_CreatedByUName", objEmpStateLnkBo.CreatedByUname);
            sqlparam[10] = new SqlParameter("@f_SessionID", objEmpStateLnkBo.SessionID);
            sqlparam[11] = new SqlParameter("@f_FormCode", objEmpStateLnkBo.FormCode);

            result = SqlHelper.ExecuteNonQuery(Conn, CommandType.StoredProcedure, "usp_lgl_Insert_AdvocateDtl", sqlparam);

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
            SqlParameter[] sqlparam = new SqlParameter[10];
           
            sqlparam[0] = new SqlParameter("@f_SapCd", objEmpStateLnkBo.StateCode);         
            sqlparam[1] = new SqlParameter("@f_StateGeoCd", objEmpStateLnkBo.StateName);       
            sqlparam[2] = new SqlParameter("@f_active", objEmpStateLnkBo.Active);        
            sqlparam[3] = new SqlParameter("@f_UpdatedID", objEmpStateLnkBo.UpdatedId);
            sqlparam[4] = new SqlParameter("@f_UpdatedType", objEmpStateLnkBo.UpdatedType);
            sqlparam[5] = new SqlParameter("@f_UpdatedIP", objEmpStateLnkBo.UpdatedIP);
            sqlparam[6] = new SqlParameter("@f_UpdatedBy", objEmpStateLnkBo.UpdatedBy);
            sqlparam[7] = new SqlParameter("@f_UpdatedByUName", objEmpStateLnkBo.UpdatedByUName);
            sqlparam[8] = new SqlParameter("@f_SessionID", objEmpStateLnkBo.SessionID);
            sqlparam[9] = new SqlParameter("@f_FormCode", objEmpStateLnkBo.FormCode);

            result = SqlHelper.ExecuteNonQuery(Conn, CommandType.StoredProcedure, "usp_lgl_Update_AdvocateDtl", sqlparam);

            return result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    //Added By Kunal on 05022016
    public DataTable BindStateDtl()
    {
        SqlConnection connStr = new SqlConnection(Conn);
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(connStr, CommandType.StoredProcedure, "usp_GetStateDtl");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    //Added By Kunal on 05022016
}