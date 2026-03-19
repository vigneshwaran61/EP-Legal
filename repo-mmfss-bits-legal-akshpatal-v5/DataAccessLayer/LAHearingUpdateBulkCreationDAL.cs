using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using BusinessObject;

namespace DataAccessLayer
{
    public class LAHearingUpdateBulkCreationDAL
    {
        string strConn;

        public LAHearingUpdateBulkCreationDAL()
        {
            try
            {
                strConn= ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataTable GetAllocHdrSeq_DownLoad_LA(string Advocate_seq, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_Advocate_Seq", Advocate_seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetAllocHdrSeq_DownLoad_LA", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetContracts_DownLoad_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@f_Advocate_Seq", HBO.AdvocateSeq);
                param[1] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);
                param[2] = new SqlParameter("@Type", HBO.CaseType);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetContracts_DownLoad_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetHearingDate_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                param[1] = new SqlParameter("@Alloc_HdrSeq", HBO.AllocationHdrSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetHearingDate_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public void InsertExcelUpDownloadLog(HearingUpdate HBO, ref string Err)
        {
            SqlConnection objConn = new SqlConnection(strConn);
            SqlCommand objCmd = new SqlCommand();

            try
            {
                objConn.Open();
                objCmd.Connection = objConn;
                objCmd.CommandTimeout = 0;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.CommandText = "USP_LGL_INSERT_EXCELDOWNLOAD_LOG_LA";
                objCmd.Parameters.Add(new SqlParameter("@P_DOWNLOADEDBY", HBO.CreatedID));
                objCmd.Parameters.Add(new SqlParameter("@P_IPADDRESS", HBO.CreatedIP));
                objCmd.Parameters.Add(new SqlParameter("@P_MACADDRESS", HBO.CreatedMac));
                objCmd.Parameters.Add(new SqlParameter("@P_MENUID", HBO.MenuCode));
                objCmd.Parameters.Add(new SqlParameter("@P_SUBMENUID", HBO.FormIDCode));
                objCmd.Parameters.Add(new SqlParameter("@P_NOTE", HBO.Note));
                objCmd.Parameters.Add(new SqlParameter("@P_ROWCOUNT", HBO.RowCount));
                objCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw;
            }
        }

        public int InserthearingQueue_Dtl(HearingUpdate HBO, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[24];
                param[0] = new SqlParameter("@HearingQueue_Dtl_Abr", HBO.HearingQueue_Dtl_Abr);
                param[1] = new SqlParameter("@HearingQueue_Dtl_Seq", HBO.HearingQueue_Dtl_Seq);
                param[2] = new SqlParameter("@HearingQueue_DtlSeq", HBO.HearingQueue_DtlSeq);
                param[3] = new SqlParameter("@Transaction_Id", HBO.Transaction_Id);
                param[4] = new SqlParameter("@Hearing_UserCd", HBO.Hearing_UserCd);
                if (string.IsNullOrEmpty(HBO.Hearing_Desc))
                {
                    param[5] = new SqlParameter("@HearingDescriptions", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@HearingDescriptions", HBO.Hearing_Desc);
                }
                param[6] = new SqlParameter("@HearingDate", HBO.HearingDate);
                param[7] = new SqlParameter("@HearingFileName", HBO.HearingFileName);
                param[8] = new SqlParameter("@HearingFileFullPath", HBO.HearingFileFullPath);


                param[9] = new SqlParameter("@Pk_HearingQueue_Dtl_Id", HBO.Pk_HearingQueue_Dtl_Id);
                param[9].Direction = ParameterDirection.Output;

                if (string.IsNullOrEmpty(HBO.Casestageseq))
                {
                    param[10] = new SqlParameter("@CastStage_Mst_Seq", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@CastStage_Mst_Seq", HBO.Casestageseq);
                }

                if (string.IsNullOrEmpty(HBO.Subcasestageseq))
                {
                    param[11] = new SqlParameter("@SubCastStage_Mst_Seq", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@SubCastStage_Mst_Seq", HBO.Subcasestageseq);
                }

                if (string.IsNullOrEmpty(HBO.AllocationHdrSeq))
                {
                    param[12] = new SqlParameter("@Alloc_HdrSeq", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@Alloc_HdrSeq", HBO.AllocationHdrSeq);
                }

                if (string.IsNullOrEmpty(HBO.CaseStageHdrSeq))
                {
                    param[13] = new SqlParameter("@CaseStageHdr_Seq", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@CaseStageHdr_Seq", HBO.CaseStageHdrSeq);
                }


                param[14] = new SqlParameter("@Filetype", HBO.FileType);
                param[15] = new SqlParameter("@Prv_HearingDate", HBO.Previous_Hearing_Date);
                param[16] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                param[17] = new SqlParameter("@Advocate_Name", HBO.AdvocateName);
                param[18] = new SqlParameter("@AllocationType", HBO.CaseType);
                param[19] = new SqlParameter("@CreatedType", HBO.CreatedType);
                param[20] = new SqlParameter("@FormCode", HBO.FormIDCode);
                param[21] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
                param[22] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
                param[23] = new SqlParameter("@SessionID", HBO.SessionID);

                SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "usp_LA_HearingQueue_Dtl_LA", param);

                result = Convert.ToInt32(param[9].Value.ToString());
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                result = 0;
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable Get_CaseStageDetails(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LA_Get_Allocation_Stage_Dtls", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public void InsertComm_HdrLog(string TransactionId, string Type)
        {

            SqlConnection objConn = new SqlConnection(strConn);
            SqlCommand objCmd = new SqlCommand();
            try
            {
                objConn.Open();
                objCmd.Connection = objConn;
                objCmd.CommandTimeout = 0;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.CommandText = "usp_La_Insert_QueueRelease_Comm_Hdr";
                objCmd.Parameters.Add(new SqlParameter("@TransactionId", TransactionId));
                objCmd.Parameters.Add(new SqlParameter("@Type", Type));
                objCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //throw;
            }
        }

        public DataTable DownloadContractsForHearing(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_Advocate_Seq", HBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Download_Contracts_For_Hearing", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
