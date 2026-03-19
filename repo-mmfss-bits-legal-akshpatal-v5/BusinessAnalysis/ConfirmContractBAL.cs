using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for SessionBAL
/// </summary>
public class ConfirmContractBAL
{
    
    ConfirmContractDAL objConfirmContractDAL = null;
    public ConfirmContractBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public int InsertContractDetail(ConfirmContractBO objBulkRequisitions, ref string Err)
        {
            int Res = 0;
            objConfirmContractDAL = new ConfirmContractDAL();
            try
            {
                
                Res = objConfirmContractDAL.InsertContractDetail(objBulkRequisitions, ref Err);
                return Res;
            }
            catch (Exception ex)
            {
               
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
    public int InsertHdr(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objConfirmContractDAL = new ConfirmContractDAL();
        try
        {

            Res = objConfirmContractDAL.InsertHdr(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractDetail_log(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objConfirmContractDAL = new ConfirmContractDAL();
        try
        {

            Res = objConfirmContractDAL.InsertContractDetail_log(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractXML(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objConfirmContractDAL = new ConfirmContractDAL();
        try
        {

            Res = objConfirmContractDAL.InsertContractXML(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int DeleteContractDetail(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objConfirmContractDAL = new ConfirmContractDAL();
        try
        {

            Res = objConfirmContractDAL.DeleteContractDetail(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int SortContractDetail(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objConfirmContractDAL = new ConfirmContractDAL();
        try
        {

            Res = objConfirmContractDAL.SortContractDetail(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public DataTable GetInvalidContracts()
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetInvalidContracts();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetContractType()
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetContractType();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable Getyyyymm()
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.Getyyyymm();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetRefNo( ConfirmContractBO objbo,ref  string Err)
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetRefNo(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetAvailabilityContract(ConfirmContractBO objBulkRequisitions, ref string Err)
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetAvailabilityContract(objBulkRequisitions, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetvalidContracts(ConfirmContractBO objbo, ref string Err)
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetvalidContracts(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetInvalidContractsNo()
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetInvalidContractsNo();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetvalidContractsNo()
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetvalidContractsNo();
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
   // GetContractNo
    public DataTable GetContractNo(ConfirmContractBO objbo, ref string Err)
    {
        try
        {
            objConfirmContractDAL = new ConfirmContractDAL();
            DataTable dt = objConfirmContractDAL.GetContractNo(objbo, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}
