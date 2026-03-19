using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;
namespace BusinessAnalysis
{
    public class AdvocateMasterBal
    {

        public AdvocateMasterBal()
        { }

        AdvocateMasterDal objAdvocateMasterDal = null;

        public DataTable GetGeography(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetGeography(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetConstitution(ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetConstitution(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAdvocateType(ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetAdvocateType(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetFirmType(ref string Err)
        {
            objAdvocateMasterDal = new AdvocateMasterDal();
            DataTable dt = objAdvocateMasterDal.GetFirmType(ref Err);
            return dt;
        }
        public DataTable GetAdvocateDetails(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetAdvocateDetails(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetGLAdvocateDetails(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetGLAdvocateDetails(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetJuriAdvocateLink(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetJuriAdvocateLink(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }

        public DataTable SearchAdvocate(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.SearchAdvocate(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetGLCodeList(AdvocateMasters objAdvocateMaster, ref string Err)
        {

            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetGLCodeList(objAdvocateMaster, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetGLCodeList_UpdateAdvocate(string Name, string AD_Code, string LoginEntityId, ref string Err)
        {

            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetGLCodeList_UpdateAdvocate(Name, AD_Code, LoginEntityId, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckAdvocateCodeExist(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.CheckAdvocateCodeExist(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetGeoMapCodes(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetGeoMapCodes(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Insert(AdvocateMasters objAdvocate, out string ErrMsg, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.Insert(objAdvocate, out ErrMsg, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                ErrMsg = "";
                return null;
            }
        }

        public DataTable InsertTemp(AdvocateMasters objAdvocate, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.InsertTemp(objAdvocate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertJuris(AdvocateMasters objAdvocate, ref string Err)
        {
            int result = 0;
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                result = objAdvocateMasterDal.InsertJuris(objAdvocate, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        public int Update(AdvocateMasters objAdvocate, out string outMsg, ref string Err)
        {
            int result = 0;
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                result = objAdvocateMasterDal.Update(objAdvocate, out outMsg, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                outMsg = "";
                return result;
            }
        }

        public int UpdateTemp(AdvocateMasters objAdvocate, out string outMsg, ref string Err)
        {
            int result = 0;
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                result = objAdvocateMasterDal.Update(objAdvocate, out outMsg, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                outMsg = "";
                return result;
            }
        }

        public int UpdateJuridiction(AdvocateMasters objAdvocate, ref string Err)
        {
            int result = 0;
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                result = objAdvocateMasterDal.UpdateJuridiction(objAdvocate, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        //NIlesh Pawar :10062017
        public DataTable GetVendorDetails(AdvocateMasters objAdvocateMaster, string SearchText, ref int TotalRecord, int pageSize_, int StartPageIndex, ref string Err)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                DataTable dt = objAdvocateMasterDal.GetVendorDetails(objAdvocateMaster, SearchText, ref TotalRecord, pageSize_, StartPageIndex, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        //NIlesh Pawar :10062017
        public bool UpdateAdvocateACountInfo(AdvocateMasters objAdvocateMaster, ref string Msg)
        {
            try
            {
                objAdvocateMasterDal = new AdvocateMasterDal();
                return objAdvocateMasterDal.UpdateAdvocateACountInfo(objAdvocateMaster, ref Msg);

            }
            catch (Exception ex)
            {
                Msg = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }
        }
    }
}
