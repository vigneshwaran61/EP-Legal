using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class CourtNameBal
    {

        public CourtNameBal()
        {

        }
        CourtNameDal objCourtNameDal = null;
        public DataTable GetCourtType(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetCourtType(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtLevel(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                //DataTable dt = objCourtNameDal.GetCourtLevel(objCourtName, ref Err);
                DataTable dt = null;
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
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetState(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CourtDetail(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.CourtDetail(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJuriCourtLink(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetJuriCourtLink(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckCourtExist(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.CheckCourtExist(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetGeoMapCodes(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetGeoMapCodes(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetSearchCourtName(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetSearchCourtName(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Insert(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.Insert(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertJuridiction(CourtNames objCourtName, ref string Err)
        {
            int Result = 0;
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                Result = objCourtNameDal.InsertJuridiction(objCourtName, ref Err);
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public int Update(CourtNames objCourtName, ref string Err)
        {

            int Result = 0;
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                Result = objCourtNameDal.Update(objCourtName, ref Err);
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public int UpdateJuridiction(CourtNames objCourtName, ref string Err)
        {
            int Result = 0;
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                Result = objCourtNameDal.UpdateJuridiction(objCourtName, ref Err);
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetNaturePreceding(ref Err);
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
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetCaseDescription(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_NPCD_CourtName(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.Get_NPCD_CourtName(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


       /* public DataTable GetCourtRelatedDetails(CourtNames objCourtName, ref string Err)
        {
            try
            {
                CourtNameDal objCourtNameDal = new CourtNameDal();
                DataTable dt = objCourtNameDal.GetCourtRelatedDetails(objCourtName, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }*/

    }
}
