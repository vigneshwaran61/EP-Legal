using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.SessionState;
using System.Linq;
using System.Text;
using System.Web;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

namespace DataAccessLayer
{
   public class NonContractCaseInformationEntryDAL
    {
        string strConn;
        public NonContractCaseInformationEntryDAL()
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

        public DataSet Insert_NonContractCase_V2(string[] _steparMain, ref string Err)
        {
            try
            {
            HttpSessionState objsession = HttpContext.Current.Session;
            SqlParameter[] SqlParam = new SqlParameter[14];

            SqlParam[0] = new SqlParameter("@CaseTitle", _steparMain[0]);
            SqlParam[1] = new SqlParameter("@CaseNo", _steparMain[1]);
            SqlParam[2] = new SqlParameter("@CaseFiledBy", _steparMain[2]);
            SqlParam[3] = new SqlParameter("@CourtName", _steparMain[3]);
            SqlParam[4] = new SqlParameter("@CourtPlace", _steparMain[4]);
            SqlParam[5] = new SqlParameter("@State", _steparMain[5]);
            SqlParam[6] = new SqlParameter("@DateOfFilling", _steparMain[6]);
            SqlParam[7] = new SqlParameter("@NatureOfCase", _steparMain[7]);
            SqlParam[8] = new SqlParameter("@CreatedID", objsession["EntityCode"].ToString());
            SqlParam[9] = new SqlParameter("@CreatedType", objsession["EntityTypeCode"].ToString());
            SqlParam[10] = new SqlParameter("@CreatedBy", objsession["EntityName"].ToString());
            SqlParam[11] = new SqlParameter("@CreatedIP", objsession["EntityTypeCode"].ToString());
            SqlParam[12] = new SqlParameter("@SessionID", objsession["SessionID"].ToString());
            SqlParam[13] = new SqlParameter("@FormID", objsession["FormID"].ToString());

            return SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGLDD_InsertNonContractCase_V2", SqlParam);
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
    }
}
