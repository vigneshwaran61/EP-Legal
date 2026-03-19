using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;

namespace BusinessAnalysis
{

    public class CourtTypesBal
    {
        CourtTypeDal objCourtTypeDal = null;

        public CourtTypesBal()
        { }

        public DataTable CheckCourtTypeExist(CourtTypes objCourtType, ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.CheckCourtTypeExist(objCourtType, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int SaveCourtType(CourtTypes objCourtType, ref string Err, ref string strSeq)
        {
            int result = 0;
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                result = objCourtTypeDal.SaveCourtType(objCourtType, ref Err, ref strSeq);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        public int CourtTypeUpdate(CourtTypes objCourtType, ref string Err)
        {
            int result = 0;
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                result = objCourtTypeDal.CourtTypeUpdate(objCourtType, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        public DataTable CourtTypeView(CourtTypes objCourtType, ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.CourtTypeView(objCourtType, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetSearchCourtType(CourtTypes objCourtType, ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.GetSearchCourtType(objCourtType, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckDependency(CourtTypes objCourtType, ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.CheckDependency(objCourtType, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDescription(CourtTypes objCourtTypes, ref string Err)
        {
            try
            {
                objCourtTypeDal = new CourtTypeDal();
                DataTable dt = objCourtTypeDal.GetCaseDescription(objCourtTypes, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        //public DataTable checkCourtLevel(CourtTypes objCourtTypes,ref String Err)
        //{
        //    try
        //    {
        //        objCourtTypeDal = new CourtTypeDal();
        //        DataTable dt = objCourtTypeDal.checkCourtLevel(objCourtTypes, ref Err);
        //        return dt;
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}
    }
}
