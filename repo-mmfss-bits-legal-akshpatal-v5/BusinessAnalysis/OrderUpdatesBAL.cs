using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;
using System.Data.SqlClient;

namespace BusinessAnalysis
{
    public class OrderUpdatesBal
    {
        public OrderUpdatesBal()
        { }

        OrderUpdatesDal objOrderUpdatedDal = null;


        public DataTable GetJuridictionDetails(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetJuridictionDetails(objOrderUpdates, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable OrderHearingSearch(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.SearchOrderHearing(objOrderUpdates, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable GetCaseStatus(ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetCaseStatus(ref Err);
            return dt;
        }

        public DataTable GetCaseDetails(string strCaseNo,ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetCaseDetails(strCaseNo,ref Err);
            return dt;
        }

        public DataTable GetOrderHearingDetail(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetOrderHearingDetail(objOrderUpdates, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetOrderHearingDetail_Order(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetOrderHearingDetail_Order(objOrderUpdates, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetJudgementCategory(ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetDayValidity(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.CheckOrderHearing(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetOrderCount(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetCaseTransactionCode(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetAllCaseStage(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetOrderHearingCount(objOrderUpdate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


       

        public void UpdateHearingDocument(OrderUpdates objOredrUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
              objOrderUpdatedDal.UpdateHearingDocument(objOredrUpdates, ref Err);
             
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
               
            }
        }
        public DataSet OrderPassingData(OrderUpdates objOrderUpdate,string XmlDocType, ref string Errs)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            try
            {
                return objOrderUpdatedDal.OrderPassingData(objOrderUpdate, XmlDocType, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //  throw;
            }
            finally
            {
                objOrderUpdatedDal = null;
            }
        }

        public DataSet UpdateOrderPassingData(OrderUpdates objOrderUpdate, string XmlDocType, ref string Errs)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            try
            {
                return objOrderUpdatedDal.UpdateOrderPassingData(objOrderUpdate, XmlDocType, ref Errs);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //  throw;
            }
            finally
            {
                objOrderUpdatedDal = null;
            }
        }
        public DataTable OrderPassing(OrderUpdates objOredrUpdates, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.OrderPassing(objOredrUpdates, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public int UpdateOrderCount(OrderUpdates objOredrUpdates)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            int result = objOrderUpdatedDal.UpdateOrderCount(objOredrUpdates);
            return result;
        }
        public int UpdateHearingOrderID(OrderUpdates objOredrUpdates)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            int result = objOrderUpdatedDal.UpdateHearingOrderID(objOredrUpdates);
            return result;
        }

        public DataSet GetOrderSelectID1(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataSet dt = objOrderUpdatedDal.GetOrderSelectID1(objOrderUpdate, ref Err);
                return dt;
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
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetOrderSelectID(objOrderUpdate, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int HearingOrderUpdate(OrderUpdates objOrderUpdate)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            int result = objOrderUpdatedDal.HearingOrderUpdate(objOrderUpdate);
            return result;
        }

        public DataTable GetHearingOrderForUpdate(OrderUpdates objOrderUpdate, ref string Err)
        {
            try
            {
                objOrderUpdatedDal = new OrderUpdatesDal();
                DataTable dt = objOrderUpdatedDal.GetHearingOrderForUpdate(objOrderUpdate, ref Err);
                return dt;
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
            objOrderUpdatedDal = new OrderUpdatesDal();
            try
            {
                return objOrderUpdatedDal.UpdateHearingStage(objOrderUpdate, ref  Errs);
            }
            catch(Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
              //  throw;
            }
            finally
            {
                objOrderUpdatedDal = null;
            }
        }

        #region Modified On 17/12/2013.

        public DataTable GetNatureProceeding(ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetNatureProceeding(ref Err);
            return dt;
        }

        public DataTable GetCourtType(OrderUpdates objOrderUpdate, ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetCourtType(objOrderUpdate, ref Err);
            return dt;
        }

        public DataTable GetCourtName(OrderUpdates objOrderUpdates, ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetCourtName(objOrderUpdates, ref Err);
            return dt;
        }

        public DataTable GetCaseDescriptionByNPCode(OrderUpdates objOrderUpdates, ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.GetCaseDescriptionByNPCode(objOrderUpdates, ref Err);
            return dt;
        }
        #endregion

        public DataTable OrderPassing_Bulk_Arb(OrderUpdates objOredrUpdates, SqlTransaction SqlTran, ref string Err)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            DataTable dt = objOrderUpdatedDal.OrderPassing_Bulk_Arb(objOredrUpdates, SqlTran, ref Err);
            return dt;
        }

        public int UpdateOrderCount_Bulk_Arb(OrderUpdates objOredrUpdates, SqlTransaction SqlTran)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            int result = objOrderUpdatedDal.UpdateOrderCount_Bulk_Arb(objOredrUpdates, SqlTran);
            return result;
        }

        public int UpdateHearingOrderID_Bulk_Arb(OrderUpdates objOredrUpdates, SqlTransaction SqlTran)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            int result = objOrderUpdatedDal.UpdateHearingOrderID_Bulk_Arb(objOredrUpdates, SqlTran);
            return result;
        }

        public int UpdateHearingStage_Bulk_Arb(OrderUpdates objOrderUpdate, SqlTransaction SqlTran, ref string Errs)
        {
            objOrderUpdatedDal = new OrderUpdatesDal();
            return objOrderUpdatedDal.UpdateHearingStage_Bulk_Arb(objOrderUpdate, SqlTran, ref Errs);
        }
    }
}
