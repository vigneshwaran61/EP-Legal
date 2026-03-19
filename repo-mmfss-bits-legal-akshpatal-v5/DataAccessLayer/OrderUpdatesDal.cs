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
    public class OrderUpdatesDal
    {
        string strConn;

        public OrderUpdatesDal()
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

        public DataTable GetCaseStatus(ref string Err)
        {
            try
            {
                //CaseStatus_mst_Select sp changed
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseStatus_mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJuridictionDetails(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                //sp cahnged Jurisdiction_SelectID
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@username", objOrderUpdate.EntityID);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Jurisdiction_SelectID_V4", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDetails(string strCase, ref string Err)
        {
            try
            {
                //sp cahnged Jurisdiction_SelectID
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseNo", strCase);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Usp_GetCaseDtl_V4", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable SearchOrderHearing(OrderUpdates objOrderUpdate, ref string Err)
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
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_HearingForOrder", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetOrderHearingDetail(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseNo", objOrderUpdate.SequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Hearing_Detail_V4", param);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetOrderHearingDetail_Order(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CaseNo", objOrderUpdate.SequenceNo);
                param[1] = new SqlParameter("@HearingDate", objOrderUpdate.Next_Hearing_Date);
                //changed sp Name Get_Hearing_Detail_For_Order
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_Hearing_Detail_For_Order_v4", param);

                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetJudgementCategory(ref string Err)
        {
            try
            {
                //sp changed FillJudgement
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "FillJudgement_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetDayValidity(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@validationDate", objOrderUpdate.ValidationDT);
                param[1] = new SqlParameter("@ValidationVal", objOrderUpdate.ValidationVAL);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "GetDayValidity", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckOrderHearing(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Next_Hearing_Date", objOrderUpdate.Next_Hearing_Date);
                param[1] = new SqlParameter("@_SysCaseNo", objOrderUpdate.SequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_ChekOrderHearing", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetOrderCount(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@_SysCaseno", objOrderUpdate.CaseNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Get_OrderCount_CaseTransaction", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseTransactionCode(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SysCaseNO", objOrderUpdate.SequenceNo);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseTransaction_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetAllCaseStage(OrderUpdates objOrderUpdate, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@NP_CODE", objOrderUpdate.NP_CODE);
                param[1] = new SqlParameter("@CD_CODE", objOrderUpdate.CD_CODE);
                param[2] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "LoadAllCaseStage", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetOrderSelectID1(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                //sp chnaged Order_SelectID
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OrderSeq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Order_SelectID_V4", param);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetOrderSelectID(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                //sp chnaged Order_SelectID
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OrderSeq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Order_SelectID_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetOrderHearingCount(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SysCaseNo", objOrderUpdate.SequenceNo);
                // usp_GetCountOfHearingOrder changed sp
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetCountOfHearingOrder_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public void UpdateHearingDocument(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[11];
                sqlparam[0] = new SqlParameter("@Header_Seq", objOrderUpdate.CaseTransaction_seq);
                sqlparam[1] = new SqlParameter("@Doc_FileName", objOrderUpdate.DocFileName);
                sqlparam[2] = new SqlParameter("@Doc_Filepath", objOrderUpdate.DocFilePath);
                sqlparam[3] = new SqlParameter("@CreatedBy", objOrderUpdate.CreatedBY);
                sqlparam[4] = new SqlParameter("@CreatedIP", objOrderUpdate.CreatedIP);
                sqlparam[5] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                sqlparam[6] = new SqlParameter("@Active", 1);
                sqlparam[7] = new SqlParameter("@FormCode", objOrderUpdate.FormIDCode);
                //sqlparam[7] = new SqlParameter("@CreatedID", objHearingUpdate.CreatedID);
                sqlparam[8] = new SqlParameter("@CreatedType", objOrderUpdate.CreatedType);
                sqlparam[9] = new SqlParameter("@CreatedByUName", objOrderUpdate.CreatedByUname);

                sqlparam[10] = new SqlParameter("@DocUploadId", objOrderUpdate.DocUploadId);
                sqlparam[10].Direction = ParameterDirection.Output;
                SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Document_Upload", sqlparam);
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);

            }
            finally
            {

            }
        }


        public DataSet OrderPassingData(OrderUpdates objOrderUpdate, string XmlDocType, ref string Err)
        {
            DataSet ds = new DataSet();
            try
            {
                int Result = 0;
                SqlParameter[] param = new SqlParameter[38];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                param[1] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[2] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[3] = new SqlParameter("@CustName", objOrderUpdate.CustomerName);
                param[4] = new SqlParameter("@HearingCount", objOrderUpdate.HearingCount);
                param[5] = new SqlParameter("@CourtCaseNo", objOrderUpdate.CourtNumber);
                if (objOrderUpdate.Case_TransactionID == 0)
                {
                    param[6] = new SqlParameter("@CaseTransactionID", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@CaseTransactionID", objOrderUpdate.Case_TransactionID);
                }
                param[7] = new SqlParameter("@CaseStageID", DBNull.Value);
                if (objOrderUpdate.HearingID == 0)
                {
                    param[8] = new SqlParameter("@HearingID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@HearingID", objOrderUpdate.HearingID);
                }

                param[9] = new SqlParameter("@Trans_Type", objOrderUpdate.Tran_Type);
                param[10] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                param[11] = new SqlParameter("@JudgementCode", DBNull.Value);
                param[12] = new SqlParameter("@OrderFavorTo", objOrderUpdate.OrderFavorTO);
                param[13] = new SqlParameter("@DateOfOrder", objOrderUpdate.OrderDate);
                param[14] = new SqlParameter("@CaseDate", objOrderUpdate.CaseDate);
                param[15] = new SqlParameter("@DecreadeAmount", objOrderUpdate.DecreadeAmount);
                param[16] = new SqlParameter("@Description", objOrderUpdate.Description);
                param[17] = new SqlParameter("@CreatedIP", objOrderUpdate.CreatedIP);
                param[18] = new SqlParameter("@CreatedBy ", objOrderUpdate.CreatedBY);
                param[19] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                param[20] = new SqlParameter("@FormID", objOrderUpdate.FormID);
                param[21] = new SqlParameter("@FormIDCode", objOrderUpdate.FormIDCode);
                param[22] = new SqlParameter("@CreatedByUName", objOrderUpdate.CreatedByUname);
                param[23] = new SqlParameter("@CaseStageCode", DBNull.Value);
                param[24] = new SqlParameter("@Hearing_Ref_No", objOrderUpdate.Hearing_Ref_No);
                param[25] = new SqlParameter("@Hearing_sequence", objOrderUpdate.Hearing_Seq);
                param[26] = new SqlParameter("@CaseTransaction_Seq", objOrderUpdate.CaseTransaction_seq);
                param[27] = new SqlParameter("@CaseStage_seq", objOrderUpdate.CaseStageSequence);
                param[28] = new SqlParameter("@CaseStageName", objOrderUpdate.CaseStageName);
                param[29] = new SqlParameter("@Abr", objOrderUpdate.Abr);
                param[30] = new SqlParameter("@f_Advocate_Seq", objOrderUpdate.AdvocateSeq);
                param[31] = new SqlParameter("@f_Advocate_Name", objOrderUpdate.AdvocateName);
                param[32] = new SqlParameter("@CreatedID", objOrderUpdate.CreatedID);
                param[33] = new SqlParameter("@CreatedType", objOrderUpdate.CreatedType);
                param[34] = new SqlParameter("@f_Case_Status_Code", objOrderUpdate.CaseStatusCode);
                param[35] = new SqlParameter("@f_Case_Status_Name", objOrderUpdate.CaseStageName);
                param[36] = new SqlParameter("@XmlDocType", XmlDocType);
                param[37] = new SqlParameter("@OrderFavorName", objOrderUpdate.OrderFavorName);
                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_OrderPassing_V4", param);
                return ds;
            }

            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return ds;
            }

        }

        public DataSet UpdateOrderPassingData(OrderUpdates objOrderUpdate, string XmlDocType, ref string Err)
        {
            DataSet ds = new DataSet();
            try
            {
                int Result = 0;
                SqlParameter[] param = new SqlParameter[19];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                param[1] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                param[2] = new SqlParameter("@JudgementCode", DBNull.Value);
                param[3] = new SqlParameter("@OrderFavorTo", objOrderUpdate.OrderFavorTO);
                param[4] = new SqlParameter("@DateOfOrder", objOrderUpdate.OrderDate);
                param[5] = new SqlParameter("@DecreadeAmount", objOrderUpdate.DecreadeAmount);
                param[6] = new SqlParameter("@Description", objOrderUpdate.Description);
                param[7] = new SqlParameter("@CreatedIP", objOrderUpdate.CreatedIP);
                param[8] = new SqlParameter("@CreatedBy ", objOrderUpdate.CreatedBY);
                param[9] = new SqlParameter("@CreatedByUName", objOrderUpdate.CreatedByUname);
                param[10] = new SqlParameter("@CreatedID", objOrderUpdate.CreatedID);
                param[11] = new SqlParameter("@CreatedType", objOrderUpdate.CreatedType);
                param[12] = new SqlParameter("@f_Case_Status_Code", objOrderUpdate.CaseStatusCode);
                param[13] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                param[14] = new SqlParameter("@FormIDCode", objOrderUpdate.FormIDCode);
                param[15] = new SqlParameter("@f_Case_Status_Name", objOrderUpdate.CaseStageName);
                param[16] = new SqlParameter("@XmlDocType", XmlDocType);
                param[17] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[18] = new SqlParameter("@OrderFavorName", objOrderUpdate.OrderFavorName);
                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_update_OrderPassing_V4", param);
                return ds;
            }

            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return ds;
            }

        }
        public DataTable OrderPassing(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[38];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                param[1] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[2] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[3] = new SqlParameter("@CustName", objOrderUpdate.CustomerName);
                param[4] = new SqlParameter("@HearingCount", objOrderUpdate.HearingCount);
                param[5] = new SqlParameter("@CourtCaseNo", objOrderUpdate.CourtNumber);
                if (objOrderUpdate.Case_TransactionID == 0)
                {
                    param[6] = new SqlParameter("@CaseTransactionID", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@CaseTransactionID", objOrderUpdate.Case_TransactionID);
                }
                param[7] = new SqlParameter("@CaseStageID", DBNull.Value);
                if (objOrderUpdate.HearingID == 0)
                {
                    param[8] = new SqlParameter("@HearingID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@HearingID", objOrderUpdate.HearingID);
                }

                param[9] = new SqlParameter("@Trans_Type", objOrderUpdate.Tran_Type);
                param[10] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                param[11] = new SqlParameter("@JudgementCode", DBNull.Value);
                param[12] = new SqlParameter("@OrderFavorTo", objOrderUpdate.OrderFavorTO);
                param[13] = new SqlParameter("@DateOfOrder", objOrderUpdate.OrderDate);
                param[14] = new SqlParameter("@CaseDate", objOrderUpdate.CaseDate);
                param[15] = new SqlParameter("@DecreadeAmount", objOrderUpdate.DecreadeAmount);
                param[16] = new SqlParameter("@Description", objOrderUpdate.Description);
                param[17] = new SqlParameter("@CreatedIP", objOrderUpdate.CreatedIP);
                param[18] = new SqlParameter("@CreatedBy ", objOrderUpdate.CreatedBY);
                param[19] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                param[20] = new SqlParameter("@FormID", objOrderUpdate.FormID);
                param[21] = new SqlParameter("@FormIDCode", objOrderUpdate.FormIDCode);
                param[22] = new SqlParameter("@CreatedByUName", objOrderUpdate.CreatedByUname);
                param[23] = new SqlParameter("@CaseStageCode", DBNull.Value);
                param[24] = new SqlParameter("@Hearing_Ref_No", objOrderUpdate.Hearing_Ref_No);
                param[25] = new SqlParameter("@Hearing_sequence", objOrderUpdate.Hearing_Seq);
                param[26] = new SqlParameter("@CaseTransaction_Seq", objOrderUpdate.CaseTransaction_seq);
                param[27] = new SqlParameter("@OrderSequence", objOrderUpdate.OrderSeq);
                param[28] = new SqlParameter("@CaseStage_seq", objOrderUpdate.CaseStageSequence);
                param[29] = new SqlParameter("@CaseStageName", objOrderUpdate.CaseStageName);
                param[30] = new SqlParameter("@Seq", objOrderUpdate.Seq);
                param[31] = new SqlParameter("@Abr", objOrderUpdate.Abr);
                param[32] = new SqlParameter("@f_Advocate_Seq", objOrderUpdate.AdvocateSeq);
                param[33] = new SqlParameter("@f_Advocate_Name", objOrderUpdate.AdvocateName);
                param[34] = new SqlParameter("@CreatedID", objOrderUpdate.CreatedID);
                param[35] = new SqlParameter("@CreatedType", objOrderUpdate.CreatedType);
                param[36] = new SqlParameter("@f_Case_Status_Code", objOrderUpdate.CaseStatusCode);
                param[37] = new SqlParameter("@f_Case_Status_Name", DBNull.Value);
                ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_OrderPassing_V4", param);
                return ds.Tables[0];
            }

            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public int UpdateOrderCount(OrderUpdates objOrderUpdate)
        {
            try
            {
                int result;
                SqlParameter[] sqlparam = new SqlParameter[5];
                sqlparam[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                sqlparam[1] = new SqlParameter("@CaseNo", objOrderUpdate.SequenceNo);
                sqlparam[2] = new SqlParameter("@OrderID", objOrderUpdate.OrderID);
                sqlparam[3] = new SqlParameter("@OrderCount", objOrderUpdate.OrderCount);
                sqlparam[4] = new SqlParameter("@Order_Seq", objOrderUpdate.OrderSeq);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "UpdateOrderCount", sqlparam);
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int UpdateHearingOrderID(OrderUpdates objOrderUpdate)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[4];
                sqlparam[0] = new SqlParameter("@Hearing_ReferenceNo", objOrderUpdate.Hearing_Seq);
                sqlparam[1] = new SqlParameter("@OrderID", objOrderUpdate.OrderID);
                sqlparam[2] = new SqlParameter("@OrderRefrenceNo", objOrderUpdate.OredrRefNo);
                sqlparam[3] = new SqlParameter("@order_seq", objOrderUpdate.OrderSeq);

                // DataSet dSet = new DataSet();
                int result;
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "UpdateHearingOrderID", sqlparam);
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int HearingOrderUpdate(OrderUpdates objOrderUpdate)
        {
            try
            {
                int result;
                SqlParameter[] param = new SqlParameter[18];
                param[0] = new SqlParameter("@CaseStageCode", DBNull.Value);
                param[1] = new SqlParameter("@DecreadeAmount", objOrderUpdate.DecreadeAmount);
                param[2] = new SqlParameter("@Description", objOrderUpdate.Description);
                param[3] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                param[4] = new SqlParameter("@OrderFavorTo", objOrderUpdate.OrderFavorTO);
                param[5] = new SqlParameter("@UpdatedIP", objOrderUpdate.UpdatedIP);
                param[6] = new SqlParameter("@UpdatedBy ", objOrderUpdate.UpdatedBy);
                param[7] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                param[8] = new SqlParameter("@FormID", objOrderUpdate.FormID);
                param[9] = new SqlParameter("@FormIDCode", objOrderUpdate.FormIDCode);
                param[10] = new SqlParameter("@UpdatedByUName", objOrderUpdate.UpdatedByUname);
                param[11] = new SqlParameter("@OrderID", objOrderUpdate.OrderID);
                param[12] = new SqlParameter("@OrderRefNo", objOrderUpdate.OrderSeq);
                param[13] = new SqlParameter("@CaseStageID", DBNull.Value);
                param[14] = new SqlParameter("@CaseStageSeq", objOrderUpdate.CaseStageSequence);
                param[15] = new SqlParameter("@JudgementCode", DBNull.Value);
                param[16] = new SqlParameter("@UpdatedID", objOrderUpdate.UpdatedID);
                param[17] = new SqlParameter("@UpdatedType", objOrderUpdate.UpdatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "HearingOrder_Update", param);
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }


        public DataTable GetHearingOrderForUpdate(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[1] = new SqlParameter("@CourtCaseNo", objOrderUpdate.CourtNumber);
                param[2] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[3] = new SqlParameter("@StartDt", objOrderUpdate.SFromDate);
                param[4] = new SqlParameter("@EndDt", objOrderUpdate.SToDate);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_GetOrderHearingForSearch", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public int UpdateHearingStage(OrderUpdates objOrderUpdate, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[3];
            // sqlparam[0] = new SqlParameter("@CaseStageID",DBNull.Value);
            sqlparam[0] = new SqlParameter("@CaseStageSeq", objOrderUpdate.CaseStageSequence);
            sqlparam[1] = new SqlParameter("@CaseStageName", objOrderUpdate.CaseStageName);
            sqlparam[2] = new SqlParameter("@CaseNo", objOrderUpdate.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Usp_UpdateCaseTransactionCaseStage", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //throw ex;
            }
            finally
            {
            }

        }

        #region Modified On 17/12/2013.

        public DataTable GetNatureProceeding(ref string Err)
        {
            try
            {
                //sp changed NatureProceeding_mst_Select
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select_V4");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtType(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objOrderUpdate.NP_CODE);
                param[1] = new SqlParameter("@CaseDescription_Seq", objOrderUpdate.CD_CODE);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_mst_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtName(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ct_Code", objOrderUpdates.CourtTypeSEQCode);
                param[1] = new SqlParameter("@JurisdictionID", objOrderUpdates.JuridictionSEQCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_GetCourtNameforTransaction", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDescriptionByNPCode(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objOrderUpdates.NP_CODE);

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
        #endregion

        public DataTable OrderPassing_Bulk_Arb(OrderUpdates objOrderUpdate, SqlTransaction SqlTran, ref string Err)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[36];
                param[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                param[1] = new SqlParameter("@SysCaseNo", objOrderUpdate.CaseNo);
                param[2] = new SqlParameter("@ContractNo", objOrderUpdate.ContractNumber);
                param[3] = new SqlParameter("@CustName", objOrderUpdate.CustomerName);
                param[4] = new SqlParameter("@HearingCount", objOrderUpdate.HearingCount);
                param[5] = new SqlParameter("@CourtCaseNo", objOrderUpdate.CourtNumber);
                if (objOrderUpdate.Case_TransactionID == 0)
                {
                    param[6] = new SqlParameter("@CaseTransactionID", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@CaseTransactionID", objOrderUpdate.Case_TransactionID);
                }
                param[7] = new SqlParameter("@CaseStageID", DBNull.Value);
                if (objOrderUpdate.HearingID == 0)
                {
                    param[8] = new SqlParameter("@HearingID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@HearingID", objOrderUpdate.HearingID);
                }

                param[9] = new SqlParameter("@Trans_Type", objOrderUpdate.Tran_Type);
                param[10] = new SqlParameter("@JudgementID", objOrderUpdate.JudgementID);
                param[11] = new SqlParameter("@JudgementCode", DBNull.Value);
                param[12] = new SqlParameter("@OrderFavorTo", objOrderUpdate.OrderFavorTO);
                param[13] = new SqlParameter("@DateOfOrder", objOrderUpdate.OrderDate);
                param[14] = new SqlParameter("@CaseDate", objOrderUpdate.CaseDate);
                param[15] = new SqlParameter("@DecreadeAmount", objOrderUpdate.DecreadeAmount);
                param[16] = new SqlParameter("@Description", objOrderUpdate.Description);
                param[17] = new SqlParameter("@CreatedIP", objOrderUpdate.CreatedIP);
                param[18] = new SqlParameter("@CreatedBy ", objOrderUpdate.CreatedBY);
                param[19] = new SqlParameter("@SessionID", objOrderUpdate.SessionID);
                param[20] = new SqlParameter("@FormID", objOrderUpdate.FormID);
                param[21] = new SqlParameter("@FormIDCode", objOrderUpdate.FormIDCode);
                param[22] = new SqlParameter("@CreatedByUName", objOrderUpdate.CreatedByUname);
                param[23] = new SqlParameter("@CaseStageCode", DBNull.Value);
                param[24] = new SqlParameter("@Hearing_Ref_No", objOrderUpdate.Hearing_Ref_No);
                param[25] = new SqlParameter("@Hearing_sequence", objOrderUpdate.Hearing_Seq);
                param[26] = new SqlParameter("@CaseTransaction_Seq", objOrderUpdate.CaseTransaction_seq);
                param[27] = new SqlParameter("@OrderSequence", objOrderUpdate.OrderSeq);
                param[28] = new SqlParameter("@CaseStage_seq", objOrderUpdate.CaseStageSequence);
                param[29] = new SqlParameter("@CaseStageName", objOrderUpdate.CaseStageName);
                param[30] = new SqlParameter("@Seq", objOrderUpdate.Seq);
                param[31] = new SqlParameter("@Abr", objOrderUpdate.Abr);
                param[32] = new SqlParameter("@f_Advocate_Seq", objOrderUpdate.AdvocateSeq);
                param[33] = new SqlParameter("@f_Advocate_Name", objOrderUpdate.AdvocateName);
                param[34] = new SqlParameter("@CreatedID", objOrderUpdate.CreatedID);
                param[35] = new SqlParameter("@CreatedType", objOrderUpdate.CreatedType);
                ds = SqlHelper.ExecuteDataset(SqlTran, CommandType.StoredProcedure, "sp_OrderPassing", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int UpdateOrderCount_Bulk_Arb(OrderUpdates objOrderUpdate, SqlTransaction SqlTran)
        {
            try
            {
                int result;
                SqlParameter[] sqlparam = new SqlParameter[5];
                sqlparam[0] = new SqlParameter("@OrderRefNo", objOrderUpdate.OredrRefNo);
                sqlparam[1] = new SqlParameter("@CaseNo", objOrderUpdate.SequenceNo);
                sqlparam[2] = new SqlParameter("@OrderID", objOrderUpdate.OrderID);
                sqlparam[3] = new SqlParameter("@OrderCount", objOrderUpdate.OrderCount);
                sqlparam[4] = new SqlParameter("@Order_Seq", objOrderUpdate.OrderSeq);
                result = SqlHelper.ExecuteNonQuery(SqlTran, CommandType.StoredProcedure, "UpdateOrderCount", sqlparam);
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int UpdateHearingOrderID_Bulk_Arb(OrderUpdates objOrderUpdate, SqlTransaction SqlTran)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[4];
                sqlparam[0] = new SqlParameter("@Hearing_ReferenceNo", objOrderUpdate.Hearing_Seq);
                sqlparam[1] = new SqlParameter("@OrderID", objOrderUpdate.OrderID);
                sqlparam[2] = new SqlParameter("@OrderRefrenceNo", objOrderUpdate.OredrRefNo);
                sqlparam[3] = new SqlParameter("@order_seq", objOrderUpdate.OrderSeq);

                // DataSet dSet = new DataSet();
                int result;
                result = SqlHelper.ExecuteNonQuery(SqlTran, CommandType.StoredProcedure, "UpdateHearingOrderID", sqlparam);
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public int UpdateHearingStage_Bulk_Arb(OrderUpdates objOrderUpdate, SqlTransaction SqlTran, ref string Errs)
        {
            DataTable dt = new DataTable();
            int result;
            SqlParameter[] sqlparam = new SqlParameter[3];
            // sqlparam[0] = new SqlParameter("@CaseStageID",DBNull.Value);
            sqlparam[0] = new SqlParameter("@CaseStageSeq", objOrderUpdate.CaseStageSequence);
            sqlparam[1] = new SqlParameter("@CaseStageName", objOrderUpdate.CaseStageName);
            sqlparam[2] = new SqlParameter("@CaseNo", objOrderUpdate.CaseTransaction_seq);
            result = SqlHelper.ExecuteNonQuery(SqlTran, CommandType.StoredProcedure, "Usp_UpdateCaseTransactionCaseStage", sqlparam);
            try
            {
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
                //throw ex;
            }
            finally
            {
            }

        }
    }
}
