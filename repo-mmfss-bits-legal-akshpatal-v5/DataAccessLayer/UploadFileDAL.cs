using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

namespace DataAccessLayer
{
    public class UploadFileDAL
    {
        string strConn;

        public UploadFileDAL()
        { 
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataTable GetDMSFileUploadInfo(string contractNo, string type, string caseNo, string courtCode, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@contractNo", contractNo);
                param[1] = new SqlParameter("@Type", type);
                if (string.IsNullOrEmpty(caseNo.Trim()))
                    param[2] = new SqlParameter("@caseNo", DBNull.Value);
                else
                    param[2] = new SqlParameter("@caseNo", caseNo);
                if (string.IsNullOrEmpty(courtCode.Trim()))
                    param[3] = new SqlParameter("@courtCode", DBNull.Value);
                else
                    param[3] = new SqlParameter("@courtCode", courtCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Lgl_GetDMSFileUplodedInfo", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertDMSFileLog(string ContractNo, string Status, string CaseNo, string CourtCode, string DMSDoc_Id, string docType, string CreatedId, string CreatedBy, string CreatedByUName, string filePath, string fileExtension, string Remark, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[12];
                param[0] = new SqlParameter("@ContractNo", ContractNo);
                param[1] = new SqlParameter("@CaseNo", CaseNo);
                param[2] = new SqlParameter("@CourtCode", CourtCode);
                param[3] = new SqlParameter("@DMSDoc_Id", DMSDoc_Id);
                param[4] = new SqlParameter("@Type", docType);
                param[5] = new SqlParameter("@Status", Status);
                param[6] = new SqlParameter("@CreatedId", CreatedId);
                param[7] = new SqlParameter("@CreatedBy", CreatedBy);
                param[8] = new SqlParameter("@CreatedByUName", CreatedByUName);
                param[9] = new SqlParameter("@filePath", filePath);
                param[10] = new SqlParameter("@fileExtension", fileExtension);
                param[11] = new SqlParameter("@Remark", Remark);
                int i = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "USP_LGL_Insert_DMSFileUpload_Log", param);
                return i;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public DataTable GetContractTransactInfo(string contractNo, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@contractNo", contractNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetContractTransInfo", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractCourtDetails(string contractNo, string caseNo, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@contractNo", contractNo);
                param[1] = new SqlParameter("@courtCaseNo", caseNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetContractCourtDtl", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
