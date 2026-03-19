using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class TransferCourtNameStatusBAL
    {
        public TransferCourtNameStatusBAL()
        { }


        TransferCourtNameStatusDAL objTransferContractStatusDAL = null;

        public DataTable GetTransCourtName(TransferCourtNameStatusBO transcourtnmobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferCourtNameStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetTransCourtName(transcourtnmobj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetReqContract(TransferCourtNameStatusBO transcourtnmobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferCourtNameStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetReqContract(transcourtnmobj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetApprDetails(TransferCourtNameStatusBO transcourtnmobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferCourtNameStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetApprDetails(transcourtnmobj, ref Err);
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
