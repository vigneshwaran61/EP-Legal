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
    public class CourtTypeDal
    {
        string strConn;
        public CourtTypeDal()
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
        public int SaveCourtType(CourtTypes objCourtType, ref string Err, ref string strSeq)
        {
            int Result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[18];
                param[0] = new SqlParameter("@CT_Name", objCourtType.Name);
                param[1] = new SqlParameter("@Code", objCourtType.Code);
                param[2] = new SqlParameter("@f_Abr", objCourtType.ABR);
                param[3] = new SqlParameter("@f_Seq", objCourtType.SEQ);
                param[5] = new SqlParameter("@CT_Desc", objCourtType.Description);
                param[6] = new SqlParameter("@NatureProceeding_Seq", objCourtType.NatureProceedingCode);
                param[7] = new SqlParameter("@CaseDescription_Seq", objCourtType.CaseDescriptionCode);
                param[8] = new SqlParameter("@CreatedBy", objCourtType.CreatedBy);
                param[9] = new SqlParameter("@CreatedIP", objCourtType.CreatedIP);
                param[10] = new SqlParameter("@Active", objCourtType.Active);
                param[11] = new SqlParameter("@SessionID", objCourtType.SessionID);
                param[12] = new SqlParameter("@StartDate", objCourtType.StartDate);
                param[13] = new SqlParameter("@EndDate", objCourtType.EndDate);
                param[14] = new SqlParameter("@FormIDCode", objCourtType.FormCode);
                param[15] = new SqlParameter("@CreatedByUName", objCourtType.CreatedByUName);
                param[16] = new SqlParameter("@CreatedID", objCourtType.CreatedID);
                param[17] = new SqlParameter("@CreatedType", objCourtType.CreatedType);
                //param[18] = new SqlParameter("@CourtTypeCode", objCourtType.CourtTypeCode);
                //param[19] = new SqlParameter("@CourtTypeDesc", objCourtType.CourtTypeDesc);
                //param[20] = new SqlParameter("@CityTypeCode", objCourtType.CityTypeCode);
                //param[21] = new SqlParameter("@CityTypeDesc", objCourtType.CityTypeDesc);
                param[4] = new SqlParameter("@f_CourtType_Seq", SqlDbType.NVarChar, 100);
                param[4].Value = objCourtType.SEQCODE;
                param[4].Direction = ParameterDirection.Output;
                //Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CourtType_mst_Insert_V5", param);
                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CourtType_mst_Insert_V4", param);
                strSeq = param[4].Value.ToString();
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public DataTable CheckCourtTypeExist(CourtTypes objCourtType, ref string Err)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@CourtTypeName", objCourtType.Name);
                param[1] = new SqlParameter("@CourtTypeCode", objCourtType.Code);
                param[2] = new SqlParameter("@NatureProceeding_Seq", objCourtType.NatureProceedingCode);
                param[3] = new SqlParameter("@CaseDescription_Seq", objCourtType.CaseDescriptionCode);
                //param[4] = new SqlParameter("@CourtTypeLevel", objCourtType.CourtTypeCode);
                //param[5] = new SqlParameter("@CityTypeCode", objCourtType.CityTypeCode);
                //ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckCourtTypeExist_v1", param);//Modified By SS.
                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckCourtTypeExist", param);//Modified By SS.
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public int CourtTypeUpdate(CourtTypes objCourtType, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[15];
                param[0] = new SqlParameter("@CT_Name", objCourtType.Name);
                param[1] = new SqlParameter("@CT_Desc", objCourtType.Description);
                param[2] = new SqlParameter("@NatureProceeding_Seq", objCourtType.NatureProceedingCode);
                param[3] = new SqlParameter("@CaseDescription_Seq", objCourtType.CaseDescriptionCode);
                param[4] = new SqlParameter("@UpdatedBy", objCourtType.UpdatedBy);
                param[5] = new SqlParameter("@UpdatedIP", objCourtType.UpdatedIP);
                param[6] = new SqlParameter("@SEQCode", objCourtType.SEQCODE);
                param[7] = new SqlParameter("@Active", objCourtType.Active);
                param[8] = new SqlParameter("@StartDate", objCourtType.StartDate);
                param[9] = new SqlParameter("@EndDate", objCourtType.EndDate);
                param[10] = new SqlParameter("@SessionID", objCourtType.SessionID);
                param[11] = new SqlParameter("@FormIDCode", objCourtType.FormCode);
                param[12] = new SqlParameter("@UpdatedByUName", objCourtType.UpdatedByUName);
                param[13] = new SqlParameter("@UpdatedID", objCourtType.UpdatedID);
                param[14] = new SqlParameter("@UpdatedType", objCourtType.UpdatedType);
                //param[15] = new SqlParameter("@CourtTypeCode", objCourtType.CourtTypeCode);
                //param[16] = new SqlParameter("@CourtTypeDesc", objCourtType.CourtTypeDesc);
                //param[17] = new SqlParameter("@CityTypeCode", objCourtType.CityTypeCode);
                //param[18] = new SqlParameter("@CityTypeDesc", objCourtType.CityTypeDesc);
                //result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_CourtType_mst_update_v1", param);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CourtType_mst_update", param);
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

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SEQCODE", objCourtType.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_View", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objCourtType.Code))
                {
                    param[0] = new SqlParameter("@Code", objCourtType.Code);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objCourtType.Name))
                {
                    param[1] = new SqlParameter("@Name", objCourtType.Name);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", objCourtType.Name);

                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_SearchCourtType", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CT_Code", objCourtType.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Check_CourtTypeDependency", param);
                return ds.Tables[0];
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

        public DataTable GetCaseDescription(CourtTypes objCourtTypes, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCourtTypes.NatureProceedingCode);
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
    }
}
