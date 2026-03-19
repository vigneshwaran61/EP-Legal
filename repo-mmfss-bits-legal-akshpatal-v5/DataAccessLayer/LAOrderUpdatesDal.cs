using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
//using Microsoft.ApplicationBlocks.Data;
using BusinessObject;

namespace DataAccessLayer
{

    public class LAOrderUpdatesDal
    {
        string strConn;

        public LAOrderUpdatesDal()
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

        public DataTable SearchOrderHearing_LA(OrderUpdates objOrderUpdate, ref string Err)
        {
            try//Sp_GetCase4OrderSearch
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@JurisdictionID", objOrderUpdate.JuridictionID);
                param[1] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[2] = new SqlParameter("@CaseNo", objOrderUpdate.CaseNo);
                param[3] = new SqlParameter("@StartDt", objOrderUpdate.StartDate);
                param[4] = new SqlParameter("@EndDt", objOrderUpdate.EndDate);
                param[5] = new SqlParameter("@CourtNumber", objOrderUpdate.CourtNumber);
                param[6] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_Get_HearingForOrder_LA", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetHearingOrderForUpdate_LA(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[1] = new SqlParameter("@CourtCaseNo", objOrderUpdate.CourtNumber);
                param[2] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[3] = new SqlParameter("@StartDt", objOrderUpdate.SFromDate);
                param[4] = new SqlParameter("@EndDt", objOrderUpdate.SToDate);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GetOrderHearingForSearch_LA", param);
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
