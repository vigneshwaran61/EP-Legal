using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BusinessObject;
using System.Data;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class CaseDescriptionBal
    {
        public CaseDescriptionBal()
        { }

        CaseDescriptionDal objCaseDescriptionDal = null;

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {

                objCaseDescriptionDal = new CaseDescriptionDal();
                DataTable dt = objCaseDescriptionDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Save(CaseDescriptions objCaseDescription, ref string Err, ref string SEQ)
        {
            int result = 0;

            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                result = objCaseDescriptionDal.Save(objCaseDescription, ref Err, ref SEQ);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }


        public int Modified(CaseDescriptions objCaseDescription, ref string Err)
        {
            int result = 0;
            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                result = objCaseDescriptionDal.Modified(objCaseDescription, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        public DataTable ExistCaseDescriptionDetails(CaseDescriptions objCaseDescription, ref string Err)
        {

            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                DataTable dt = objCaseDescriptionDal.ExistCaseDescriptionDetails(objCaseDescription, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable SearchCaseDescription(CaseDescriptions objCaseDescription, ref string Err)
        {
            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                DataTable dt = objCaseDescriptionDal.SearchCaseDescription(objCaseDescription, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable GetCaseDescription(CaseDescriptions objCaseDescription, ref string Err)
        {
            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                DataTable dt = objCaseDescriptionDal.GetCaseDescription(objCaseDescription, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable CheckDependency(CaseDescriptions objCaseDescription, ref string Err)
        {
            try
            {
                objCaseDescriptionDal = new CaseDescriptionDal();
                DataTable dt = objCaseDescriptionDal.CheckDependency(objCaseDescription, ref Err);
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
