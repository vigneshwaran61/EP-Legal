using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;


/// <summary>
/// Summary description for ContractAllocationExceptionDAL
/// </summary>
public class ContractAllocationExceptionDAL
{
    string ConnCommon;

    string ConnLegalLive;

	public ContractAllocationExceptionDAL()
	{
        try
        {
            ConnCommon = ConfigurationManager.AppSettings["CommonDBConnectionString"].ToString();
            ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetBranchData(string StateId, int MonthId, string Year)
    {

        try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[3];

                 sqlparam[0] = new SqlParameter("@VarStateId", StateId);
            sqlparam[1] = new SqlParameter("@VarMonthId", 1);
            sqlparam[2] = new SqlParameter("@VarYear", 2013);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedBranches", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetStateData(string SapCode, int MonthId, string Year)
    {

        try
        {

            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
              
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@VarEntityId", SapCode);
            sqlparam[1] = new SqlParameter("@VarMonthId", 1);
            sqlparam[2] = new SqlParameter("@VarYear", 2013);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedState", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetEmployeeData(string BranchId, int MonthId, string Year)
    {
      
        try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@VarBranchCode", BranchId);
            sqlparam[1] = new SqlParameter("@VarMonthId", 1);
            sqlparam[2] = new SqlParameter("@VarYear", 2013);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_GetUnallocatedResources", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetTypeData()
    {
      try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Get_ProcContractType");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetUNAExceptionalContractData(int MonthId, string Year, string empCode, string BranchCode)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[5];
            sqlparam[0] = new SqlParameter("@f_Select", "UN");
            sqlparam[1] = new SqlParameter("@f_MonthID", MonthId);
            sqlparam[2] = new SqlParameter("@f_Year", Year);
            sqlparam[3] = new SqlParameter("@f_sapcd", empCode);
            sqlparam[4] = new SqlParameter("@f_BranchCd", BranchCode);          
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Get_LegalContractsMultiSelect", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw;
        }
    }

    public DataTable GetAExceptionalContractData(int MonthId,string Year,string empCode,string BranchCode)
    {
        
        try
        {
            /// string conn = GetConnectionString_legal_Live();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[5];
            sqlparam[0] = new SqlParameter("@f_Select", "AL");
            sqlparam[1] = new SqlParameter("@f_MonthID", MonthId);
            sqlparam[2] = new SqlParameter("@f_Year", Year);
            sqlparam[3] = new SqlParameter("@f_sapcd", empCode);         
            sqlparam[4] = new SqlParameter("@f_BranchCd", BranchCode);
            ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Get_LegalContractsMultiSelect", sqlparam);

            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public bool InsertLegalEmployeeLnkBranch(clsLegal objclsLegal)
    {
        int result = 0;
        try
        { //try catch block started	
            string strConn = ConnLegalLive;
            SqlConnection conn = new SqlConnection(strConn);
            conn.Open();
            System.Data.SqlClient.SqlCommand cmDB = new System.Data.SqlClient.SqlCommand();
            cmDB.CommandType = System.Data.CommandType.StoredProcedure;
            cmDB.CommandText = "Sp_Insert_LegalEmployeeLinkBranch";
            cmDB.Connection = conn;

            System.Data.SqlClient.SqlParameter p1 = new System.Data.SqlClient.SqlParameter();
            p1.ParameterName = "@f_HrisCd";
            p1.SqlDbType = System.Data.SqlDbType.VarChar;
            p1.Direction = System.Data.ParameterDirection.Input;
            p1.Value = objclsLegal.HrisCd;
            cmDB.Parameters.Add(p1);

            System.Data.SqlClient.SqlParameter p2 = new System.Data.SqlClient.SqlParameter();
            p2.ParameterName = "@f_SAPCd";
            p2.SqlDbType = System.Data.SqlDbType.VarChar;
            p2.Direction = System.Data.ParameterDirection.Input;
            p2.Value = objclsLegal.SAPCd;
            cmDB.Parameters.Add(p2);

            System.Data.SqlClient.SqlParameter p3 = new System.Data.SqlClient.SqlParameter();
            p3.ParameterName = "@f_EmpNM";
            p3.SqlDbType = System.Data.SqlDbType.VarChar;
            p3.Direction = System.Data.ParameterDirection.Input;
            p3.Value = objclsLegal.EmpName;
            cmDB.Parameters.Add(p3);


            System.Data.SqlClient.SqlParameter p4 = new System.Data.SqlClient.SqlParameter();
            p4.ParameterName = "@f_BrnCd";
            p4.SqlDbType = System.Data.SqlDbType.VarChar;
            p4.Direction = System.Data.ParameterDirection.Input;
            p4.Value = objclsLegal.BrnCd;
            cmDB.Parameters.Add(p4);

            System.Data.SqlClient.SqlParameter p5 = new System.Data.SqlClient.SqlParameter();
            p5.ParameterName = "@f_BrnNm";
            p5.SqlDbType = System.Data.SqlDbType.VarChar;
            p5.Direction = System.Data.ParameterDirection.Input;
            p5.Value = objclsLegal.BrnNm;
            cmDB.Parameters.Add(p5);

            System.Data.SqlClient.SqlParameter p6 = new System.Data.SqlClient.SqlParameter();
            p6.ParameterName = "@f_StateSNCd";
            p6.SqlDbType = System.Data.SqlDbType.VarChar;
            p6.Direction = System.Data.ParameterDirection.Input;
            p6.Value = objclsLegal.StateSNCd;
            cmDB.Parameters.Add(p6);

            System.Data.SqlClient.SqlParameter p7 = new System.Data.SqlClient.SqlParameter();
            p7.ParameterName = "@f_StateGeoCd";
            p7.SqlDbType = System.Data.SqlDbType.VarChar;
            p7.Direction = System.Data.ParameterDirection.Input;
            p7.Value = objclsLegal.StateCd;
            cmDB.Parameters.Add(p7);

            System.Data.SqlClient.SqlParameter p8 = new System.Data.SqlClient.SqlParameter();
            p8.ParameterName = "@f_StateNm";
            p8.SqlDbType = System.Data.SqlDbType.VarChar;
            p8.Direction = System.Data.ParameterDirection.Input;
            p8.Value = objclsLegal.StateNm;
            cmDB.Parameters.Add(p8);

            System.Data.SqlClient.SqlParameter p9 = new System.Data.SqlClient.SqlParameter();
            p9.ParameterName = "@f_Month";
            p9.SqlDbType = System.Data.SqlDbType.VarChar;
            p9.Direction = System.Data.ParameterDirection.Input;
            p9.Value = objclsLegal.Month;
            cmDB.Parameters.Add(p9);

            System.Data.SqlClient.SqlParameter p10 = new System.Data.SqlClient.SqlParameter();
            p10.ParameterName = "@f_MonthID";
            p10.SqlDbType = System.Data.SqlDbType.Int;
            p10.Direction = System.Data.ParameterDirection.Input;
            p10.Value = objclsLegal.MonthId;
            cmDB.Parameters.Add(p10);

            System.Data.SqlClient.SqlParameter p11 = new System.Data.SqlClient.SqlParameter();
            p11.ParameterName = "@f_Year";
            p11.SqlDbType = System.Data.SqlDbType.BigInt;
            p11.Direction = System.Data.ParameterDirection.Input;
            p11.Value = objclsLegal.Year;
            cmDB.Parameters.Add(p11);

            System.Data.SqlClient.SqlParameter p12 = new System.Data.SqlClient.SqlParameter();
            p12.ParameterName = "@CreatedBy";
            p12.SqlDbType = System.Data.SqlDbType.VarChar;
            p12.Direction = System.Data.ParameterDirection.Input;
            p12.Value = objclsLegal.Createdby;
            cmDB.Parameters.Add(p12);

            System.Data.SqlClient.SqlParameter p13 = new System.Data.SqlClient.SqlParameter();
            p13.ParameterName = "@UpdatedBy";
            p13.SqlDbType = System.Data.SqlDbType.VarChar;
            p13.Direction = System.Data.ParameterDirection.Input;
            p13.Value = objclsLegal.Updatedby;
            cmDB.Parameters.Add(p13);


            System.Data.SqlClient.SqlParameter p14 = new System.Data.SqlClient.SqlParameter();
            p14.ParameterName = "@SessionID";
            p14.SqlDbType = System.Data.SqlDbType.BigInt;
            p14.Value = objclsLegal.SessionID;
            cmDB.Parameters.Add(p14);

            if (objclsLegal.FormID == 0)
            {
                System.Data.SqlClient.SqlParameter p15 = new System.Data.SqlClient.SqlParameter();
                p15.ParameterName = "@FormID";
                p15.SqlDbType = System.Data.SqlDbType.BigInt;
                p15.Direction = System.Data.ParameterDirection.Input;
                p15.Value = DBNull.Value;
                cmDB.Parameters.Add(p15);
            }
            else
            {
                System.Data.SqlClient.SqlParameter p15 = new System.Data.SqlClient.SqlParameter();
                p15.ParameterName = "@FormID";
                p15.SqlDbType = System.Data.SqlDbType.BigInt;
                p15.Direction = System.Data.ParameterDirection.Input;
                p15.Value = objclsLegal.FormID;
                cmDB.Parameters.Add(p15);

            }
            if (!string.IsNullOrEmpty(objclsLegal.FormIDCode))
            {
                System.Data.SqlClient.SqlParameter p16 = new System.Data.SqlClient.SqlParameter();
                p16.ParameterName = "@FormCode";
                p16.SqlDbType = System.Data.SqlDbType.VarChar;
                p16.Direction = System.Data.ParameterDirection.Input;
                p16.Value = objclsLegal.FormIDCode;
                cmDB.Parameters.Add(p16);
            }
            else
            {
                System.Data.SqlClient.SqlParameter p16 = new System.Data.SqlClient.SqlParameter();
                p16.ParameterName = "@FormCode";
                p16.SqlDbType = System.Data.SqlDbType.VarChar;
                p16.Direction = System.Data.ParameterDirection.Input;
                p16.Value = DBNull.Value;
                cmDB.Parameters.Add(p16);
            }
            System.Data.SqlClient.SqlParameter p17 = new System.Data.SqlClient.SqlParameter();
            p17.ParameterName = "@CreatedIP";
            p17.SqlDbType = System.Data.SqlDbType.VarChar;
            p17.Direction = System.Data.ParameterDirection.Input;
            p17.Value = objclsLegal.Createdip;
            cmDB.Parameters.Add(p17);

            System.Data.SqlClient.SqlParameter p18 = new System.Data.SqlClient.SqlParameter();
            p18.ParameterName = "@UpdatedIP";
            p18.SqlDbType = System.Data.SqlDbType.VarChar;
            p18.Direction = System.Data.ParameterDirection.Input;
            p18.Value = objclsLegal.Updatedip;
            cmDB.Parameters.Add(p18);

            //  result = Convert.ToBoolean(cmDB.ExecuteNonQuery());
            result = cmDB.ExecuteNonQuery();
            conn.Close();
            return Convert.ToBoolean(result);


        } //try block end 
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return false;
            //throw ex;
        }
        finally
        {

        }
    }

    public int InesrtContractAllocationExceptionData(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;
        try
        {
        
            SqlParameter[] sqlParam = new SqlParameter[9];
            sqlParam[0] = new SqlParameter("@f_MonthID", objCAExce.MonthId);
            sqlParam[1] = new SqlParameter("@f_Year", objCAExce.Year);
            sqlParam[2] = new SqlParameter("@f_sapcd", objCAExce.SapCode);
            sqlParam[3] = new SqlParameter("@f_contractcd", objCAExce.ContractCode);
            sqlParam[4] = new SqlParameter("@f_BranchCd", objCAExce.BranchCode);
            sqlParam[5] = new SqlParameter("@CreatedIp", objCAExce.CreatedIP);
            sqlParam[6] = new SqlParameter("@CreatedBy", objCAExce.CreatedBy);
            if (!string.IsNullOrEmpty(objCAExce.FormCode))
            {
                sqlParam[7] = new SqlParameter("@FormCode", objCAExce.FormCode);
            }
            else
            {
                sqlParam[7] = sqlParam[7] = new SqlParameter("@FormCode", "0");
            }
            sqlParam[8] = new SqlParameter("@SessionId", objCAExce.Sessionid);
            res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Add_UnAllocatedContracts", sqlParam);

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            
            //throw;
        }
        return res;
    }

    public int InesrtContractAllocationExceptionData_07022013(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;
        try
        {

            SqlParameter[] sqlParam = new SqlParameter[9];
            sqlParam[0] = new SqlParameter("@f_MonthID", objCAExce.MonthId);
            sqlParam[1] = new SqlParameter("@f_Year", objCAExce.Year);
            sqlParam[2] = new SqlParameter("@f_sapcd", objCAExce.SapCode);
            sqlParam[3] = new SqlParameter("@f_contractcd", objCAExce.ContractCode);
            sqlParam[4] = new SqlParameter("@f_BranchCd", objCAExce.BranchCode);
            sqlParam[5] = new SqlParameter("@CreatedIp", objCAExce.CreatedIP);
            sqlParam[6] = new SqlParameter("@CreatedBy", objCAExce.CreatedBy);
            if (!string.IsNullOrEmpty(objCAExce.FormCode))
            {
                sqlParam[7] = new SqlParameter("@FormCode", objCAExce.FormCode);
            }
            else
            {
                sqlParam[7] = sqlParam[7] = new SqlParameter("@FormCode", "0");
            }
            sqlParam[8] = new SqlParameter("@SessionId", objCAExce.Sessionid);
            res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Add_UnAllocatedContracts_07022013", sqlParam);

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           

            //throw;
        }
        return res;
    }
    public int Remove_UnAllocatedContracts(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;
        try
        {

            SqlParameter[] sqlParam = new SqlParameter[5];
            sqlParam[0] = new SqlParameter("@f_MonthID", objCAExce.MonthId);
            sqlParam[1] = new SqlParameter("@f_Year", objCAExce.Year);
            sqlParam[2] = new SqlParameter("@f_sapcd", objCAExce.SapCode);
            sqlParam[3] = new SqlParameter("@f_contractcd", objCAExce.ContractCode);
            sqlParam[4] = new SqlParameter("@f_BranchCd", objCAExce.BranchCode);         
          res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Remove_UnAllocatedContracts", sqlParam);

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           
            //throw;
        }
        return res;
    }

    public int Remove_UnAllocatedContracts_07022013(ContractAllocationExceptionBO objCAExce)
    {
        int res = 0;
        try
        {

            SqlParameter[] sqlParam = new SqlParameter[5];
            sqlParam[0] = new SqlParameter("@f_MonthID", objCAExce.MonthId);
            sqlParam[1] = new SqlParameter("@f_Year", objCAExce.Year);
            sqlParam[2] = new SqlParameter("@f_sapcd", objCAExce.SapCode);
            sqlParam[3] = new SqlParameter("@f_contractcd", objCAExce.ContractCode);
            sqlParam[4] = new SqlParameter("@f_BranchCd", objCAExce.BranchCode);
            res = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_Lgl_Remove_UnAllocatedContracts_07022013", sqlParam);

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           
            //throw;
        }
        return res;
    }

}