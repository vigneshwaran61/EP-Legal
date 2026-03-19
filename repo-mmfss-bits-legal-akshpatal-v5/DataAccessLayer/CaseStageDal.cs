using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using BusinessObject;
//using Microsoft.ApplicationBlocks.Data;

namespace DataAccessLayer
{
    public class CaseStageDal
    {
        string strConn;
        public CaseStageDal()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
                return ds.Tables[0];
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
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_mst_Select");
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@var", objCaseStage.Name);
                param[1] = new SqlParameter("@SEL", objCaseStage.Code);
                param[2] = new SqlParameter("@NatureProceeding_Seq", objCaseStage.NP_Sequence);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckCaseStagesDetailsExist", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCaseStage.NatureProceedingCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_mst_SelectID", param);
                return ds.Tables[0];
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
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_Judgement");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int Save(CaseStages objCaseStage, ref string Err, ref string strSeq)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[18];

                //   param[0] = new SqlParameter("@NP_Code", DBNull.Value);

                param[0] = new SqlParameter("@NP_Sequence", objCaseStage.NP_Sequence);
                // param[2] = new SqlParameter("@NP_ID",Convert.ToInt32(objCaseStage.NatureProceedingID));
                //param[3] = new SqlParameter("@CD_Code", objCaseStage.CaseDescriptionCode);
                param[1] = new SqlParameter("@CD_Sequence", objCaseStage.CD_Sequence);
                //param[5] = new SqlParameter("@CD_ID",Convert.ToInt32(objCaseStage.CaseDescriptionID));
                param[2] = new SqlParameter("@CSTG_Name", objCaseStage.Name);
                param[3] = new SqlParameter("@CSTG_Discription", objCaseStage.Details);
                param[4] = new SqlParameter("@CreatedBy", objCaseStage.CreatedBy);
                param[5] = new SqlParameter("@CreatedIP", objCaseStage.CreatedIP);

                param[6] = new SqlParameter("@Active", objCaseStage.Active);
                param[7] = new SqlParameter("@SessionID", objCaseStage.SessionID);
                param[8] = new SqlParameter("@FormIDCode", objCaseStage.FormCode);
                param[10] = new SqlParameter("@Abr", objCaseStage.Abr);
                param[11] = new SqlParameter("@Seq", objCaseStage.Seq1);
                param[12] = new SqlParameter("@CreatedByUName", objCaseStage.CreatedByUName);
                param[13] = new SqlParameter("@JudgeID", objCaseStage.JudgeID);
                param[14] = new SqlParameter("@Code", DBNull.Value);
                param[15] = new SqlParameter("@CreatedID", objCaseStage.CreatedID);
                param[16] = new SqlParameter("@CreatedType", objCaseStage.CreatedType);
                param[17] = new SqlParameter("@EndDate", objCaseStage.EndDate);
                param[9] = new SqlParameter("@SequenceNo", SqlDbType.NVarChar, 100);
                param[9].Value = objCaseStage.SequenceNo;
                param[9].Direction = ParameterDirection.Output;
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseStages_mst_Insert_V4", param);
                strSeq = param[9].Value.ToString();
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
                SqlParameter[] param = new SqlParameter[18];
                // param[0] = new SqlParameter("@CSTG_ID", objCaseStage.CaseStageID);
                param[0] = new SqlParameter("@NP_Code", DBNull.Value);
                param[1] = new SqlParameter("@CD_Code", DBNull.Value);
                param[2] = new SqlParameter("@CSTG_Name", objCaseStage.Name);
                param[3] = new SqlParameter("@CSTG_Discription", objCaseStage.Details);
                param[4] = new SqlParameter("@UpdatedBy", objCaseStage.UpdatedBy);
                param[5] = new SqlParameter("@UpdatedIP", objCaseStage.UpdatedIP);
                param[6] = new SqlParameter("@Code", objCaseStage.Code);
                param[7] = new SqlParameter("@Active", objCaseStage.Active);
                param[8] = new SqlParameter("@SessionID", objCaseStage.SessionID);
                param[9] = new SqlParameter("@FormIDCode", objCaseStage.FormCode);
                param[10] = new SqlParameter("@NP_Sequence", objCaseStage.NP_Sequence);
                param[11] = new SqlParameter("@CD_Sequence", objCaseStage.CD_Sequence);
                param[12] = new SqlParameter("@NP_ID", DBNull.Value);
                param[13] = new SqlParameter("@CD_ID", DBNull.Value);
                param[14] = new SqlParameter("@UpdatedByUName", objCaseStage.UpdatedByUName);
                param[15] = new SqlParameter("@EnDate", objCaseStage.EndDate);
                param[16] = new SqlParameter("@UpdatedID", objCaseStage.UpdatedID);
                param[17] = new SqlParameter("@UpdatedType", objCaseStage.UpdatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseStages_mst_update", param);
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objCaseStage.Name))
                {
                    param[0] = new SqlParameter("@strName", objCaseStage.Name);
                }
                else
                {
                    param[0] = new SqlParameter("@strName", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objCaseStage.Code))
                {
                    param[1] = new SqlParameter("@strCode", objCaseStage.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@strCode", DBNull.Value);
                }

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseStage_Search", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CODE", objCaseStage.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseStages_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }


        }

        #region Sub CASESTAGE

        public DataTable Get_CASESTAGE_Details(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objCaseStage.NP_Sequence);
                param[1] = new SqlParameter("@CaseDescription_Seq", objCaseStage.CD_Sequence);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_CASESTAGE_Details", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable IsExist_Sub_CaseStages(CaseStages objCaseStage, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@var", objCaseStage.Name);
                param[1] = new SqlParameter("@SEL", objCaseStage.Code);
                param[2] = new SqlParameter("@MstCaseStage_Seq", objCaseStage.MstCaseStage_Seq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_Check_Sub_CaseStagesDetailsExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public int Save_Sub_CaseStages_mst(CaseStages objCaseStage, ref string Err, ref string strSEQ)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[17];
                param[0] = new SqlParameter("@f_Abr", objCaseStage.Abr);
                param[1] = new SqlParameter("@f_Seq", objCaseStage.Seq1);
                param[3] = new SqlParameter("@f_MstCaseStage_Seq", objCaseStage.MstCaseStage_Seq);
                param[4] = new SqlParameter("@Code", objCaseStage.Code);
                param[5] = new SqlParameter("@CSTG_Name", objCaseStage.Name);
                param[6] = new SqlParameter("@CSTG_Discription", objCaseStage.Details);
                param[7] = new SqlParameter("@CreatedID", objCaseStage.CreatedID);
                param[8] = new SqlParameter("@CreatedType", objCaseStage.CreatedType);
                param[9] = new SqlParameter("@CreatedBy", objCaseStage.CreatedBy);
                param[10] = new SqlParameter("@CreatedIP", objCaseStage.CreatedIP);
                param[11] = new SqlParameter("@FormID", objCaseStage.FormCode);
                param[12] = new SqlParameter("@SessionID", objCaseStage.SessionID);
                param[13] = new SqlParameter("@Active", objCaseStage.Active);
                param[14] = new SqlParameter("@FormIDCode", objCaseStage.FormCode);
                param[15] = new SqlParameter("@CreatedByUName", objCaseStage.CreatedByUName);
                param[16] = new SqlParameter("@EndDate", objCaseStage.EndDate);
                param[2] = new SqlParameter("@f_SubCaseStage_Seq", SqlDbType.NVarChar, 100);
                param[2].Value = objCaseStage.SequenceNo;
                param[2].Direction = ParameterDirection.Output;
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sub_CaseStages_mst_Insert_V4", param);
                strSEQ = param[2].Value.ToString();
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CODE", objCaseStage.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sub_CaseStages_Select", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[12];

                param[0] = new SqlParameter("@f_SubCaseStage_Seq", objCaseStage.SequenceNo);
                param[1] = new SqlParameter("@f_MstCaseStage_Seq", objCaseStage.MstCaseStage_Seq);
                param[2] = new SqlParameter("@Code", objCaseStage.Code);
                param[3] = new SqlParameter("@CSTG_Name", objCaseStage.Name);
                param[4] = new SqlParameter("@CSTG_Discription", objCaseStage.Details);
                param[5] = new SqlParameter("@End_Date", objCaseStage.EndDate);
                param[6] = new SqlParameter("@UpdatedID", objCaseStage.UpdatedID);
                param[7] = new SqlParameter("@UpdatedType", objCaseStage.UpdatedType);
                param[8] = new SqlParameter("@UpdatedBy", objCaseStage.UpdatedBy);
                param[9] = new SqlParameter("@UpdatedIP", objCaseStage.UpdatedIP);
                param[10] = new SqlParameter("@Active", objCaseStage.Active);
                param[11] = new SqlParameter("@UpdatedByUName", objCaseStage.UpdatedByUName);


                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sub_CaseStages_mst_update", param);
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
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@f_SubCaseStage_Seq", objCaseStage.SequenceNo);
                param[1] = new SqlParameter("@SubCSTG_Name", objCaseStage.Name);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_Check_Update_Sub_CaseStage_dtl", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objCaseStage.Name))
                {
                    param[0] = new SqlParameter("@strName", objCaseStage.Name);
                }
                else
                {
                    param[0] = new SqlParameter("@strName", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objCaseStage.Code))
                {
                    param[1] = new SqlParameter("@strCode", objCaseStage.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@strCode", DBNull.Value);
                }

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sub_CaseStage_Search", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseStage_Seq", objCaseStage.MstCaseStage_Seq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_NPCD_SubCaseStage", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #endregion
    }
}
