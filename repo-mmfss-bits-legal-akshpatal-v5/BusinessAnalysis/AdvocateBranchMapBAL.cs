using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
   public class AdvocateBranchMapBAL
    {
        public AdvocateBranchMapBAL()
        {

        }
        public DataTable GetState(string ValSetID, ref string Err)
        {
            try
            {
                AdvocateBranchMapDAL objadvNameDal = new AdvocateBranchMapDAL();
                DataTable dt = objadvNameDal.GetState(ValSetID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAdvocateName(string StateID, ref string Err)
        {
            try
            {
                AdvocateBranchMapDAL objadvNameDal = new AdvocateBranchMapDAL();
                DataTable dt = objadvNameDal.GetAdvocateName(StateID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataSet Get_AdvocateMappedUnmapped_Data(string Advocate_Seq, string StateID, ref string Err)
        {
            try
            {
                AdvocateBranchMapDAL objadvNameDal = new AdvocateBranchMapDAL();
                DataSet dt = objadvNameDal.Get_AdvocateMappedUnmapped_Data(Advocate_Seq, StateID, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Save(Dictionary<string, string> paraList, ref string Err)
        {

            AdvocateBranchMapDAL objadvNameDal = new AdvocateBranchMapDAL();
            try
            {
                return objadvNameDal.Save(paraList, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
                objadvNameDal = null;
            }
        }
    }
}
