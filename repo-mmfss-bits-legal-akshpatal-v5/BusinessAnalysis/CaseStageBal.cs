using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{
    public class CaseStageBal
    {
        public CaseStageBal()
        { }
        CaseStageDal objCaseStageDal = null;


        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.GetNaturePreceding(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescription(ref string Err)
        {
            try
            {

                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.GetCaseDescription(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable IsExistCaseStages(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.IsExistCaseStages(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int Save(CaseStages objCaseStage, ref string Err, ref string strSeq)
        {
            int result = 0;
            try
            {
                objCaseStageDal = new CaseStageDal();
                result = objCaseStageDal.Save(objCaseStage, ref Err, ref strSeq);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }
        public int Modified(CaseStages objCaseStage, ref string Err)
        {
            int result = 0;
            try
            {
                objCaseStageDal = new CaseStageDal();
                result = objCaseStageDal.Modified(objCaseStage, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }
        public DataTable SearchCaseStage(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.SearchCaseStage(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseStageDetail(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.GetCaseStageDetail(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescriptionCode(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.GetCaseDescriptionCode(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJudgementCategory(ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.GetJudgementCategory(ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #region sub CaseStage

        public DataTable IsExist_Sub_CaseStages(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.IsExist_Sub_CaseStages(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_CASESTAGE_Details(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.Get_CASESTAGE_Details(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Save_Sub_CaseStages_mst(CaseStages objCaseStage, ref string Err, ref string strSEQ)
        {
            int result = 0;
            try
            {
                objCaseStageDal = new CaseStageDal();
                result = objCaseStageDal.Save_Sub_CaseStages_mst(objCaseStage, ref Err, ref strSEQ);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable Get_Sub_CaseStageDetail(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.Get_Sub_CaseStageDetail(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Modified_Sub_CaseStage(CaseStages objCaseStage, ref string Err)
        {
            int result = 0;
            try
            {
                objCaseStageDal = new CaseStageDal();
                result = objCaseStageDal.Modified_Sub_CaseStage(objCaseStage, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable Check_Update_Sub_CaseStage_dtl(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.Check_Update_Sub_CaseStage_dtl(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Search_Sub_CaseStage(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.Search_Sub_CaseStage(objCaseStage, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable Get_NPCD_SubCaseStage(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                objCaseStageDal = new CaseStageDal();
                DataTable dt = objCaseStageDal.Get_NPCD_SubCaseStage(objCaseStage, ref Err);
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
