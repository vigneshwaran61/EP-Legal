using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
/// <summary>
/// Summary description for SessionDAL
/// </summary>
public class ConfirmContractDAL
{
    //string connStr = string.Empty;
    //ConnectionStr.Service obj = new ConnectionStr.Service();
    //ConfirmContractBO objConfirmContractBO = null; 
    string ConnLegal;
    public ConfirmContractDAL()
    {
        try
        {
            ConnLegal = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    
    public int InsertContractDetail(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[13];
            sqlParam[0] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No.ToString());
            sqlParam[1] = new SqlParameter("@Code", objUploadContractDetail.ContractTypeCode);
            sqlParam[2] = new SqlParameter("@ID", objUploadContractDetail.ContractTypeId);
            sqlParam[3] = new SqlParameter("@CreatedID", objUploadContractDetail.CreatedID);
            sqlParam[4] = new SqlParameter("@ReferenceNo", objUploadContractDetail.RefNo);
            sqlParam[5] = new SqlParameter("@CreatedType", objUploadContractDetail.CreatedType);
            sqlParam[6] = new SqlParameter("@CreatedBy", objUploadContractDetail.CreatedBy);
            sqlParam[7] = new SqlParameter("@CreatedIP", objUploadContractDetail.CreatedIP);
            sqlParam[8] = new SqlParameter("@SessionID", objUploadContractDetail.SessionID);
            sqlParam[9] = new SqlParameter("@FormIDCode", objUploadContractDetail.FormIDCode);
            sqlParam[10] = new SqlParameter("@CreatedByUName", objUploadContractDetail.CreatedByUName);
            sqlParam[11] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[12] = new SqlParameter("@IsValid", objUploadContractDetail.IsValid);

            Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_insert", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertHdr(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[10];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@CreatedID", objUploadContractDetail.CreatedID);
            sqlParam[2] = new SqlParameter("@ReferenceNo", objUploadContractDetail.RefNo);
            sqlParam[3] = new SqlParameter("@CreatedType", objUploadContractDetail.CreatedType);
            sqlParam[4] = new SqlParameter("@CreatedBy", objUploadContractDetail.CreatedBy);
            sqlParam[5] = new SqlParameter("@CreatedIP", objUploadContractDetail.CreatedIP);
            sqlParam[6] = new SqlParameter("@SessionID", objUploadContractDetail.SessionID);
            sqlParam[7] = new SqlParameter("@FormIDCode", objUploadContractDetail.FormIDCode);
            sqlParam[8] = new SqlParameter("@CreatedByUName", objUploadContractDetail.CreatedByUName);
            sqlParam[9] = new SqlParameter("@FileName", objUploadContractDetail.FileName);

            Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_hdr", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractDetail_log(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@EntityId", objUploadContractDetail.EntityID);
            Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_LOG_INSERT", sqlParam);
            
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractXML(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[1];
            sqlParam[0] = new SqlParameter("@XmlDocument", objUploadContractDetail.ContractXML.ToString());
            Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_XMLLegal", sqlParam);

            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int DeleteContractDetail(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@EntityId", objUploadContractDetail.EntityID);
           // sqlParam[1] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No);
            Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_delete", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int SortContractDetail(ConfirmContractBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(ConnLegal);

            using (SqlCommand cmd = new SqlCommand("usp_FilterInvalidContract", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@ReferenceNo", objUploadContractDetail.RefNo);
                Res = cmd.ExecuteNonQuery();
                con.Close();

                return Res;
            }


            //SqlParameter[] sqlParam = new SqlParameter[1];
            //sqlParam[0] = new SqlParameter("@ReferenceNo", objUploadContractDetail.RefNo);
            //// sqlParam[1] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No);
            //Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_FilterInvalidContract", sqlParam);
            //return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
   
    public DataTable GetContractType()
    {

        try
        {

            DataSet ds = new DataSet();

            //usp_ContractType_mst
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_t_lgl_ContractType_mst");
            
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable Getyyyymm()
    {

        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_yyyymm_mst");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetRefNo(ConfirmContractBO objo,ref string Err)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@yyyymm", objo.yyyymm);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_GetRefNo",param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetAvailabilityContract(ConfirmContractBO objUploadContractDetail, ref string Err)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] sqlParam = new SqlParameter[1];
           // sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[0] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_GetAvailabilityContract",sqlParam);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetvalidContracts( ConfirmContractBO objbo,ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@yyyymm", objbo.yyyymm);
            param[1] = new SqlParameter("@RefNo", objbo.RefNo);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_GetvalidContractNo",param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetInvalidContracts()
    {

        try
        {
            DataSet ds = new DataSet();
            //usp_ContractType_mst
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_GetInvalidContractNo");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetInvalidContractsNo()
    {

        try
        {
            DataSet ds = new DataSet();
            //usp_ContractType_mst
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "Usp_GetInValidContract");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetvalidContractsNo()
    {
        try
        {
            DataSet ds = new DataSet();
            //usp_ContractType_mst
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "Usp_GetValidContract");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetContractNo(ConfirmContractBO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@yyyymm", objbo.yyyymm);
            param[1] = new SqlParameter("@RefNo", objbo.RefNo);
            param[2] = new SqlParameter("@IsValid", objbo.IsValid);
            ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_GetContractNo", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
}
