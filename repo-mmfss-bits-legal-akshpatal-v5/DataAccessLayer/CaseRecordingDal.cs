using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using BusinessObject;
using System.Threading;

namespace DataAccessLayer
{
    public class CaseRecordingDal
    {
        string strConn;
        string MFEKACONN;
        public CaseRecordingDal()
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

        public DataTable GetCaseFiledDetails(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Filled_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCompanyDetails(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Company_mst_Select");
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
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@strContractNo", objCaseRecording.ContractNo);
                param[1] = new SqlParameter("@IsRefContractNo", "0");
                param[1].Direction = ParameterDirection.Output;
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetContractInfo_V4", param);
                objCaseRecording.IsRefContractNo = param[1].Value.ToString();
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseParties(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Company_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseSubTypes(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Case_Subtype_mst_Select_v4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetNatureProceeding(ref string Err)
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

        public DataTable GetCaseDescriptionByNPCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCaseRecording.NatureProceedingSEQCode);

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

        public DataTable GetCaseStagedByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NP_Code", objCaseRecording.NatureProceedingSEQCode);
                param[1] = new SqlParameter("@CD_Code", objCaseRecording.CaseDescriptionSEQCODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseStages_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllegationByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NP_Code", objCaseRecording.NatureProceedingSEQCode);
                param[1] = new SqlParameter("@CD_Code", objCaseRecording.CaseDescriptionSEQCODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Allegation_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetSubAllegation(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AllegationSeq", objCaseRecording.AllegationSeq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Sub_Allegation", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJurisdictionByUser(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@username", objCaseRecording.EntityID);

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

        public DataTable GetAdvocateByJurisdiction(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@JurisdictionID", objCaseRecording.JurisdicationCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_Advocate_mst_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtType(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objCaseRecording.NatureProceedingSEQCode);
                param[1] = new SqlParameter("@CaseDescription_Seq", objCaseRecording.CaseDescriptionSEQCODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_mst_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtName(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ct_Code", objCaseRecording.CourtTypeSEQCode);
                param[1] = new SqlParameter("@JurisdictionID", objCaseRecording.JurisdicationCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_GetCourtNameforTransaction", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDayValidity(CaseRecordings objCaseRecording, ref string Err)
        {
            DataSet dSet = new DataSet();
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.Text, "Select dbo.fn_GetDayValidity('" + objCaseRecording.DateFiling + "'," + objCaseRecording.ID + ")");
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

        public DataTable GetSelectedAllegationByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@f_SysCase_Seq", objCaseRecording.CaseTransactionSEQ);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseAllegation_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllegationByContractNo(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ContarctNo", objCaseRecording.ContractNo);
                param[1] = new SqlParameter("@sysCaseNo", objCaseRecording.CaseNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Allegation", param);//Created By : Shailesh Shinde.
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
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
            string XmlCaseSubTypes = "";
            string XmlCaseParties = "";
            string XmlCaseAgainst = "";
            string XmlAllegations = "";
            string XmlSubAllegations = "";
            string XmlDtTran = "";
            string XmlAmount = "";

            SqlConnection conn = new SqlConnection(strConn);
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            try
            {
                // Connection Open
                conn.Open();

                //Transaction Begin
                XmlCaseSubTypes += "<root>";
                foreach (CaseSubType objtype in objCaseRecording.CaseSubType)
                {
                    //objtype.CaseSuTypeID = InsertCaseSubTypes(objCaseRecording, objtype, sqltrn, ref Err).ToString();
                    var count = 1;
                    XmlCaseSubTypes += "<CaseSubTypes>";
                    XmlCaseSubTypes += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    XmlCaseSubTypes += "<F_CaseSubTypeCode>" + objtype.Code + "</F_CaseSubTypeCode>";
                    XmlCaseSubTypes += "<F_CaseSubTypeName>" + objtype.Name + "</F_CaseSubTypeName>";
                    XmlCaseSubTypes += "</CaseSubTypes>";
                    count++;
                }
                XmlCaseSubTypes += "</root>";
                objCaseRecording.XmlCaseSubTypes = XmlCaseSubTypes;
                //Case Parties
                XmlCaseParties += "<root>";
                foreach (CaseParties objCaseParties in objCaseRecording.CaseParties)
                { //objCaseParties.CasePartiesID = InsertCaseParties(objCaseRecording, objCaseParties, sqltrn, ref Err).ToString();
                    var count = 1;
                    XmlCaseParties += "<CaseParties>";
                    XmlCaseParties += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    XmlCaseParties += "<F_CasePartiesCode>" + objCaseParties.Code + "</F_CasePartiesCode>";
                    XmlCaseParties += "<F_CasePartiesName>" + objCaseParties.Name + "</F_CasePartiesName>";
                    XmlCaseParties += "</CaseParties>";
                    count++;
                }
                XmlCaseParties += "</root>";
                objCaseRecording.XmlCaseParties = XmlCaseParties;

                XmlCaseAgainst += "<root>";
                foreach (CaseAgainst objCaseAgainst in objCaseRecording.CaseAgainstLst)
                {
                    var count = 1;
                    XmlCaseAgainst += "<CaseAgainst>";
                    XmlCaseAgainst += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                    XmlCaseAgainst += "<F_CaseAgainstCode>" + objCaseAgainst.Code + "</F_CaseAgainstCode>";
                    XmlCaseAgainst += "<F_CaseAgainstName>" + objCaseAgainst.Name + "</F_CaseAgainstName>";
                    XmlCaseAgainst += "</CaseAgainst>";
                    count++;
                }
                XmlCaseAgainst += "</root>";
                objCaseRecording.XmlCaseAgainst = XmlCaseAgainst;

                #region Commented.
                #endregion

                //InsertDocumentUpload(objCaseRecording, sqltrn, ref Err);
                if (dt_Allegation != null)
                {
                    if (dt_Allegation != null && dt_Allegation.Rows.Count == 0)
                    {
                        intRes_Alleg = 1;
                    }
                    XmlAllegations += "<root>";
                    //save multiple alligation for one transaction.
                    for (int i = 0; i < dt_Allegation.Rows.Count; i++)
                    {
                        var count = 1;
                        XmlAllegations += "<Allegation>";
                        XmlAllegations += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                        //XmlAllegations += "<F_AllegationCode>" + Convert.ToString(dt_Allegation.Rows[i]["SEQ"]) + "</F_AllegationCode>";
                        XmlAllegations += "<F_AllegationName>" + Convert.ToString(dt_Allegation.Rows[i]["NAME"]) + "</F_AllegationName>";
                        XmlAllegations += "<F_AllegationSeq>" + Convert.ToString(dt_Allegation.Rows[i]["SEQ"]) + "</F_AllegationSeq>";
                        XmlAllegations += "</Allegation>";
                        count++;
                    }
                    XmlAllegations += "</root>";
                    //intRes_Alleg = InsertCaseAlligationg(objCaseRecording, sqltrn, ref Err);

                    if (dt_SubAllegation != null)
                    {

                        if (dt_SubAllegation != null && dt_SubAllegation.Rows.Count == 0)
                        {
                            intRes_SubAlleg = 1;
                        }
                        XmlSubAllegations += "<root>";
                        //save multiple Sub Alligation for one transaction.
                        for (int i = 0; i < dt_SubAllegation.Rows.Count; i++)
                        {
                            var count = 1;
                            XmlSubAllegations += "<SubAllegation>";
                            XmlSubAllegations += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                            XmlSubAllegations += "<F_AllegationSEQCode>" + Convert.ToString(dt_SubAllegation.Rows[i]["AllegationCode"]) + "</F_AllegationSEQCode>";
                            XmlSubAllegations += "<F_SubAllegationName>" + Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]) + "</F_SubAllegationName>";
                            XmlSubAllegations += "<F_SubAllegationSeq>" + Convert.ToString(dt_SubAllegation.Rows[i]["SEQ"]) + "</F_SubAllegationSeq>";
                            XmlSubAllegations += "</SubAllegation>";
                            count++;
                        }
                        XmlSubAllegations += "</root>";
                    }

                    if (dt_Trans != null)
                    {
                        XmlDtTran += "<root>";
                        // Save multiple case transaction transfer on one case Code.
                        for (int i = 0; i < dt_Trans.Rows.Count; i++)
                        {
                            var count = 1;
                            XmlDtTran += "<Jurisdiction>";
                            XmlDtTran += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                            XmlDtTran += "<F_JurisdictionFromCode>" + Convert.ToString(dt_Trans.Rows[i]["CODE"]) + "</F_JurisdictionFromCode>";
                            XmlDtTran += "<F_JurisdictionFromName>" + Convert.ToString(dt_Trans.Rows[i]["NAME"]) + "</F_JurisdictionFromName>";
                            XmlDtTran += "<F_FromDate>" + Convert.ToDateTime(dt_Trans.Rows[i]["DATE"]) + "</F_FromDate>";
                            XmlDtTran += "<F_CaseTranType>" + Convert.ToString(dt_Trans.Rows[i]["TYPE"]) + "</F_CaseTranType>";
                            XmlDtTran += "</Jurisdiction>";
                            count++;
                        }
                        XmlDtTran += "</root>";
                        if (dt_Amt != null)
                        {
                            XmlAmount += "<root>";
                            //Save Amount Details to Transaction transfer
                            for (int i = 0; i < dt_Amt.Rows.Count; i++)
                            {
                                var count = 1;
                                XmlAmount += "<TranAmount>";
                                XmlAmount += "<SRNo>" + Convert.ToString(count) + "</SRNo>";
                                XmlAmount += "<F_OutStandingAmount>" + Convert.ToString(dt_Amt.Rows[i]["AMT"]) + "</F_OutStandingAmount>";
                                XmlAmount += "<F_ToOutStandingAmount>" + Convert.ToString(dt_Amt.Rows[i]["AMT"]) + "</F_ToOutStandingAmount>";
                                XmlAmount += "<F_FromDate>" + Convert.ToDateTime(dt_Amt.Rows[i]["DATE"]) + "</F_FromDate>";
                                XmlAmount += "<F_CaseTranType>" + Convert.ToString(dt_Amt.Rows[i]["TYPE"]) + "</F_CaseTranType>";
                                XmlAmount += "</TranAmount>";
                                count++;
                            }
                            XmlAmount += "</root>";
                        }

                        objCaseRecording.XmlAllegation = XmlAllegations;
                        objCaseRecording.XmlSubAllegation = XmlSubAllegations;
                        objCaseRecording.XmlJurisdiction = XmlDtTran;
                        objCaseRecording.XmlTranAmount = XmlAmount;

                        if (objCaseRecording.strAction == "Add")
                            intTransactionID = InsertCaseRecording(objCaseRecording, ref Err);
                        else if (objCaseRecording.strAction == "Edit")
                            intTransactionID = UpdateCaseRecording(objCaseRecording, ref Err);

                        strRes[0] = intTransactionID.ToString();
                    }
                }
                else
                {
                    // sqltrn.Rollback();
                    strRes[0] = "0";
                }
                return strRes;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                //  sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return strRes;
            }
            finally
            {
                conn.Close();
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

        public DataSet GetNatureOfContract(ref string Err, string strContractNo)
        {
            try
            {

                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@ContractNo", strContractNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Case_GetNatureOfContract_V4", sqlparam);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }



        public DataSet GetCaseProductVerticles(ref string Err, string strContractNo)
        {
            try
            {

                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@ContractNo", strContractNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_GetProductVerticleNames_v4", sqlparam);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseLegalVerticles(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_exp_GetVerticleNames");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseAgainst(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Case_Against_mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseContractFiledDTLS(CaseRecordings CRO, ref string Err)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@ContractNum", CRO.ContractNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseFiledAndCompny_Select_V4", sqlparam);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseClassification(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseClassification_Mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public bool ISDuplicateRecordExists(string strCourtCaseNumber, string strContractNo)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[2];
                sqlparam[0] = new SqlParameter("@ContractNo", strContractNo);
                sqlparam[1] = new SqlParameter("@CourtCaseNo", strCourtCaseNumber);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Check_Duplicate_RecordExists", sqlparam);
                bool blnExists = Convert.ToBoolean(ds.Tables[0].Rows[0][0]);
                return blnExists;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }
        public DataTable GetAutoCompleteCaseOwnerList(ref string Err, string perfixText)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Name", perfixText);

            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_LegalEmpDataForLkp_Autofill_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetBenifitTypes(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "BenefitType_Mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseRisks(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Risk_Type_Mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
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
                //throw ex;
                return result;
            }
            finally
            {

            }


        }

        public int UpdateCaseRecording(CaseRecordings objCaseRecording, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_Trans, DataTable dt_Amt, ref string Err)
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
                    #region Commented.
                    //if (dt_Allegation == null)
                    //{
                    //    DataTable dt = new DataTable();
                    //    if (dt_Trans != null)
                    //    {
                    //        for (int i = 0; i < dt_Trans.Rows.Count; i++)
                    //        {
                    //            objCaseRecording.JurisdictionToCode = Convert.ToString(dt_Trans.Rows[i]["CODE"]);
                    //            objCaseRecording.JurisdictionToName = Convert.ToString(dt_Trans.Rows[i]["NAME"]);
                    //            objCaseRecording.FromDate = Convert.ToDateTime(dt_Trans.Rows[i]["DATE"]);
                    //            objCaseRecording.CaseTranType = Convert.ToString(dt_Trans.Rows[i]["TYPE"]);
                    //            dt = GetCaseTransferByID(objCaseRecording, sqltrn, ref Err);
                    //            if (dt.Rows.Count != 0)
                    //            {
                    //                if (dt.Rows[0]["Tag"].ToString() == "F")
                    //                {
                    //                    objCaseRecording.JurisdictionFromCode = dt.Rows[0]["FromRefCode"].ToString();
                    //                    objCaseRecording.JurisdictionFromName = dt.Rows[0]["FromName"].ToString();
                    //                    objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["FromDate"].ToString());
                    //                }
                    //                else
                    //                {
                    //                    objCaseRecording.JurisdictionFromCode = dt.Rows[0]["ToCode"].ToString();
                    //                    objCaseRecording.JurisdictionFromName = dt.Rows[0]["ToName"].ToString();
                    //                    objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["ToDate"].ToString());
                    //                }
                    //                if ((objCaseRecording.JurisdictionFromCode != null) && (objCaseRecording.JurisdictionFromCode != ""))
                    //                {
                    //                    if (objCaseRecording.JurisdictionFromCode != objCaseRecording.JurisdictionToCode)
                    //                    {
                    //                        Result = InsertCaseTranTransfer(objCaseRecording, sqltrn, ref Err);
                    //                    }
                    //                    else
                    //                    {
                    //                        Result = 1;
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                    Result = 1;
                    //                }
                    //            }
                    //            else
                    //            {
                    //                Result = 1;
                    //            }
                    //        }
                    //        if (Result > 0)
                    //        {
                    //            if (dt_Amt != null)
                    //            {
                    //                for (int i = 0; i < dt_Amt.Rows.Count; i++)
                    //                {
                    //                    objCaseRecording.ToOutStandingAmount = Convert.ToString(dt_Amt.Rows[i]["AMT"]);
                    //                    objCaseRecording.CaseTranType = Convert.ToString(dt_Amt.Rows[i]["TYPE"]);
                    //                    objCaseRecording.FromDate = Convert.ToDateTime(dt_Amt.Rows[0]["DATE"].ToString());
                    //                    dt = GetCaseTransferByID(objCaseRecording, sqltrn, ref Err);

                    //                    if (dt.Rows.Count > 0)
                    //                    {
                    //                        objCaseRecording.OutStandingAmount = dt.Rows[0]["ToRefCode"].ToString();
                    //                        //objCaseRecording.FromDate = Convert.ToDateTime(dt.Rows[0]["FromDate"].ToString());
                    //                        if (objCaseRecording.OutStandingAmount != objCaseRecording.ToOutStandingAmount)
                    //                        {
                    //                            Result = InsertCaseAmtTransfer(objCaseRecording, sqltrn, ref Err);
                    //                        }
                    //                        if (Result > 0)
                    //                        {
                    //                            Result = 1;
                    //                        }
                    //                        else
                    //                        {
                    //                            Result = 1;
                    //                        }
                    //                    }
                    //                }
                    //                if (Result > 0)
                    //                {
                    //                    sqltrn.Commit();
                    //                }
                    //                else
                    //                {
                    //                    sqltrn.Rollback();
                    //                }
                    //            }
                    //        }
                    //        else
                    //        {
                    //            sqltrn.Commit();
                    //        }
                    //    }
                    //    else
                    //    {
                    //        sqltrn.Rollback();
                    //    }
                    //}
                    #endregion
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
                                    //objCaseRecording.Allegation_Dtl = Convert.ToString(dt_SubAllegation.Rows[i]["DTLSEQ"]);
                                    objCaseRecording.SubAllegationSeq = Convert.ToString(dt_SubAllegation.Rows[i]["SEQ"]);
                                    objCaseRecording.SubAllegationName = Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]);
                                    objCaseRecording.AlgHdrTranID = Result; // Convert.ToString(dt_SubAllegation.Rows[i]["NAME"]);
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

        public string GetCaseNo(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            string result;
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@dtDateFiling", objCaseRecording.DateFiling);
            param[1] = new SqlParameter("@strCaseNO", SqlDbType.VarChar, 100);
            param[1].Value = objCaseRecording.CaseNo;
            param[1].Direction = ParameterDirection.Output;
            param[2] = new SqlParameter("@SrNo", objCaseRecording.SrNo);
            param[2].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteDataset(sqltrn, CommandType.StoredProcedure, "usp_Get_GenrateCaseNo", param);
            result = Convert.ToString(param[1].Value);
            objCaseRecording.SrNo = Convert.ToInt32(param[2].Value);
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

        public int Update_SerialNo(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int result;
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Code", objCaseRecording.No);
            param[1] = new SqlParameter("@SrNo", objCaseRecording.SrNo);
            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Update_SerialNo", param);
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

        public int InsertCaseRecording(CaseRecordings objCaseRecording, ref string Err)
        {
            int Result = 0;
            try
            {
                #region Case Transaction Save

                SqlParameter[] param = new SqlParameter[148];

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

                if (string.IsNullOrEmpty(objCaseRecording.CourtSEQCODE))
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = DBNull.Value;
                }
                else
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = objCaseRecording.CourtSEQCODE;
                }
                if (string.IsNullOrEmpty(objCaseRecording.CourtName))
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = DBNull.Value;
                }
                else
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = objCaseRecording.CourtName;
                }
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
                if (objCaseRecording.ContractDt.ToString() == "01/01/0001 00:00:00")
                {
                    param[98].Value = DBNull.Value;
                }
                else
                {
                    param[98].Value = objCaseRecording.ContractDt;
                }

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

                param[107] = new SqlParameter("@CaseTitle", SqlDbType.NVarChar);
                param[107].Value = objCaseRecording.CaseTitle;

                param[108] = new SqlParameter("@BenefitType_Code", SqlDbType.NVarChar);
                param[108].Value = objCaseRecording.BenefitTypeCode;

                param[109] = new SqlParameter("@BenefitRemarks", SqlDbType.NVarChar);
                param[109].Value = objCaseRecording.BenefitRemarks;

                param[110] = new SqlParameter("@ImpactAnalysis", SqlDbType.NVarChar);
                param[110].Value = objCaseRecording.ImpactAnalysis;

                if (objCaseRecording.BenefitTypeName == string.Empty)
                {
                    param[111] = new SqlParameter("@BenefitType_Name", SqlDbType.NVarChar);
                    param[111].Value = DBNull.Value;
                }
                else
                {
                    param[111] = new SqlParameter("@BenefitType_Name", SqlDbType.NVarChar);
                    param[111].Value = objCaseRecording.BenefitTypeName;
                }

                param[112] = new SqlParameter("@ImpactValue", SqlDbType.Int);
                param[112].Value = objCaseRecording.ImpactValue;

                param[113] = new SqlParameter("@CaseDescription", SqlDbType.NVarChar);
                param[113].Value = objCaseRecording.CaseDescription;

                param[114] = new SqlParameter("@ProvisioningAmount", SqlDbType.Float);
                param[114].Value = objCaseRecording.ProvisioningAmount;

                param[115] = new SqlParameter("@ProvisioningReasoning", SqlDbType.NVarChar);
                param[115].Value = objCaseRecording.ProvisioningReasoning;

                param[116] = new SqlParameter("@PlaceofFiling", SqlDbType.NVarChar);
                param[116].Value = objCaseRecording.PlaceofFiling;

                param[117] = new SqlParameter("@CNRNumber", SqlDbType.NVarChar);
                param[117].Value = objCaseRecording.CNRNumber;

                param[118] = new SqlParameter("@RiskType_Code", SqlDbType.NVarChar);
                param[118].Value = objCaseRecording.RiskType_Code;

                param[119] = new SqlParameter("@RiskType_Name", SqlDbType.NVarChar);
                param[119].Value = objCaseRecording.RiskType_Name;

                param[120] = new SqlParameter("@WinningProbability", SqlDbType.NVarChar);
                param[120].Value = objCaseRecording.WinningProbability;

                param[121] = new SqlParameter("@NoticeReceipt", SqlDbType.DateTime);
                if (objCaseRecording.NoticeReceipt.ToString() == "01/01/0001 00:00:00")
                {
                    param[121].Value = DBNull.Value;
                }
                else
                {
                    param[121].Value = objCaseRecording.NoticeReceipt;
                }

                param[122] = new SqlParameter("@Classification_Code", SqlDbType.NVarChar);
                param[122].Value = objCaseRecording.ClassificationCode;

                param[123] = new SqlParameter("@Classification_Name", SqlDbType.NVarChar);
                param[123].Value = objCaseRecording.ClassificationName;

                param[124] = new SqlParameter("@XmlCaseSubTypes", SqlDbType.NVarChar);
                param[124].Value = objCaseRecording.XmlCaseSubTypes;

                param[125] = new SqlParameter("@XmlCaseParties", SqlDbType.NVarChar);
                param[125].Value = objCaseRecording.XmlCaseParties;

                param[126] = new SqlParameter("@ActiveSubTypes", 1);

                param[127] = new SqlParameter("@ActiveParties", 1);

                param[128] = new SqlParameter("@XmlDocType", SqlDbType.NVarChar);
                if (objCaseRecording.XmlDocType == null)
                {
                    param[128].Value = DBNull.Value;
                }
                else
                {
                    param[128].Value = objCaseRecording.XmlDocType;
                }
                param[129] = new SqlParameter("@XmlCaseAgainst", SqlDbType.NVarChar);
                if (objCaseRecording.XmlCaseAgainst == null)
                {
                    param[128].Value = DBNull.Value;
                }
                else
                {
                    param[129].Value = objCaseRecording.XmlCaseAgainst;
                }

                param[130] = new SqlParameter("@ProductVerticle", SqlDbType.NVarChar);
                param[130].Value = objCaseRecording.ProdVerticle;

                param[131] = new SqlParameter("@LegalVerticle", SqlDbType.NVarChar);
                param[131].Value = objCaseRecording.LegalVerticle;

                param[132] = new SqlParameter("@AdvocateEmail", SqlDbType.NVarChar);
                param[132].Value = objCaseRecording.AdvocateEmail;

                param[133] = new SqlParameter("@AdvocateConact", SqlDbType.NVarChar);
                param[133].Value = objCaseRecording.AdvocateContact;
                param[134] = new SqlParameter("@Last_Date_of_hearing", SqlDbType.DateTime);
                if (objCaseRecording.LstDateOfHearing.ToString() == "01/01/0001 00:00:00")
                {
                    param[134].Value = DBNull.Value;
                }
                else
                {
                    param[134].Value = objCaseRecording.LstDateOfHearing;
                }
                param[135] = new SqlParameter("@Police_Complaint_FIR_No", SqlDbType.NVarChar);
                param[135].Value = objCaseRecording.FIRNumber;

                param[136] = new SqlParameter("@Police_Station_Name", SqlDbType.NVarChar);
                param[136].Value = objCaseRecording.StationName;

                param[137] = new SqlParameter("@Date_Of_Complaint_FIR", SqlDbType.DateTime);
                if (objCaseRecording.DateOfFIR.ToString() == "01/01/0001 00:00:00")
                {
                    param[137].Value = DBNull.Value;
                }
                else
                {

                    param[137].Value = objCaseRecording.DateOfFIR;
                }

                param[138] = new SqlParameter("@NONCNatureOfContract", SqlDbType.NVarChar);
                param[138].Value = objCaseRecording.NONCNatureOfContract;

                param[139] = new SqlParameter("@ProvisionOFActApplicable", SqlDbType.NVarChar);
                param[139].Value = objCaseRecording.POAApplicable;

                param[140] = new SqlParameter("@XmlAllegation", SqlDbType.NVarChar);
                param[140].Value = objCaseRecording.XmlAllegation;

                param[141] = new SqlParameter("@XmlSubAllegation", SqlDbType.NVarChar);
                if (objCaseRecording.XmlSubAllegation == "<root></root>")
                {
                    param[141].Value = DBNull.Value;
                }
                else
                {
                    param[141].Value = objCaseRecording.XmlSubAllegation;
                }
                param[142] = new SqlParameter("@XmlJurisdiction", SqlDbType.NVarChar);
                param[142].Value = objCaseRecording.XmlJurisdiction;

                param[143] = new SqlParameter("@XmlTranAmount", SqlDbType.NVarChar);
                param[143].Value = objCaseRecording.XmlTranAmount;

                param[144] = new SqlParameter("@CaseTransactionID", SqlDbType.BigInt);
                param[144].Value = objCaseRecording.CaseTransactionID;
                param[144].Direction = ParameterDirection.Output;

                param[145] = new SqlParameter("@LegalVerticle_cd", SqlDbType.NVarChar);
                if (objCaseRecording.LegalVerticle_cd.ToString() == "0")
                {
                    param[145].Value = DBNull.Value;
                }
                else
                {

                    param[145].Value = objCaseRecording.LegalVerticle_cd;
                }

                param[146] = new SqlParameter("@Case_NatureOfContract_cd", SqlDbType.NVarChar);
                if (objCaseRecording.f_Case_NatureOfContract_cd.ToString() == "0")
                {
                    param[146].Value = DBNull.Value;
                }
                else
                {

                    param[146].Value = objCaseRecording.f_Case_NatureOfContract_cd;
                }
                param[147] = new SqlParameter("@ProductVerticle_cd", SqlDbType.NVarChar);
                if (objCaseRecording.ProductVerticle_cd.ToString() == "0")
                {
                    param[147].Value = DBNull.Value;
                }
                else
                {

                    param[147].Value = objCaseRecording.ProductVerticle_cd;
                }

                DataSet dt = new DataSet();
                //dt = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_CaseTransaction_Insert_V4", param);
                int execResult = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "USP_lgl_CaseTransaction_Insert_V4", param);

                if (execResult > 0)
                    Result = Convert.ToInt32(param[144].Value);

                if (dt != null)
                    Result = Convert.ToInt32(param[144].Value);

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

        public int UpdateCaseRecording(CaseRecordings objCaseRecording, ref string Err)
        {
            int Result = 0;
            try
            {
                #region Case Transaction Save

                SqlParameter[] param = new SqlParameter[148];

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

                if (string.IsNullOrEmpty(objCaseRecording.CourtSEQCODE))
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = DBNull.Value;
                }
                else
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = objCaseRecording.CourtSEQCODE;
                }
                if (string.IsNullOrEmpty(objCaseRecording.CourtName))
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = DBNull.Value;
                }
                else
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = objCaseRecording.CourtName;
                }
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
                if (objCaseRecording.ContractDt.ToString() == "01/01/0001 00:00:00")
                {
                    param[98].Value = DBNull.Value;
                }
                else
                {
                    param[98].Value = objCaseRecording.ContractDt;
                }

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

                param[107] = new SqlParameter("@CaseTitle", SqlDbType.NVarChar);
                param[107].Value = objCaseRecording.CaseTitle;

                param[108] = new SqlParameter("@BenefitType_Code", SqlDbType.NVarChar);
                param[108].Value = objCaseRecording.BenefitTypeCode;

                param[109] = new SqlParameter("@BenefitRemarks", SqlDbType.NVarChar);
                param[109].Value = objCaseRecording.BenefitRemarks;

                param[110] = new SqlParameter("@ImpactAnalysis", SqlDbType.NVarChar);
                param[110].Value = objCaseRecording.ImpactAnalysis;

                if (objCaseRecording.BenefitTypeName == string.Empty)
                {
                    param[111] = new SqlParameter("@BenefitType_Name", SqlDbType.NVarChar);
                    param[111].Value = DBNull.Value;
                }
                else
                {
                    param[111] = new SqlParameter("@BenefitType_Name", SqlDbType.NVarChar);
                    param[111].Value = objCaseRecording.BenefitTypeName;
                }

                param[112] = new SqlParameter("@ImpactValue", SqlDbType.Int);
                param[112].Value = objCaseRecording.ImpactValue;

                param[113] = new SqlParameter("@CaseDescription", SqlDbType.NVarChar);
                param[113].Value = objCaseRecording.CaseDescription;

                param[114] = new SqlParameter("@ProvisioningAmount", SqlDbType.Float);
                param[114].Value = objCaseRecording.ProvisioningAmount;

                param[115] = new SqlParameter("@ProvisioningReasoning", SqlDbType.NVarChar);
                param[115].Value = objCaseRecording.ProvisioningReasoning;

                param[116] = new SqlParameter("@PlaceofFiling", SqlDbType.NVarChar);
                param[116].Value = objCaseRecording.PlaceofFiling;

                param[117] = new SqlParameter("@CNRNumber", SqlDbType.NVarChar);
                param[117].Value = objCaseRecording.CNRNumber;

                param[118] = new SqlParameter("@RiskType_Code", SqlDbType.NVarChar);
                param[118].Value = objCaseRecording.RiskType_Code;

                param[119] = new SqlParameter("@RiskType_Name", SqlDbType.NVarChar);
                param[119].Value = objCaseRecording.RiskType_Name;

                param[120] = new SqlParameter("@WinningProbability", SqlDbType.NVarChar);
                param[120].Value = objCaseRecording.WinningProbability;

                param[121] = new SqlParameter("@NoticeReceipt", SqlDbType.DateTime);
                if (objCaseRecording.NoticeReceipt.ToString() == "01/01/0001 00:00:00")
                {
                    param[121].Value = DBNull.Value;
                }
                else
                {
                    param[121].Value = objCaseRecording.NoticeReceipt;
                }

                param[122] = new SqlParameter("@Classification_Code", SqlDbType.NVarChar);
                param[122].Value = objCaseRecording.ClassificationCode;

                param[123] = new SqlParameter("@Classification_Name", SqlDbType.NVarChar);
                param[123].Value = objCaseRecording.ClassificationName;

                param[124] = new SqlParameter("@XmlCaseSubTypes", SqlDbType.NVarChar);
                param[124].Value = objCaseRecording.XmlCaseSubTypes;

                param[125] = new SqlParameter("@XmlCaseParties", SqlDbType.NVarChar);
                param[125].Value = objCaseRecording.XmlCaseParties;

                param[126] = new SqlParameter("@ActiveSubTypes", 1);

                param[127] = new SqlParameter("@ActiveParties", 1);

                param[128] = new SqlParameter("@XmlDocType", SqlDbType.NVarChar);
                if (objCaseRecording.XmlDocType == null)
                {
                    param[128].Value = DBNull.Value;
                }
                else
                {
                    param[128].Value = objCaseRecording.XmlDocType;
                }
                param[129] = new SqlParameter("@XmlCaseAgainst", SqlDbType.NVarChar);
                if (objCaseRecording.XmlCaseAgainst == null)
                {
                    param[128].Value = DBNull.Value;
                }
                else
                {
                    param[129].Value = objCaseRecording.XmlCaseAgainst;
                }

                param[130] = new SqlParameter("@ProductVerticle", SqlDbType.NVarChar);
                param[130].Value = objCaseRecording.ProdVerticle;

                param[131] = new SqlParameter("@LegalVerticle", SqlDbType.NVarChar);
                param[131].Value = objCaseRecording.LegalVerticle;

                param[132] = new SqlParameter("@AdvocateEmail", SqlDbType.NVarChar);
                param[132].Value = objCaseRecording.AdvocateEmail;

                param[133] = new SqlParameter("@AdvocateConact", SqlDbType.NVarChar);
                param[133].Value = objCaseRecording.AdvocateContact;
                param[134] = new SqlParameter("@Last_Date_of_hearing", SqlDbType.DateTime);
                if (objCaseRecording.LstDateOfHearing.ToString() == "01/01/0001 00:00:00")
                {
                    param[134].Value = DBNull.Value;
                }
                else
                {
                    param[134].Value = objCaseRecording.LstDateOfHearing;
                }
                param[135] = new SqlParameter("@Police_Complaint_FIR_No", SqlDbType.NVarChar);
                param[135].Value = objCaseRecording.FIRNumber;

                param[136] = new SqlParameter("@Police_Station_Name", SqlDbType.NVarChar);
                param[136].Value = objCaseRecording.StationName;

                param[137] = new SqlParameter("@Date_Of_Complaint_FIR", SqlDbType.DateTime);
                if (objCaseRecording.DateOfFIR.ToString() == "01/01/0001 00:00:00")
                {
                    param[137].Value = DBNull.Value;
                }
                else
                {

                    param[137].Value = objCaseRecording.DateOfFIR;
                }

                param[138] = new SqlParameter("@NONCNatureOfContract", SqlDbType.NVarChar);
                param[138].Value = objCaseRecording.NONCNatureOfContract;

                param[139] = new SqlParameter("@ProvisionOFActApplicable", SqlDbType.NVarChar);
                param[139].Value = objCaseRecording.POAApplicable;

                param[140] = new SqlParameter("@XmlAllegation", SqlDbType.NVarChar);
                param[140].Value = objCaseRecording.XmlAllegation;

                param[141] = new SqlParameter("@XmlSubAllegation", SqlDbType.NVarChar);
                if (objCaseRecording.XmlSubAllegation == "<root></root>")
                {
                    param[141].Value = DBNull.Value;
                }
                else
                {
                    param[141].Value = objCaseRecording.XmlSubAllegation;
                }
                param[142] = new SqlParameter("@XmlJurisdiction", SqlDbType.NVarChar);
                param[142].Value = objCaseRecording.XmlJurisdiction;

                param[143] = new SqlParameter("@XmlTranAmount", SqlDbType.NVarChar);
                param[143].Value = objCaseRecording.XmlTranAmount;

                param[144] = new SqlParameter("@CaseTransactionID", SqlDbType.BigInt);
                param[144].Value = objCaseRecording.CaseTransactionID;
                param[144].Direction = ParameterDirection.Output;

                param[145] = new SqlParameter("@LegalVerticle_cd", SqlDbType.NVarChar);
                if (objCaseRecording.LegalVerticle_cd.ToString() == "0")
                {
                    param[145].Value = DBNull.Value;
                }
                else
                {

                    param[145].Value = objCaseRecording.LegalVerticle_cd;
                }

                param[146] = new SqlParameter("@Case_NatureOfContract_cd", SqlDbType.NVarChar);
                if (objCaseRecording.f_Case_NatureOfContract_cd.ToString() == "0")
                {
                    param[146].Value = DBNull.Value;
                }
                else
                {

                    param[146].Value = objCaseRecording.f_Case_NatureOfContract_cd;
                }
                param[147] = new SqlParameter("@ProductVerticle_cd", SqlDbType.NVarChar);
                if (objCaseRecording.ProductVerticle_cd.ToString() == "0")
                {
                    param[147].Value = DBNull.Value;
                }
                else
                {

                    param[147].Value = objCaseRecording.ProductVerticle_cd;
                }

                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseTransaction_Update_V4", param);

                //Result = 0;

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
            SqlParameter[] sqlparam = new SqlParameter[14];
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
            sqlparam[12] = new SqlParameter("@AlgHdrTranID", objCaseRecording.AlgHdrTranID); //BY NVK.

            sqlparam[13] = new SqlParameter("@AlgTranID", objCaseRecording.AllegationID);
            sqlparam[13].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "Usp_CaseTransaction_InsertSubAllegation", sqlparam);//Created By : Shailesh Shinde.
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
                //throw ex;
                return result;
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

        public DataTable GetCaseNo(ref string Err)
        {
            DataSet dSet = new DataSet();
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseTransaction_CaseNo");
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

        public DataTable SearchCaseFiling(CaseRecordings objCaseRecording, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[6];
            sqlparam[0] = new SqlParameter("@BranchCode", objCaseRecording.JurisdicationCode);
            sqlparam[1] = new SqlParameter("@ContractNo", objCaseRecording.ContractNo);
            sqlparam[2] = new SqlParameter("@CourtCaseNo", objCaseRecording.CourtCaseNo);
            sqlparam[3] = new SqlParameter("@SysCaseNo", objCaseRecording.CaseNo);
            sqlparam[4] = new SqlParameter("@StartDt", objCaseRecording.SFromDate);
            sqlparam[5] = new SqlParameter("@EndDt", objCaseRecording.SToDate);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetCaseTransaction4Search", sqlparam);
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

        public DataSet GetCaseFilingByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@f_CaseTransaction_Seq", objCaseRecording.CaseTransactionSEQ);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "GetCaseTransactionByCode_V4", sqlparam);
            try
            {
                return dSet;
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

        public DataTable IsCheckCaseTransactionExist(string ContractNo, double LegalAmount, DateTime Datefiling, string ProceedingName, string CaseStageName, string CourtCaseNo, string AdvocateName, string AllegationSeq, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[8];
            sqlparam[0] = new SqlParameter("@ContractNo", ContractNo);
            sqlparam[1] = new SqlParameter("@LegalAmount", LegalAmount);
            sqlparam[2] = new SqlParameter("@Datefiling", Datefiling);
            sqlparam[3] = new SqlParameter("@ProceedingName", ProceedingName);
            sqlparam[4] = new SqlParameter("@CaseStageName", CaseStageName);
            if (string.IsNullOrEmpty(CourtCaseNo))
            {
                sqlparam[5] = new SqlParameter("@CourtCaseNo", DBNull.Value);
            }
            else
            {
                sqlparam[5] = new SqlParameter("@CourtCaseNo", CourtCaseNo);
            }
            sqlparam[6] = new SqlParameter("@AdvocateName", AdvocateName);
            if (string.IsNullOrEmpty(AllegationSeq))
            {
                sqlparam[7] = new SqlParameter("@AllegationSeq", DBNull.Value);
            }
            else
            {
                sqlparam[7] = new SqlParameter("@AllegationSeq", AllegationSeq);
            }
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_CheckCaseTransactionExist", sqlparam);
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

        }

        public DataTable IsCheckCaseTransactionExistNew(string ContractNo, double LegalAmount, DateTime Datefiling, string ProceedingName, string CourtCaseNo, string AdvocateName, string AllegationSeq, string SubAllegationSeq, string CNRNo, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[9];
            sqlparam[0] = new SqlParameter("@ContractNo", ContractNo);
            sqlparam[1] = new SqlParameter("@LegalAmount", LegalAmount);
            sqlparam[2] = new SqlParameter("@Datefiling", Datefiling);
            sqlparam[3] = new SqlParameter("@ProceedingName", ProceedingName);
            if (string.IsNullOrEmpty(CourtCaseNo))
            {
                sqlparam[4] = new SqlParameter("@CourtCaseNo", DBNull.Value);
            }
            else
            {
                sqlparam[4] = new SqlParameter("@CourtCaseNo", CourtCaseNo);
            }
            sqlparam[5] = new SqlParameter("@AdvocateName", AdvocateName);
            if (string.IsNullOrEmpty(AllegationSeq))
            {
                sqlparam[6] = new SqlParameter("@AllegationSeq", DBNull.Value);
            }
            else
            {
                sqlparam[6] = new SqlParameter("@AllegationSeq", AllegationSeq);
            }
            if (string.IsNullOrEmpty(SubAllegationSeq))
            {
                sqlparam[7] = new SqlParameter("@SubAllegationSeq", DBNull.Value);
            }
            else
            {
                sqlparam[7] = new SqlParameter("@SubAllegationSeq", SubAllegationSeq);
            }
            if (string.IsNullOrEmpty(CNRNo))
            {
                sqlparam[8] = new SqlParameter("@CNRNo", string.Empty);
            }
            else
            {
                sqlparam[8] = new SqlParameter("@CNRNo", CNRNo);
            }
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_CheckCaseTransactionExist", sqlparam);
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

        }

        public int UpdateCaseTransaction(CaseRecordings objCaseRecording, SqlTransaction sqltrn, ref string Err)
        {
            int Result = 0;

            try
            {

                SqlParameter[] param = new SqlParameter[66];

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
                if (string.IsNullOrEmpty(objCaseRecording.CourtTypeName))
                {
                    param[46] = new SqlParameter("@CourtTypeName", SqlDbType.VarChar);
                    param[46].Value = DBNull.Value;
                }
                else
                {
                    param[46] = new SqlParameter("@CourtTypeName", SqlDbType.VarChar);
                    param[46].Value = objCaseRecording.CourtTypeName;
                }
                if (string.IsNullOrEmpty(objCaseRecording.CourtSEQCode))
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = DBNull.Value;
                }
                else
                {
                    param[47] = new SqlParameter("@f_CourtName_Seq", SqlDbType.VarChar);
                    param[47].Value = objCaseRecording.CourtSEQCode;
                }
                if (string.IsNullOrEmpty(objCaseRecording.CourtName))
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = DBNull.Value;
                }
                else
                {
                    param[48] = new SqlParameter("@CourtName", SqlDbType.VarChar);
                    param[48].Value = objCaseRecording.CourtName;
                }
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
                Result = SqlHelper.ExecuteNonQuery(sqltrn, CommandType.StoredProcedure, "CaseTransaction_Update", param);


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
                return 0;//
                //throw ex;
            }
            finally
            {

            }

        }

        public string GetCourt_Address(CaseRecordings objCaseRecording, ref string Err)
        {
            string result;
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CourtName", objCaseRecording.CourtName);
            result = Convert.ToString(SqlHelper.ExecuteScalar(strConn, CommandType.StoredProcedure, "usp_Get_Court_Address", param));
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

        public DataTable GetCaseOwneinfo(string EntityType, string EntityId, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[6];
            sqlparam[0] = new SqlParameter("@EntityTypeCode", EntityType);
            sqlparam[1] = new SqlParameter("@EntityId", EntityId);

            dSet = SqlHelper.ExecuteDataset(MFEKACONN, CommandType.StoredProcedure, "usp_MFK_Get_UserDemography", sqlparam);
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

        public DataTable CheckSubAllegation_Mandate(string AllegationSeq, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@Allegation_Seq", AllegationSeq);

            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_CheckSubAllegation_Mandate", sqlparam);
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

        public DataTable GetAwardDetails(string strContractNo)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@ContractNo", strContractNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_Award_details_v4", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }


       /* public DataTable GetCourtRelatedDetails(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CourtType_Seq", objCaseRecording.CourtTypeSEQCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_GetCourtRelatedDetails", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }*/
    }
}
