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
    public class SubAdvocateLinkDAL
    {
        string strConn;

        public SubAdvocateLinkDAL()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();

            }
            catch (Exception ex)
            { ExceptionLog.LogException(ex, ex.Source); }
        }


        public DataTable GetArbtratorDetils(string ArbtratorCode, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ArbitratorCode", ArbtratorCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Arbitrator_Dtl", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetSubAdvocates(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_SubAdvocates");
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet Get_SubAdv_Lnk(string ArbtratorCode, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@ArbitratorCode", ArbtratorCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Lnk_SubAdvToArb", param);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertSubAdvLnk(SubAdvocateLinkBO objSubAdvocateLinkBO, ref string Err)
        {
            int res = 0;
            SqlConnection conn = new SqlConnection(strConn);
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[13];
                sqlparam[0] = new SqlParameter("@SubAdv_lnk_Abr", objSubAdvocateLinkBO.Abr);
                sqlparam[1] = new SqlParameter("@SubAdv_lnk_Seq", objSubAdvocateLinkBO.Seq);
                sqlparam[2] = new SqlParameter("@SubAdv_lnkSeq", objSubAdvocateLinkBO.Sequence);
                sqlparam[3] = new SqlParameter("@SubAdvSeq", objSubAdvocateLinkBO.SubAdvocateCode);
                sqlparam[4] = new SqlParameter("@Advocate_Seq", objSubAdvocateLinkBO.ArbitratorCode);
                sqlparam[5] = new SqlParameter("@Active", true);
                sqlparam[6] = new SqlParameter("@CreatedID", objSubAdvocateLinkBO.CreatedId);
                sqlparam[7] = new SqlParameter("@CreatedType", objSubAdvocateLinkBO.CreatedType);
                sqlparam[8] = new SqlParameter("@CreatedBy", objSubAdvocateLinkBO.CreatedBy);
                sqlparam[9] = new SqlParameter("@CreatedIP", objSubAdvocateLinkBO.CreatedIP);
                sqlparam[10] = new SqlParameter("@FormID", objSubAdvocateLinkBO.FormIdCode);
                sqlparam[11] = new SqlParameter("@SessionID", objSubAdvocateLinkBO.SessionId);
                sqlparam[12] = new SqlParameter("@CreatedByUName", objSubAdvocateLinkBO.CreatedByUname);

                res = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "Usp_Insert_SubAdv_Lnk", sqlparam);

                return res;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int UpdateSubAdvLnk(SubAdvocateLinkBO objSubAdvocateLinkBO, ref string Err)
        {
            int res = 0;
            SqlConnection conn = new SqlConnection(strConn);
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[8];
                sqlparam[0] = new SqlParameter("@pk_SubAdv_lnk_Id", objSubAdvocateLinkBO.ID);
                sqlparam[1] = new SqlParameter("@AdvSeq", objSubAdvocateLinkBO.ArbitratorCode);
                sqlparam[2] = new SqlParameter("@Active", objSubAdvocateLinkBO.IsActive);
                sqlparam[3] = new SqlParameter("@UpdatedID", objSubAdvocateLinkBO.UpdatedId);
                sqlparam[4] = new SqlParameter("@UpdatedType", objSubAdvocateLinkBO.UpdatedType);
                sqlparam[5] = new SqlParameter("@UpdatedBy", objSubAdvocateLinkBO.UpdatedBy);
                sqlparam[6] = new SqlParameter("@UpdatedIP", objSubAdvocateLinkBO.UpdatedIP);
                sqlparam[7] = new SqlParameter("@UpdatedByUName", objSubAdvocateLinkBO.UpdatedBy);

                res = SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "Usp_Update_SubAdv_Lnk", sqlparam);

                return res;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
    }
}
