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

    public class LAHearingUpdateDal
    {
        string strConn;

        public LAHearingUpdateDal()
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

        public DataTable UpdateHearingSearch_LA(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@JurisdictionID", HBO.JurisdictionID);
            param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);
            param[2] = new SqlParameter("@CaseNo", HBO.CaseNo);
            param[3] = new SqlParameter("@StartDt", HBO.StartDt);
            param[4] = new SqlParameter("@EndDt", HBO.EndDt);
            param[5] = new SqlParameter("@CourtNumber", HBO.CourtCaseNumber);
            param[6] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearing_ReferenceNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetCase4HearingSearch_LA", param);
            try
            {
                return dSet.Tables[0];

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
        public DataTable SearchCaseHearing_LA(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[5];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            sqlparam[1] = new SqlParameter("@CourtCaseNo", HBO.CourtCaseNumber);
            sqlparam[2] = new SqlParameter("@SysCaseNo", HBO.CaseNo);
            sqlparam[3] = new SqlParameter("@StartDt", HBO.SFromDate);
            sqlparam[4] = new SqlParameter("@EndDt", HBO.SToDate);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lGL_GetCaseHearing4Search_LA", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
            finally
            {

            }
        }
        public int InsertHearingdtl(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Err)
        {
            SqlTransaction sqltrn = null;
            SqlConnection conn = new SqlConnection(strConn);

            int intHearingID = 0;
            int int_CaseStage = 0;
            int int_SubCaseStage = 0;
            string[] strRes = new string[2];
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();

                if (dt_CaseStage != null)
                {
                    if (dt_CaseStage != null && dt_CaseStage.Rows.Count == 0)
                    {
                        int_CaseStage = 1;
                    }
                    //save multiple alligation for one transaction.
                    for (int i = 0; i < dt_CaseStage.Rows.Count; i++)
                    {
                        HBO.CaseStage_Sequence = Convert.ToString(dt_CaseStage.Rows[i]["SEQ"]);
                        HBO.CaseStage_seq = Convert.ToInt32(dt_CaseStage.Rows[i]["SEQCODE"]);
                        HBO.CaseStageName = Convert.ToString(dt_CaseStage.Rows[i]["NAME"]);
                        int_CaseStage = InsertCaseStage(HBO, sqltrn, ref Err);
                    }
                    if (int_CaseStage > 0)
                    {
                        if (dt_SubCaseStage != null)
                        {
                            if (dt_SubCaseStage != null && dt_SubCaseStage.Rows.Count == 0)
                            {
                                int_SubCaseStage = 1;
                            }
                            //save multiple Sub Alligation for one transaction.
                            for (int i = 0; i < dt_SubCaseStage.Rows.Count; i++)
                            {
                                //for (int j = 0; j < dt_CaseStage.Rows.Count; j++)
                                //{
                                //    if()
                                //HBO.CaseStage_Dtl = Convert.ToString(dt_CaseStage.Rows[j]["SEQCODE"]);
                                HBO.SubCaseStage_Sequence = Convert.ToString(dt_SubCaseStage.Rows[i]["SEQCODE"]);
                                HBO.SubCaseStageName = Convert.ToString(dt_SubCaseStage.Rows[i]["NAME"]);
                                int_SubCaseStage = InsertSubCaseStage(HBO, sqltrn, ref Err);
                                //}
                            }
                        }

                        if (int_SubCaseStage > 0)
                        {
                            SqlParameter[] sqlparam = new SqlParameter[55];

                            if (string.IsNullOrEmpty(HBO.CaseTransactionID))
                            {
                                sqlparam[0] = new SqlParameter("@CaseTransactionID", DBNull.Value);
                            }
                            else
                            {
                                sqlparam[0] = new SqlParameter("@CaseTransactionID", HBO.CaseTransactionID);
                            }
                            if (!string.IsNullOrEmpty(HBO.CaseNo))
                            {
                                sqlparam[1] = new SqlParameter("@SysCaseNo", HBO.CaseNo);
                            }
                            else
                            {
                                sqlparam[1] = new SqlParameter("@SysCaseNo", DBNull.Value);
                            }

                            sqlparam[2] = new SqlParameter("@CourtCaseNumber", HBO.CourtCaseNumber);
                            sqlparam[3] = new SqlParameter("@ContractNo", HBO.ContractNo);
                            sqlparam[4] = new SqlParameter("@Previous_Hearing_Date", HBO.Previous_Hearing_Date);
                            sqlparam[5] = new SqlParameter("@Next_Hearing_Date", HBO.Next_Hearing_Date);
                            if (HBO.Previous_CaseStageID == 0)
                            {
                                sqlparam[6] = new SqlParameter("@Previous_CaseStageID", DBNull.Value);
                            }
                            else
                            {
                                sqlparam[6] = new SqlParameter("@Previous_CaseStageID", HBO.Previous_CaseStageID);
                            }
                            if (!string.IsNullOrEmpty(HBO.Previous_CaseStageCode))
                            {
                                sqlparam[7] = new SqlParameter("@Previous_CaseStageCode", HBO.Previous_CaseStageCode);
                            }
                            else
                            {
                                sqlparam[7] = new SqlParameter("@Previous_CaseStageCode", DBNull.Value);
                            }
                            sqlparam[8] = new SqlParameter("@Previous_CaseStageName", HBO.Previous_CaseStageName);

                            if (HBO.Next_CaseStageID == 0)
                            {
                                sqlparam[9] = new SqlParameter("@Next_CaseStageID", DBNull.Value);
                            }
                            else
                            {
                                sqlparam[9] = new SqlParameter("@Next_CaseStageID", HBO.Next_CaseStageID);
                            }
                            if (!string.IsNullOrEmpty(HBO.Next_CaseStageCode))
                            {
                                sqlparam[10] = new SqlParameter("@Next_CaseStageCode", HBO.Next_CaseStageCode);
                            }
                            else
                            {
                                sqlparam[10] = new SqlParameter("@Next_CaseStageCode", DBNull.Value);
                            }
                            sqlparam[11] = new SqlParameter("@Next_CaseStageName", HBO.Next_CaseStageName);
                            //New Added Start.
                            sqlparam[12] = new SqlParameter("@Previous_SubCaseStage_seq", HBO.Pre_SubCaseStage_seq);
                            if (HBO.Previous_SubCaseStageID == 0)
                            {
                                sqlparam[13] = new SqlParameter("@Previous_SubCaseStageID", DBNull.Value);
                            }
                            else
                            {
                                sqlparam[13] = new SqlParameter("@Previous_SubCaseStageID", HBO.Previous_SubCaseStageID);
                            }
                            if (!string.IsNullOrEmpty(HBO.Previous_SubCaseStageCode))
                            {
                                sqlparam[14] = new SqlParameter("@Previous_SubCaseStageCode", HBO.Previous_SubCaseStageCode);
                            }
                            else
                            {
                                sqlparam[14] = new SqlParameter("@Previous_SubCaseStageCode", DBNull.Value);
                            }
                            sqlparam[15] = new SqlParameter("@Previous_SubCaseStageName", HBO.Previous_SubCaseStageName);
                            sqlparam[16] = new SqlParameter("@Next_SubCaseStage_seq", HBO.Next_SubCaseStage_seq);
                            if (HBO.Next_SubCaseStageID == 0)
                            {
                                sqlparam[17] = new SqlParameter("@Next_SubCaseStageID", DBNull.Value);
                            }
                            else
                            {
                                sqlparam[17] = new SqlParameter("@Next_SubCaseStageID", HBO.Next_SubCaseStageID);
                            }
                            if (!string.IsNullOrEmpty(HBO.Next_SubCaseStageCode))
                            {
                                sqlparam[18] = new SqlParameter("@Next_SubCaseStageCode", HBO.Next_SubCaseStageCode);
                            }
                            else
                            {
                                sqlparam[18] = new SqlParameter("@Next_SubCaseStageCode", DBNull.Value);
                            }
                            sqlparam[19] = new SqlParameter("@Next_SubCaseStageName", HBO.Next_SubCaseStageName);
                            //New Added End.
                            sqlparam[20] = new SqlParameter("@Proceeding_Remark", HBO.Proceeding_Remark);
                            sqlparam[21] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearing_ReferenceNo);
                            sqlparam[22] = new SqlParameter("@Tran_Type", HBO.Tran_Type);
                            sqlparam[23] = new SqlParameter("@CreatedIP", HBO.CreatedIP);
                            sqlparam[24] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
                            sqlparam[25] = new SqlParameter("@SessionID", HBO.SessionID);
                            sqlparam[26] = new SqlParameter("@FormID", HBO.FormID);
                            sqlparam[27] = new SqlParameter("@FormIDCode", HBO.FormIDCode);
                            sqlparam[28] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
                            sqlparam[29] = new SqlParameter("@Tag", HBO.Tag);
                            sqlparam[30] = new SqlParameter("@Active", HBO.Active);
                            sqlparam[31] = new SqlParameter("@Hearing_Seq", HBO.Hearingupdate_seq);
                            sqlparam[32] = new SqlParameter("@SyaCase_seq", HBO.CaseTransaction_seq);
                            sqlparam[33] = new SqlParameter("@PreviousCaseStage_seq", HBO.PreCaseStage_seq);
                            sqlparam[34] = new SqlParameter("@NextCaseStage_seq", HBO.NextCaseStage_seq);
                            sqlparam[35] = new SqlParameter("@Abr", HBO.Abr);
                            sqlparam[36] = new SqlParameter("@seq", HBO.Seq);
                            if (!string.IsNullOrEmpty(HBO.AdvocateSeq))
                            {
                                sqlparam[37] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                            }
                            else
                            {
                                sqlparam[37] = new SqlParameter("@AdvocateSeq", DBNull.Value);
                            }
                            //sqlparam[29] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                            if (!string.IsNullOrEmpty(HBO.AdvocateName))
                            {
                                sqlparam[38] = new SqlParameter("@AdvocateName", HBO.AdvocateName);
                            }
                            else
                            {
                                sqlparam[38] = new SqlParameter("@AdvocateName", DBNull.Value);
                            }
                            // sqlparam[30] = new SqlParameter("@AdvocateName", HBO.AdvocateName);
                            sqlparam[39] = new SqlParameter("@CustName", HBO.CustName);
                            sqlparam[40] = new SqlParameter("@CreatedID", HBO.CreatedID);
                            sqlparam[41] = new SqlParameter("@CreatedType", HBO.CreatedType);
                            sqlparam[42] = new SqlParameter("@f_Lot_Hdr_UserCd", HBO.Lotcode);
                            sqlparam[43] = new SqlParameter("@f_Batch_Hdr_UserCd", HBO.Batchcode);
                            sqlparam[44] = new SqlParameter("@f_CustomerClusterId", HBO.CustomerClusterId);
                            sqlparam[45] = new SqlParameter("@f_RecallCode", HBO.RecallCode);
                            sqlparam[46] = new SqlParameter("@f_RecallDate", HBO.RecallDate);
                            sqlparam[47] = new SqlParameter("@f_Lotdate", HBO.Lotdate);
                            sqlparam[48] = new SqlParameter("@f_BatchDate", HBO.BatchDate);
                            sqlparam[49] = new SqlParameter("@f_AllocationHdrCode", HBO.AllocationHdrCode);
                            sqlparam[50] = new SqlParameter("@f_AllocationDtlCode", HBO.AllocationDtlCode);
                            sqlparam[51] = new SqlParameter("@f_AllocationDate", HBO.AllocationDate);
                            sqlparam[52] = new SqlParameter("@f_Lot_HdrSeq", HBO.LotSeqNo);
                            sqlparam[53] = new SqlParameter("@f_Batch_HdrSeq", HBO.BatchSeq);
                            sqlparam[54] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);

                            intHearingID = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "usp_LGL_Insert_CaseHearing_LA", sqlparam);
                            //return intHearingID;

                            sqltrn.Commit();
                            intHearingID = 1;
                        }
                        else
                        {
                            sqltrn.Rollback();
                            intHearingID = 0;
                        }
                    }
                    else
                    {
                        sqltrn.Rollback();
                        intHearingID = 0;
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    intHearingID = 0;
                }

                return intHearingID;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return intHearingID;
                
            }
            finally
            {
                conn.Close();
            }

        }
        public int InsertCaseStage(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[28];
            sqlparam[0] = new SqlParameter("@CaseStage_Abr", HBO.CaseStage_Abr);
            sqlparam[1] = new SqlParameter("@CaseStage_Seq", HBO.CaseStage_seq);
            sqlparam[2] = new SqlParameter("@CaseStage_Sequence", HBO.CaseStage_Sequence);
            sqlparam[3] = new SqlParameter("@CaseStage_Mst", HBO.CaseStage_Mst);
            sqlparam[4] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);
            //sqlparam[5] = new SqlParameter("@CaseTransactionID", HBO.CaseTransactionID);
            //sqlparam[6] = new SqlParameter("@SysCaseNo", HBO.CaseNo);
            sqlparam[5] = new SqlParameter("@CaseStageName", HBO.CaseStageName);
            sqlparam[6] = new SqlParameter("@Hearing_Seq", HBO.Hearingupdate_seq);
            sqlparam[7] = new SqlParameter("@FormID", HBO.FormID);
            sqlparam[8] = new SqlParameter("@CreatedID", HBO.CreatedID);
            sqlparam[9] = new SqlParameter("@CreatedType", HBO.CreatedType);
            sqlparam[10] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
            sqlparam[11] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
            sqlparam[12] = new SqlParameter("@CreatedIP", HBO.CreatedIP);
            sqlparam[13] = new SqlParameter("@SessionID", HBO.SessionID);
            sqlparam[14] = new SqlParameter("@FormIDCode", HBO.FormIDCode);
            sqlparam[15] = new SqlParameter("@f_Lot_Hdr_UserCd", HBO.Lotcode);
            sqlparam[16] = new SqlParameter("@f_Batch_Hdr_UserCd", HBO.Batchcode);
            sqlparam[17] = new SqlParameter("@f_CustomerClusterId", HBO.CustomerClusterId);
            sqlparam[18] = new SqlParameter("@f_RecallCode", HBO.RecallCode);
            sqlparam[19] = new SqlParameter("@f_RecallDate", HBO.RecallDate);
            sqlparam[20] = new SqlParameter("@f_Lotdate", HBO.Lotdate);
            sqlparam[21] = new SqlParameter("@f_BatchDate", HBO.BatchDate);
            sqlparam[22] = new SqlParameter("@f_AllocationHdrCode", HBO.AllocationHdrCode);
            sqlparam[23] = new SqlParameter("@f_AllocationDtlCode", HBO.AllocationDtlCode);
            sqlparam[24] = new SqlParameter("@f_AllocationDate", HBO.AllocationDate);
            sqlparam[25] = new SqlParameter("@f_Lot_HdrSeq", HBO.LotSeqNo);
            sqlparam[26] = new SqlParameter("@f_Batch_HdrSeq", HBO.BatchSeq);
            sqlparam[27] = new SqlParameter("@f_Alloc_HdrSeq", HBO.AllocationHdrSeq);

            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "usp_LGL_Insert_CaseStage_Dtl_LA", sqlparam);
            //result = Convert.ToInt32(sqlparam[11].Value);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
            finally
            {

            }

        }
        public int InsertSubCaseStage(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[15];
            sqlparam[0] = new SqlParameter("@SubCaseStage_Abr", HBO.SubCaseStage_Abr);
            sqlparam[1] = new SqlParameter("@SubCaseStage_Seq", HBO.SubCaseStage_seq);
            sqlparam[2] = new SqlParameter("@SubCaseStage_Sequence", HBO.SubCaseStage_Sequence);
            sqlparam[3] = new SqlParameter("@SubCaseStage_Mst", HBO.SubCaseStage_Mst);
            sqlparam[4] = new SqlParameter("@CaseStage_Dtl", HBO.CaseStage_Dtl);
            sqlparam[5] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);
            //sqlparam[6] = new SqlParameter("@CaseTransactionID", HBO.CaseTransactionID);
            //sqlparam[7] = new SqlParameter("@SysCaseNo", HBO.CaseNo);
            sqlparam[6] = new SqlParameter("@SubCaseStageName", HBO.SubCaseStageName);
            sqlparam[7] = new SqlParameter("@FormID", HBO.FormID);
            sqlparam[8] = new SqlParameter("@CreatedID", HBO.CreatedID);
            sqlparam[9] = new SqlParameter("@CreatedType", HBO.CreatedType);
            sqlparam[10] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
            sqlparam[11] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
            sqlparam[12] = new SqlParameter("@CreatedIP", HBO.CreatedIP);
            sqlparam[13] = new SqlParameter("@SessionID", HBO.SessionID);
            sqlparam[14] = new SqlParameter("@FormIDCode", HBO.FormIDCode);
            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Insert_SubCaseStage_Dtl", sqlparam);
            //result = Convert.ToInt32(sqlparam[11].Value);
            try
            {
                //if (result > 0)
                //{
                //    sqltrn.Commit();
                //}
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
            finally
            {

            }
        }

        #region NewcCase Stage Entry

        public DataTable GetCaseStageByContractNo_LA(string ContractNo, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ContractNo", ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_LGL_Get_CaseStage_Details_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseStageDtl_CSTSeq_LA(string ContractNo, string CaseTransaction_Seq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ContractNo", ContractNo);
                param[1] = new SqlParameter("@CaseTransaction_Seq", CaseTransaction_Seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_LGL_Get_CaseStageDtl_CSTSeq_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStagedtl(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Err)
        {
            SqlTransaction sqltrn = null;
            SqlConnection conn = new SqlConnection(strConn);

            int intCaseStageID = 0;
            int int_CaseStage = 0;
            int int_SubCaseStage = 0;
            //string[] strRes = new string[2];
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();

                if (dt_CaseStage != null)
                {
                    if (dt_CaseStage != null && dt_CaseStage.Rows.Count == 0)
                    {
                        int_CaseStage = 1;
                    }
                    //save multiple alligation for one transaction.
                    for (int i = 0; i < dt_CaseStage.Rows.Count; i++)
                    {
                        HBO.CaseStage_seq = Convert.ToInt32(dt_CaseStage.Rows[i]["SEQCODE"]);
                        HBO.CaseStage_Sequence = Convert.ToString(dt_CaseStage.Rows[i]["SEQ"]);
                        HBO.CaseStageName = Convert.ToString(dt_CaseStage.Rows[i]["NAME"]);
                        int_CaseStage = InsertCaseStage(HBO, sqltrn, ref Err);
                    }
                    if (int_CaseStage > 0)
                    {
                        if (dt_SubCaseStage != null)
                        {
                            if (dt_SubCaseStage != null && dt_SubCaseStage.Rows.Count == 0)
                            {
                                int_SubCaseStage = 1;
                            }
                            //save multiple Sub Alligation for one transaction.
                            for (int i = 0; i < dt_SubCaseStage.Rows.Count; i++)
                            {
                                HBO.CaseStage_Dtl = Convert.ToString(dt_SubCaseStage.Rows[i]["DTLSEQ"]);
                                HBO.SubCaseStage_seq = Convert.ToInt32(dt_SubCaseStage.Rows[i]["SEQCODE"]);
                                HBO.SubCaseStage_Sequence = Convert.ToString(dt_SubCaseStage.Rows[i]["SEQ"]);
                                HBO.SubCaseStageName = Convert.ToString(dt_SubCaseStage.Rows[i]["NAME"]);
                                int_SubCaseStage = InsertSubCaseStage(HBO, sqltrn, ref Err);
                            }
                        }

                        if (int_SubCaseStage > 0)
                        {
                            sqltrn.Commit();
                            intCaseStageID = 1;
                        }
                        else
                        {
                            sqltrn.Rollback();
                            intCaseStageID = 0;
                        }
                    }
                    else
                    {
                        sqltrn.Rollback();
                        intCaseStageID = 0;
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    intCaseStageID = 0;
                }

                return intCaseStageID;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return intCaseStageID;
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable CheckContractType(string ContractNo, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ContractNo", ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Check_ContractType", param);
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
    }
}
