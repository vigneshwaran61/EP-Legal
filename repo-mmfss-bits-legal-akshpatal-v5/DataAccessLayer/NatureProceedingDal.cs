using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using BusinessObject;

namespace DataAccessLayer
{
    public class NatureProceedingDal
    {
        public NatureProceedingDal()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            { ExceptionLog.LogException(ex, ex.Source); }
        }

        string strConn;

        public int SaveNatureProceeding(NatureProceedings objNatureProceeding, ref string Err, ref string strSeq)
        {
            int Result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[13];

                param[0] = new SqlParameter("@NP_Name", objNatureProceeding.Name);
                param[1] = new SqlParameter("@NP_Discription", objNatureProceeding.Description);
                param[2] = new SqlParameter("@NP_Code", DBNull.Value);
                //param[3] = new SqlParameter("@f_Abr", objNatureProceeding.ABR);
                //param[4] = new SqlParameter("@f_Seq", objNatureProceeding.SEQ);
               // param[5] = new SqlParameter("@f_NatureProceeding_Seq", objNatureProceeding.SEQCODE);
                param[3] = new SqlParameter("@CreatedBy", objNatureProceeding.CreatedBy);
                param[4] = new SqlParameter("@CreatedIP", objNatureProceeding.CreatedIP);
                param[5] = new SqlParameter("@Active", objNatureProceeding.Active);
                param[6] = new SqlParameter("@SessionID", objNatureProceeding.SessionID);
                param[7] = new SqlParameter("@FormIDCode", objNatureProceeding.FormCode);
                param[8] = new SqlParameter("@CreatedByUName", objNatureProceeding.CreatedByUName);
                param[9] = new SqlParameter("@CreatedID", objNatureProceeding.CreatedID);
                param[10] = new SqlParameter("@CreatedType", objNatureProceeding.CreatedType);
                param[11] = new SqlParameter("@EndDate", objNatureProceeding.EndDate);
                param[12] = new SqlParameter("@f_NatureProceeding_Seq", SqlDbType.NVarChar, 100);
                param[12].Value = objNatureProceeding.SEQCODE;
                param[12].Direction = ParameterDirection.Output;

                // Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Insert", param);
                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Insert_V4", param);
                strSeq = param[12].Value.ToString();
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public int ModifiedNatureProceeding(NatureProceedings objNatureProceeding, ref string Err)
        {
            int Result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[12];
                param[0] = new SqlParameter("@NP_Name", objNatureProceeding.Name);
                param[1] = new SqlParameter("@NP_Discription", objNatureProceeding.Description);
                param[2] = new SqlParameter("@UpdatedBy", objNatureProceeding.UpdatedBy);
                param[3] = new SqlParameter("@UpdatedIP", objNatureProceeding.UpdatedIP);
                param[4] = new SqlParameter("@SEQCODE", objNatureProceeding.SEQCODE);
                param[5] = new SqlParameter("@Active", objNatureProceeding.Active);
                param[6] = new SqlParameter("@SessionID", objNatureProceeding.SessionID);
                param[7] = new SqlParameter("@FormIDCode", objNatureProceeding.FormCode);
                param[8] = new SqlParameter("@UpdatedByUName", objNatureProceeding.UpdatedByUName);
                param[9] = new SqlParameter("@Enddate", objNatureProceeding.EndDate);
                param[10] = new SqlParameter("@UpdatedID", objNatureProceeding.UpdatedID);
                param[11] = new SqlParameter("@UpdatedType", objNatureProceeding.UpdatedType);

                Result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Update", param);
                return Result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return Result;
            }
        }

        public DataTable IsExistNatureProceeding(NatureProceedings objNatureProceeding, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@var", objNatureProceeding.Name);
                param[1] = new SqlParameter("@SEL", objNatureProceeding.Code);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckNatureProceedingDetailsExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }



        public DataTable SearchNatureProceeding(NatureProceedings objNatureProceedings, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objNatureProceedings.Code))
                {
                    param[0] = new SqlParameter("@Code", objNatureProceedings.Code);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objNatureProceedings.Name))
                {
                    param[1] = new SqlParameter("@Name", objNatureProceedings.Name);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", objNatureProceedings.Name);

                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_SearchNatureOfProceeding", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetNPBYCode(NatureProceedings objNatureProceedings, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[1];
            sqlparam[0] = new SqlParameter("@SeqCode", objNatureProceedings.SEQCODE);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_View", sqlparam);
            try
            {
                return dSet.Tables[0];
            }
            catch(Exception ex) 
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                // throw;
            }
            finally
            {
            }
        }

        public DataTable CheckDependency(NatureProceedings objNatureProceeding, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NpCode", objNatureProceeding.Code);
                param[1] = new SqlParameter("@Value", objNatureProceeding.Val);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Check_natureproceedingDependency", param);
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
