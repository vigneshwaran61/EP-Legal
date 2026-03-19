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
    public class CaseDescriptionDal
    {
        string strConn;
        public CaseDescriptionDal()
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

        public int Save(CaseDescriptions objCaseDescription, ref string Err, ref string SEQID)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[19];
                if (objCaseDescription.NatureProceedingID == 0)
                {
                    param[0] = new SqlParameter("@NP_ID", DBNull.Value);
                }
                else
                {
                    param[0] = new SqlParameter("@NP_ID", objCaseDescription.NatureProceedingID);
                }
                if (!string.IsNullOrEmpty(objCaseDescription.NatureProceedingCode))
                {
                    param[1] = new SqlParameter("@NP_Code", objCaseDescription.NatureProceedingCode);
                }
                else
                {
                    param[1] = new SqlParameter("@NP_Code", DBNull.Value);
                }
                param[2] = new SqlParameter("@CD_Code", DBNull.Value);
                param[3] = new SqlParameter("@CD_Name", objCaseDescription.CaseDiscriptionName);
                param[4] = new SqlParameter("@CD_Detail", objCaseDescription.CaseDiscriptionDetail);
                param[5] = new SqlParameter("@CreatedBy", objCaseDescription.CreatedBy);
                param[6] = new SqlParameter("@CreatedIP", objCaseDescription.CreatedIP);
                param[7] = new SqlParameter("@Active", objCaseDescription.Active);
                param[8] = new SqlParameter("@SessionID", objCaseDescription.SessionID);
                param[9] = new SqlParameter("@f_abr", objCaseDescription.Abr);
                param[10] = new SqlParameter("@f_seq", objCaseDescription.Seq);
                param[11] = new SqlParameter("@FormIDCode", objCaseDescription.FormCode);
                param[12] = new SqlParameter("@f_casedescription_seq", objCaseDescription.SequenceNo);
                param[13] = new SqlParameter("@Natureproceeding_Seq", objCaseDescription.NatureProceedinseq);
                param[14] = new SqlParameter("@CreatedByUName", objCaseDescription.CreatedByUname);
                param[15] = new SqlParameter("@CreatedID", objCaseDescription.CreatedID);
                param[16] = new SqlParameter("@CreatedType", objCaseDescription.CreatedType);
                param[17] = new SqlParameter("@EndDate", objCaseDescription.EndDate);
                //result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseDescription_mst_Insert", param);
                param[18] = new SqlParameter("@CD_ID", SqlDbType.VarChar, 50);
                param[18].Direction = ParameterDirection.Output;

                param[18] = new SqlParameter("@CD_ID", SqlDbType.VarChar, 50);
                param[18].Direction = ParameterDirection.Output;
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_lgl_CaseDescription_mst_Insert_V4", param);
                SEQID  = Convert.ToString(param[18].Value);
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
                SqlParameter[] param = new SqlParameter[17];

                if (objCaseDescription.CaseDescriptionID == 0)
                {
                    param[0] = new SqlParameter("@CD_ID", DBNull.Value);
                }
                else
                {
                    param[0] = new SqlParameter("@CD_ID", objCaseDescription.CaseDescriptionID);
                }

                if (objCaseDescription.NatureProceedingID == 0)
                {
                    param[1] = new SqlParameter("@NP_ID", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@NP_ID", objCaseDescription.NatureProceedingID);
                }

                if (!string.IsNullOrEmpty(objCaseDescription.NatureProceedingCode))
                {
                    param[2] = new SqlParameter("@NP_Code", objCaseDescription.NatureProceedingCode);
                }
                else
                {
                    param[2] = new SqlParameter("@NP_Code", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objCaseDescription.CaseDescriptionCode))
                {
                    param[3] = new SqlParameter("@CD_Code", objCaseDescription.CaseDescriptionCode);
                }
                else
                {
                    param[3] = new SqlParameter("@CD_Code", DBNull.Value);
                }

                param[4] = new SqlParameter("@CD_Name", objCaseDescription.CaseDiscriptionName);
                param[5] = new SqlParameter("@CD_Detail", objCaseDescription.CaseDiscriptionDetail);
                param[6] = new SqlParameter("@UpdatedBy", objCaseDescription.UpdateBy);
                param[7] = new SqlParameter("@UpdatedIP", objCaseDescription.UpdatedIP);
                param[8] = new SqlParameter("@Active", objCaseDescription.Active);
                param[9] = new SqlParameter("@SessionID", objCaseDescription.SessionID);
                param[10] = new SqlParameter("@CaseDescriptionSeq", objCaseDescription.SequenceNo);
                param[11] = new SqlParameter("@natureProceedingSeq", objCaseDescription.NatureProceedinseq);
                param[12] = new SqlParameter("@FormIDCode", objCaseDescription.FormCode);
                param[13] = new SqlParameter("@UpdatedByUName", objCaseDescription.UpdatedByUName);
                param[14] = new SqlParameter("@EndDate", objCaseDescription.EndDate);
                param[15] = new SqlParameter("@UpdatedID", objCaseDescription.UpdatedID);
                param[16] = new SqlParameter("@UpdatedType", objCaseDescription.UpdatedType);

                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CaseDescription_mst_update", param);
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
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@var", objCaseDescription.CaseDiscriptionName);
                param[1] = new SqlParameter("@SEL", objCaseDescription.CaseDescriptionCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckCaseDescriptionDetailsExist", param);
                return ds.Tables[0];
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objCaseDescription.CaseDiscriptionName))
                {
                    param[0] = new SqlParameter("@Name", objCaseDescription.CaseDiscriptionName);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objCaseDescription.CaseDescriptionCode))
                {
                    param[1] = new SqlParameter("@Code", objCaseDescription.CaseDescriptionCode);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_Search", param);
                return ds.Tables[0];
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
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@Code", objCaseDescription.CaseDescriptionCode);
                DataSet result = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_Select", sqlparam);
                return result.Tables[0];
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
                SqlParameter[] sqlparam = new SqlParameter[2];
                sqlparam[0] = new SqlParameter("@CD_Code", objCaseDescription.CaseDescriptionCode);
                sqlparam[1] = new SqlParameter("@Value", objCaseDescription.Val);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Check_CaseDescriptionDependency", sqlparam);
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
