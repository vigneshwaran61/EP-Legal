using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
   public class CaseClosureBAL
    {
        CaseClosureDAL obj = new CaseClosureDAL();
        public DataTable BindOrderpassed(ref string Err)
        {
       
            DataTable dt = obj.BindOrderpassed(ref Err);
            return dt;
        }
        public DataTable BindModeofDisposal(ref string Err)
        {
           
            DataTable dt = obj.BindModeofDisposal(ref Err);
            return dt;
        }
        public DataTable GetCaseRecordingDetail(string caseNo, ref string Err)
        {

            DataTable dt = obj.GetCaseRecordingDetail(caseNo, ref  Err);
            return dt;
        }
        public DataSet GetCaseClosureDetail(string caseNo, ref string Err)
        {

            DataSet dt = obj.GetCaseClosureDetail(caseNo, ref Err);
            return dt;
        }
        public DataSet GetCaseNo(string caseNo,ref string Err)
        {

            DataSet dt = obj.GetCaseNo( caseNo, ref Err);
            return dt;
        }
        
        public int InsertCaseClosure(CaseClosureBO objOrderUpdate, ref string Errs, string XmlDocType)
        {
           
            try
            {
                return obj.InsertCaseClosureData(objOrderUpdate, ref Errs, XmlDocType);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //  throw;
            }
            finally
            {
               // objOrderUpdatedDal = null;
            }
        }

        public DataTable GetDocType(ref string Err)
        {
            try
            { 
                return obj.GetDocType(ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
