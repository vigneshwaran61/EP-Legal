using BusinessObject;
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
   public class CourtBranchMapDAL
    {
        string strConn;
        public CourtBranchMapDAL()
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
    
    public DataTable Save(Dictionary<string, string> paraList,ref string Err)
    {


        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        SqlParameter[] sqlparam = new SqlParameter[8];
        try
        {
            sqlparam[0] = new SqlParameter("@CourtName_Seq", Convert.ToString(paraList["CourtName_Seq"]));
            sqlparam[1] = new SqlParameter("@XMLUnMappedBranch", Convert.ToString(paraList["XMLUnMappedBranch"]));
            sqlparam[2] = new SqlParameter("@XMLMappedBranch", Convert.ToString(paraList["XMLMappedBranch"]));
            sqlparam[3] = new SqlParameter("@CreatedType", Convert.ToString(HttpContext.Current.Session["EntityTypeCode"]));
            sqlparam[4] = new SqlParameter("@CreatedBy", Convert.ToString(HttpContext.Current.Session["EntityCode"]));
            sqlparam[5] = new SqlParameter("@CreatedByUName", Convert.ToString(HttpContext.Current.Session["EntityName"]));
            sqlparam[6] = new SqlParameter("@CreatedIP", Convert.ToString(HttpContext.Current.Request.UserHostAddress));
            sqlparam[7] = new SqlParameter("@SessionID", Convert.ToString(HttpContext.Current.Session["SessionID"]));
              
            ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_SaveCourtBranchMapping_V4", sqlparam);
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
        public DataTable GetCourtType(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objCourtName.NatureProceedingCode);
                param[1] = new SqlParameter("@CaseDescription_Seq", objCourtName.CaseDescriptionCode);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_mst_Select", param);
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetState(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ValSel", objCourtName.ValSetID);
                param[1] = new SqlParameter("@ValState", objCourtName.StateID);
                param[2] = new SqlParameter("@ValDistrict", objCourtName.DistrictID);
                param[3] = new SqlParameter("@ValTaluk", objCourtName.TalukaID);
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
        public DataTable GetCaseDescription(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCourtName.NatureProceedingCode);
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
        public DataTable GetCourtName(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CourtType_Seq", objCourtName.CourtTypeCode);
                //param[1] = new SqlParameter("@State_ID", objCourtName.StateID);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_lgl_Get_CourtName_ByStateID_V4", param);
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataSet GetMappedUnmapped_Data(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CourtName_Seq", objCourtName.CourtName_Seq);
                param[1] = new SqlParameter("@State", objCourtName.StateID);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Lgl_Get_mapped_Court_JurBranch_V4", param);
                return dSet;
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
