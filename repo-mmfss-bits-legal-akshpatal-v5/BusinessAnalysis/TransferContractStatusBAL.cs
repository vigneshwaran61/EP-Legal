using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class TransferContractStatusBAL
    {
        public TransferContractStatusBAL()
        { }


        TransferContractStatusDAL objTransferContractStatusDAL = null;

        public DataTable GetTransContract(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferContractStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetTransContract(transcontractobj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetReqContract(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferContractStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetReqContract(transcontractobj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetApprDetails(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                objTransferContractStatusDAL = new TransferContractStatusDAL();
                DataTable dt = objTransferContractStatusDAL.GetApprDetails(transcontractobj, ref Err);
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
