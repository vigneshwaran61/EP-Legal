using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class TransferContractBAL
    {
        public TransferContractBAL()
        { }


        TransferContractDAL objTransferContractDAL = null;


        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                objTransferContractDAL = new TransferContractDAL();
                DataTable dt = objTransferContractDAL.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetValidContracts(TransferContractBO obj, ref string Err)
        {
            try
            {
                objTransferContractDAL = new TransferContractDAL();
                DataTable dt = objTransferContractDAL.GetValidContracts(obj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseList(string strnatureproc, string strAdvocateSeq, string nature_Seq, ref string Err)
        {
            try
            {
                objTransferContractDAL = new TransferContractDAL();
                DataTable dt = objTransferContractDAL.GetCaseList(strnatureproc, strAdvocateSeq, nature_Seq, ref Err);
                return dt;
            }
            catch(Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet InsertTransferContract(TransferContractBO objTransCont,  ref string Err, String XmlContType)
        {
            try
            {
                objTransferContractDAL = new TransferContractDAL();
                DataSet result = objTransferContractDAL.InsertTransferContract(objTransCont, ref Err, XmlContType);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertTransferContractStatus(TransferContractBO objTransCont, ref string Err, String Xml)
        {
            try
            {
                objTransferContractDAL = new TransferContractDAL();
                int result = objTransferContractDAL.InsertTransferContractStatus(objTransCont, ref Err, Xml);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
    }
}
