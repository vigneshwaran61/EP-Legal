using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using BusinessObject;

namespace DataAccessLayer
{

    public class LACaseRecordingDal
    {
        string strConn;
        string MFEKACONN;

        public LACaseRecordingDal()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
                MFEKACONN = ConfigurationManager.ConnectionStrings["MFEKACONN"].ConnectionString.ToString();

            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public DataTable GetCaseFiledDetails_LA(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Filled_mst_Select_LA");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCompanyDetails_LA(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Company_mst_Select_LA");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_ARB_JurisdictionBranch_LA(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Get_ARB_JurisdictionBranch");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAdvocate_LA(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetAdvocate_LA");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtType_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objCaseRecording.NatureProceedingSEQCode);
                param[1] = new SqlParameter("@CaseDescription_Seq", objCaseRecording.CaseDescriptionSEQCODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_CourtType_mst_Select_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtName_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ct_Code", objCaseRecording.CourtTypeSEQCode);
                param[1] = new SqlParameter("@JurisdictionID", objCaseRecording.JurisdicationCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetCourtName_LA", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetNatureProceeding_LA(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetNatureProceeding_LA");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDescription_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCaseRecording.NatureProceedingSEQCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_CaseDescription_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllegationByCode_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NP_Code", objCaseRecording.NatureProceedingSEQCode);
                param[1] = new SqlParameter("@CD_Code", objCaseRecording.CaseDescriptionSEQCODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetAllegation_mst_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetSubAllegation_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AllegationSeq", objCaseRecording.AllegationSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_LGL_Get_SubAllegation_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractDetails_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CONTRACTNO", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetcontractDetails_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable SearchCaseFiling_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[6];
            sqlparam[0] = new SqlParameter("@BranchCode", objCaseRecording.JurisdicationCode);
            sqlparam[1] = new SqlParameter("@ContractNo", objCaseRecording.ContractNo);
            sqlparam[2] = new SqlParameter("@CourtCaseNo", objCaseRecording.CourtCaseNo);
            sqlparam[3] = new SqlParameter("@SysCaseNo", objCaseRecording.CaseNo);
            sqlparam[4] = new SqlParameter("@StartDt", objCaseRecording.SFromDate);
            sqlparam[5] = new SqlParameter("@EndDt", objCaseRecording.SToDate);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetCaseTransaction4Search_LA", sqlparam);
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

        public DataTable CheckBatchApproved_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CONTRACTNO", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_CheckBatchApproved_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseFilingByCode_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@f_CaseTransaction_Seq", objCaseRecording.CaseTransactionSEQ);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_LGL_GetCaseTransactionByCode_LA", sqlparam);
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

        public string[] SaveCaseRecording(CaseRecordings objCaseRecording, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_Trans, DataTable dt_Amt, ref string Err)
        {
            int Result = 0;
            string strCaseNo = string.Empty;
            string[] strRes = new string[2];
            int intTransactionID = 0;
            int intRes_Alleg = 0;
            int intRes_SubAlleg = 0;
            int intRes_Trans = 0;
            int intRes_Amt = 0;
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqltrn = null;
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            try
            {
                // Connection Open
                conn.Open();

                //Transaction Begin
                sqltrn = conn.BeginTransaction();

                //Get next Case Code.
                //strCaseNo = GetCaseNo(objCaseRecording, sqltrn, ref Err);
                //
                //if (strCaseNo.Length > 1)
                //{

                //Find the Case NO for updating the records.
                //objCaseRecording.No = Convert.ToInt32(strCaseNo.Substring(3, strCaseNo.Length - 3));
                // objCaseRecording.CaseNo = strCaseNo;

                //store case No in array with the position 1.
                // strRes[0] = strCaseNo;

                //Insert the case transaction for particular case Code.
                intTransactionID = InsertCaseRecording(objCaseRecording, sqltrn, ref Err);

                //Get Transacation ID and store in array on position 2.

                strRes[0] = intTransactionID.ToString();

                // store value on class Case recording.
                objCaseRecording.CaseTransactionID = intTransactionID;

                // update the serion no on basis of case code .
                // Result = Update_SerialNo(objCaseRecording, sqltrn, ref Err);

                //if (Result > 0)
                //{
                if (dt_Allegation != null)
                {
                    if (dt_Allegation != null && dt_Allegation.Rows.Count == 0)
                    {
                        intRes_Alleg = 1;
                    }
                    //save multiple alligation for one transaction.
                    for (int i = 0; i < dt_Allegation.Rows.Count; i++)
                    {
                        objCaseRecording.AllegationSeq = Convert.ToString(dt_Allegation.Rows[i]["SEQ"]);
                        objCaseRecording.AllegationSEQCode = Convert.ToString(dt_Allegation.Rows[i]["SEQ"]);
                        objCaseRecording.AllegationName = Convert.ToString(dt_Allegation.Rows[i]["NAME"]);

                        //objCaseRecording.AllegationSEQCode = Convert.ToString(dt_Allegation.Rows[i]["SEQCODE"]);
                        //objCaseRecording.AllegationName = Convert.ToString(dt_Allegation.Rows[i]["NAME"]);
                        intRes_Alleg = InsertCaseAlligationg(objCaseRecording, sqltrn, ref Err);
                    }
                    if (intRes_Alleg > 0)
                    {
                        if (dt_SubAllegation != null)
                        {
                            if (dt_SubAllegation != null && dt_SubAllegation.Rows.Count == 0)
                            {
                                intRes_SubAlleg = 1;
                            }
                            //save multiple Sub Alligation for one transaction.
                            for (int i = 0; i < dt_SubAllegation.Rows.Count; i++)
                            {
                                objCaseRecording.Allegation_Dtl = Convert.ToString(dt_SubAllegation.Rows[i]["DTLSEQ"]);
                                objCaseRecording.SubAllegationSeq = Convert.ToString(dt_SubAllegation.Rows[i]["SEQ"]);
                                objCaseRecording.SubAllegationSEQCode = Convert.ToString(dt_SubAllegation.Rows[i]["SEQ"]);
                                objCaseRecording.SubAllegationName = Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]);

                                //objCaseRecording.SubAllegationSEQCode = Convert.ToString(dt_SubAllegation.Rows[i]["SEQCODE"]);
                                //objCaseRecording.SubAllegationName = Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]);
                                intRes_SubAlleg = InsertCaseSubAlligationg(objCaseRecording, sqltrn, ref Err);
                            }
                        }
                        if (intRes_SubAlleg > 0)
                        {
                            if (dt_Trans != null)
                            {

                                // Save multiple case transaction transfer on one case Code.
                                for (int i = 0; i < dt_Trans.Rows.Count; i++)
                                {
                                    objCaseRecording.JurisdictionToCode = "0";
                                    objCaseRecording.JurisdictionToName = "0";
                                    objCaseRecording.JurisdictionFromCode = Convert.ToString(dt_Trans.Rows[i]["CODE"]);
                                    objCaseRecording.JurisdictionFromName = Convert.ToString(dt_Trans.Rows[i]["NAME"]);
                                    objCaseRecording.FromDate = Convert.ToDateTime(dt_Trans.Rows[i]["DATE"]);
                                    objCaseRecording.CaseTranType = Convert.ToString(dt_Trans.Rows[i]["TYPE"]);

                                    intRes_Trans = InsertCaseTranTransfer(objCaseRecording, sqltrn, ref Err);

                                }

                                if (intRes_Trans > 0)
                                {
                                    if (dt_Amt != null)
                                    {
                                        //Save Amount Details to Transaction transfer
                                        for (int i = 0; i < dt_Amt.Rows.Count; i++)
                                        {
                                            objCaseRecording.OutStandingAmount = Convert.ToString(dt_Amt.Rows[i]["AMT"]);
                                            objCaseRecording.ToOutStandingAmount = Convert.ToString(dt_Amt.Rows[i]["AMT"]);
                                            objCaseRecording.CaseTranType = Convert.ToString(dt_Amt.Rows[i]["TYPE"]);
                                            objCaseRecording.FromDate = Convert.ToDateTime(dt_Amt.Rows[i]["DATE"]);

                                            intRes_Amt = InsertCaseAmtTransfer(objCaseRecording, sqltrn, ref Err);
                                        }
                                    }
                                    if (intRes_Amt > 0)
                                    {
                                        sqltrn.Commit();
                                    }
                                    else
                                    {
                                        sqltrn.Rollback();
                                    }
                                }
                                else
                                {
                                    sqltrn.Rollback();
                                }
                            }
                            else
                            {
                                sqltrn.Rollback();
                                strRes[0] = "0";
                            }
                        }
                        else
                        {
                            sqltrn.Rollback();
                            strRes[0] = "0";
                        }
                    }
                    else
                    {
                        sqltrn.Rollback();
                        strRes[0] = "0";
                    }
                }
                else
                {
                    sqltrn.Rollback();
                    strRes[0] = "0";
                }
                return strRes;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return strRes;
            }
            finally
            {
                conn.Close();
            }
        }

        public int InsertCaseRecording(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int Result = 0;
            try
            {
                #region Case Transaction Save

                SqlParameter[] param = new SqlParameter[113];

                param[0] = new SqlParameter("@f_CaseTransaction_Seq", SqlDbType.VarChar);
                param[0].Value = objCaseRecording.CaseTransactionSEQ;

                if (objCaseRecording.FiledByID == 0)
                {
                    param[1] = new SqlParameter("@FiledByID", SqlDbType.Int);
                    param[1].Value = DBNull.Value;
                }
                else
                {
                    param[1] = new SqlParameter("@FiledByID", SqlDbType.Int);
                    param[1].Value = objCaseRecording.FiledByID;
                }

                param[2] = new SqlParameter("@FBy_Code", SqlDbType.Char);
                param[2].Value = objCaseRecording.FBy_Code;

                param[3] = new SqlParameter("@FiledByName", SqlDbType.VarChar);
                param[3].Value = objCaseRecording.FiledByName;


                if (objCaseRecording.CompanyID == 0)
                {
                    param[4] = new SqlParameter("@CompanyID", SqlDbType.Int);
                    param[4].Value = DBNull.Value;
                }
                else
                {
                    param[4] = new SqlParameter("@CompanyID", SqlDbType.Int);
                    param[4].Value = objCaseRecording.CompanyID;
                }

                param[5] = new SqlParameter("@C_Code", SqlDbType.VarChar);
                param[5].Value = objCaseRecording.CompanyCode;

                param[6] = new SqlParameter("@CompanyName", SqlDbType.VarChar);
                param[6].Value = objCaseRecording.CompanyName;

                param[7] = new SqlParameter("@ContractNo", SqlDbType.VarChar);
                param[7].Value = objCaseRecording.ContractNo;

                param[8] = new SqlParameter("@CustName", SqlDbType.VarChar);
                param[8].Value = objCaseRecording.CustName;

                param[9] = new SqlParameter("@EntityType", SqlDbType.VarChar);
                param[9].Value = objCaseRecording.EntityType;

                param[10] = new SqlParameter("@GurantorName", SqlDbType.VarChar);
                param[10].Value = objCaseRecording.GurantorName;

                if (!string.IsNullOrEmpty(objCaseRecording.CoApplicantName))
                {
                    param[11] = new SqlParameter("@CoApplicantName", SqlDbType.VarChar);
                    param[11].Value = objCaseRecording.CoApplicantName;
                }
                else
                {
                    param[11] = new SqlParameter("@CoApplicantName", SqlDbType.VarChar);
                    param[11].Value = DBNull.Value;
                }
                param[12] = new SqlParameter("@ContractBranch", SqlDbType.VarChar);
                param[12].Value = objCaseRecording.ContractBranch;

                param[13] = new SqlParameter("@ContractStatus", SqlDbType.VarChar);
                param[13].Value = objCaseRecording.ContractStatus;

                param[14] = new SqlParameter("@Aging", SqlDbType.VarChar);
                param[14].Value = objCaseRecording.Aging;
                if (!string.IsNullOrEmpty(objCaseRecording.NatureOfContract))
                {
                    param[15] = new SqlParameter("@NatureOfContract", SqlDbType.VarChar);
                    param[15].Value = objCaseRecording.NatureOfContract;
                }
                else
                {
                    param[15] = new SqlParameter("@NatureOfContract", SqlDbType.VarChar);
                    param[15].Value = DBNull.Value;
                }

                param[16] = new SqlParameter("@NPAIndicator", SqlDbType.VarChar);
                param[16].Value = objCaseRecording.NPAIndicator;

                param[17] = new SqlParameter("@LegalAmount", SqlDbType.Float);
                param[17].Value = objCaseRecording.LegalAmount;

                param[18] = new SqlParameter("@CollectnAmtPreNotice", SqlDbType.VarChar);
                param[18].Value = objCaseRecording.CollectAmtPreNotice;

                param[19] = new SqlParameter("@CollectnAmtPostNotice", SqlDbType.VarChar);
                param[19].Value = objCaseRecording.CollectAmtPostNotice;


                if (objCaseRecording.ProceedingID == 0)
                {
                    param[20] = new SqlParameter("@ProceedingID", SqlDbType.Int);
                    param[20].Value = DBNull.Value;
                }
                else
                {
                    param[20] = new SqlParameter("@ProceedingID", SqlDbType.Int);
                    param[20].Value = objCaseRecording.ProceedingID;
                }


                param[21] = new SqlParameter("@f_NatureProceeding_Seq", SqlDbType.VarChar);
                param[21].Value = objCaseRecording.ProceedingSEQCode;


                if (!string.IsNullOrEmpty(objCaseRecording.ProceedingCode))
                {
                    param[22] = new SqlParameter("@ProceedingCode", SqlDbType.VarChar);
                    param[22].Value = objCaseRecording.ProceedingCode;
                }
                else
                {
                    param[22] = new SqlParameter("@ProceedingCode", SqlDbType.VarChar);
                    param[22].Value = DBNull.Value;
                }

                param[23] = new SqlParameter("@ProceedingName", SqlDbType.VarChar);
                param[23].Value = objCaseRecording.ProceedingName;

                if (objCaseRecording.CaseDescriptionID == 0)
                {
                    param[24] = new SqlParameter("@CaseDescriptID", SqlDbType.Int);
                    param[24].Value = DBNull.Value;
                }
                else
                {
                    param[24] = new SqlParameter("@CaseDescriptID", SqlDbType.Int);
                    param[24].Value = objCaseRecording.CaseDescriptionID;
                }

                param[25] = new SqlParameter("@f_CaseDescription_Seq", SqlDbType.VarChar);
                param[25].Value = objCaseRecording.CaseDescriptionSEQCODE;

                if (!string.IsNullOrEmpty(objCaseRecording.CaseDescriptionCode))
                {
                    param[26] = new SqlParameter("@CaseDescriptCode", SqlDbType.VarChar);
                    param[26].Value = objCaseRecording.CaseDescriptionCode;
                }
                else
                {
                    param[26] = new SqlParameter("@CaseDescriptCode", SqlDbType.VarChar);
                    param[26].Value = DBNull.Value;
                }

                param[27] = new SqlParameter("@CaseDescriptName", SqlDbType.VarChar);
                param[27].Value = objCaseRecording.CaseDescriptionName;

                param[28] = new SqlParameter("@DateFiling", SqlDbType.DateTime);
                param[28].Value = objCaseRecording.DateFiling;

                if (objCaseRecording.AdvocateID == 0)
                {
                    param[29] = new SqlParameter("@AdvocateID", SqlDbType.Int);
                    param[29].Value = DBNull.Value;
                }
                else
                {
                    param[29] = new SqlParameter("@AdvocateID", SqlDbType.Int);
                    param[29].Value = objCaseRecording.AdvocateID;
                }

                param[30] = new SqlParameter("@f_Advocate_Seq", SqlDbType.VarChar);
                param[30].Value = objCaseRecording.AdvocateSEQCode;

                if (!string.IsNullOrEmpty(objCaseRecording.AdvocateCode))
                {
                    param[31] = new SqlParameter("@AdvocateCode", SqlDbType.VarChar);
                    param[31].Value = objCaseRecording.AdvocateCode;
                }
                else
                {
                    param[31] = new SqlParameter("@AdvocateCode", SqlDbType.VarChar);
                    param[31].Value = DBNull.Value;
                }

                param[32] = new SqlParameter("@AdvocateName", SqlDbType.VarChar);
                param[32].Value = objCaseRecording.AdvocateName;

                param[33] = new SqlParameter("@CaseNo", SqlDbType.VarChar);
                param[33].Value = objCaseRecording.CaseNo;

                param[34] = new SqlParameter("@CourtNumber", SqlDbType.VarChar);
                param[34].Value = objCaseRecording.CourtCaseNo;

                if (!string.IsNullOrEmpty(objCaseRecording.JurisdictionID))
                {
                    param[35] = new SqlParameter("@JurisdictionID", SqlDbType.VarChar);
                    param[35].Value = objCaseRecording.JurisdictionID;
                }
                else
                {
                    param[35] = new SqlParameter("@JurisdictionID", SqlDbType.VarChar);
                    param[35].Value = DBNull.Value;
                }

                param[36] = new SqlParameter("@JurisdictionCode", SqlDbType.VarChar);
                param[36].Value = objCaseRecording.JurisdicationCode;

                param[37] = new SqlParameter("@JurisdictionName", SqlDbType.VarChar);
                param[37].Value = objCaseRecording.JurisdicationName;

                if (objCaseRecording.CaseStageID == 0)
                {
                    param[38] = new SqlParameter("@CaseStageID", SqlDbType.Int);
                    param[38].Value = DBNull.Value;
                }
                else
                {
                    param[38] = new SqlParameter("@CaseStageID", SqlDbType.Int);
                    param[38].Value = objCaseRecording.CaseStageID;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CaseStageCode))
                {
                    param[39] = new SqlParameter("@CaseStageCode", SqlDbType.VarChar);
                    param[39].Value = objCaseRecording.CaseStageCode;
                }
                else
                {
                    param[39] = new SqlParameter("@CaseStageCode", SqlDbType.VarChar);
                    param[39].Value = DBNull.Value;
                }

                param[40] = new SqlParameter("@f_CurrentCaseStage_Seq", SqlDbType.VarChar);
                param[40].Value = objCaseRecording.CaseStageSEQCode;

                param[41] = new SqlParameter("@CaseStageName", SqlDbType.VarChar);
                param[41].Value = objCaseRecording.CaseStageName;

                if (objCaseRecording.CourtID == 0)
                {
                    param[42] = new SqlParameter("@CourtID", SqlDbType.Int);
                    param[42].Value = DBNull.Value;
                }
                else
                {
                    param[42] = new SqlParameter("@CourtID", SqlDbType.Int);
                    param[42].Value = objCaseRecording.CourtID;
                }

                if (objCaseRecording.CourtTypeID == 0)
                {
                    param[43] = new SqlParameter("@CourtTypeID", SqlDbType.Int);
                    param[43].Value = DBNull.Value;
                }
                else
                {
                    param[43] = new SqlParameter("@CourtTypeID", SqlDbType.Int);
                    param[43].Value = objCaseRecording.CourtTypeID;
                }
                if (!string.IsNullOrEmpty(objCaseRecording.CourtTypeCode))
                {
                    param[44] = new SqlParameter("@CT_Code", SqlDbType.VarChar);
                    param[44].Value = objCaseRecording.CourtTypeCode;
                }
                else
                {
                    param[44] = new SqlParameter("@CT_Code", SqlDbType.VarChar);
                    param[44].Value = DBNull.Value;
                }

                param[45] = new SqlParameter("@f_CourtType_Seq", SqlDbType.VarChar);
                param[45].Value = objCaseRecording.CourtTypeSEQCode;

                param[46] = new SqlParameter("@CourtTypeName", SqlDbType.VarChar);
                param[46].Value = objCaseRecording.CourtTypeName;

                param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                param[47].Value = objCaseRecording.CourtSEQCODE;

                param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                param[48].Value = objCaseRecording.CourtName;

                if (!string.IsNullOrEmpty(objCaseRecording.Location))
                {
                    param[49] = new SqlParameter("@Location", SqlDbType.VarChar);
                    param[49].Value = objCaseRecording.Location;
                }
                else
                {
                    param[49] = new SqlParameter("@Location", SqlDbType.VarChar);
                    param[49].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.Address))
                {
                    param[50] = new SqlParameter("@Address", SqlDbType.VarChar);
                    param[50].Value = objCaseRecording.Address;
                }
                else
                {
                    param[50] = new SqlParameter("@Address", SqlDbType.VarChar);
                    param[50].Value = DBNull.Value;
                }

                param[51] = new SqlParameter("@CreatedBy", SqlDbType.VarChar);
                param[51].Value = objCaseRecording.CreatedBy;

                param[52] = new SqlParameter("@CreatedIP", SqlDbType.VarChar);
                param[52].Value = objCaseRecording.CreatedIP;

                param[53] = new SqlParameter("@SessionID", SqlDbType.Int);
                param[53].Value = objCaseRecording.SessionID;

                param[54] = new SqlParameter("@FormIDCode", SqlDbType.VarChar);
                param[54].Value = objCaseRecording.FormCode;

                param[55] = new SqlParameter("@CreatedByUName", SqlDbType.VarChar);
                param[55].Value = objCaseRecording.CreatedByUName;

                param[56] = new SqlParameter("@CaseTranDate", SqlDbType.DateTime);
                param[56].Value = objCaseRecording.CaseTranDate;

                if (!string.IsNullOrEmpty(objCaseRecording.CustLandLine))
                {
                    param[57] = new SqlParameter("@CustLandline", SqlDbType.VarChar);
                    param[57].Value = objCaseRecording.CustLandLine;
                }
                else
                {
                    param[57] = new SqlParameter("@CustLandline", SqlDbType.VarChar);
                    param[57].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CustMobile))
                {
                    param[58] = new SqlParameter("@CustMobile", SqlDbType.VarChar);
                    param[58].Value = objCaseRecording.CustMobile;
                }
                else
                {
                    param[58] = new SqlParameter("@CustMobile", SqlDbType.VarChar);
                    param[58].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CustAddress))
                {
                    param[59] = new SqlParameter("@CustAddress", SqlDbType.VarChar);
                    param[59].Value = objCaseRecording.CustAddress;
                }
                else
                {
                    param[59] = new SqlParameter("@CustAddress", SqlDbType.VarChar);
                    param[59].Value = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(objCaseRecording.CustTalukaCode))
                {
                    param[60] = new SqlParameter("@CustTalukCode", SqlDbType.VarChar);
                    param[60].Value = objCaseRecording.CustTalukaCode;
                }
                else
                {
                    param[60] = new SqlParameter("@CustTalukCode", SqlDbType.VarChar);
                    param[60].Value = DBNull.Value;

                }

                if (!string.IsNullOrEmpty(objCaseRecording.CustTalukaDesc))
                {
                    param[61] = new SqlParameter("@CustTalukDesc", SqlDbType.VarChar);
                    param[61].Value = objCaseRecording.CustTalukaDesc;
                }
                else
                {
                    param[61] = new SqlParameter("@CustTalukDesc", SqlDbType.VarChar);
                    param[61].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CustCityCode))
                {
                    param[62] = new SqlParameter("@CustCityCode", SqlDbType.VarChar);
                    param[62].Value = objCaseRecording.CustCityCode;
                }
                else
                {
                    param[62] = new SqlParameter("@CustCityCode", SqlDbType.VarChar);
                    param[62].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CustCityDesc))
                {
                    param[63] = new SqlParameter("@CustCityDesc", SqlDbType.VarChar);
                    param[63].Value = objCaseRecording.CustCityDesc;
                }
                else
                {
                    param[63] = new SqlParameter("@CustCityDesc", SqlDbType.VarChar);
                    param[63].Value = DBNull.Value;
                }


                param[64] = new SqlParameter("@CustBranchCode", SqlDbType.VarChar);
                param[64].Value = objCaseRecording.CustBranchCode;

                param[65] = new SqlParameter("@CustBranchDesc", SqlDbType.VarChar);
                param[65].Value = objCaseRecording.CustBranchDesc;

                param[66] = new SqlParameter("@CustRegionCode", SqlDbType.VarChar);
                param[66].Value = objCaseRecording.CustRegionCode;

                param[67] = new SqlParameter("@CustRegionDesc", SqlDbType.VarChar);
                param[67].Value = objCaseRecording.CustRegionDesc;

                param[68] = new SqlParameter("@CustStateCode", SqlDbType.VarChar);
                param[68].Value = objCaseRecording.CustStateCode;

                param[69] = new SqlParameter("@CustStateDesc", SqlDbType.VarChar);
                param[69].Value = objCaseRecording.CustStateDesc;

                param[70] = new SqlParameter("@CustZoneCode", SqlDbType.VarChar);
                param[70].Value = objCaseRecording.CustRegionCode;

                param[71] = new SqlParameter("@CustZoneDesc", SqlDbType.VarChar);
                param[71].Value = objCaseRecording.CustRegionDesc;

                param[72] = new SqlParameter("@MarketingExecutiveCode", SqlDbType.VarChar);
                param[72].Value = objCaseRecording.MarketingExecutiveCode;

                param[73] = new SqlParameter("@MarketingExecutiveDesc", SqlDbType.VarChar);
                param[73].Value = objCaseRecording.MarketingExecutiveDesc;

                param[74] = new SqlParameter("@ManufacturerCode", SqlDbType.VarChar);
                param[74].Value = objCaseRecording.ManufacturerCode;

                param[75] = new SqlParameter("@ManufacturerDesc", SqlDbType.VarChar);
                param[75].Value = objCaseRecording.ManufacturerDesc;

                param[76] = new SqlParameter("@SectorOfLoan", SqlDbType.VarChar);
                param[76].Value = objCaseRecording.SectorOfLoan;

                param[77] = new SqlParameter("@BranchIRR", SqlDbType.VarChar);
                param[77].Value = objCaseRecording.BranchIRR;

                param[78] = new SqlParameter("@CompanyIRR", SqlDbType.VarChar);
                param[78].Value = objCaseRecording.CompanyIRR;

                param[79] = new SqlParameter("@FirstLoanOutstandingAmt", SqlDbType.Float);
                param[79].Value = objCaseRecording.FirstLoanOutstandingAmt;

                param[80] = new SqlParameter("@MovingLoanOutstandingAmt", SqlDbType.Float);
                param[80].Value = objCaseRecording.MovingLoanOutstandingAmt;

                param[81] = new SqlParameter("@InstallmentsNo", SqlDbType.VarChar);
                param[81].Value = objCaseRecording.InstallmentsNo;

                param[82] = new SqlParameter("@FirstAging", SqlDbType.VarChar);
                param[82].Value = objCaseRecording.FirstAging;

                param[83] = new SqlParameter("@MovingAging", SqlDbType.VarChar);
                param[83].Value = objCaseRecording.MovingAging;

                param[84] = new SqlParameter("@FirstNPA", SqlDbType.VarChar);
                param[84].Value = objCaseRecording.FirstNPA;

                param[85] = new SqlParameter("@MovingNPA", SqlDbType.VarChar);
                if (objCaseRecording.MovingNPA != null)
                {
                    param[85].Value = objCaseRecording.MovingNPA;
                }
                else
                {
                    param[85].Value = DBNull.Value;
                }

                param[86] = new SqlParameter("@LoanInvoiceValue", SqlDbType.Float);
                param[86].Value = objCaseRecording.LoanInvoiceValue;

                param[87] = new SqlParameter("@LoanFinanceAmt", SqlDbType.Float);
                param[87].Value = objCaseRecording.LoanFinanceAmt;

                param[88] = new SqlParameter("@LoanFinanceCharge", SqlDbType.Float);
                param[88].Value = objCaseRecording.LoanFinanceCharge;

                param[89] = new SqlParameter("@ReFinanceIndecator", SqlDbType.Char);
                param[89].Value = objCaseRecording.ReFinanceIndecator;

                param[90] = new SqlParameter("@Asset_Sector_Code", SqlDbType.VarChar);
                param[90].Value = objCaseRecording.Asset_Sector_Code;

                param[91] = new SqlParameter("@Asset_Sector_Desc", SqlDbType.VarChar);
                param[91].Value = objCaseRecording.Asset_Sector_Desc;

                param[92] = new SqlParameter("@LoanTenure", SqlDbType.Float);
                param[92].Value = objCaseRecording.LoanTenure;

                param[93] = new SqlParameter("@AssetCode", SqlDbType.VarChar);
                param[93].Value = objCaseRecording.AssetCode;

                param[94] = new SqlParameter("@AssetDesc", SqlDbType.VarChar);
                param[94].Value = objCaseRecording.AssetDesc;

                if (!string.IsNullOrEmpty(objCaseRecording.DealerCode))
                {
                    param[95] = new SqlParameter("@DealerCode", SqlDbType.VarChar);
                    param[95].Value = objCaseRecording.DealerCode;
                }
                else
                {
                    param[95] = new SqlParameter("@DealerCode", SqlDbType.VarChar);
                    param[95].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.DealerName))
                {
                    param[96] = new SqlParameter("@DealerName", SqlDbType.VarChar);
                    param[96].Value = objCaseRecording.DealerName;
                }
                else
                {
                    param[96] = new SqlParameter("@DealerName", SqlDbType.VarChar);
                    param[96].Value = DBNull.Value;
                }


                param[97] = new SqlParameter("@CN_Code", SqlDbType.VarChar);
                if (!string.IsNullOrEmpty(objCaseRecording.CourtCode))
                {
                    param[97].Value = objCaseRecording.CourtCode;
                }
                else
                {
                    param[97].Value = DBNull.Value;
                }

                param[98] = new SqlParameter("@ContractDt", SqlDbType.DateTime);
                param[98].Value = objCaseRecording.ContractDt;

                param[99] = new SqlParameter("@CaseSysType", SqlDbType.VarChar);
                param[99].Value = objCaseRecording.CaseSysType;

                param[100] = new SqlParameter("@f_Abr", SqlDbType.VarChar);
                param[100].Value = objCaseRecording.ABR;

                param[101] = new SqlParameter("@f_Sequence", SqlDbType.BigInt);
                param[101].Value = objCaseRecording.SEQ;

                param[102] = new SqlParameter("@CreatedID", SqlDbType.VarChar);
                param[102].Value = objCaseRecording.CreatedID;

                param[103] = new SqlParameter("@CreatedType", SqlDbType.VarChar);
                param[103].Value = objCaseRecording.CreatedType;

                param[104] = new SqlParameter("@f_EntityID", SqlDbType.NVarChar);
                param[104].Value = objCaseRecording.CaseOwnerID;

                param[105] = new SqlParameter("@f_EntityType", SqlDbType.NVarChar);
                param[105].Value = objCaseRecording.CaseOwnerType;

                param[106] = new SqlParameter("@f_EntityName", SqlDbType.NVarChar);
                param[106].Value = objCaseRecording.CaseOwnerName;

                param[107] = new SqlParameter("@f_Lot_Hdr_UserCd", SqlDbType.NVarChar);
                param[107].Value = objCaseRecording.Lotcode;

                param[108] = new SqlParameter("@f_Batch_Hdr_UserCd", SqlDbType.NVarChar);
                param[108].Value = objCaseRecording.Batchcode;

                param[109] = new SqlParameter("@f_CaseType", SqlDbType.Char);
                param[109].Value = objCaseRecording.CaseType;

                param[110] = new SqlParameter("@f_ContractCanc", SqlDbType.Int);
                param[110].Value = objCaseRecording.ContractCanc;

                param[111] = new SqlParameter("@f_CustomerClusterId", SqlDbType.NVarChar);
                param[111].Value = objCaseRecording.CustomerClusterId;

                param[112] = new SqlParameter("@CaseTransactionID", SqlDbType.BigInt);
                param[112].Value = objCaseRecording.CaseTransactionID;
                param[112].Direction = ParameterDirection.Output;



                //param[111] = new SqlParameter("@f_RecallCode", SqlDbType.NVarChar);
                //param[111].Value = objCaseRecording.RecallCode;

                //param[112] = new SqlParameter("@f_RecallDate", SqlDbType.DateTime);
                //param[112].Value = objCaseRecording.RecallDate;

                //param[113] = new SqlParameter("@f_Lotdate", SqlDbType.DateTime);
                //param[113].Value = objCaseRecording.Lotdate;

                //param[114] = new SqlParameter("@f_BatchDate", SqlDbType.DateTime);
                //param[114].Value = objCaseRecording.BatchDate;

                //param[115] = new SqlParameter("@f_AllocationHdrCode", SqlDbType.NVarChar);
                //param[115].Value = objCaseRecording.AllocationHdrCode;

                //param[116] = new SqlParameter("@f_AllocationDtlCode", SqlDbType.NVarChar);
                //param[116].Value = objCaseRecording.AllocationDtlCode;

                //param[117] = new SqlParameter("@f_AllocationDate", SqlDbType.DateTime);
                //param[117].Value = objCaseRecording.AllocationDate;



                //param[119] = new SqlParameter("@f_Lot_HdrSeq", SqlDbType.NVarChar);
                //param[119].Value = objCaseRecording.LotSeqNo;

                //param[120] = new SqlParameter("@f_Batch_HdrSeq", SqlDbType.NVarChar);
                //param[120].Value = objCaseRecording.BatchSeq;

                //param[121] = new SqlParameter("@f_Alloc_HdrSeq", SqlDbType.NVarChar);
                //param[121].Value = objCaseRecording.AllocationHdrSeq;


                SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "usp_CaseTransaction_Insert_LA", param);

                Result = Convert.ToInt32(param[112].Value);

                #endregion

                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;

            }
        }

        public int InsertCaseAlligationg(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[12];
            // sqlparam[0] = new SqlParameter("@AllegationID", objCaseRecording.AllegationID);
            // sqlparam[1] = new SqlParameter("@AllegationCode", objCaseRecording.AllegationCode);
            sqlparam[0] = new SqlParameter("@f_Allegation_Seq", objCaseRecording.AllegationSeq);
            sqlparam[1] = new SqlParameter("@AllegationName", objCaseRecording.AllegationName);
            sqlparam[2] = new SqlParameter("@CreatedBy", objCaseRecording.CreatedBy);
            sqlparam[3] = new SqlParameter("@CreatedIP", objCaseRecording.CreatedIP);
            //sqlparam[5] = new SqlParameter("@CaseTransactionID", objCaseRecording.CaseTransactionID);
            sqlparam[4] = new SqlParameter("@f_SysCase_Seq", objCaseRecording.CaseTransactionSEQ);
            //sqlparam[7] = new SqlParameter("@SysCaseNo", objCaseRecording.CaseNo);
            sqlparam[5] = new SqlParameter("@FormIDCode", objCaseRecording.FormCode);
            sqlparam[6] = new SqlParameter("@SessionID", objCaseRecording.SessionID);
            sqlparam[7] = new SqlParameter("@CreatedByUName", objCaseRecording.CreatedByUName);
            sqlparam[8] = new SqlParameter("@CaseTranDate", objCaseRecording.CaseTranDate);
            sqlparam[9] = new SqlParameter("@CreatedID", objCaseRecording.CreatedID);
            sqlparam[10] = new SqlParameter("@CreatedType", objCaseRecording.CreatedType);
            sqlparam[11] = new SqlParameter("@AlgTranID", objCaseRecording.AllegationID);
            sqlparam[11].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "CaseTransaction_InsertAllegation", sqlparam);
            result = Convert.ToInt32(sqlparam[11].Value);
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

        public int InsertCaseSubAlligationg(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[13];
            sqlparam[0] = new SqlParameter("@f_Allegation_Seq", objCaseRecording.Allegation_Dtl);
            sqlparam[1] = new SqlParameter("@SubAllegationName", objCaseRecording.SubAllegationName);
            sqlparam[2] = new SqlParameter("@CreatedBy", objCaseRecording.CreatedBy);
            sqlparam[3] = new SqlParameter("@CreatedIP", objCaseRecording.CreatedIP);
            sqlparam[4] = new SqlParameter("@f_SysCase_Seq", objCaseRecording.CaseTransactionSEQ);
            sqlparam[5] = new SqlParameter("@FormIDCode", objCaseRecording.FormCode);
            sqlparam[6] = new SqlParameter("@SessionID", objCaseRecording.SessionID);
            sqlparam[7] = new SqlParameter("@CreatedByUName", objCaseRecording.CreatedByUName);
            sqlparam[8] = new SqlParameter("@CaseTranDate", objCaseRecording.CaseTranDate);
            sqlparam[9] = new SqlParameter("@CreatedID", objCaseRecording.CreatedID);
            sqlparam[10] = new SqlParameter("@CreatedType", objCaseRecording.CreatedType);
            sqlparam[11] = new SqlParameter("@SubAllegation_Seq", objCaseRecording.SubAllegationSeq);
            sqlparam[12] = new SqlParameter("@AlgTranID", objCaseRecording.AllegationID);
            sqlparam[12].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Usp_CaseTransaction_InsertSubAllegation", sqlparam);
            result = Convert.ToInt32(sqlparam[12].Value);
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

        public int InsertCaseAmtTransfer(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {

            int result;
            SqlParameter[] sqlparam = new SqlParameter[20];
            sqlparam[0] = new SqlParameter("@CaseTransactionID", DBNull.Value);
            sqlparam[1] = new SqlParameter("@f_CaseTransaction_Seq", objCaseRecording.CaseTransactionSEQ);
            sqlparam[2] = new SqlParameter("@CaseTranType", objCaseRecording.CaseTranType);
            sqlparam[3] = new SqlParameter("@SysCaseNo", DBNull.Value);
            sqlparam[4] = new SqlParameter("@CourtCaseNo", objCaseRecording.CourtCaseNo);
            sqlparam[5] = new SqlParameter("@ContractNo", objCaseRecording.ContractNo);
            sqlparam[6] = new SqlParameter("@FromCode", objCaseRecording.OutStandingAmount);
            if (string.IsNullOrEmpty(objCaseRecording.ToOutStandingAmount))
            {
                sqlparam[7] = new SqlParameter("@ToCode", DBNull.Value);
            }
            else
            {
                sqlparam[7] = new SqlParameter("@ToCode", objCaseRecording.ToOutStandingAmount);
            }
            sqlparam[8] = new SqlParameter("@FromName", DBNull.Value);
            sqlparam[9] = new SqlParameter("@ToName", DBNull.Value);
            sqlparam[10] = new SqlParameter("@ToDate", objCaseRecording.ToDate);
            sqlparam[11] = new SqlParameter("@FromDate", objCaseRecording.FromDate);
            sqlparam[12] = new SqlParameter("@CreatedBy", objCaseRecording.CreatedBy);
            sqlparam[13] = new SqlParameter("@CreatedByUName", objCaseRecording.CreatedByUName);
            sqlparam[14] = new SqlParameter("@CreatedIP", objCaseRecording.CreatedIP);
            sqlparam[15] = new SqlParameter("@FormIDCode", objCaseRecording.FormCode);
            sqlparam[16] = new SqlParameter("@SessionID", objCaseRecording.SessionID);
            sqlparam[17] = new SqlParameter("@CreatedID", objCaseRecording.CreatedID);
            sqlparam[18] = new SqlParameter("@CreatedType", objCaseRecording.CreatedType);
            sqlparam[19] = new SqlParameter("@CaseTranTransferID", objCaseRecording.CaseTranTransferID);
            sqlparam[19].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "CaseTransactionTransfer_Insert", sqlparam);
            result = Convert.ToInt32(sqlparam[19].Value);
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

        public int InsertCaseTranTransfer(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] sqlparam = new SqlParameter[20];
            sqlparam[0] = new SqlParameter("@CaseTransactionID", DBNull.Value);
            sqlparam[1] = new SqlParameter("@f_CaseTransaction_Seq", objCaseRecording.CaseTransactionSEQ);
            sqlparam[2] = new SqlParameter("@CaseTranType", objCaseRecording.CaseTranType);
            sqlparam[3] = new SqlParameter("@SysCaseNo", DBNull.Value);
            sqlparam[4] = new SqlParameter("@CourtCaseNo", objCaseRecording.CourtCaseNo);
            sqlparam[5] = new SqlParameter("@ContractNo", objCaseRecording.ContractNo);
            sqlparam[6] = new SqlParameter("@FromCode", objCaseRecording.JurisdictionFromCode);
            sqlparam[7] = new SqlParameter("@ToCode", DBNull.Value);
            sqlparam[8] = new SqlParameter("@FromName", objCaseRecording.JurisdictionFromName);
            sqlparam[9] = new SqlParameter("@ToName", objCaseRecording.JurisdictionToName);
            sqlparam[10] = new SqlParameter("@ToDate", objCaseRecording.ToDate);
            sqlparam[11] = new SqlParameter("@FromDate", objCaseRecording.FromDate);
            sqlparam[12] = new SqlParameter("@CreatedBy", objCaseRecording.CreatedBy);
            sqlparam[13] = new SqlParameter("@CreatedByUName", objCaseRecording.CreatedByUName);
            sqlparam[14] = new SqlParameter("@CreatedIP", objCaseRecording.CreatedIP);
            sqlparam[15] = new SqlParameter("@FormIDCode", objCaseRecording.FormCode);
            sqlparam[16] = new SqlParameter("@SessionID", objCaseRecording.SessionID);
            sqlparam[17] = new SqlParameter("@CreatedID", objCaseRecording.CreatedID);
            sqlparam[18] = new SqlParameter("@CreatedType", objCaseRecording.CreatedType);
            sqlparam[19] = new SqlParameter("@CaseTranTransferID", objCaseRecording.CaseTranTransferID);
            sqlparam[19].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "CaseTransactionTransfer_Insert", sqlparam);
            result = Convert.ToInt32(sqlparam[19].Value);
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

        public int UpdateCaseRecording_LA(CaseRecordings objCaseRecording, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_Trans, DataTable dt_Amt, ref string Err)
        {
            int Result = 0;
            int SubResult = 0;
            string strCaseNo = string.Empty;
            SqlConnection conn = new SqlConnection(strConn);
            SqlTransaction sqltrn = null;
            try
            {
                conn.Open();
                sqltrn = conn.BeginTransaction();

                Result = UpdateCaseTransaction(objCaseRecording, sqltrn, ref Err);
                if (Result > 0)
                {
                    //Result = DeleteAllAlligationDetail(objCaseRecording, sqltrn, ref Err);
                    //if (Result >= 0)
                    //{
                    if (dt_Allegation != null)
                    {
                        objCaseRecording.CreatedBy = objCaseRecording.UpdatedBy;
                        objCaseRecording.CreatedByUName = objCaseRecording.UpdatedByUName;
                        objCaseRecording.CreatedIP = objCaseRecording.UpdatedIP;
                        objCaseRecording.CreatedID = objCaseRecording.UpdatedID;
                        objCaseRecording.CreatedType = objCaseRecording.UpdatedType;
                        for (int i = 0; i < dt_Allegation.Rows.Count; i++)
                        {
                            // objCaseRecording.AllegationID = Convert.ToInt32(dt_Allegation.Rows[i]["ID"]);
                            // objCaseRecording.AllegationCode = Convert.ToString(dt_Allegation.Rows[i]["CODE"]);
                            objCaseRecording.AllegationSeq = Convert.ToString(dt_Allegation.Rows[i]["SEQ"]);
                            objCaseRecording.AllegationName = Convert.ToString(dt_Allegation.Rows[i]["NAME"]);

                            Result = InsertCaseAlligationg(objCaseRecording, sqltrn, ref Err);
                        }

                        if (Result > 0)
                        {
                            if (dt_SubAllegation != null)
                            {
                                objCaseRecording.CreatedBy = objCaseRecording.UpdatedBy;
                                objCaseRecording.CreatedByUName = objCaseRecording.UpdatedByUName;
                                objCaseRecording.CreatedIP = objCaseRecording.UpdatedIP;
                                objCaseRecording.CreatedID = objCaseRecording.UpdatedID;
                                objCaseRecording.CreatedType = objCaseRecording.UpdatedType;
                                for (int i = 0; i < dt_SubAllegation.Rows.Count; i++)
                                {
                                    objCaseRecording.Allegation_Dtl = Convert.ToString(dt_SubAllegation.Rows[i]["DTLSEQ"]);
                                    objCaseRecording.SubAllegationSeq = Convert.ToString(dt_SubAllegation.Rows[i]["SEQ"]);
                                    objCaseRecording.SubAllegationName = Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]);

                                    SubResult = InsertCaseSubAlligationg(objCaseRecording, sqltrn, ref Err);
                                }
                            }
                            if (SubResult > 0)
                            {
                                DataTable dt = new DataTable();
                                if (dt_Trans != null)
                                {
                                    for (int i = 0; i < dt_Trans.Rows.Count; i++)
                                    {
                                        objCaseRecording.JurisdictionToCode = Convert.ToString(dt_Trans.Rows[i]["CODE"]);
                                        objCaseRecording.JurisdictionToName = Convert.ToString(dt_Trans.Rows[i]["NAME"]);
                                        objCaseRecording.FromDate = Convert.ToDateTime(dt_Trans.Rows[i]["DATE"]);
                                        objCaseRecording.CaseTranType = Convert.ToString(dt_Trans.Rows[i]["TYPE"]);
                                        dt = GetCaseTransferByID(objCaseRecording, sqltrn, ref Err);
                                        if (dt.Rows.Count != 0)
                                        {
                                            if (dt.Rows[0]["Tag"].ToString() == "F")
                                            {
                                                objCaseRecording.JurisdictionFromCode = dt.Rows[0]["FromRefCode"].ToString();
                                                objCaseRecording.JurisdictionFromName = dt.Rows[0]["FromName"].ToString();
                                                objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["FromDate"].ToString());
                                            }
                                            else
                                            {
                                                objCaseRecording.JurisdictionFromCode = dt.Rows[0]["ToCode"].ToString();
                                                objCaseRecording.JurisdictionFromName = dt.Rows[0]["ToName"].ToString();
                                                objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["ToDate"].ToString());
                                            }
                                            if ((objCaseRecording.JurisdictionFromCode != null) && (objCaseRecording.JurisdictionFromCode != ""))
                                            {
                                                if (objCaseRecording.JurisdictionFromCode != objCaseRecording.JurisdictionToCode)
                                                {
                                                    Result = InsertCaseTranTransfer(objCaseRecording, sqltrn, ref Err);
                                                }
                                                else
                                                {
                                                    Result = 1;
                                                }
                                            }
                                            else
                                            {
                                                Result = 1;
                                            }
                                        }
                                        else
                                        {
                                            Result = 1;
                                        }
                                    }
                                    if (Result > 0)
                                    {
                                        if (dt_Amt != null)
                                        {
                                            for (int i = 0; i < dt_Amt.Rows.Count; i++)
                                            {
                                                objCaseRecording.ToOutStandingAmount = Convert.ToString(dt_Amt.Rows[i]["AMT"]);
                                                objCaseRecording.CaseTranType = Convert.ToString(dt_Amt.Rows[i]["TYPE"]);
                                                objCaseRecording.FromDate = Convert.ToDateTime(dt_Amt.Rows[0]["DATE"].ToString());
                                                dt = GetCaseTransferByID(objCaseRecording, sqltrn, ref Err);

                                                if (dt.Rows.Count > 0)
                                                {
                                                    objCaseRecording.OutStandingAmount = dt.Rows[0]["ToRefCode"].ToString();
                                                    //objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["FromDate"].ToString());
                                                    if (objCaseRecording.OutStandingAmount != objCaseRecording.ToOutStandingAmount)
                                                    {
                                                        Result = InsertCaseAmtTransfer(objCaseRecording, sqltrn, ref Err);
                                                    }
                                                    if (Result > 0)
                                                    {
                                                        Result = 1;
                                                    }
                                                    else
                                                    {
                                                        Result = 1;
                                                    }
                                                }
                                            }
                                            if (Result > 0)
                                            {
                                                sqltrn.Commit();
                                            }
                                            else
                                            {
                                                sqltrn.Rollback();
                                            }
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
                                }
                            }
                            else
                            {
                                sqltrn.Rollback();
                            }
                        }
                        else
                        {
                            sqltrn.Rollback();
                        }
                    }
                    else
                    {
                        sqltrn.Rollback();
                    }
                    //}
                    //else
                    //{
                    //    sqltrn.Rollback();
                    //}
                }
                else
                {
                    sqltrn.Rollback();
                }


                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }

        public int UpdateCaseTransaction(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int Result = 0;

            try
            {

                SqlParameter[] param = new SqlParameter[68];

                param[0] = new SqlParameter("@f_CaseTransaction_Seq", SqlDbType.VarChar);
                param[0].Value = objCaseRecording.CaseTransactionSEQ;

                if (objCaseRecording.FiledByID == 0)
                {
                    param[1] = new SqlParameter("@FiledByID", SqlDbType.Int);
                    param[1].Value = DBNull.Value;
                }
                else
                {
                    param[1] = new SqlParameter("@FiledByID", SqlDbType.Int);
                    param[1].Value = objCaseRecording.FiledByID;
                }

                param[2] = new SqlParameter("@FBy_Code", SqlDbType.Char);
                param[2].Value = objCaseRecording.FBy_Code;

                param[3] = new SqlParameter("@FiledByName", SqlDbType.VarChar);
                param[3].Value = objCaseRecording.FiledByName;

                if (objCaseRecording.CompanyID == 0)
                {
                    param[4] = new SqlParameter("@CompanyID", SqlDbType.Int);
                    param[4].Value = DBNull.Value;
                }
                else
                {
                    param[4] = new SqlParameter("@CompanyID", SqlDbType.Int);
                    param[4].Value = objCaseRecording.CompanyID;
                }
                param[5] = new SqlParameter("@C_Code", SqlDbType.VarChar);
                param[5].Value = objCaseRecording.CompanyCode;

                param[6] = new SqlParameter("@CompanyName", SqlDbType.VarChar);
                param[6].Value = objCaseRecording.CompanyName;

                param[7] = new SqlParameter("@ContractNo", SqlDbType.VarChar);
                param[7].Value = objCaseRecording.ContractNo;

                param[8] = new SqlParameter("@CustName", SqlDbType.VarChar);
                param[8].Value = objCaseRecording.CustName;

                param[9] = new SqlParameter("@EntityType", SqlDbType.VarChar);
                param[9].Value = objCaseRecording.EntityType;

                if (!string.IsNullOrEmpty(objCaseRecording.GurantorName))
                {
                    param[10] = new SqlParameter("@GurantorName", SqlDbType.VarChar);
                    param[10].Value = objCaseRecording.GurantorName;
                }
                else
                {
                    param[10] = new SqlParameter("@GurantorName", SqlDbType.VarChar);
                    param[10].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.CoApplicantName))
                {
                    param[11] = new SqlParameter("@CoApplicantName", SqlDbType.VarChar);
                    param[11].Value = objCaseRecording.CoApplicantName;
                }
                else
                {
                    param[11] = new SqlParameter("@CoApplicantName", SqlDbType.VarChar);
                    param[11].Value = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(objCaseRecording.ContractBranch))
                {
                    param[12] = new SqlParameter("@ContractBranch", SqlDbType.VarChar);
                    param[12].Value = objCaseRecording.ContractBranch;
                }
                else
                {
                    param[12] = new SqlParameter("@ContractBranch", SqlDbType.VarChar);
                    param[12].Value = DBNull.Value;
                }

                param[13] = new SqlParameter("@ContractStatus", SqlDbType.VarChar);
                param[13].Value = objCaseRecording.ContractStatus;

                param[14] = new SqlParameter("@Aging", SqlDbType.VarChar);
                param[14].Value = objCaseRecording.Aging;

                param[15] = new SqlParameter("@NatureOfContract", SqlDbType.VarChar);
                param[15].Value = objCaseRecording.NatureOfContract;

                param[16] = new SqlParameter("@NPAIndicator", SqlDbType.VarChar);
                param[16].Value = objCaseRecording.NPAIndicator;

                param[17] = new SqlParameter("@LegalAmount", SqlDbType.Float);
                param[17].Value = objCaseRecording.LegalAmount;

                param[18] = new SqlParameter("@CollectnAmtPreNotice", SqlDbType.VarChar);
                param[18].Value = objCaseRecording.CollectAmtPreNotice;

                param[19] = new SqlParameter("@CollectnAmtPostNotice", SqlDbType.VarChar);
                param[19].Value = objCaseRecording.CollectAmtPostNotice;

                if (objCaseRecording.ProceedingID == 0)
                {
                    param[20] = new SqlParameter("@ProceedingID", SqlDbType.Int);
                    param[20].Value = DBNull.Value;
                }
                else
                {
                    param[20] = new SqlParameter("@ProceedingID", SqlDbType.Int);
                    param[20].Value = objCaseRecording.ProceedingID;
                }

                param[21] = new SqlParameter("@f_NatureProceeding_Seq", SqlDbType.VarChar);
                param[21].Value = objCaseRecording.ProceedingSEQCode;

                if (!string.IsNullOrEmpty(objCaseRecording.ProceedingCode))
                {
                    param[22] = new SqlParameter("@ProceedingCode", SqlDbType.VarChar);
                    param[22].Value = objCaseRecording.ProceedingCode;
                }
                else
                {
                    param[22] = new SqlParameter("@ProceedingCode", SqlDbType.VarChar);
                    param[22].Value = DBNull.Value;
                }

                param[23] = new SqlParameter("@ProceedingName", SqlDbType.VarChar);
                param[23].Value = objCaseRecording.ProceedingName;

                if (objCaseRecording.CaseDescriptionID == 0)
                {
                    param[24] = new SqlParameter("@CaseDescriptID", SqlDbType.Int);
                    param[24].Value = DBNull.Value;
                }
                else
                {
                    param[24] = new SqlParameter("@CaseDescriptID", SqlDbType.Int);
                    param[24].Value = objCaseRecording.CaseDescriptionID;
                }

                param[25] = new SqlParameter("@f_CaseDescription_Seq", SqlDbType.VarChar);
                param[25].Value = objCaseRecording.CaseDescriptionSEQCODE;

                if (!string.IsNullOrEmpty(objCaseRecording.CaseDescriptionCode))
                {
                    param[26] = new SqlParameter("@CaseDescriptCode", SqlDbType.VarChar);
                    param[26].Value = objCaseRecording.CaseDescriptionCode;
                }
                else
                {
                    param[26] = new SqlParameter("@CaseDescriptCode", SqlDbType.VarChar);
                    param[26].Value = DBNull.Value;
                }

                param[27] = new SqlParameter("@CaseDescriptName", SqlDbType.VarChar);
                param[27].Value = objCaseRecording.CaseDescriptionName;

                param[28] = new SqlParameter("@DateFiling", SqlDbType.DateTime);
                param[28].Value = objCaseRecording.DateFiling;

                if (objCaseRecording.AdvocateID == 0)
                {
                    param[29] = new SqlParameter("@AdvocateID", SqlDbType.Int);
                    param[29].Value = DBNull.Value;
                }
                else
                {
                    param[29] = new SqlParameter("@AdvocateID", SqlDbType.Int);
                    param[29].Value = objCaseRecording.AdvocateID;
                }

                param[30] = new SqlParameter("@f_Advocate_Seq", SqlDbType.VarChar);
                param[30].Value = objCaseRecording.AdvocateSEQCode;

                if (!string.IsNullOrEmpty(objCaseRecording.AdvocateCode))
                {
                    param[31] = new SqlParameter("@AdvocateCode", SqlDbType.VarChar);
                    param[31].Value = objCaseRecording.AdvocateCode;
                }
                else
                {
                    param[31] = new SqlParameter("@AdvocateCode", SqlDbType.VarChar);
                    param[31].Value = DBNull.Value;
                }

                param[32] = new SqlParameter("@AdvocateName", SqlDbType.VarChar);
                param[32].Value = objCaseRecording.AdvocateName;

                param[33] = new SqlParameter("@CaseNo", SqlDbType.VarChar);
                param[33].Value = objCaseRecording.CaseNo;

                param[34] = new SqlParameter("@CourtNumber", SqlDbType.VarChar);
                param[34].Value = objCaseRecording.CourtCaseNo;

                if (string.IsNullOrEmpty(objCaseRecording.JurisdictionID))
                {
                    param[35] = new SqlParameter("@JurisdictionID", SqlDbType.VarChar);
                    param[35].Value = DBNull.Value;
                }
                else
                {
                    param[35] = new SqlParameter("@JurisdictionID", SqlDbType.VarChar);
                    param[35].Value = objCaseRecording.JurisdictionID;
                }

                param[36] = new SqlParameter("@JurisdictionCode", SqlDbType.VarChar);
                param[36].Value = objCaseRecording.JurisdicationCode;

                param[37] = new SqlParameter("@JurisdictionName", SqlDbType.VarChar);
                param[37].Value = objCaseRecording.JurisdicationName;

                if (objCaseRecording.CaseStageID == 0)
                {
                    param[38] = new SqlParameter("@CaseStageID", SqlDbType.Int);
                    param[38].Value = DBNull.Value;
                }
                else
                {
                    param[38] = new SqlParameter("@CaseStageID", SqlDbType.Int);
                    param[38].Value = objCaseRecording.CaseStageID;
                }

                param[39] = new SqlParameter("@f_CurrentCaseStage_Seq", SqlDbType.VarChar);
                param[39].Value = objCaseRecording.CaseStageSEQCode;

                if (!string.IsNullOrEmpty(objCaseRecording.CaseStageCode))
                {
                    param[40] = new SqlParameter("@CaseStageCode", SqlDbType.VarChar);
                    param[40].Value = objCaseRecording.CaseStageCode;
                }
                else
                {
                    param[40] = new SqlParameter("@CaseStageCode", SqlDbType.VarChar);
                    param[40].Value = DBNull.Value;
                }
                param[41] = new SqlParameter("@CaseStageName", SqlDbType.VarChar);
                param[41].Value = objCaseRecording.CaseStageName;

                if (objCaseRecording.CourtID == 0)
                {
                    param[42] = new SqlParameter("@CourtID", SqlDbType.Int);
                    param[42].Value = DBNull.Value;
                }
                else
                {
                    param[42] = new SqlParameter("@CourtID", SqlDbType.Int);
                    param[42].Value = objCaseRecording.CourtID;
                }

                if (objCaseRecording.CourtTypeID == 0)
                {
                    param[43] = new SqlParameter("@CourtTypeID", SqlDbType.Int);
                    param[43].Value = DBNull.Value;
                }
                else
                {
                    param[43] = new SqlParameter("@CourtTypeID", SqlDbType.Int);
                    param[43].Value = objCaseRecording.CourtTypeID;
                }

                param[44] = new SqlParameter("@f_CourtType_Seq", SqlDbType.VarChar);
                param[44].Value = objCaseRecording.CourtTypeSEQCode;

                if (!string.IsNullOrEmpty(objCaseRecording.CourtTypeCode))
                {
                    param[45] = new SqlParameter("@CT_Code", SqlDbType.VarChar);
                    param[45].Value = objCaseRecording.CourtTypeCode;
                }
                else
                {
                    param[45] = new SqlParameter("@CT_Code", SqlDbType.VarChar);
                    param[45].Value = DBNull.Value;

                }

                param[46] = new SqlParameter("@CourtTypeName", SqlDbType.VarChar);
                param[46].Value = objCaseRecording.CourtTypeName;

                param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                param[47].Value = objCaseRecording.CourtSEQCode;

                param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                param[48].Value = objCaseRecording.CourtName;

                if (!string.IsNullOrEmpty(objCaseRecording.Location))
                {
                    param[49] = new SqlParameter("@Location", SqlDbType.VarChar);
                    param[49].Value = objCaseRecording.Location;
                }
                else
                {
                    param[49] = new SqlParameter("@Location", SqlDbType.VarChar);
                    param[49].Value = DBNull.Value;
                }


                param[50] = new SqlParameter("@Address", SqlDbType.VarChar);
                param[50].Value = objCaseRecording.Address;

                param[51] = new SqlParameter("@UpdatedBy", SqlDbType.VarChar);
                param[51].Value = objCaseRecording.UpdatedBy;

                param[52] = new SqlParameter("@UpdatedIP", SqlDbType.VarChar);
                param[52].Value = objCaseRecording.UpdatedIP;

                param[53] = new SqlParameter("@SessionID", SqlDbType.Int);
                param[53].Value = objCaseRecording.SessionID;

                param[54] = new SqlParameter("@FormIDCode", SqlDbType.VarChar);
                param[54].Value = objCaseRecording.FormCode;

                param[55] = new SqlParameter("@UpdatedByUName", SqlDbType.VarChar);
                param[55].Value = objCaseRecording.UpdatedByUName;

                param[56] = new SqlParameter("@CaseTranDate", SqlDbType.DateTime);
                param[56].Value = objCaseRecording.CaseTranDate;

                if (!string.IsNullOrEmpty(objCaseRecording.CourtCode))
                {
                    param[57] = new SqlParameter("@CN_Code", SqlDbType.VarChar);
                    param[57].Value = objCaseRecording.CourtCode;
                }
                else
                {
                    param[57] = new SqlParameter("@CN_Code", SqlDbType.VarChar);
                    param[57].Value = DBNull.Value;
                }

                param[58] = new SqlParameter("@CaseSysType", SqlDbType.VarChar);
                param[58].Value = objCaseRecording.CaseSysType;

                param[59] = new SqlParameter("@FirstLoanOutstandingAmt", SqlDbType.VarChar);
                param[59].Value = objCaseRecording.FirstLoanOutstandingAmt;

                param[60] = new SqlParameter("@CaseTransactionID", SqlDbType.BigInt);
                param[60].Value = objCaseRecording.CaseTransactionID;

                param[61] = new SqlParameter("@UpdatedID", SqlDbType.VarChar);
                param[61].Value = objCaseRecording.UpdatedID;

                param[62] = new SqlParameter("@UpdatedType", SqlDbType.VarChar);
                param[62].Value = objCaseRecording.UpdatedType;

                param[63] = new SqlParameter("@f_EntityID", SqlDbType.NVarChar);
                param[63].Value = objCaseRecording.CaseOwnerID;

                param[64] = new SqlParameter("@f_EntityType", SqlDbType.NVarChar);
                param[64].Value = objCaseRecording.CaseOwnerType;

                param[65] = new SqlParameter("@f_EntityName", SqlDbType.NVarChar);
                param[65].Value = objCaseRecording.CaseOwnerName;

                param[66] = new SqlParameter("@f_ContractCanc", SqlDbType.Int);
                param[66].Value = objCaseRecording.ContractCanc;

                if (!string.IsNullOrEmpty(objCaseRecording.ContractCancduid))
                {
                    param[67] = new SqlParameter("@f_ContractCancduid", SqlDbType.NVarChar);
                    param[67].Value = objCaseRecording.ContractCancduid;
                }
                else
                {
                    param[67] = new SqlParameter("@f_ContractCancduid", SqlDbType.NVarChar);
                    param[67].Value = DBNull.Value;
                }

                Result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "usp_LGL_CaseTransaction_Update_LA", param);


                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
            finally
            {
            }
        }

        public DataTable GetCaseTransferByID(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[2];
            sqlparam[0] = new SqlParameter("@SysCAseNO", objCaseRecording.CaseNo);
            sqlparam[1] = new SqlParameter("@CaseTranType", objCaseRecording.CaseTranType);
            dSet = SqlHelper.ExecuteDataset(sqltrn, CommandType.StoredProcedure, "CaseTransactionTransfer_Select", sqlparam);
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

        public int DeleteAllAlligationDetail(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@SysCaseNo", objCaseRecording.CaseNo);
            param[0] = new SqlParameter("@SysCaseNo", objCaseRecording.CaseTransactionSEQ);
            //CaseTransactionSEQ
            result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "CaseTran_DeleteAllAllegation", param);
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
            finally
            {

            }

        }

        public DataTable CheckContractToEdit_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CONTRACTNO", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_CheckContractToEdit_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public DataTable GetCaseDetailsByContractNo(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@strContractNo", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetRecallContractInfo", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckContractExists_CST_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CONTRACTNO", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_CheckContractExists_CST_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetClaimAmount_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CONTRACTNO", objCaseRecording.ContractNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetClaimAmount_LA", param);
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
