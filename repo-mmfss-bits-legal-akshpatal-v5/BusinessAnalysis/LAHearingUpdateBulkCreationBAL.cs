using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{

    public class LAHearingUpdateBulkCreationBAL
    {
        LAHearingUpdateBulkCreationDAL objLAHearingUpdateBulkCreationDAL = null;

        public DataTable GetAllocHdrSeq_DownLoad_LA(string Advocate_seq, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                DataTable dt = objLAHearingUpdateBulkCreationDAL.GetAllocHdrSeq_DownLoad_LA(Advocate_seq, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public DataTable GetContracts_DownLoad_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                DataTable dt = objLAHearingUpdateBulkCreationDAL.GetContracts_DownLoad_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetHearingDate_LA(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                DataTable dt = objLAHearingUpdateBulkCreationDAL.GetHearingDate_LA(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CaseStageDetails(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                DataTable dt = objLAHearingUpdateBulkCreationDAL.Get_CaseStageDetails(HBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public void InsertExcelUpDownloadLog(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                objLAHearingUpdateBulkCreationDAL.InsertExcelUpDownloadLog(HBO, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               // return null;
            }
        }

        public int InserthearingQueue_Dtl(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                return objLAHearingUpdateBulkCreationDAL.InserthearingQueue_Dtl(HBO, ref Err);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public void InsertComm_HdrLog(string TransactionId, string Type)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                objLAHearingUpdateBulkCreationDAL.InsertComm_HdrLog(TransactionId, Type);
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
               // return null;
            }
        }

        public DataTable DownloadContractsForHearing(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
                DataTable dt = objLAHearingUpdateBulkCreationDAL.DownloadContractsForHearing(HBO, ref Err);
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
