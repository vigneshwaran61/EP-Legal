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

    public class LANewCaseStageBulkCreationDAL
    {
        string strConn;

        public LANewCaseStageBulkCreationDAL()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                
              ExceptionLog.LogException(ex,ex.Source);
            }
        }

        public DataTable GetAllocHdrSeq(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetAllocHdrSeq_DL_Hearing_LA", param);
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

        public DataTable GetCaseSeq_DL_Hearing_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetCaseSeq_DL_Hearing_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContracts(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);
                //param[1] = new SqlParameter("@f_CaseTransaction_Seq", HBO.CaseTransaction_seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetContracts_DL_Hearing_LA ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractsAllocated(HearingUpdate HBO, ref string Err)
        {
            try
            {

                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter("exec USP_LGL_Get_Contract_Allocated '" + HBO.AdvocateSeq + "'", strConn);
                da.SelectCommand.CommandTimeout =200;
                da.Fill(ds);

                //SqlParameter[] param = new SqlParameter[1];
                //param[0] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);

                //DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_Contract_Allocated", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseStage_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@f_casetransaction_seq", HBO.CaseTransaction_seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetCaseStage_LA ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_SubCaseStage_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@CaseStageSeq", HBO.CaseStage_Sequence);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Get_SubCaseStage_LA ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStageQueue_Dtl(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqltrn = null;
            int result = 0;
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();

                SqlParameter[] param = new SqlParameter[24];
                param[0] = new SqlParameter("@CaseStageQueue_Dtl_Abr", HBO.CaseStageQueue_Dtl_Abr);
                param[1] = new SqlParameter("@CaseStageQueue_Dtl_Seq", HBO.CaseStageQueue_Dtl_Seq);
                param[2] = new SqlParameter("@CaseStageQueue_DtlSeq", HBO.CaseStageQueue_DtlSeq);
                param[3] = new SqlParameter("@Transaction_Id", HBO.Transaction_Id);
                param[4] = new SqlParameter("@CaseStage_UserCd", HBO.CaseStage_UserCd);
                param[5] = new SqlParameter("@Alloc_HdrSeq", HBO.AllocationHdrSeq);
                param[6] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);
                param[7] = new SqlParameter("@Batch_HdrSeq", HBO.BatchHdr_Seq);
                param[8] = new SqlParameter("@CaseStageSeq", HBO.CaseStage_Sequence);
                param[9] = new SqlParameter("@SubCaseStageSeq", HBO.SubCaseStage_Sequence);
                if (string.IsNullOrEmpty(HBO.CaseStage_Desc))
                {
                    param[10] = new SqlParameter("@CaseStageDescriptions", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@CaseStageDescriptions", HBO.CaseStage_Desc);
                }
                param[11] = new SqlParameter("@CaseStageFileName", HBO.CaseStageFileName);
                param[12] = new SqlParameter("@CaseStageFileFullPath", HBO.CaseStageFileFullPath);
                param[13] = new SqlParameter("@FileType", HBO.FileType);
                param[14] = new SqlParameter("@CaseStage_Name", HBO.CaseStageName);
                param[15] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);
                param[16] = new SqlParameter("@Advocate_Name", HBO.AdvocateName);
                param[17] = new SqlParameter("@AllocationType", "S");
                param[18] = new SqlParameter("@CreatedType", HBO.CreatedType);
                param[19] = new SqlParameter("@FormCode", HBO.FormIDCode);
                param[20] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
                param[21] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
                param[22] = new SqlParameter("@SessionID", HBO.SessionID);
                param[23] = new SqlParameter("@Pk_CaseStageQueue_Dtl_Id", HBO.Pk_CaseStageQueue_Dtl_Id);
                param[23].Direction = ParameterDirection.Output;

                SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "USP_LGL_CaseStageQueue_Dtl_LA", param);

                result = Convert.ToInt32(param[23].Value.ToString());

                if (result > 0)
                {

                    if (dtFileupload != null)
                    {
                        int docres = 0;
                        for (int i = 0; i < dtFileupload.Rows.Count; i++)
                        {
                            HBO.Stage_Doc_Abr = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Abr"]);
                            HBO.Stage_Doc_Seq = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Seq"]);
                            HBO.Stage_DocSeq = Convert.ToString(dtFileupload.Rows[i]["Stage_DocSeq"]);
                            HBO.Pk_Doc_Config_ID = Convert.ToInt32(dtFileupload.Rows[i]["Doc_Config_ID"]);
                            HBO.DocumentName = Convert.ToString(dtFileupload.Rows[i]["DocumentName"]);
                            HBO.TypeOfDoc = Convert.ToString(dtFileupload.Rows[i]["TypeOfDoc"]);
                            HBO.FileNameDoc = Convert.ToString(dtFileupload.Rows[i]["FileName"]);
                            HBO.FilePathNameDoc = Convert.ToString(dtFileupload.Rows[i]["FilePathName"]);

                            docres = Insert_Stage_Doc_Queue_Dtl(HBO, sqltrn, ref Err);

                        }

                        if (docres > 0)
                        {
                            sqltrn.Commit();

                        }
                        else
                        {
                            sqltrn.Rollback();
                            result = 0;
                        }
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    result = 0;
                }

                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                result = 0;
                return result;
            }
            finally
            {
                conn.Close();
            }
        }

        public int InsertCaseStageQueue_Dtl_Multi_Allocation(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqltrn = null;
            int result = 0;
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();
                SqlParameter[] param = new SqlParameter[21];
                param[0] = new SqlParameter("@CaseStageQueue_Dtl_Abr", HBO.CaseStageQueue_Dtl_Abr);
                param[1] = new SqlParameter("@CaseStageQueue_Dtl_Seq", HBO.CaseStageQueue_Dtl_Seq);
                param[2] = new SqlParameter("@CaseStageQueue_DtlSeq", HBO.CaseStageQueue_DtlSeq);
                param[3] = new SqlParameter("@Transaction_Id", HBO.Transaction_Id);
                param[4] = new SqlParameter("@CaseStage_UserCd", HBO.CaseStage_UserCd);
                if (string.IsNullOrEmpty(HBO.CaseStage_Desc))
                {
                    param[5] = new SqlParameter("@CaseStageDescriptions", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@CaseStageDescriptions", HBO.CaseStage_Desc);
                }
                param[6] = new SqlParameter("@CaseStageFileName", HBO.CaseStageFileName);
                param[7] = new SqlParameter("@CaseStageFileFullPath", HBO.CaseStageFileFullPath);
                param[8] = new SqlParameter("@FileType", HBO.FileType);
                param[9] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);
                param[10] = new SqlParameter("@Advocate_Name", HBO.AdvocateName);
                param[11] = new SqlParameter("@AllocationType", "M");
                param[12] = new SqlParameter("@CreatedType", HBO.CreatedType);
                param[13] = new SqlParameter("@FormCode", HBO.FormIDCode);
                param[14] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
                param[15] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
                param[16] = new SqlParameter("@SessionID", HBO.SessionID);
                param[17] = new SqlParameter("@Pk_CaseStageQueue_Dtl_Id", HBO.Pk_CaseStageQueue_Dtl_Id);
                param[17].Direction = ParameterDirection.Output;

                if (!string.IsNullOrEmpty(HBO.DMS_Status))
                    param[18] = new SqlParameter("@DMS_Status", HBO.DMS_Status);
                else
                    param[18] = new SqlParameter("@DMS_Status", DBNull.Value);
                if (!string.IsNullOrEmpty(HBO.DMS_UNQ_ID))
                    param[19] = new SqlParameter("@DMS_UNQ_ID", HBO.DMS_UNQ_ID);
                else
                    param[19] = new SqlParameter("@DMS_UNQ_ID", DBNull.Value);
                if (!string.IsNullOrEmpty(HBO.DMS_Remarks))
                    param[20] = new SqlParameter("@DMS_Remarks", HBO.DMS_Remarks);
                else
                    param[20] = new SqlParameter("@DMS_Remarks", DBNull.Value);

                SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "USP_LGL_CaseStageQueue_For_Multi_Alloc", param);

                result = Convert.ToInt32(param[17].Value.ToString());
                if (result > 0)
                {

                    if (dtFileupload != null && dtFileupload.Rows.Count != 0)
                    {
                        int docres = 0;
                        for (int i = 0; i < dtFileupload.Rows.Count; i++)
                        {
                            HBO.Stage_Doc_Abr = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Abr"]);
                            HBO.Stage_Doc_Seq = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Seq"]);
                            HBO.Stage_DocSeq = Convert.ToString(dtFileupload.Rows[i]["Stage_DocSeq"]);
                            HBO.Pk_Doc_Config_ID = Convert.ToInt32(dtFileupload.Rows[i]["Doc_Config_ID"]);
                            HBO.DocumentName = Convert.ToString(dtFileupload.Rows[i]["DocumentName"]);
                            HBO.TypeOfDoc = Convert.ToString(dtFileupload.Rows[i]["TypeOfDoc"]);
                            HBO.FileNameDoc = Convert.ToString(dtFileupload.Rows[i]["FileName"]);
                            HBO.FilePathNameDoc = Convert.ToString(dtFileupload.Rows[i]["FilePathName"]);
                            HBO.DMS_Status = Convert.ToString(dtFileupload.Rows[i]["DMS_Status"]);
                            HBO.DMS_UNQ_ID = Convert.ToString(dtFileupload.Rows[i]["DMS_UNQ_ID"]);
                            HBO.DMS_Remarks = Convert.ToString(dtFileupload.Rows[i]["DMS_Remarks"]);

                            docres = Insert_Stage_Doc_Queue_Dtl(HBO, sqltrn, ref Err);
                        }
                        if (docres > 0)
                        {
                            sqltrn.Commit();

                        }
                        else
                        {
                            sqltrn.Rollback();
                            result = 0;
                        }
                    }
                    else
                    {
                        sqltrn.Commit();
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    result = 0;
                }
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                result = 0;
                return result;
            }
            finally
            {
                conn.Close();
            }
        }

        public int Insert_Stage_Doc_Queue_Dtl(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);

            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[14];
                param[0] = new SqlParameter("@f_Pk_Stage_Doc_ID", HBO.Pk_Stage_Doc_ID);
                param[0].Direction = ParameterDirection.Output;
                param[1] = new SqlParameter("@f_Stage_Doc_Abr", HBO.Stage_Doc_Abr);
                param[2] = new SqlParameter("@f_Stage_Doc_Seq", HBO.Stage_Doc_Seq);
                param[3] = new SqlParameter("@f_Stage_DocSeq", HBO.Stage_DocSeq);
                param[4] = new SqlParameter("@f_CaseStageQueue_DtlSeq", HBO.CaseStageQueue_DtlSeq);

                param[5] = new SqlParameter("@f_Transaction_Id", HBO.Transaction_Id);

                param[6] = new SqlParameter("@f_Pk_Doc_Config_ID", HBO.Pk_Doc_Config_ID);
                param[7] = new SqlParameter("@f_DocumentName", HBO.DocumentName);
                param[8] = new SqlParameter("@f_TypeOfDoc", HBO.TypeOfDoc);
                param[9] = new SqlParameter("@f_FileName", HBO.FileNameDoc);
                param[10] = new SqlParameter("@f_FilePathName", HBO.FilePathNameDoc);

                if (!string.IsNullOrEmpty(HBO.DMS_Status))
                    param[11] = new SqlParameter("@DMS_Status", HBO.DMS_Status);
                else
                    param[11] = new SqlParameter("@DMS_Status", DBNull.Value);
                if (!string.IsNullOrEmpty(HBO.DMS_UNQ_ID))
                    param[12] = new SqlParameter("@DMS_UNQ_ID", HBO.DMS_UNQ_ID);
                else
                    param[12] = new SqlParameter("@DMS_UNQ_ID", DBNull.Value);
                if (!string.IsNullOrEmpty(HBO.DMS_Remarks))
                    param[13] = new SqlParameter("@DMS_Remarks", HBO.DMS_Remarks);
                else
                    param[13] = new SqlParameter("@DMS_Remarks", DBNull.Value);

                SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "USP_LGL_Stage_Doc_Queue_Dtl_LA_V4", param);

                result = Convert.ToInt32(param[0].Value.ToString());
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                result = 0;
                return result;
            }

        }

        public DataTable CaseStageCodeExist(string CaseStageCode, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseStageCode", CaseStageCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_CheckCaseStageCodeExist ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseTran_Dtl(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Alloc_HdrSeq", HBO.AllocationHdrSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_CaseTran_Dtl", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDocument_Config(string DocOption, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@DocOption", DocOption);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_LGL_Get_Doc_Config_Dtl ", param);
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

        #region New CaseStage Migration

        public DataTable GetContractsMigrated(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_Contract_MIG", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetRateRevision(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@f_AdvocateSeq", HBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_GetRateRevision", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStageQueue_Dtl_Multi_Allocation_MIG(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqltrn = null;
            int result = 0;
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();
                SqlParameter[] param = new SqlParameter[21];
                param[0] = new SqlParameter("@CaseStageQueue_Dtl_Abr", HBO.CaseStageQueue_Dtl_Abr);
                param[1] = new SqlParameter("@CaseStageQueue_Dtl_Seq", HBO.CaseStageQueue_Dtl_Seq);
                param[2] = new SqlParameter("@CaseStageQueue_DtlSeq", HBO.CaseStageQueue_DtlSeq);
                param[3] = new SqlParameter("@Transaction_Id", HBO.Transaction_Id);
                param[4] = new SqlParameter("@CaseStage_UserCd", HBO.CaseStage_UserCd);
                if (string.IsNullOrEmpty(HBO.CaseStage_Desc))
                {
                    param[5] = new SqlParameter("@CaseStageDescriptions", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@CaseStageDescriptions", HBO.CaseStage_Desc);
                }
                param[6] = new SqlParameter("@CaseStageFileName", HBO.CaseStageFileName);
                param[7] = new SqlParameter("@CaseStageFileFullPath", HBO.CaseStageFileFullPath);
                param[8] = new SqlParameter("@FileType", HBO.FileType);
                param[9] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);
                param[10] = new SqlParameter("@Advocate_Name", HBO.AdvocateName);
                param[11] = new SqlParameter("@AllocationType", "M");
                param[12] = new SqlParameter("@CreatedType", HBO.CreatedType);
                param[13] = new SqlParameter("@FormCode", HBO.FormIDCode);
                param[14] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
                param[15] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
                param[16] = new SqlParameter("@SessionID", HBO.SessionID);
                param[17] = new SqlParameter("@Pk_CaseStageQueue_Dtl_Id", HBO.Pk_CaseStageQueue_Dtl_Id);
                param[17].Direction = ParameterDirection.Output;

                param[18] = new SqlParameter("@f_MigRateRevHdrSeq", HBO.MigRateRevHdrSeq);
                param[19] = new SqlParameter("@f_MigRateRev_UserCd", HBO.MigRateRev_UserCd);
                param[20] = new SqlParameter("@f_CreatedIp", HBO.CreatedIP);

                SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "USP_LGL_CaseStageQueue_For_Multi_Alloc_MIG_V4", param);

                result = Convert.ToInt32(param[17].Value.ToString());
                if (result > 0)
                {
                    HBO.CaseStageQueue_DtlSeq = "CSBCR" + Convert.ToString(result);

                    if (dtFileupload != null && dtFileupload.Rows.Count != 0)
                    {
                        int docres = 0;
                        for (int i = 0; i < dtFileupload.Rows.Count; i++)
                        {
                            HBO.Stage_Doc_Abr = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Abr"]);
                            HBO.Stage_Doc_Seq = Convert.ToString(dtFileupload.Rows[i]["Stage_Doc_Seq"]);
                            HBO.Stage_DocSeq = Convert.ToString(dtFileupload.Rows[i]["Stage_DocSeq"]);
                            HBO.Pk_Doc_Config_ID = Convert.ToInt32(dtFileupload.Rows[i]["Doc_Config_ID"]);
                            HBO.DocumentName = Convert.ToString(dtFileupload.Rows[i]["DocumentName"]);
                            HBO.TypeOfDoc = Convert.ToString(dtFileupload.Rows[i]["TypeOfDoc"]);
                            HBO.FileNameDoc = Convert.ToString(dtFileupload.Rows[i]["FileName"]);
                            HBO.FilePathNameDoc = Convert.ToString(dtFileupload.Rows[i]["FilePathName"]);

                            docres = Insert_Stage_Doc_Queue_Dtl(HBO, sqltrn, ref Err);
                        }
                        if (docres > 0)
                        {
                            sqltrn.Commit();

                        }
                        else
                        {
                            sqltrn.Rollback();
                            result = 0;
                        }
                    }
                    else
                    {
                        sqltrn.Commit();
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    result = 0;
                }
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                result = 0;
                return result;
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable CaseStageCodeExist_MIG(string CaseStageCode, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseStageCode", CaseStageCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_CheckCaseStageCodeExist_MIG ", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #endregion

        public DataTable Get_Adv_Dtl(HearingUpdate HBO, ref string Err)
        {
            try
            {


                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Arbitrator_Code", HBO.AdvocateSeq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_Adv_Dtl", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractsToDownload(HearingUpdate HBO, ref string Err)
        {
            try
            {
               

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_Contract_To_Download", param);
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
