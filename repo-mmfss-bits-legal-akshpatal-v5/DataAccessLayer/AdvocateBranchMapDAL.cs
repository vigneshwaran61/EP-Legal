//using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace DataAccessLayer
{
   public class AdvocateBranchMapDAL
    {
        string strConn = string.Empty;
        public AdvocateBranchMapDAL()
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
        public DataTable GetState(string ValSetID, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ValSel", ValSetID);
                param[1] = new SqlParameter("@ValState", DBNull.Value);
                param[2] = new SqlParameter("@ValDistrict", DBNull.Value);
                param[3] = new SqlParameter("@ValTaluk", DBNull.Value);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_GetGeographyIn_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetAdvocateName(string StateID,ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
               // param[0] = new SqlParameter("@Advocate_Seq", Advocate_Seq);
                param[0] = new SqlParameter("@State_ID", StateID);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_Get_AdvocateName_ByStateID_V4", param);
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataSet Get_AdvocateMappedUnmapped_Data(string Advocate_Seq, string StateID, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@AdvocateSeq", Advocate_Seq);
                param[1] = new SqlParameter("@State", StateID);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Lgl_Get_mapped_Advocate_JurBranch_V4", param);
                return dSet;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable Save(Dictionary<string, string> paraList, ref string Err)
        {


            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            SqlParameter[] sqlparam = new SqlParameter[8];
            try
            {
                sqlparam[0] = new SqlParameter("@AdvocateName_Seq", Convert.ToString(paraList["AdvocateName_Seq"]));
                sqlparam[1] = new SqlParameter("@XMLUnMappedBranch", Convert.ToString(paraList["XMLUnMappedBranch"]));
                sqlparam[2] = new SqlParameter("@XMLMappedBranch", Convert.ToString(paraList["XMLMappedBranch"]));
                sqlparam[3] = new SqlParameter("@CreatedType", Convert.ToString(HttpContext.Current.Session["EntityTypeCode"]));
                sqlparam[4] = new SqlParameter("@CreatedBy", Convert.ToString(HttpContext.Current.Session["EntityCode"]));
                sqlparam[5] = new SqlParameter("@CreatedByUName", Convert.ToString(HttpContext.Current.Session["EntityName"]));
                sqlparam[6] = new SqlParameter("@CreatedIP", Convert.ToString(HttpContext.Current.Request.UserHostAddress));
                sqlparam[7] = new SqlParameter("@SessionID", Convert.ToString(HttpContext.Current.Session["SessionID"]));

                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_SaveAdvocateBranchMapping_V4", sqlparam);
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {

                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            return dt;
        }
    }
}
