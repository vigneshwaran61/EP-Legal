using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
/// <summary>
/// Summary description for ContractDownloadBal
/// </summary>
public class ContractDownloadBal
{
	public ContractDownloadBal()
	{
	}
    ContractDownloadDal objContractDownLoadDal = null;
    public DataTable GetMonth(ref string Err)
    {
        try
        {
            objContractDownLoadDal=new ContractDownloadDal();
            DataTable dt = objContractDownLoadDal.GeMonth(ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetYear(ref string Err)
    {
        try
        {
            objContractDownLoadDal = new ContractDownloadDal();
            DataTable dt = objContractDownLoadDal.GeYear(ref Err);

            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetState(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        try
        {
            objContractDownLoadDal = new ContractDownloadDal();
            DataTable dt = objContractDownLoadDal.GetStateData(objContractDownloadBO, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetBranch(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        try
        {
            objContractDownLoadDal = new ContractDownloadDal();
            DataTable dt = objContractDownLoadDal.GetBranchData(objContractDownloadBO, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public int InsertDownload(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        int Result = 0;
        try
        {
            objContractDownLoadDal = new ContractDownloadDal();
            Result = objContractDownLoadDal.InsertDownload(objContractDownloadBO, ref Err);
            return Result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return Result;
        }
    }

    public int InsertUpload(ContractDownloadBO objContractDownloadBO, ref string Err)
    {
        int Result = 0;
        try
        {
            objContractDownLoadDal = new ContractDownloadDal();
            Result = objContractDownLoadDal.InsertUpload(objContractDownloadBO, ref Err);
            return Result;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return Result;
        }
    }
}