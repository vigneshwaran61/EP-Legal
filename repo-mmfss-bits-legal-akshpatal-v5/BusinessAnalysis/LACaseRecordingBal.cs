using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;

namespace BusinessAnalysis
{
    
    public class LACaseRecordingBal
    {
        LACaseRecordingDal objLACaseRecordingDal = null;


        public DataTable GetCaseFiledDetails_LA(ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCaseFiledDetails_LA(ref Err);

                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCompanyDetails_LA(ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.Get_ARB_JurisdictionBranch_LA(ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetAdvocate_LA(ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCourtType_LA(objCaseRecording, ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCourtName_LA(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetNatureProceeding_LA( ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetNatureProceeding_LA( ref Err);

                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCaseDescription_LA(objCaseRecording, ref Err);

                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetAllegationByCode_LA(objCaseRecording, ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetSubAllegation_LA(objCaseRecording, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractDetails_LA(CaseRecordings objCaseRecording,ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetContractDetails_LA(objCaseRecording,ref Err);

                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

     

        public DataTable CheckBatchApproved_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.CheckBatchApproved_LA(objCaseRecording, ref Err);

                return dt;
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
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetCaseFilingByCode_LA(objCaseRecording, ref Err);
                return dt;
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
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.SearchCaseFiling_LA(objCaseRecording, ref Err);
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                return strRes = objLACaseRecordingDal.SaveCaseRecording(objCaseRecording, dt_Allegation, dt_SubAllegation, dt_Trans, dt_Amt, ref Err);
                //return strRes;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return strRes;
            }
        }

        public int UpdateCaseRecording_LA(CaseRecordings objCaseRecording, DataTable dt_Allegation, DataTable dt_SubAllegation, DataTable dt_Trans, DataTable dt_Amt, ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                int intRes = objLACaseRecordingDal.UpdateCaseRecording_LA(objCaseRecording, dt_Allegation, dt_SubAllegation, dt_Trans, dt_Amt, ref Err);
                return intRes;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public DataTable CheckContractToEdit_LA(CaseRecordings objCaseRecording, ref string Err)
        {
            try
            {
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.CheckContractToEdit_LA(objCaseRecording, ref Err);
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
                objLACaseRecordingDal = new LACaseRecordingDal();

                DataTable dt = objLACaseRecordingDal.GetCaseDetailsByContractNo(objCaseRecording, ref Err);
                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.CheckContractExists_CST_LA(objCaseRecording, ref Err);

                return dt;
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
                objLACaseRecordingDal = new LACaseRecordingDal();
                DataTable dt = objLACaseRecordingDal.GetClaimAmount_LA(objCaseRecording, ref Err);
                return dt;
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
