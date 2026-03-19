using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
public class LegalPortfolioDAL
{
    string ConnLegal;

    public LegalPortfolioDAL()
    {
        try
        {
            ConnLegal = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            
          ExceptionLog.LogException(ex,ex.Source);
        }
    }
    #region LegalPortfolio
    public DataTable GetCounrtyGroupName()
    {

        try
        {

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_GetCounrtyGroupName");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetZonalName(string CG_ID)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CG_ID", CG_ID);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_GetZonalName", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetZonalSubOrdinates(string ZONE)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ZONEDID", ZONE);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_GetZonalSubOrdinates", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetZonalSubOrdinates_CONTRACTS(string sapcode)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@SAPCODE", sapcode);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_GetZonalSubOrdinates_CONTRACTS", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetContractInfo(string ContractNo)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CONTRACTNO", ContractNo);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_GetContractInfo", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    
    #endregion

    #region LegalPortfolioEnrty

    public DataTable GetVisited(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetVisited", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetVehichle(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetVehichle", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetBorrower(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetBorrower", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetPotential(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetPotential", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetImmovableProperty(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetImmovableProperty", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetGender(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetGender", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetSourceOfIncome(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetSourceOfIncome", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetAwardPassed(string MasterType)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@MasterType", MasterType);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_Port_GetAwardPassed", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    //public DataTable GetSourceofIncome()
    //{

    //    try
    //    {

    //        DataSet ds = new DataSet();
    //        ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "USP_LGL_GetSourceOfIncome");
    //        return ds.Tables[0];

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}

    public DataTable CheckContractExists(string ContractNo)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ContractCd", ContractNo);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_lgl_CheckContractExists_Port", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public int Insert_LegalPortfolio_Entry(LegalPortfolioBO objLegalPortfolioBO, ref string Err)
    {
        int result = 0;
        try
        {
            SqlParameter[] sqlparam = new SqlParameter[19];

            sqlparam[0] = new SqlParameter("@f_ContractNo", objLegalPortfolioBO.ContractNo);
            sqlparam[1] = new SqlParameter("@f_Visited", objLegalPortfolioBO.Visited);
            sqlparam[2] = new SqlParameter("@f_VehicleAvailable", objLegalPortfolioBO.VehicleAvailable);
            sqlparam[3] = new SqlParameter("@f_BorrowerAvailable", objLegalPortfolioBO.BorrowerAvailable);


            if (string.IsNullOrEmpty(objLegalPortfolioBO.AddressChanged))
            {
                sqlparam[4] = new SqlParameter("@f_AddressChanged", DBNull.Value);
            }
            else
            {
                sqlparam[4] = new SqlParameter("@f_AddressChanged", objLegalPortfolioBO.AddressChanged);
            }

            if (string.IsNullOrEmpty(objLegalPortfolioBO.BorrowerAddress))
            {
                sqlparam[5] = new SqlParameter("@f_BorrowerAddress", DBNull.Value);
            }
            else
            {
                sqlparam[5] = new SqlParameter("@f_BorrowerAddress", objLegalPortfolioBO.BorrowerAddress);
            }
            if (string.IsNullOrEmpty(objLegalPortfolioBO.GuarantorAddress))
            {
                sqlparam[6] = new SqlParameter("@f_GuarantorAddress", DBNull.Value);
            }
            else
            {
                sqlparam[6] = new SqlParameter("@f_GuarantorAddress", objLegalPortfolioBO.GuarantorAddress);
            }

            sqlparam[7] = new SqlParameter("@f_Potential", objLegalPortfolioBO.Potential);

            sqlparam[8] = new SqlParameter("@f_ImmovableProperty", objLegalPortfolioBO.ImmovableProperty);
            sqlparam[9] = new SqlParameter("@f_Gender", objLegalPortfolioBO.Gender);
            sqlparam[10] = new SqlParameter("@f_SourceOfIncome", objLegalPortfolioBO.SourceOfIncome);
            sqlparam[11] = new SqlParameter("@f_AwardPassed", objLegalPortfolioBO.AwardPassed);
            sqlparam[12] = new SqlParameter("@CreatedID", objLegalPortfolioBO.CreatedID);
            sqlparam[13] = new SqlParameter("@CreatedType", objLegalPortfolioBO.CreatedType);
            sqlparam[14] = new SqlParameter("@CreatedBy", objLegalPortfolioBO.CreatedBy);
            sqlparam[15] = new SqlParameter("@CreatedByUName", objLegalPortfolioBO.CreatedByUName);
            sqlparam[16] = new SqlParameter("@CreatedIP", objLegalPortfolioBO.CreatedIP);
            sqlparam[17] = new SqlParameter("@SessionID", objLegalPortfolioBO.SessionID);
            sqlparam[18] = new SqlParameter("@FormID", objLegalPortfolioBO.FormIDCode);

            result = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_lgl_Insert_LegalPortfolio_Entry", sqlparam);

            return result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    #endregion



}