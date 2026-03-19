using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{
    public class AllegationBal
    {
        public AllegationBal()
        { }

        AlligationDal objAlligationDal = null;

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetCaseDescription(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.GetCaseDescription(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Save(Alligations objAlligation, ref string Err, ref string Sequence)
        {
            int result = 0;
            try
            {
                objAlligationDal = new AlligationDal();
                result = objAlligationDal.Save(objAlligation, ref Err, ref Sequence);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public int Modified(Alligations objAlligation, ref string Err)
        {
            int result = 0;

            try
            {
                objAlligationDal = new AlligationDal();
                result = objAlligationDal.Modified(objAlligation, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable SearchAllegation(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.SearchAllegation(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAllegationByCode(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.GetAllegationByCode(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable IsExistAllegation(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.IsExistAllegation(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #region Sub Allegation

        public DataTable IsExist_sub_Allegation(Alligations objAlligation, ref string Err)
        {
            try
            {

                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.IsExist_sub_Allegation(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAllegation_Details(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.GetAllegation_Details(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Save_SubAllegation(Alligations objAlligation, ref string Err,ref string strSEQ)
        {
            int result = 0;
            try
            {
                objAlligationDal = new AlligationDal();
                result = objAlligationDal.Save_SubAllegation(objAlligation, ref Err,ref strSEQ);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable Get_Sub_AllegationByCode(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.Get_Sub_AllegationByCode(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Modified_SubAllegation(Alligations objAlligation, ref string Err)
        {
            int result = 0;

            try
            {
                objAlligationDal = new AlligationDal();
                result = objAlligationDal.Modified_SubAllegation(objAlligation, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable Search_Sub_Allegation(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.Search_Sub_Allegation(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Check_Update_sub_Allegation_dtl(Alligations objAlligation, ref string Err)
        {
            try
            {
                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.Check_Update_sub_Allegation_dtl(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_NPCD_SubAllegation(Alligations objAlligation, ref string Err)
        {
            try
            {

                objAlligationDal = new AlligationDal();
                DataTable dt = objAlligationDal.Get_NPCD_SubAllegation(objAlligation, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #endregion
    }
}
