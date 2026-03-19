using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

/// <summary>
/// Summary description for SessionDAL
/// </summary>
public class UploadContractDetailDAL
{
    //string connStr = string.Empty;
    //ConnectionStr.Service obj = new ConnectionStr.Service();
    //UploadContractDetailBO objUploadContractDetailBO = null; 
    //string ConnLegal = ConfigurationManager.AppSettings["ConnectionString"].ToString();
   // string Conn70 = ConfigurationManager.AppSettings["Conn70"].ToString();
    // for confirm contrac
    public DataTable GetRefNoForConfirm(string branch, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@PARA", "BRANCH_REFNO");
            param[1] = new SqlParameter("@branch", branch);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Get_RefNo_Branch", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    //End for confirm contract

 
    public int InsertContractDetail(UploadContractDetailBO objUploadContractDetail, ref string Err)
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

            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_insert", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertHdr(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            TimeSpan tsp = objUploadContractDetail.eTime.Subtract(objUploadContractDetail.sTime);
            
            SqlParameter[] sqlParam = new SqlParameter[11];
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
            sqlParam[10] = new SqlParameter("@Duration", tsp.Hours + ":" + tsp.Minutes + ":" + tsp.Seconds);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_T_LGL_UPLOAD_RECALL_hdr", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int UpdateCreatedDetails(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[8];
            sqlParam[0] = new SqlParameter("@ReferenceNo", objUploadContractDetail.RefNo);
            sqlParam[1] = new SqlParameter("@CreatedID", objUploadContractDetail.CreatedID);
            sqlParam[2] = new SqlParameter("@CreatedType", objUploadContractDetail.CreatedType);
            sqlParam[3] = new SqlParameter("@CreatedBy", objUploadContractDetail.CreatedBy);
            sqlParam[4] = new SqlParameter("@CreatedIP", objUploadContractDetail.CreatedIP);
            sqlParam[5] = new SqlParameter("@SessionID", objUploadContractDetail.SessionID);
            sqlParam[6] = new SqlParameter("@FormIDCode", objUploadContractDetail.FormIDCode);
            sqlParam[7] = new SqlParameter("@CreatedByUName", objUploadContractDetail.CreatedByUName);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Update_UPLOAD_RECALL_DTL", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractDetail_log(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@EntityId", objUploadContractDetail.EntityID);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_LOG_INSERT", sqlParam);
            
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractXML(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            //SqlParameter[] sqlParam = new SqlParameter[1];
            //sqlParam[0] = new SqlParameter("@XmlDocument", objUploadContractDetail.ContractXML.ToString());
            //Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_XMLLegal", sqlParam);
            //return Res;
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_Recall_XMLLegal", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@XmlDocument", objUploadContractDetail.ContractXML.ToString());
                Res = cmd.ExecuteNonQuery();
                con.Close();

                return Res;
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int DeleteContractDetail(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@EntityId", objUploadContractDetail.EntityID);
           // sqlParam[1] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_DTL_delete", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int SortContractDetail(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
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
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_t_lgl_ContractType_mst");
            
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
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Period_mst");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetyyyymmForConfirm()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Period_IsConfirm");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetRefNoForConfirm(UploadContractDetailBO objo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@yyyymm", objo.yyyymm);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetRefNo", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetyyyymmForUpload()
    {

        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Period_IsConfirm");
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetBranchForConfirm(string YYYYMM)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@PARA", "BRANCH");
            param[1] = new SqlParameter("@YYYYMM", YYYYMM);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Get_RefNo_Branch", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetRefNo(UploadContractDetailBO objo,ref string Err)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@yyyymm", objo.yyyymm);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Recall_GetRefNo_V1", param);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

   

    public DataTable GetAvailabilityContract(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] sqlParam = new SqlParameter[1];
           // sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[0] = new SqlParameter("@Contract_No", objUploadContractDetail.Contract_No);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetAvailabilityContract", sqlParam);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetYYYYMMId(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {

        try
        {

            DataSet ds = new DataSet();
            SqlParameter[] sqlParam = new SqlParameter[1];
            //sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[0] = new SqlParameter("@F_YYYYMM", objUploadContractDetail.yyyymm);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Period_ID", sqlParam);
            return ds.Tables[0];

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetvalidContracts( UploadContractDetailBO objbo,ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@yyyymm", objbo.yyyymm);
            param[1] = new SqlParameter("@RefNo", objbo.RefNo);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetvalidContractNo", param);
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
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetInvalidContractNo");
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
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "Usp_GetInValidContract");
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
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "Usp_GetValidContract");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataTable GetContractNo(UploadContractDetailBO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_Recall_GetContractNo", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RefNo", objbo.RefNo);
                cmd.Parameters.AddWithValue("@IsValid", objbo.IsValid);
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
                return ds.Tables[0];
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetReceiptReport(UploadContractDetailBO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@yyyymmFrom", objbo.yyyymmFrom);
            param[1] = new SqlParameter("@yyyymmTo", objbo.yyyymmTo);

            if (String.IsNullOrEmpty(objbo.Contract_No))
            {
                param[2] = new SqlParameter("@Contract_No", DBNull.Value);
            }
            else
            {
                param[2] = new SqlParameter("@Contract_No", objbo.Contract_No);
            }
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetPeriodReceipt_Report", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public DataTable GetDuplicateNo(UploadContractDetailBO objbo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
           // param[0] = new SqlParameter("@yyyymm", objbo.yyyymm);
            param[0] = new SqlParameter("@RefNo", objbo.RefNo);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_GetDuplicateContractNo", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }
    public int UpdateYYYYMMFlag(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[8];
            sqlParam[0] = new SqlParameter("@YYYYMM", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@CreatedID", objUploadContractDetail.CreatedID);
            sqlParam[2] = new SqlParameter("@CreatedType", objUploadContractDetail.CreatedType);
            sqlParam[3] = new SqlParameter("@CreatedBy", objUploadContractDetail.CreatedBy);
            sqlParam[4] = new SqlParameter("@CreatedIP", objUploadContractDetail.CreatedIP);
            sqlParam[5] = new SqlParameter("@SessionID", objUploadContractDetail.SessionID);
            sqlParam[6] = new SqlParameter("@FormIDCode", objUploadContractDetail.FormIDCode);
            sqlParam[7] = new SqlParameter("@CreatedByUName", objUploadContractDetail.CreatedByUName);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_yyyymm_flagUpdate", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int UpdateHdr(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@Reference_No", objUploadContractDetail.RefNo);
            sqlParam[1] = new SqlParameter("@ConfirmedBy", objUploadContractDetail.ConfirmedBy);
            
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_UpdateCONTRACT_hdr", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int SendMail(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@yyyymm", objUploadContractDetail.yyyymm);
            sqlParam[1] = new SqlParameter("@RefNo", objUploadContractDetail.RefNo);

            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_SendMailAfterConfirmContract", sqlParam);
            return Res;

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public DataTable GetValidInvalidCnt(UploadContractDetailBO objo, ref string Err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
           // param[0] = new SqlParameter("@yyyymm", objo.yyyymm);
            param[0] = new SqlParameter("@RefNo", objo.RefNo);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Recall_GetValidInvalidCnt", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataSet GetAllContractNo(UploadContractDetailBO objbo, ref string Err)
    {
       
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_Recall_GetAllLetigated", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);                            
                con.Close();
                return ds;
            }

            //DataSet ds = new DataSet();
            //SqlParameter[] param = new SqlParameter[0];
            //ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_t_lgl_Get_All_Letigated", param);
            //return ds;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex;
        }
    }

    public DataSet GetAllContractNo_Upld(UploadContractDetailBO objbo, ref string Err)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_Recall_GetAllLetigated_Upl", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
                return ds;
            }

            //DataSet ds = new DataSet();
            //SqlParameter[] param = new SqlParameter[0];
            //ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_t_lgl_Get_All_Letigated", param);
            //return ds;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex; 
        }
    }
    public int lgl_recall_valid_Step1(string refno, ref string Err)
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_valid_Step1", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    i = step2(refno);
                    con.Close();
                }
            }
            return i;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    private int step2(string refno)
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_valid_Step2", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                //if (i > 0)
                //{
                //    i = step3(refno, string.Empty, string.Empty);
                //    con.Close();
                //}
                con.Close();
            }
            return i;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int step3(string refno, string contractno, string age)
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_Valid_Step3", con))
            {
                if (!string.IsNullOrEmpty(contractno))
                {
                    cmd.Parameters.AddWithValue("@NEW_HPANO", contractno);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NEW_HPANO", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(age))
                {
                    cmd.Parameters.AddWithValue("@age", age);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@age", DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@refno", refno);
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                con.Close();

            }
            return i;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }

    }

    public DataTable GetContractSummaryForConfirm(string type, string branch, string refNo,string YYYYMM)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@PARA", "SUMMARY");
            param[1] = new SqlParameter("@BRANCH", branch);
           
            if (String.IsNullOrEmpty(refNo))
            {
                param[2] = new SqlParameter("@F_REFERENCE_NO", DBNull.Value);
            }
            else
            {
                param[2] = new SqlParameter("@F_REFERENCE_NO", refNo);
            }
            param[3] = new SqlParameter("@NoticeType", type);
            param[4] = new SqlParameter("@YYYYMM", YYYYMM);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Get_ContractDtl_ForConfirm", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex; 
        }
    }

    public DataTable GetContractDtlForConfirm(string type, string branch, string refNo)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@PARA", "DETAIL");
            param[1] = new SqlParameter("@BRANCH", branch);
            if (String.IsNullOrEmpty(refNo))
            {
                param[2] = new SqlParameter("@F_REFERENCE_NO", DBNull.Value);
            }
            else
            {
                param[2] = new SqlParameter("@F_REFERENCE_NO", refNo);
            }
            param[3] = new SqlParameter("@NoticeType", type);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Get_ContractDtl_ForConfirm", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex; 
        }
    }

    public int UpdateConfirmContractXML(string XML, ref string Err)
    {
        int Res = 0;
        try
        {           
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_Recall_update_ConfirmContract", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@XmlDocument", XML.ToString());
                Res = cmd.ExecuteNonQuery();
                con.Close();
                return Res;
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public DataTable GetALLContractSummary()
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@PARA", "ALL");
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_Get_ContractDtl_ForConfirm", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex; 
        }
    }

    public DataTable GetLotNo(ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "Usp_Recall_GetLotNo");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable CheckValidContract(string ContractNo, ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@contractno", ContractNo);
            ds = SqlHelper.ExecuteDataset(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "Usp_CheckValidContract", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw ex; 
        }
    }

    public DataSet GetAllCurrentNotice_70(ref string Err)
    {

        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_70_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("Usp_Recall_GetCurrentLegalContract", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
                return ds;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    #region UploadLetigatedContracts
    public int Insert_Recall_XMLManual(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            //SqlParameter[] sqlParam = new SqlParameter[1];
            //sqlParam[0] = new SqlParameter("@XmlDocument", objUploadContractDetail.ContractXML.ToString());
            //Res = SqlHelper.ExecuteNonQuery(ConnLegal, CommandType.StoredProcedure, "usp_XMLLegal", sqlParam);
            //return Res;
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_Insert_Recall_XMLManual", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@XmlDocument", objUploadContractDetail.ContractXML.ToString());
                Res = cmd.ExecuteNonQuery();
                con.Close();

                return Res;
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int Insert_Recall_XMLManualHDR(UploadContractDetailBO objUploadContractDetail, ref string Err)
    {
        int Res = 0;
        try
        {
            TimeSpan tsp = objUploadContractDetail.eTime.Subtract(objUploadContractDetail.sTime);

            SqlParameter[] sqlParam = new SqlParameter[11];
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
            sqlParam[10] = new SqlParameter("@Duration", tsp.Hours + ":" + tsp.Minutes + ":" + tsp.Seconds);
            Res = SqlHelper.ExecuteNonQuery(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString, CommandType.StoredProcedure, "usp_T_LGL_EXCEPTION_CONTRACT_hdr", sqlParam);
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

    public int InsertContractDetailValidInvalid(ValidInvalidBO ValidInvalidBO, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("USP_VALID_INVALID_RECALL_Dtls", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@Age", ValidInvalidBO.Age);
                cmd.Parameters.AddWithValue("@AgeVal", ValidInvalidBO.AgeVal);
                cmd.Parameters.AddWithValue("@Status", ValidInvalidBO.Status);
                cmd.Parameters.AddWithValue("@StatusVal", ValidInvalidBO.StatusVal);
                cmd.Parameters.AddWithValue("@PIN", ValidInvalidBO.PIN);
                cmd.Parameters.AddWithValue("@EngNo", ValidInvalidBO.EngNo);
                cmd.Parameters.AddWithValue("@gu_Pincode", ValidInvalidBO.gu_Pincode);
                cmd.Parameters.AddWithValue("@RecallContract", ValidInvalidBO.RecallContract);
                cmd.Parameters.AddWithValue("@GoldLoan", ValidInvalidBO.GoldLoan);
                cmd.Parameters.AddWithValue("@PersonalLoan", ValidInvalidBO.PersonalLoan);
                cmd.Parameters.AddWithValue("@Created_By", ValidInvalidBO.Created_By);
                Res = cmd.ExecuteNonQuery();
                con.Close();

                return Res;
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetValidCnt(ref string Err) 
    {
        try
        {
            DataTable dt = new DataTable();
          
            using (SqlDataAdapter da = new SqlDataAdapter("select * from t_Valid_Recall_list", Connection.Conn_MMFSL_APP_LEGAL_PROCESS))
            {                
                da.Fill(dt);
               return dt; 
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            throw ;
        }
    }

    public DataTable GetInvalidCnt(ref string Err)
    { 
       
        try
        {
            DataTable dt = new DataTable();
            
            using (SqlDataAdapter da = new SqlDataAdapter("select * from t_INValid_Recall_list", Connection.Conn_MMFSL_APP_LEGAL_PROCESS))
            {
                da.Fill(dt);

                return dt;               
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            throw;
        }
    }

    public DataTable GetValidRecallCnt(ref string Err)
    {
        try
        {
            DataTable dt = new DataTable();
           
            using (SqlDataAdapter da = new SqlDataAdapter("select * from t_Valid_Recall_contract", Connection.Conn_MMFSL_APP_LEGAL_PROCESS))
            {
                da.Fill(dt);
                return dt;
            }

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            throw;
        }
    }
    public DataTable GetInValidRecallCnt(ref string Err)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter("select * from t_INValid_Recall_contract", Connection.Conn_MMFSL_APP_LEGAL_PROCESS))
            {
                da.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            throw;
        }
    }
    public DataTable GetRecallLitigatedCnt(ref string Err)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter("select * from T_RECALL_MAIN", Connection.Conn_30_3_BussTarget))
            {
                da.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            throw;
        }
    }
}
