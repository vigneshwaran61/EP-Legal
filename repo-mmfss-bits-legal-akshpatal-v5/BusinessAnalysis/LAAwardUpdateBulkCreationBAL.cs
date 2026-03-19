using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{

    public class LAAwardUpdateBulkCreationBAL
    {
        LAAwardUpdateBulkCreationDAL objLAAwardUpdateBulkCreationDAL = null;

        public DataTable GethearingHdrSeq_DownLoad_LA(ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetHearingHdrSeq_DownLoad_LA(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllocHdrSeq_Award_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetAllocHdrSeq_Award_LA(objOrderUpdatesBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJudgementCategory_LA(ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetJudgementCategory_LA(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetContracts_DownLoad_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetContracts_DownLoad_LA(objOrderUpdatesBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAwardDate_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetAwardDate_LA(objOrderUpdatesBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetHearingHdrSeq_LA(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.GetHearingHdrSeq_LA(objOrderUpdatesBO, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        //public DataTable Get_CaseStageDetails(HearingUpdate HBO, ref string Err)
        //{
        //    objLAHearingUpdateBulkCreationDAL = new LAHearingUpdateBulkCreationDAL();
        //    DataTable dt = objLAHearingUpdateBulkCreationDAL.Get_CaseStageDetails(HBO, ref Err);
        //    return dt;
        //}

        public void InsertExcelUpDownloadLog(HearingUpdate HBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                objLAAwardUpdateBulkCreationDAL.InsertExcelUpDownloadLog(HBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // return null;
                // throw;
            }
        }

        public int InsertAwardQueue_Dtl(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                return objLAAwardUpdateBulkCreationDAL.InsertAwardQueue_Dtl(objOrderUpdatesBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                // throw;
            }
        }

        public void InsertComm_HdrLog(string TransactionId, string Type)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                objLAAwardUpdateBulkCreationDAL.InsertComm_HdrLog(TransactionId, Type);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // return null;
                // throw;
            }
        }

        public DataTable Download_Contracts_For_Order(OrderUpdates objOrderUpdatesBO, ref string Err)
        {
            try
            {
                objLAAwardUpdateBulkCreationDAL = new LAAwardUpdateBulkCreationDAL();
                DataTable dt = objLAAwardUpdateBulkCreationDAL.Download_Contracts_For_Order(objOrderUpdatesBO, ref Err);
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
