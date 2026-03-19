using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;


namespace BusinessAnalysis
{
    public class CaseRecordingBal
    {
        public CaseRecordingBal()
        { }

        CaseRecordingDal objCaseRecordingDal = null;

        public DataTable GetCaseFiledDetails(ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseFiledDetails(ref Err);

                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCompanyDetails(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();

                DataTable dt = objCaseRecordingDal.GetCaseDetailsByContractNo(objCaseRecording, ref Err);

                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseParties(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseSubTypes(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetNatureProceeding(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseDescriptionByNPCode(objCaseRecording, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseStagedByCode(objCaseRecording, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetAllegationByCode(objCaseRecording, ref Err);
                return dt;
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

                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetSubAllegation(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJurisdictionByUser(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetJurisdictionByUser(objCaseRecording, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetAdvocateByJurisdiction(objCaseRecording, ref Err);
                return dt;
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
            string[] strRes = new string[2];
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                //if (dt_Allegation != null & dt_SubAllegation != null)
                return strRes = objCaseRecordingDal.SaveCaseRecording(objCaseRecording, dt_Allegation, dt_SubAllegation, dt_Trans, dt_Amt, ref Err);
                //else
                //    return strRes = objCaseRecordingDal.SaveCaseRecording(objCaseRecording, null, null, dt_Trans, dt_Amt, ref Err);
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return strRes;
            }
        }

        public DataTable GetCourtType(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCourtType(objCaseRecording, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCourtName(objCaseRecording, ref Err);
                return dt;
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
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetDayValidity(objCaseRecording, ref Err);

                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseNo(ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseNo(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable SearchCaseFiling(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.SearchCaseFiling(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetCaseFilingByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataSet dt = objCaseRecordingDal.GetCaseFilingByCode(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetSelectedAllegationByCode(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetSelectedAllegationByCode(objCaseRecording, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetAllegationByContractNo(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int UpdateCaseRecording(CaseRecordings objCaseRecording, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_Trans, DataTable dt_Amt, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                int intRes = 0;
                //if (dt_Allegation != null && dt_SubAllegation != null)
                intRes = objCaseRecordingDal.UpdateCaseRecording(objCaseRecording, dt_Allegation, dt_SubAllegation, dt_Trans, dt_Amt, ref Err);
                //else
                //    intRes = objCaseRecordingDal.UpdateCaseRecording(objCaseRecording, null, null, dt_Trans, dt_Amt, ref Err);
                return intRes;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public DataTable GetSearchCourtType(SearchType objSearchType, ref string Err)
        {
            try
            {
                CaseRecordings caseRecordings = new CaseRecordings();
                caseRecordings.ContractNo = objSearchType.Contract;
                objCaseRecordingDal = new CaseRecordingDal();

                DataTable dt = objCaseRecordingDal.GetCaseDetailsByContractNo(caseRecordings, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public string GetCourt_Address(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                return objCaseRecordingDal.GetCourt_Address(objCaseRecording, ref Err);

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable IsCheckCaseTransactionExist(string ContractNo, double LegalAmount, DateTime Datefiling, string ProceedingName, string CaseStageName, string CourtCaseNo, string AdvocateName, string AllegationSeq, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.IsCheckCaseTransactionExist(ContractNo, LegalAmount, Datefiling, ProceedingName, CaseStageName, CourtCaseNo, AdvocateName, AllegationSeq, ref Err);
                return dt;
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
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.IsCheckCaseTransactionExistNew(ContractNo, LegalAmount, Datefiling, ProceedingName, CourtCaseNo, AdvocateName, AllegationSeq, SubAllegationSeq, CNRNo, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseOwneinfo(string EntityType, string EntityId, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseOwneinfo(EntityType, EntityId, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckSubAllegation_Mandate(string AllegationSeq, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.CheckSubAllegation_Mandate(AllegationSeq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAwardDetails(string strContractNo)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetAwardDetails(strContractNo);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseRisks(ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseRisks(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetBenifitTypes(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public List<string> GetAutoCompleteCaseOwnerList(ref string Err, string perfixText)
        {
            try
            {
                List<string> CaseOwnerList = new List<string>();
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetAutoCompleteCaseOwnerList(ref Err, perfixText);
                foreach (DataRow dr in dt.Rows)
                {
                    CaseOwnerList.Add(dr["Name"].ToString() + "(" + dr["Code"].ToString() + ")");
                }
                return CaseOwnerList;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseClassification(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseContractFiledDTLS(CRO, ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseAgainst(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCaseLegalVerticles(ref Err);
                return dt;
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
                objCaseRecordingDal = new CaseRecordingDal();
                DataSet ds = objCaseRecordingDal.GetCaseProductVerticles(ref Err, strContractNo);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetNatureOfContract(ref string Err, string strContractNo)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataSet ds = objCaseRecordingDal.GetNatureOfContract(ref Err, strContractNo);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDocType(ref string Err)
        {

            try
            {
                objCaseRecordingDal = new CaseRecordingDal(); ;
                return objCaseRecordingDal.GetDocType(ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public bool ISDuplicateRecordExists(string strCourtCaseNumber, string strContractNo)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                bool blnExists = objCaseRecordingDal.ISDuplicateRecordExists(strCourtCaseNumber, strContractNo);
                return blnExists;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }

        /*public DataTable GetCourtRelatedDetails(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objCaseRecordingDal = new CaseRecordingDal();
                DataTable dt = objCaseRecordingDal.GetCourtRelatedDetails(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }*/
    }
}