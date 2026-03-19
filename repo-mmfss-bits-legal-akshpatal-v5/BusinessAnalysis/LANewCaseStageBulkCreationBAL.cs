using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{

    public class LANewCaseStageBulkCreationBAL
    {
        LANewCaseStageBulkCreationDAL objLACSBulkCreationDAL = null;

        public DataTable GetAllocHdrSeq(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetAllocHdrSeq(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseSeq_DL_Hearing_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetCaseSeq_DL_Hearing_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContracts(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetContracts(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractsAllocated(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetContractsAllocated(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseStage_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetCaseStage_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_SubCaseStage_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.Get_SubCaseStage_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStageQueue_Dtl(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                return objLACSBulkCreationDAL.InsertCaseStageQueue_Dtl(HBO, dtFileupload, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int InsertCaseStageQueue_Dtl_Multi_Allocation(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                return objLACSBulkCreationDAL.InsertCaseStageQueue_Dtl_Multi_Allocation(HBO, dtFileupload, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public DataTable CaseStageCodeExist(string CaseStageCode, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.CaseStageCodeExist(CaseStageCode, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseTran_Dtl(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.Get_CaseTran_Dtl(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDocument_Config(string DocOption, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetDocument_Config(DocOption, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public void InsertComm_HdrLog(string TransactionId, string Type)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                objLACSBulkCreationDAL.InsertComm_HdrLog(TransactionId, Type);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
             
            }
        }

        #region New CaseStage Migration

        public DataTable GetContractsMigrated(HearingUpdate HBO, ref string Err)
        {
            objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
            DataTable dt = objLACSBulkCreationDAL.GetContractsMigrated(HBO, ref Err);
            return dt;
        }

        public DataTable GetRateRevision(HearingUpdate HBO, ref string Err)
        {
            objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
            DataTable dt = objLACSBulkCreationDAL.GetRateRevision(HBO, ref Err);
            return dt;
        }

        public int InsertCaseStageQueue_Dtl_Multi_Allocation_MIG(HearingUpdate HBO, DataTable dtFileupload, ref string Err)
        {
            objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
            return objLACSBulkCreationDAL.InsertCaseStageQueue_Dtl_Multi_Allocation_MIG(HBO, dtFileupload, ref Err);
        }

        public DataTable CaseStageCodeExist_MIG(string CaseStageCode, ref string Err)
        {
            objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
            DataTable dt = objLACSBulkCreationDAL.CaseStageCodeExist_MIG(CaseStageCode, ref Err);
            return dt;
        }
        #endregion

        public DataTable Get_Adv_Dtl(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.Get_Adv_Dtl(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContractsToDownload(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationDAL = new LANewCaseStageBulkCreationDAL();
                DataTable dt = objLACSBulkCreationDAL.GetContractsToDownload(HBO, ref Err);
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
