using BusinessObject;
//using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DataAccessLayer
{
   public class CaseClosureDAL
    {
        string strConn;
        public CaseClosureDAL()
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

        public DataSet GetCaseClosureDetail(string CaseNo, ref string Err)
        {
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseNo", CaseNo);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_Closure_Dtl_V4", param);
            try
            {
                return dSet;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }
        public DataTable GetCaseRecordingDetail(string CaseNo, ref string Err)
        {
            object result;
            DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseNo", CaseNo);
            //param[1] = new SqlParameter("@NatureProceeding_Seq", HBO.NatureProceedingCode);
            //param[2] = new SqlParameter("@CaseDescription_Seq", HBO.CaseDescriptionCode);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_Get_CaseRedording_Dtl_V4", param);
            try
            {
                return dSet.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }
        public DataSet GetCaseNo(string CaseNo, ref string Err)
        {
            object result;
           DataSet dSet = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CaseNo", CaseNo);
            //param[1] = new SqlParameter("@NatureProceeding_Seq", HBO.NatureProceedingCode);
            //param[2] = new SqlParameter("@CaseDescription_Seq", HBO.CaseDescriptionCode);
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_IsOrderUpdate_V4", param);
            try
            {
                return dSet;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable GetDocType(ref string Err)
        {
            DataSet dSet = new DataSet();
            dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_Lgl_DocType_Mst_V4");
            try
            {
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
            finally
            {

            }
        }

        public DataTable BindModeofDisposal(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_ModeofDisposalType_Mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }



        public DataTable BindOrderpassed(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_OrderPassedinType_Mst_Select_v4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertCaseClosureData(CaseClosureBO objCaseClosure,  ref string Errs, string docXML)
        {
         
            SqlConnection conn = new SqlConnection(strConn);

            int intHearingID = 0;
           
            string[] strRes = new string[2];
            try
            {
                conn.Open();
                ///sqltrn = conn.BeginTransaction();

                SqlParameter[] sqlparam = new SqlParameter[20];
                sqlparam[0] = new SqlParameter("@f_Status", objCaseClosure.Status);
                sqlparam[1] = new SqlParameter("@DisposalDate", objCaseClosure.DisposalDate);
                sqlparam[2] = new SqlParameter("@XmlDocType", docXML);
                //sqlparam[2] = new SqlParameter("@Dummy", objCaseClosure.Dummy);
                sqlparam[3] = new SqlParameter("@ModeofDisposalCode", objCaseClosure.ModeofDisposalCode);
                sqlparam[4] = new SqlParameter("@ModeofDisposalName", objCaseClosure.ModeofDisposalName);
               
                sqlparam[5] = new SqlParameter("@OrderPassedinCode", objCaseClosure.OrderPassedinCode);

                sqlparam[6] = new SqlParameter("@OrderPassedinName", objCaseClosure.OrderPassedinName);
                //New Added Start.
                sqlparam[7] = new SqlParameter("@SLMName", objCaseClosure.SLMName);
                
                sqlparam[8] = new SqlParameter("@SLMRemarks", objCaseClosure.SLMRemarks);
                sqlparam[9] = new SqlParameter("@ALMName", objCaseClosure.ALMName);
                
                sqlparam[10] = new SqlParameter("@ALMRemarks", objCaseClosure.ALMRemarks);
                sqlparam[11] = new SqlParameter("@CreatedIP", objCaseClosure.CreatedIP);
                sqlparam[12] = new SqlParameter("@CreatedBy", objCaseClosure.CreatedBy);
                sqlparam[13] = new SqlParameter("@SessionID", objCaseClosure.SessionID);
                sqlparam[14] = new SqlParameter("@FormCode", objCaseClosure.FormCode);
                sqlparam[15] = new SqlParameter("@CreatedType", objCaseClosure.CreatedType);
                sqlparam[16] = new SqlParameter("@CreatedByUName", objCaseClosure.CreatedByUName);
                sqlparam[17] = new SqlParameter("@CaseNo", objCaseClosure.CaseNo);
                sqlparam[18] = new SqlParameter("@ContractNo", objCaseClosure.ContrctNo);
                sqlparam[19] = new SqlParameter("@CaseTransaction_Seq", objCaseClosure.CaseTransaction_Seq);
                intHearingID = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "uSP_Case_Closure_Dtl_Insert_V4", sqlparam);
               
               // intHearingID = 1;
                
                return intHearingID;
            }
            catch (Exception ex)
            {
                // Err = ex.Message.ToString();
               // sqltrn.Rollback();
                ExceptionLog.LogException(ex, ex.Source);
                return intHearingID;
            }
            finally
            {
                conn.Close();
            }

        }

    }
}
