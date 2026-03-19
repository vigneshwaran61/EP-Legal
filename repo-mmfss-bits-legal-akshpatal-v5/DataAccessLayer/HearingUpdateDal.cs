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
    public class HearingUpdateDal
    {
        string strConn;
        public HearingUpdateDal()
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
        public string GetHearingCaseNo(string CaseNo, ref string Err)
        {
            object result;
            //DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseNo", CaseNo);
            //param[1] = new SqlParameter("@NatureProceeding_Seq", HBO.NatureProceedingCode);
            //param[2] = new SqlParameter("@CaseDescription_Seq", HBO.CaseDescriptionCode);
            result = SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "usp_Get_Hearing_CaseNo_V4", param);
            try
            {
                return result.ToString();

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

        public int UpdateRevierwerDetails(HearingUpdate HBO, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@f_Status", "REV");
            sqlparam[1] = new SqlParameter("@HearingID", HBO.HearingID);
            sqlparam[2] = new SqlParameter("@ReviewerRemark", HBO.f_ReviewerRemark);

            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Usp_Update_Reviewer_Remark_V4", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {
            }

        }


        public int InsertCaseStageDetails(HearingUpdate HBO, string XmlCaseStage, string XmlSubCaseStage,
      string XmlDocDtl, ref string Err)
        {
            SqlConnection sqlConn = new SqlConnection(strConn);
            int result;
            SqlParameter[] sqlparam = new SqlParameter[12];
            sqlparam[0] = new SqlParameter("@XmlCaseStage", XmlCaseStage);
            sqlparam[1] = new SqlParameter("@XmlSubCaseStage", XmlSubCaseStage);
            if (!string.IsNullOrEmpty(XmlDocDtl))
            {
                sqlparam[2] = new SqlParameter("@XmlDocType", XmlDocDtl);
            }
            else
            {
                sqlparam[2] = new SqlParameter("@XmlDocType", DBNull.Value);
            }
            sqlparam[3] = new SqlParameter("@FormID", HBO.FormID);
            sqlparam[4] = new SqlParameter("@CreatedID", HBO.CreatedID);
            sqlparam[5] = new SqlParameter("@CreatedType", HBO.CreatedType);
            sqlparam[6] = new SqlParameter("@CreatedBy", HBO.CreatedBy);
            sqlparam[7] = new SqlParameter("@CreatedByUName", HBO.CreatedByUName);
            sqlparam[8] = new SqlParameter("@CreatedIP", HBO.CreatedIP);
            sqlparam[9] = new SqlParameter("@SessionID", HBO.SessionID);
            sqlparam[10] = new SqlParameter("@FormIDCode", HBO.FormIDCode);
            sqlparam[11] = new SqlParameter("@ContractNo", HBO.ContractNo);

            result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Insert_CaseStage_Dtl_V4", sqlparam);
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
        public DataTable GetSearchCourtType(SearchType objSearchType, ref string Err, string FormCode)
        {

            try
            {

                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[5];
                if (!string.IsNullOrEmpty(objSearchType.Contract))
                {
                    param[0] = new SqlParameter("@ContractNo", objSearchType.Contract);
                }
                else
                {
                    param[0] = new SqlParameter("@ContractNo", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objSearchType.Case))
                {
                    param[1] = new SqlParameter("@SysCaseNo", objSearchType.Case);
                }
                else
                {
                    param[1] = new SqlParameter("@SysCaseNo", DBNull.Value);

                }
                if (!string.IsNullOrEmpty(objSearchType.CNR))
                {
                    param[2] = new SqlParameter("@CNRNumber", objSearchType.CNR);
                }
                else
                {
                    param[2] = new SqlParameter("@CNRNumber", DBNull.Value);

                }
                if (!string.IsNullOrEmpty(objSearchType.CourtCaseNo))
                {
                    param[3] = new SqlParameter("@CourtCaseNo", objSearchType.CourtCaseNo);
                }
                else
                {
                    param[3] = new SqlParameter("@CourtCaseNo", DBNull.Value);

                }

                if (!string.IsNullOrEmpty(objSearchType.JuridictionID))
                {
                    param[4] = new SqlParameter("@JurisdictionID", objSearchType.JuridictionID);
                }
                else
                {
                    param[4] = new SqlParameter("@JurisdictionID", DBNull.Value);
                }

                if (FormCode == "MBPSBM00189" || FormCode == "MBPSBM00145")
                {
                    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_HearingOrderData_V4", param);
                }
                else if (FormCode == "MBPSBM01647" || FormCode == "MBPSBM02327") //MBPSBM02327 UAT - NonContractCaseInformationEntry
                {
                    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_NonContractCaseInformationEntry_Search_V4", param);
                }
                else
                {
                    ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_CaseTransaction_Search_V4", param);

                }
                if (ds.Tables.Count > 0)
                    return ds.Tables[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        //public DataTable GetSearchCourtType(SearchType objSearchType, ref string Err,string FormCode)
        //{

        //    try
        //    {
        //        DataSet ds = new DataSet();
        //        SqlParameter[] param = new SqlParameter[3];
        //        if (!string.IsNullOrEmpty(objSearchType.Contract))
        //        {
        //            param[0] = new SqlParameter("@ContractNo", objSearchType.Contract);
        //        }
        //        else
        //        {
        //            param[0] = new SqlParameter("@ContractNo", DBNull.Value);
        //        }
        //        if (!string.IsNullOrEmpty(objSearchType.Case))
        //        {
        //            param[1] = new SqlParameter("@SysCaseNo", objSearchType.Case);
        //        }
        //        else
        //        {
        //            param[1] = new SqlParameter("@SysCaseNo", objSearchType.Case);

        //        }
        //        if (!string.IsNullOrEmpty(objSearchType.CNR))
        //        {
        //            param[2] = new SqlParameter("@CNRNumber", objSearchType.CNR);
        //        }
        //        else
        //        {
        //            param[2] = new SqlParameter("@CNRNumber", objSearchType.CNR);

        //        }
        //        //if (!string.IsNullOrEmpty(objSearchType.Court))
        //        //{
        //        //    param[3] = new SqlParameter("@CourtCaseNo", objSearchType.Court);
        //        //}
        //        //else
        //        //{
        //        //    param[3] = new SqlParameter("@CourtCaseNo", DBNull.Value);

        //        //}
        //        if (FormCode== "MBPSBM00145")
        //        {
        //            ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_HearingForOrderUpdate", param);

        //            //ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_HearingOrderData_V4", param);
        //        }
        //        else
        //        {
        //            ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_CaseStageMovement_Search", param);
        //        }


        //        return ds.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}
        public DataTable GetJuricdictionBranch(HearingUpdate HBO, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@username", HBO.UserName);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Jurisdiction_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable UpdateHearingSearch(HearingUpdate HBO, ref string Err)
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
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetCase4HearingSearch_v4", param);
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
        public DataTable GetHearingDetail(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_Hearing_Detail_v4", sqlparam);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
            finally
            {

            }
        }
        public DataTable HearingDetail(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Hearing_Detail_V4", sqlparam);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
            finally
            {

            }
        }
        public string GetHearingCount(HearingUpdate HBO, ref string Err)
        {
            string strHearingCount = string.Empty;
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseNo", HBO.CaseNo);
            strHearingCount = Convert.ToString(SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "usp_Get_hearingCount_v4", param));
            try
            {
                return strHearingCount;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return strHearingCount;
            }
            finally
            {

            }
        }
        public int GetHearingStatus(HearingUpdate HBO, ref string Err)
        {
            int intHearingCount = 0;
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);
            intHearingCount = Convert.ToInt32(SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "sp_CheckHearingStatus", param));
            try
            {
                return intHearingCount;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return intHearingCount;
            }
            finally
            {

            }
        }
        public int CheckHearingOrderExist(HearingUpdate HBO, ref string Err)
        {
            int intHearingCount = 0;
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearingupdate_seq);
            intHearingCount = Convert.ToInt32(SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "sp_CheckHearingOrderExist", param));
            try
            {
                return intHearingCount;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return intHearingCount;
            }
            finally
            {

            }
        }
        public DataTable GetCasedtl(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);
            if (string.IsNullOrEmpty(HBO.ContractNo))
            {
                param[1] = new SqlParameter("@ContractNo", DBNull.Value);
            }
            else
            {
                param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);
            }
            //param[1] = new SqlParameter("@NatureProceeding_Seq", HBO.NatureProceedingCode);
            //param[2] = new SqlParameter("@CaseDescription_Seq", HBO.CaseDescriptionCode);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetCase_V4", param);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return dSet.Tables[0];
            }
            finally
            {

            }
        }
        public DataTable GetCasedtlByAdvCd(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ArbitratorCode", HBO.AdvocateSeq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_GetCaseStages", param);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return dSet.Tables[0];
            }
            finally
            {
            }
        }
        public DataTable GetSubCasedtl(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseStageSeq", HBO.CaseStageCode);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_SubCase_V4", param);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return dSet.Tables[0];
            }
            finally
            {

            }
        }

        public int InsertCaseStage_ArbBulk(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[17];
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
            sqlparam[15] = new SqlParameter("@ContractNo", HBO.ContractNo);
            sqlparam[16] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);

            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "USP_LGL_Insert_CaseStage_Dtl_Bulk_LA", sqlparam);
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
        public int InsertSubCaseStage_ArbBulk(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[16];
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

            sqlparam[15] = new SqlParameter("@CaseStage_Seq", HBO.Casestageseq);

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
        public int InsertCaseStage(HearingUpdate HBO, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[16];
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
            sqlparam[15] = new SqlParameter("@ContractNo", HBO.ContractNo);

            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Insert_CaseStage_Dtl", sqlparam);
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
            SqlParameter[] sqlparam = new SqlParameter[16];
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

            sqlparam[15] = new SqlParameter("@CaseStage_Seq", HBO.Casestageseq);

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

        public int InsertHearingdtl_Bulk_Arb(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, SqlTransaction sqltrn, ref string Err)
        {
            //SqlTransaction sqltrn = null;
            //SqlConnection conn = new SqlConnection(strConn);

            int intHearingID = 0;
            int int_CaseStage = 0;
            int int_SubCaseStage = 0;
            string[] strRes = new string[2];
            try
            {
                //conn.Open();
                //sqltrn = conn.BeginTransaction();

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
                            SqlParameter[] sqlparam = new SqlParameter[42];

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
                            intHearingID = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Insert_CaseHearing", sqlparam);
                            //return intHearingID;

                            //sqltrn.Commit();
                            intHearingID = 1;
                        }
                        else
                        {
                            //sqltrn.Rollback();
                            intHearingID = 0;
                        }
                    }
                    else
                    {
                        //sqltrn.Rollback();
                        intHearingID = 0;
                    }
                }
                else
                {
                    //sqltrn.Rollback();
                    intHearingID = 0;
                }

                return intHearingID;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                //sqltrn.Rollback();
                return intHearingID;
            }
            //finally
            //{
            //    conn.Close();
            //}
        }
        public int UpdateHearingCount_Bulk_Arb(HearingUpdate HBO, SqlTransaction sqltrn, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearingupdate_seq);
            sqlparam[1] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "UpdateHearingCount", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //throw ex;
            }
        }
        public int UpdateHearingStage_Bulk_Arb(HearingUpdate HBO, SqlTransaction sqltrn, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[3];
            sqlparam[0] = new SqlParameter("@CaseStageSeq", HBO.NextCaseStage_seq);
            sqlparam[1] = new SqlParameter("@CaseStageName", HBO.Next_CaseStageName);
            sqlparam[2] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Usp_UpdateCaseTransactionCaseStage", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //throw ex;
            }
        }

        public int InsertHearingdtlData(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs, string docXML, string caseXML, string subCaseXML,ref string  strHearingCode)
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
                ///sqltrn = conn.BeginTransaction();

                SqlParameter[] sqlparam = new SqlParameter[48];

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
                sqlparam[31] = new SqlParameter("@SyaCase_seq", HBO.CaseTransaction_seq);
                sqlparam[32] = new SqlParameter("@PreviousCaseStage_seq", HBO.PreCaseStage_seq);
                sqlparam[33] = new SqlParameter("@NextCaseStage_seq", HBO.NextCaseStage_seq);
                sqlparam[34] = new SqlParameter("@Abr", HBO.Abr);
                //sqlparam[36] = new SqlParameter("@seq", HBO.Seq);
                if (!string.IsNullOrEmpty(HBO.AdvocateSeq))
                {
                    sqlparam[35] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                }
                else
                {
                    sqlparam[35] = new SqlParameter("@AdvocateSeq", DBNull.Value);
                }
                //sqlparam[29] = new SqlParameter("@AdvocateSeq", HBO.AdvocateSeq);
                if (!string.IsNullOrEmpty(HBO.AdvocateName))
                {
                    sqlparam[36] = new SqlParameter("@AdvocateName", HBO.AdvocateName);
                }
                else
                {
                    sqlparam[36] = new SqlParameter("@AdvocateName", DBNull.Value);
                }
                // sqlparam[30] = new SqlParameter("@AdvocateName", HBO.AdvocateName);
                sqlparam[37] = new SqlParameter("@CustName", HBO.CustName);
                sqlparam[38] = new SqlParameter("@CreatedID", HBO.CreatedID);
                sqlparam[39] = new SqlParameter("@CreatedType", HBO.CreatedType);
                if (!string.IsNullOrEmpty(HBO.f_ReviewerRemark))
                {
                    sqlparam[40] = new SqlParameter("@f_ReviewerRemark", HBO.f_ReviewerRemark);
                }
                else
                {
                    sqlparam[40] = new SqlParameter("@f_ReviewerRemark", DBNull.Value);
                }

                sqlparam[41] = new SqlParameter("@f_RequsitionRemark", HBO.f_RequsitionRemark);
                sqlparam[42] = new SqlParameter("@f_Status", HBO.Status);
                sqlparam[43] = new SqlParameter("@CaseStageName", HBO.Next_CaseStageName);
                //sqlparam[45] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearingupdate_seq);
                sqlparam[44] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
                sqlparam[45] = new SqlParameter("@CaseStageSeq", HBO.NextCaseStage_seq);
                if (!string.IsNullOrEmpty(docXML))
                {
                    sqlparam[46] = new SqlParameter("@XmlDocType", docXML);
                }
                else
                {
                    sqlparam[46] = new SqlParameter("@XmlDocType", DBNull.Value);

                }

                sqlparam[47] = new SqlParameter("@Hearing_Seq",SqlDbType.NVarChar,50);
                sqlparam[47].Direction = ParameterDirection.Output;
                //sqlparam[3] = new SqlParameter("@SubCaseStageName", HBO.Next_SubCaseStageName);

                //sqlparam[46] = new SqlParameter("@XmlCaseStage", caseXML);
                //sqlparam[47] = new SqlParameter("@XmlSubCaseStage", subCaseXML);
                intHearingID = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Insert_CaseHearing_Dtl_V4", sqlparam);
                //intHearingID= SqlHelper2.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Insert_CaseHearing_V4_BACK", sqlparam);
                strHearingCode = Convert.ToString(sqlparam[47].Value);
                intHearingID = 1;
                //return intHearingID;

                //sqltrn.Commit();
                //intHearingID = 1;


                return intHearingID;
            }
            catch (Exception ex)
            {
                // Err = ex.Message.ToString();
                sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return intHearingID;
            }
            finally
            {
                conn.Close();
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
                            SqlParameter[] sqlparam = new SqlParameter[44];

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
                            if (!string.IsNullOrEmpty(HBO.f_ReviewerRemark))
                            {
                                sqlparam[42] = new SqlParameter("@f_ReviewerRemark", HBO.f_ReviewerRemark);
                            }
                            else
                            {
                                sqlparam[42] = new SqlParameter("@f_ReviewerRemark", DBNull.Value);
                            }

                            sqlparam[43] = new SqlParameter("@f_RequsitionRemark", HBO.f_RequsitionRemark);
                            sqlparam[44] = new SqlParameter("@f_Status", HBO.Status);
                            intHearingID = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Insert_CaseHearing", sqlparam);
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
        public string UpdateHearingCode(HearingUpdate HBO, ref string Err)
        {
            string strHearingCode;
            int result = 0;
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@HearingID", HBO.HearingCode);
            sqlparam[1] = new SqlParameter("@HearingCode", SqlDbType.NVarChar);
            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Update_CaseHearing_Code", sqlparam);
            sqlparam[1].Direction = ParameterDirection.Output;
            strHearingCode = Convert.ToString(sqlparam[1].Value);
            try
            {
                return strHearingCode;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return "";
                //throw ex;
            }
            finally
            {

            }

        }
        public DataTable PreviousHearingDetail(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@SyscaseNo", HBO.CaseTransaction_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_Hearing_Previous", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
            }
        }

        public DataTable PreviousOrderDetail(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@CaseNo", HBO.CaseNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "OrderUpdate_SelectAll_V4", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
            }
        }
        public DataTable Get_AllPreviousUpdateDetails(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@CaseNo", HBO.CaseNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseHearing_SelectAll_V4", sqlparam);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
            }
        }
        public DataTable Fn_GetDayValidity(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.Text, "Select dbo.fn_GetDayValidity('" + HBO.ValidationDt + "'," + HBO.ValidationVal + ")");
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }
        public DataTable ContractDetail(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@New_HPANO", HBO.ContractNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetContractInfo", sqlparam);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
            }
        }
        public int UpdateHearingCount(HearingUpdate HBO, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@Hearing_ReferenceNo", HBO.Hearingupdate_seq);
            sqlparam[1] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "UpdateHearingCount", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {
            }

        }
        public DataTable GetHearingdetailsByCode(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@HearingCode", HBO.Hearingupdate_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_HearingDetailByCode", param);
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
        public DataTable SearchCaseHearing(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[5];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            sqlparam[1] = new SqlParameter("@CourtCaseNo", HBO.CourtCaseNumber);
            sqlparam[2] = new SqlParameter("@SysCaseNo", HBO.CaseNo);
            sqlparam[3] = new SqlParameter("@StartDt", HBO.SFromDate);
            sqlparam[4] = new SqlParameter("@EndDt", HBO.SToDate);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetCaseHearing4Search", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public void UpdateHearingDocument(HearingUpdate objHearingUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[11];
                sqlparam[0] = new SqlParameter("@Header_Seq", objHearingUpdate.CaseTransaction_seq);
                sqlparam[1] = new SqlParameter("@Doc_FileName", objHearingUpdate.DocFileName);
                sqlparam[2] = new SqlParameter("@Doc_Filepath", objHearingUpdate.DocFilePath);
                sqlparam[3] = new SqlParameter("@CreatedBy", objHearingUpdate.CreatedBy);
                sqlparam[4] = new SqlParameter("@CreatedIP", objHearingUpdate.CreatedIP);
                sqlparam[5] = new SqlParameter("@SessionID", objHearingUpdate.SessionID);
                sqlparam[6] = new SqlParameter("@Active", 1);
                sqlparam[7] = new SqlParameter("@FormCode", objHearingUpdate.FormCode);
                //sqlparam[7] = new SqlParameter("@CreatedID", objHearingUpdate.CreatedID);
                sqlparam[8] = new SqlParameter("@CreatedType", objHearingUpdate.CreatedType);
                sqlparam[9] = new SqlParameter("@CreatedByUName", objHearingUpdate.CreatedByUName);

                sqlparam[10] = new SqlParameter("@DocUploadId", objHearingUpdate.DocUploadId);
                sqlparam[10].Direction = ParameterDirection.Output;
                SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Document_Upload", sqlparam);
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }
            finally
            {

            }
        }

        public int UpdateHearingdtl(HearingUpdate HBO, ref string Err)
        {
            int intHearingID = 0;
            SqlParameter[] sqlparam = new SqlParameter[20];
            sqlparam[0] = new SqlParameter("@HearingCode", HBO.Hearingupdate_seq);
            sqlparam[1] = new SqlParameter("@Next_Hearing_Date", HBO.Next_Hearing_Date);
            if (HBO.Next_CaseStageID == 0)
            {
                sqlparam[2] = new SqlParameter("@Next_CaseStageID", DBNull.Value);
            }
            else
            {
                sqlparam[2] = new SqlParameter("@Next_CaseStageID", HBO.Next_CaseStageID);
            }
            if (!string.IsNullOrEmpty(HBO.Next_CaseStageCode))
            {
                sqlparam[3] = new SqlParameter("@Next_CaseStageCode", HBO.Next_CaseStageCode);
            }
            else
            {
                sqlparam[3] = new SqlParameter("@Next_CaseStageCode", DBNull.Value);
            }
            sqlparam[4] = new SqlParameter("@Next_CaseStageName", HBO.Next_CaseStageName);
            if (HBO.Next_SubCaseStageID == 0)
            {
                sqlparam[5] = new SqlParameter("@Next_SubCaseStageID", DBNull.Value);
            }
            else
            {
                sqlparam[5] = new SqlParameter("@Next_SubCaseStageID", HBO.Next_SubCaseStageID);
            }
            if (!string.IsNullOrEmpty(HBO.Next_SubCaseStageCode))
            {
                sqlparam[6] = new SqlParameter("@Next_SubCaseStageCode", HBO.Next_SubCaseStageCode);
            }
            else
            {
                sqlparam[6] = new SqlParameter("@Next_SubCaseStageCode", DBNull.Value);
            }
            sqlparam[7] = new SqlParameter("@Next_SubCaseStageName", HBO.Next_SubCaseStageName);
            if (!string.IsNullOrEmpty(HBO.Proceeding_Remark))
            {
                sqlparam[8] = new SqlParameter("@Proceeding_Remark", HBO.Proceeding_Remark);
            }
            else
            {
                sqlparam[8] = new SqlParameter("@Proceeding_Remark", DBNull.Value);
            }
            sqlparam[9] = new SqlParameter("@UpdatedIP", HBO.UpdatedIp);
            sqlparam[10] = new SqlParameter("@UpdatedBy", HBO.UpdatedBy);
            sqlparam[11] = new SqlParameter("@UpdatedByUName", HBO.UpdatedByUName);
            sqlparam[12] = new SqlParameter("@SessionID", HBO.SessionID);
            sqlparam[13] = new SqlParameter("@FormIDCode", HBO.FormIDCode);
            sqlparam[14] = new SqlParameter("@Next_CaseStageSeq", HBO.NextCaseStage_seq);
            sqlparam[15] = new SqlParameter("@Next_SubCaseStageSeq", HBO.Next_SubCaseStage_seq);
            sqlparam[16] = new SqlParameter("@UpdatedID", HBO.UpdatedID);
            sqlparam[17] = new SqlParameter("@UpdatedType", HBO.UpdatedType);

            if (!string.IsNullOrEmpty(HBO.f_ReviewerRemark))
            {
                sqlparam[18] = new SqlParameter("@f_ReviewerRemark", HBO.f_ReviewerRemark);
            }
            else
            {
                sqlparam[18] = new SqlParameter("@f_ReviewerRemark", DBNull.Value);
            }
            sqlparam[19] = new SqlParameter("@f_RequsitionRemark", HBO.f_RequsitionRemark);
            intHearingID = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseHearing_Update", sqlparam);
            return intHearingID;
            //try
            //{
            //    return intHearingID;
            //}
            //catch (Exception ex)
            //{
            //    //throw ex;
            //    ExceptionLog.LogException(ex, ex.Source);
            //    return 0;
            //}
            //finally
            //{

            //}

        }
        public int UpdateHearingStage(HearingUpdate HBO, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[3];
            // sqlparam[0] = new SqlParameter("@CaseStageID", HBO.Next_CaseStageID);
            sqlparam[0] = new SqlParameter("@CaseStageSeq", HBO.NextCaseStage_seq);
            sqlparam[1] = new SqlParameter("@CaseStageName", HBO.Next_CaseStageName);
            //sqlparam[2] = new SqlParameter("@SubCaseStageSeq", HBO.Next_SubCaseStage_seq);
            //sqlparam[3] = new SqlParameter("@SubCaseStageName", HBO.Next_SubCaseStageName);
            sqlparam[2] = new SqlParameter("@CaseNo", HBO.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Usp_UpdateCaseTransactionCaseStage", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {
            }

        }
        public DataTable SearchCountForHearing(string TranSeq, ref string Errs)
        {
            DataTable dt = new DataTable();

            SqlParameter[] sqlparam = new SqlParameter[1];
            // sqlparam[0] = new SqlParameter("@CaseStageID", HBO.Next_CaseStageID);
            sqlparam[0] = new SqlParameter("@TranSeq", TranSeq);

            DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetSerchCountForHearing", sqlparam);
            try
            {
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }


        }

        public DataTable GetCaseStageByContractNo(string ContractNo, string strCaseTransaction_Seq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ContractNo", ContractNo);
                param[1] = new SqlParameter("@CaseTransaction_Seq", strCaseTransaction_Seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_CaseStage_Details_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStagedtl_ArbBulk(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, SqlTransaction sqltrn, ref string Err)
        {
            //SqlTransaction sqltrn = null;
            //SqlConnection conn = new SqlConnection(strConn);

            int intCaseStageID = 0;
            int int_CaseStage = 0;
            int int_SubCaseStage = 0;
            //string[] strRes = new string[2];
            try
            {
                //conn.Open();
                //sqltrn = conn.BeginTransaction();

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
                        HBO.CaseStage_Mst = Convert.ToString(dt_CaseStage.Rows[i]["CaseStage_Mst"]);

                        int_CaseStage = InsertCaseStage_ArbBulk(HBO, sqltrn, ref Err);
                    }
                    if (int_CaseStage != 0)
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
                                HBO.Casestageseq = Convert.ToString(dt_SubCaseStage.Rows[i]["CaseStage_Seq"]);
                                HBO.SubCaseStage_Mst = Convert.ToString(dt_SubCaseStage.Rows[i]["SubCaseStage_Mst"]);

                                int_SubCaseStage = InsertSubCaseStage_ArbBulk(HBO, sqltrn, ref Err);
                            }
                        }

                        if (int_SubCaseStage > 0)
                        {
                            //sqltrn.Commit();
                            intCaseStageID = 1;
                        }
                        else
                        {
                            //sqltrn.Rollback();
                            intCaseStageID = 0;
                        }
                    }
                    else
                    {
                        //sqltrn.Rollback();
                        intCaseStageID = 0;
                    }
                }
                else
                {
                    //sqltrn.Rollback();
                    intCaseStageID = 0;
                }

                return intCaseStageID;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                //sqltrn.Rollback();
                return intCaseStageID;
            }
            finally
            {
                //conn.Close();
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
                        HBO.CaseStage_Mst = Convert.ToString(dt_CaseStage.Rows[i]["CaseStage_Mst"]);

                        int_CaseStage = InsertCaseStage(HBO, sqltrn, ref Err);
                    }
                    if (int_CaseStage != 0)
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
                                HBO.Casestageseq = Convert.ToString(dt_SubCaseStage.Rows[i]["CaseStage_Seq"]);
                                HBO.SubCaseStage_Mst = Convert.ToString(dt_SubCaseStage.Rows[i]["SubCaseStage_Mst"]);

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
        public DataTable Get_Ddl_CaseStages(ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[0];
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_All_CaseStage", param);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return dSet.Tables[0];
            }
            finally
            {

            }
        }
        public DataTable GetCaseStageDetailsBO(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            sqlparam[1] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_CaseStage_BODetail_V4", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
            finally
            {

            }
        }

        public DataTable GetDocType(ref string Err)
        {
            DataSet dSet = new DataSet();
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_Lgl_DocType_Mst_V4");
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

        public DataTable Get_CaseStage_BODetail_WithoutDate(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            sqlparam[1] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_CaseStage_BODetail_WithoutDate_v4", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw ex;
            }
            finally
            {

            }
        }
        public DataTable GetCaseStageDetails(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_CaseStage_Details", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }
        public DataTable GetHearingDetails(HearingUpdate HBO, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@ContractNo", HBO.ContractNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Hearing_Details_V4", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                //throw ex;
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescriptionCode(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", HBO.NatureProceedingCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseTranSeq(string ContractNo, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ContractNo", ContractNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Get_CaseTransaction_Seq_LA_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseStageDtl_CSTSeq(string ContractNo, string CaseTransaction_Seq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ContractNo", ContractNo);
                param[1] = new SqlParameter("@CaseTransaction_Seq", CaseTransaction_Seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_CaseStage_Details_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckCaseStg_Exists(HearingUpdate HBO, string CaseStageSeq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CaseStage_Seq", CaseStageSeq);
                param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_CheckCaseStg_Exists_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckCaseStageExists(HearingUpdate HBO, string CaseStageSeq, string SubCaseStageSeq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@CaseStage_Seq", CaseStageSeq);
                param[1] = new SqlParameter("@SubCaseStage_Seq", SubCaseStageSeq);
                param[2] = new SqlParameter("@ContractNo", HBO.ContractNo);
                param[3] = new SqlParameter("@CaseTransaction_Seq", HBO.CaseTransaction_seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_CheckCaseStageExists", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckContractAssignToArb(HearingUpdate HBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Advocate_Seq", HBO.AdvocateSeq);
                param[1] = new SqlParameter("@ContractNo", HBO.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Check_Contract_Assign_to_Arb", param);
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
