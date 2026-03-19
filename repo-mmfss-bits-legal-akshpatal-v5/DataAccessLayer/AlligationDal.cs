using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using BusinessObject;

namespace DataAccessLayer
{
    public class AlligationDal
    {
        string strConn;
        public AlligationDal()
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
        public DataTable GetCaseDescription(Alligations objAlligation, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objAlligation.NatureProceedingCode);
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

        public int Save(Alligations objAlligation, ref string Err, ref string Sequence)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[23];
                param[0] = new SqlParameter("@NP_CODE", DBNull.Value);
                param[1] = new SqlParameter("@CD_CODE", DBNull.Value);
                param[2] = new SqlParameter("@ALL_Name", objAlligation.AllegationName);
                param[3] = new SqlParameter("@ALL_Desc", objAlligation.AllegationDesc);
                param[4] = new SqlParameter("@CreatedBy", objAlligation.CreatedBy);
                param[5] = new SqlParameter("@CreatedIP", objAlligation.CreatedIP);
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[6] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[6] = new SqlParameter("@Code", DBNull.Value);
                }
                param[7] = new SqlParameter("@Active", objAlligation.Active);
                param[8] = new SqlParameter("@SessionID", objAlligation.SessionID);
                param[9] = new SqlParameter("@f_Abr", objAlligation.AllAbr);
                param[10] = new SqlParameter("@f_Allegation_Seq", objAlligation.AllSequenceNo);
                param[11] = new SqlParameter("@FormIDCode", objAlligation.FormCode);
                param[12] = new SqlParameter("@CD_ID", DBNull.Value);
                param[13] = new SqlParameter("@f_Seq", objAlligation.Seq);
                param[14] = new SqlParameter("@NP_ID", DBNull.Value);
                param[15] = new SqlParameter("@NP_Sequence", objAlligation.NP_Seq);
                param[16] = new SqlParameter("@CD_Sequence", objAlligation.CD_Seq);
                param[17] = new SqlParameter("@CreatedByUname", objAlligation.CreatedByUName);
                param[18] = new SqlParameter("@CreatedID", objAlligation.CreatedID);
                param[19] = new SqlParameter("@CreatedType", objAlligation.CreatedType);
                param[20] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[21] = new SqlParameter("@IsSubAllegationMandate", objAlligation.IsSubAllegationMandate);
                param[22] = new SqlParameter("@SeqID", SqlDbType.VarChar, 50);
                param[22].Direction = ParameterDirection.Output;
                //result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Allegation_mst_Insert", param);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Allegation_mst_Insert_V4", param);
                Sequence = Convert.ToString(param[22].Value);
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
                SqlParameter[] param = new SqlParameter[21];
                param[0] = new SqlParameter("@ALL_ID", objAlligation.AllegationID);
                param[1] = new SqlParameter("@NP_ID", DBNull.Value);
                param[2] = new SqlParameter("@CD_ID", DBNull.Value);
                param[3] = new SqlParameter("@ALL_Name", objAlligation.AllegationName);
                param[4] = new SqlParameter("@ALL_Desc", objAlligation.AllegationDesc);
                param[5] = new SqlParameter("@UpdatedBy", objAlligation.UpdatedBy);
                param[6] = new SqlParameter("@UpdatedIP", objAlligation.UpdatedIP);
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[7] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[7] = new SqlParameter("@Code", DBNull.Value);
                }
                param[8] = new SqlParameter("@Active", objAlligation.Active);
                param[9] = new SqlParameter("@SessionID", objAlligation.SessionID);
                param[10] = new SqlParameter("@All_Sequence", objAlligation.AllSequenceNo);
                // param[11] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[11] = new SqlParameter("@FormIDCode", objAlligation.FormCode);
                param[12] = new SqlParameter("@NP_Code", DBNull.Value);
                param[13] = new SqlParameter("@CD_Code", DBNull.Value);
                param[14] = new SqlParameter("@CD_Sequence", objAlligation.CD_Seq);
                param[15] = new SqlParameter("@NP_Sequence", objAlligation.NP_Seq);
                param[16] = new SqlParameter("@UpdatedByUName", objAlligation.UpdatedByUName);
                param[17] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[18] = new SqlParameter("@UpdatedID", objAlligation.UpdatedID);
                param[19] = new SqlParameter("@UpdatedType", objAlligation.UpdatedType);
                param[20] = new SqlParameter("@IsSubAllegationMandate", objAlligation.IsSubAllegationMandate);

                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Allegation_mst_update", param);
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objAlligation.AllegationName))
                {
                    param[0] = new SqlParameter("@Name", objAlligation.AllegationName);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[1] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Allegation_Search", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ALL_Code", objAlligation.AllSequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Allegation_Select", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@var", objAlligation.AllegationName);
                param[1] = new SqlParameter("@SEL", objAlligation.Code);
                param[2] = new SqlParameter("@NatureProceeding_Seq", objAlligation.NP_Seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckAllegationDetailsExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        #region Sub Allegation

        public DataTable IsExist_sub_Allegation(Alligations objAlligation, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@var", objAlligation.SubAllegationName);
                param[1] = new SqlParameter("@SEL", objAlligation.Code);
                param[2] = new SqlParameter("@Mst_Allegation_Seq", objAlligation.AllSequenceNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_Check_sub_AllegationDetailsExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllegation_Details(Alligations objAlligation, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@NatureProceeding_Seq", objAlligation.NP_Seq);
                param[1] = new SqlParameter("@CaseDescription_Seq", objAlligation.CD_Seq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetAllegation_Details", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Save_SubAllegation(Alligations objAlligation, ref string Err,ref string strSeq)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[16];
                param[0] = new SqlParameter("@f_Abr", objAlligation.AllAbr);
                param[1] = new SqlParameter("@f_Seq", objAlligation.Seq);
                param[3] = new SqlParameter("@f_Mst_Allegation_Seq", objAlligation.AllSequenceNo);
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[4] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[4] = new SqlParameter("@Code", DBNull.Value);
                }
                param[5] = new SqlParameter("@ALL_Name", objAlligation.SubAllegationName);
                param[6] = new SqlParameter("@ALL_Desc", objAlligation.SubAllegationDesc);
                param[7] = new SqlParameter("@CreatedID", objAlligation.CreatedID);
                param[8] = new SqlParameter("@CreatedType", objAlligation.CreatedType);
                param[9] = new SqlParameter("@CreatedBy", objAlligation.CreatedBy);
                param[10] = new SqlParameter("@CreatedByUname", objAlligation.CreatedByUName);
                param[11] = new SqlParameter("@CreatedIP", objAlligation.CreatedIP);
                param[12] = new SqlParameter("@SessionID", objAlligation.SessionID);
                param[13] = new SqlParameter("@Active", objAlligation.Active);
                param[14] = new SqlParameter("@FormIDCode", objAlligation.FormCode);
                param[15] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[15] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[2] = new SqlParameter("@f_Sub_Allegation_Seq", SqlDbType.NVarChar,100);
                param[2].Value = objAlligation.SubAllSequenceNo;
                param[2].Direction = ParameterDirection.Output;
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "sub_Allegation_mst_Insert_v4", param);
                strSeq = param[2].Value.ToString();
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ALL_Code", objAlligation.SubAllSequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sub_Allegation_Select", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[13];
                param[0] = new SqlParameter("@f_Sub_Allegation_Seq", objAlligation.SubAllSequenceNo);
                param[1] = new SqlParameter("@f_Mst_Allegation_Seq", objAlligation.AllSequenceNo);
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[2] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[2] = new SqlParameter("@Code", DBNull.Value);
                }
                param[3] = new SqlParameter("@ALL_Name", objAlligation.SubAllegationName);
                param[4] = new SqlParameter("@ALL_Desc", objAlligation.SubAllegationDesc);
                param[5] = new SqlParameter("@EndDate", objAlligation.EndDate);
                param[6] = new SqlParameter("@UpdatedID", objAlligation.UpdatedID);
                param[7] = new SqlParameter("@UpdatedType", objAlligation.UpdatedType);
                param[8] = new SqlParameter("@UpdatedBy", objAlligation.UpdatedBy);
                param[9] = new SqlParameter("@UpdatedByUName", objAlligation.UpdatedByUName);
                param[10] = new SqlParameter("@UpdatedIP", objAlligation.UpdatedIP);
                param[11] = new SqlParameter("@Active", objAlligation.Active);

                param[12] = new SqlParameter("@FormIDCode", objAlligation.FormCode);

                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sub_Allegation_mst_update", param);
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objAlligation.SubAllegationName))
                {
                    param[0] = new SqlParameter("@Name", objAlligation.SubAllegationName);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objAlligation.Code))
                {
                    param[1] = new SqlParameter("@Code", objAlligation.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sub_Allegation_Search", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@f_Sub_Allegation_Seq", objAlligation.SubAllSequenceNo);
                param[1] = new SqlParameter("@SubAll_Name", objAlligation.SubAllegationName);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_Check_Update_sub_Allegation_dtl", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Allegation_Seq", objAlligation.AllSequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_NPCD_SubAllegation", param);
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
