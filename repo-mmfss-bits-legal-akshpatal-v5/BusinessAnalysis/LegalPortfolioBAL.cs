using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for LegalPortfolioBAL
/// </summary>
public class LegalPortfolioBAL
{
    LegalPortfolioDAL ObjLegalPortfolioDAL = new LegalPortfolioDAL();
    public LegalPortfolioBAL()
    {

    }

    #region LegalPortfolio

    public DataTable GetCounrtyGroupName()
    {
         
        DataTable dt = ObjLegalPortfolioDAL.GetCounrtyGroupName();
        return dt;
    }

    public DataTable GetZonalName(string CG_ID)
    {

        DataTable dt = ObjLegalPortfolioDAL.GetZonalName(CG_ID);
        return dt;
    }

    public DataTable GetZonalSubOrdinates(string ZONE)
    {

        DataTable dt = ObjLegalPortfolioDAL.GetZonalSubOrdinates(ZONE);
        return dt;
    }

    public DataTable GetZonalSubOrdinates_CONTRACTS(string Sapcode)
    {

        DataTable dt = ObjLegalPortfolioDAL.GetZonalSubOrdinates_CONTRACTS(Sapcode);
        return dt;
    }

    public DataTable GetContractInfo(string ContractNo)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetContractInfo(ContractNo);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }
    #endregion

    #region LegalPortfolio Entry

    public DataTable GetVisited(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetVisited(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetVehichle(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetVehichle(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetBorrower(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetBorrower(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetPotential(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetPotential(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetImmovableProperty(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetImmovableProperty(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetGender(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetGender(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetSourceOfIncome(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetSourceOfIncome(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable GetAwardPassed(string MasterType)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.GetAwardPassed(MasterType);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public DataTable CheckContractExists(string ContractNo)
    {
        try
        {
            DataTable dt = ObjLegalPortfolioDAL.CheckContractExists(ContractNo);
            return dt;

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
    }

    public int Insert_LegalPortfolio_Entry(LegalPortfolioBO objLegalPortfolioBO, ref string Err)
    {
        int Res = 0;
       
        try
        {

            Res = ObjLegalPortfolioDAL.Insert_LegalPortfolio_Entry(objLegalPortfolioBO, ref Err);
            return Res;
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