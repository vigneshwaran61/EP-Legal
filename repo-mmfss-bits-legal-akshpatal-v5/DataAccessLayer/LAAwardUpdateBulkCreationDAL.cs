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

    public class LAAwardUpdateBulkCreationDAL
    {
        string strConn;

        public LAAwardUpdateBulkCreationDAL()
        {
            try
            {
                strConn= ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex,ex.Source);
            }
        }

        public DataTable GetHearingHdrSeq_DownLoad_LA(ref string Err)
        {

            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetHearingHdrSeq_DownLoad_LA");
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

        public DataTable GetContracts_DownLoad_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@AdvocateSeq", objOrderUpdatesBO.AdvocateSeq);
                param[1] = new SqlParameter("@Alloc_HdrSeq", objOrderUpdatesBO.AllocationHdrSeq);
                param[2] = new SqlParameter("@f_Hearing_HdrSeq", objOrderUpdatesBO.Hearing_Seq);
                param[3] = new SqlParameter("@Type", objOrderUpdatesBO.Type);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetHearingContracts_DownLoad_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAwardDate_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@AdvocateSeq", objOrderUpdatesBO.AdvocateSeq);
                param[1] = new SqlParameter("@Alloc_HdrSeq", objOrderUpdatesBO.AllocationHdrSeq);
                param[2] = new SqlParameter("@f_Hearing_HdrSeq", objOrderUpdatesBO.Hearing_Seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetHearingDate_Award_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetHearingHdrSeq_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Alloc_HdrSeq", objOrderUpdatesBO.AllocationHdrSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetHearingHdrSeq_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllocHdrSeq_Award_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {

            try
            {

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AdvocateSeq", objOrderUpdatesBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetAllocHdrSeq_Award_LA", param);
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

        public DataTable GetJudgementCategory_LA(ref string Err)
        {

            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetJudgementCategory_LA");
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

        public int InsertAwardQueue_Dtl(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);

            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[25];
                param[0] = new SqlParameter("@Pk_AwardQueue_Dtl_Id", objOrderUpdatesBO.Pk_AwardQueue_Dtl_Id);
                param[0].Direction = ParameterDirection.Output;
                param[1] = new SqlParameter("@AwardQueue_Dtl_Abr", objOrderUpdatesBO.AwardQueue_Dtl_Abr);
                param[2] = new SqlParameter("@AwardQueue_Dtl_Seq", objOrderUpdatesBO.AwardQueue_Dtl_Seq);
                param[3] = new SqlParameter("@AwardQueue_DtlSeq", objOrderUpdatesBO.AwardQueue_DtlSeq);
                param[4] = new SqlParameter("@Transaction_Id", objOrderUpdatesBO.Transaction_Id);
                param[5] = new SqlParameter("@AwardUserCode", objOrderUpdatesBO.Award_UserCd);
                if (string.IsNullOrEmpty(objOrderUpdatesBO.AllocationHdrSeq))
                {
                    param[6] = new SqlParameter("@Alloc_HdrSeq", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@Alloc_HdrSeq", objOrderUpdatesBO.AllocationHdrSeq);
                }

                if (string.IsNullOrEmpty(objOrderUpdatesBO.Hearing_Seq))
                {
                    param[7] = new SqlParameter("@Hearing_HdrSeq", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@Hearing_HdrSeq", objOrderUpdatesBO.Hearing_Seq);
                }

                param[8] = new SqlParameter("@AwardDate", objOrderUpdatesBO.OrderDate);
                param[9] = new SqlParameter("@JudgementCategory_Seq", objOrderUpdatesBO.JudgementCode);
                param[10] = new SqlParameter("@JudgementCategory_Name", objOrderUpdatesBO.JudgementName);
                param[11] = new SqlParameter("@OrderFavouredTo_Code", objOrderUpdatesBO.OrderFavorTO);
                param[12] = new SqlParameter("@ProceedingRemark", objOrderUpdatesBO.ProceedingRemark);
                param[13] = new SqlParameter("@AwardDescriptions", objOrderUpdatesBO.Description);
                param[14] = new SqlParameter("@AwardFileName", objOrderUpdatesBO.AwardFileName);
                param[15] = new SqlParameter("@AwardFileFullPath", objOrderUpdatesBO.AwardFileFullPath);
                param[16] = new SqlParameter("@FileType", objOrderUpdatesBO.FileType);
                param[17] = new SqlParameter("@AdvocateSeq", objOrderUpdatesBO.AdvocateSeq);
                param[18] = new SqlParameter("@Advocate_Name", objOrderUpdatesBO.AdvocateName);
                param[19] = new SqlParameter("@AllocationType", objOrderUpdatesBO.Type);
                param[20] = new SqlParameter("@CreatedType", objOrderUpdatesBO.CreatedType);
                param[21] = new SqlParameter("@FormCode", objOrderUpdatesBO.FormIDCode);
                param[22] = new SqlParameter("@CreatedBy", objOrderUpdatesBO.CreatedBY);
                param[23] = new SqlParameter("@CreatedByUName", objOrderUpdatesBO.CreatedByUname);
                param[24] = new SqlParameter("@SessionID", objOrderUpdatesBO.SessionID);

                SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "usp_LA_AwardQueue_Dtl_LA", param);

                result = Convert.ToInt32(param[0].Value.ToString());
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

        //public DataTable Get_CaseStageDetails(HearingUpdate HBO, ref string Err)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);

        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LA_Get_Allocation_Stage_Dtls", param);
        //        return ds.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        return null;
        //    }
        //}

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

        public DataTable Download_Contracts_For_Order(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AdvocateSeq", objOrderUpdatesBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Download_Hearing_For_Order", param);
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
