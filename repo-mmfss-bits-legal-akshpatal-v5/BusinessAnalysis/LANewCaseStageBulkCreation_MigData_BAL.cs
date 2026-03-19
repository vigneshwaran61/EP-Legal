using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{

    public class LANewCaseStageBulkCreationMigDataBAL
    {
        LANewCaseStageBulkCreationMigDataDAL objLACSBulkCreationMigDataDAL = null;

        public DataTable GetAllocHdrSeq(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetAllocHdrSeq(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetCaseSeq_DL_Hearing_LA(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetContracts(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetContractsAllocated(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetCaseStage_LA(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.Get_SubCaseStage_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseStageQueue_Dtl(HearingUpdate HBO, DataTable dtFileupload,ref string Err)
        {
            try
            {
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                return objLACSBulkCreationMigDataDAL.InsertCaseStageQueue_Dtl(HBO, dtFileupload, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int InsertCaseStageQueue_Dtl_Multi_Allocation(HearingUpdate HBO,DataTable dtFileupload, ref string Err)
        {
            try
            {
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                return objLACSBulkCreationMigDataDAL.InsertCaseStageQueue_Dtl_Multi_Allocation(HBO, dtFileupload, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.CaseStageCodeExist(CaseStageCode, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.Get_CaseTran_Dtl(HBO, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                DataTable dt = objLACSBulkCreationMigDataDAL.GetDocument_Config(DocOption, ref Err);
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
                objLACSBulkCreationMigDataDAL = new LANewCaseStageBulkCreationMigDataDAL();
                objLACSBulkCreationMigDataDAL.InsertComm_HdrLog(TransactionId, Type);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
             
            }
        }
    
    }
}
