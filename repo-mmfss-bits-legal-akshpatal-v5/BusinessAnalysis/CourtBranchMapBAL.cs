using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class CourtBranchMapBAL
    {
        public CourtBranchMapBAL()
        {

        }
        public DataTable GetCourtType(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataTable dt = objCourtBranchMapDal.GetCourtType(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataTable dt = objCourtBranchMapDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescription(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataTable dt = objCourtBranchMapDal.GetCaseDescription(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetState(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataTable dt = objCourtBranchMapDal.GetState(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCourtName(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataTable dt = objCourtBranchMapDal.GetCourtName(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataSet GetMappedUnmapped_Data(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtBranchMapDAL objCourtBranchMapDal = new CourtBranchMapDAL();
                DataSet dt = objCourtBranchMapDal.GetMappedUnmapped_Data(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Save(Dictionary<string, string> paraList,ref string Err)
        {

            CourtBranchMapDAL CBDAL = new CourtBranchMapDAL();
            try
            {
                return CBDAL.Save(paraList,ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {
                CBDAL = null;
            }
        }
    }
}
