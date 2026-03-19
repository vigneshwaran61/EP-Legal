using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;
using System.Data.SqlClient;

namespace BusinessAnalysis
{
    public class HearingUpdateBal
    {
        HearingUpdateDal objHearingUpdateDal = null;
        HearingUpdate HBO = null;

        public DataTable GetSearchCourtType(SearchType objSearchType, ref string Err,string FormCode)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.GetSearchCourtType(objSearchType, ref Err, FormCode);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int InsertCaseStageDetails(HearingUpdate HBO, string XmlCaseStage, string XmlSubCaseStage,
          string XmlDocDtl, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertCaseStageDetails(HBO, XmlCaseStage, XmlSubCaseStage, XmlDocDtl, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public string GetHearingCaseNo(string CaseNo, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                string dt = objHearingUpdateDal.GetHearingCaseNo(CaseNo, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetJuricdictionBranch(string strUserName, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                HBO = new HearingUpdate();
                HBO.UserName = strUserName;
                DataTable dt = objHearingUpdateDal.GetJuricdictionBranch(HBO, ref  Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable UpdateHearingSearch(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.UpdateHearingSearch(HBO, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable HearingDetail(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.HearingDetail(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable GetHearingDetail(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.GetHearingDetail(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public string GetHearingCount(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.GetHearingCount(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public int GetHearingStatus(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.GetHearingStatus(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
              //  throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public int UpdateRevierwerDetails(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.UpdateRevierwerDetails(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //  throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        
        public int CheckHearingOrderExist(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.CheckHearingOrderExist(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable GetCasedtl(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.GetCasedtl(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable GetCasedtlByAdvCd(HearingUpdate HBO, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetCasedtlByAdvCd(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetSubCasedtl(HearingUpdate HBO, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetSubCasedtl(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertHearingdtl_Bulk_Arb(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, SqlTransaction sqltrn, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertHearingdtl_Bulk_Arb(HBO, dt_CaseStage, dt_SubCaseStage, sqltrn, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public int UpdateHearingCount_Bulk_Arb(HearingUpdate HBO, SqlTransaction sqltrn, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.UpdateHearingCount_Bulk_Arb(HBO, sqltrn, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public int UpdateHearingStage_Bulk_Arb(HearingUpdate HBO, SqlTransaction sqltrn, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.UpdateHearingStage_Bulk_Arb(HBO, sqltrn, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public int InsertHearingdtlData(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs, string docXML,string caseXML,string subCaseXML, ref string strHearingCode)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertHearingdtlData(HBO, dt_CaseStage, dt_SubCaseStage, ref Errs, docXML, caseXML, subCaseXML,ref strHearingCode);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public int InsertHearingdtl(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public string UpdateHearingCode(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.UpdateHearingCode(HBO, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable PreviousHearingDetail(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.PreviousHearingDetail(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
               // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public DataTable PreviousOrderDetail(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.PreviousOrderDetail(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable Get_AllPreviousHearingDetails(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.Get_AllPreviousUpdateDetails(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public DataTable Get_AllPreviousOrderDetails(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.Get_AllPreviousUpdateDetails(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable Fn_GetDayValidity(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.Fn_GetDayValidity(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable ContractDetail(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.ContractDetail(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public int UpdateHearingCount(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.UpdateHearingCount(HBO, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable GetHearingdetailsByCode(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.GetHearingdetailsByCode(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public DataTable SearchCaseHearing(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.SearchCaseHearing(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }
        public int UpdateHearingdtl(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.UpdateHearingdtl(HBO, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public void UpdateHearingDocument(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                objHearingUpdateDal.UpdateHearingDocument(HBO, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
              
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public int UpdateHearingStage(HearingUpdate HBO, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            return objHearingUpdateDal.UpdateHearingStage(HBO, ref  Errs);
        }


        public DataTable SearchCountForHearing(string TranCode, ref string Errs)
        {
            objHearingUpdateDal = new HearingUpdateDal();
            try
            {
                return objHearingUpdateDal.SearchCountForHearing(TranCode, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
                objHearingUpdateDal = null;
            }
        }

        public DataTable GetCaseStageByContractNo(string ContractNo, string strCaseTransaction_Seq, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.GetCaseStageByContractNo(ContractNo, strCaseTransaction_Seq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStagedtl_ArbBulk(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, SqlTransaction sqltrn, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertCaseStagedtl_ArbBulk(HBO, dt_CaseStage, dt_SubCaseStage, sqltrn, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public int InsertCaseStagedtl(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.InsertCaseStagedtl(HBO, dt_CaseStage, dt_SubCaseStage, ref  Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public DataTable Get_Ddl_CaseStages(ref string Errs)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.Get_Ddl_CaseStages(ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseStageDetailsBO(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetCaseStageDetailsBO(HBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDocType(ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetDocType(ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseStage_BODetail_WithoutDate(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.Get_CaseStage_BODetail_WithoutDate(HBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseStageDetails(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetCaseStageDetails(HBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetHearingDetails(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                return objHearingUpdateDal.GetHearingDetails(HBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescriptionCode(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.GetCaseDescriptionCode(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseTranSeq(string ContractNo, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.GetCaseTranSeq(ContractNo, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Get_CaseStageDtl_CSTSeq(string ContractNo, string CaseTransaction_Seq, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.Get_CaseStageDtl_CSTSeq(ContractNo, CaseTransaction_Seq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckCaseStg_Exists(HearingUpdate HBO, string CaseStageSeq, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.CheckCaseStg_Exists(HBO, CaseStageSeq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckCaseStageExists(HearingUpdate HBO, string CaseStageSeq, string SubCaseStageSeq, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.CheckCaseStageExists(HBO, CaseStageSeq, SubCaseStageSeq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckContractAssignToArb(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objHearingUpdateDal = new HearingUpdateDal();
                DataTable dt = objHearingUpdateDal.CheckContractAssignToArb(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
