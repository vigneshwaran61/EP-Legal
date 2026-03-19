using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class TransferCourtNameBAL
    {
        public TransferCourtNameBAL()
        { }


        TransferCourtNameDAL objTransferCourtNameDAL = null;


        public DataTable GetNaturePreceding()
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetNaturePreceding();
                return dt;
            }
            catch (Exception ex)
            {
                //Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDescriptionByNPCode(TransferCourtNameBO objTransferCourtNm, ref string Err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetCaseDescriptionByNPCode(objTransferCourtNm, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJurisdictionByUser(TransferCourtNameBO objTransferCourtName, ref string Err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetJurisdictionByUser(objTransferCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtName(TransferCourtNameBO objTransferCourtName, ref string err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetCourtName(objTransferCourtName, ref err);
                return dt;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtType(TransferCourtNameBO objTransferCourtName, ref string Err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetCourtType(objTransferCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseList(string NatureProc, string CaseDesc, string JuridictionBranch, string CourtType, string CourtName, ref string Err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetCaseList(NatureProc, CaseDesc, JuridictionBranch, CourtType, CourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetValidContracts(TransferCourtNameBO obj, ref string Err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable dt = objTransferCourtNameDAL.GetValidContracts(obj, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public DataSet InsertTransferCourtName(TransferCourtNameBO objTransCont, ref string err, string xmlContType)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataSet result = objTransferCourtNameDAL.InsertTransferCourtName(objTransCont, ref err, xmlContType);
                return result;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetTransCourtName(TransferCourtNameBO objTransferCourtNameBO, ref string err)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                DataTable result = objTransferCourtNameDAL.GetTransCourtName(objTransferCourtNameBO, ref err);
                return result;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertTransferCourtNameStatus(TransferCourtNameBO objTransCont, ref string err, string xml)
        {
            try
            {
                objTransferCourtNameDAL = new TransferCourtNameDAL();
                int result = objTransferCourtNameDAL.InsertTransferCourtNameStatus(objTransCont, ref err, xml);
                return result;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        //public DataTable GetCaseList(string strnatureproc, string strAdvocateSeq, string nature_Seq, ref string Err)
        //{
        //    try
        //    {
        //        objTransferContractDAL = new TransferContractDAL();
        //        DataTable dt = objTransferContractDAL.GetCaseList(strnatureproc, strAdvocateSeq, nature_Seq, ref Err);
        //        return dt;
        //    }
        //    catch(Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}

        //public DataSet InsertTransferContract(TransferContractBO objTransCont,  ref string Err, String XmlContType)
        //{
        //    try
        //    {
        //        objTransferContractDAL = new TransferContractDAL();
        //        DataSet result = objTransferContractDAL.InsertTransferContract(objTransCont, ref Err, XmlContType);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}

        //public int InsertTransferContractStatus(TransferContractBO objTransCont, ref string Err, String Xml)
        //{
        //    try
        //    {
        //        objTransferContractDAL = new TransferContractDAL();
        //        int result = objTransferContractDAL.InsertTransferContractStatus(objTransCont, ref Err, Xml);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return 0;
        //    }
        //}
    }
}
