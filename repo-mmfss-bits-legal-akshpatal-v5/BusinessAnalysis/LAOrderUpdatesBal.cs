using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{
  
    public class LAOrderUpdatesBal
    {
        LAOrderUpdatesDal objLAOrderUpdatesDal = null;

        public DataTable SearchOrderHearing_LA(OrderUpdates objOrderUpdates, ref string Err)
        {
            try
            {
                objLAOrderUpdatesDal = new LAOrderUpdatesDal();
                DataTable dt = objLAOrderUpdatesDal.SearchOrderHearing_LA(objOrderUpdates, ref Err);
                return dt;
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
                objLAOrderUpdatesDal = new LAOrderUpdatesDal();
                DataTable dt = objLAOrderUpdatesDal.GetHearingOrderForUpdate_LA(objOrderUpdate, ref Err);
                return dt;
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
