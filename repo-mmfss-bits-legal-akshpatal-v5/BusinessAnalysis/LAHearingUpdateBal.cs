using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class LAHearingUpdateBal
    {
        LAHearingUpdateDal objLAHearingUpdateDal = null;
        HearingUpdate HBO = null;

        public DataTable UpdateHearingSearch_LA(HearingUpdate HBO, ref string Errs)
        {
            objLAHearingUpdateDal = new LAHearingUpdateDal();
            try
            {

                return objLAHearingUpdateDal.UpdateHearingSearch_LA(HBO, ref  Errs);
            }
            catch (Exception ex)
            {
               
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
                objLAHearingUpdateDal = null;
            }
        }
        public DataTable SearchCaseHearing_LA(HearingUpdate HBO, ref string Errs)
        {
            objLAHearingUpdateDal = new LAHearingUpdateDal();
            try
            {
                return objLAHearingUpdateDal.SearchCaseHearing_LA(HBO, ref Errs);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
                objLAHearingUpdateDal = null;
            }
        }
        public int InsertHearingdtl(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs)
        {
            try
            {
                objLAHearingUpdateDal = new LAHearingUpdateDal();
                return objLAHearingUpdateDal.InsertHearingdtl(HBO, dt_CaseStage, dt_SubCaseStage, ref  Errs);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }

        }

        public int InsertCaseStagedtl_LA(HearingUpdate HBO, DataTable dt_CaseStage, DataTable dt_SubCaseStage, ref string Errs)
        {
            try
            {
                objLAHearingUpdateDal = new LAHearingUpdateDal();
                return objLAHearingUpdateDal.InsertCaseStagedtl(HBO, dt_CaseStage, dt_SubCaseStage, ref  Errs);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
        public DataTable GetCaseStageByContractNo_LA(string ContractNo, ref string Err)
        {
            try
            {
                objLAHearingUpdateDal = new LAHearingUpdateDal();
                DataTable dt = objLAHearingUpdateDal.GetCaseStageByContractNo_LA(ContractNo, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseStageDtl_CSTSeq_LA(string ContractNo, string CaseTransaction_Seq, ref string Err)
        {
            try
            {
                objLAHearingUpdateDal = new LAHearingUpdateDal();
                DataTable dt = objLAHearingUpdateDal.Get_CaseStageDtl_CSTSeq_LA(ContractNo, CaseTransaction_Seq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckContractType(string ContractNo, ref string Err)
        {
            try
            {
                objLAHearingUpdateDal = new LAHearingUpdateDal();
                DataTable dt = objLAHearingUpdateDal.CheckContractType(ContractNo, ref Err);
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
