using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class DLNoticeBAL
    {

        public DataSet GetDLNotice()
        {
            try
            {
                DLNoticeDAL objdlnDAL = new DLNoticeDAL();
                DataSet ds = objdlnDAL.GetDLNotice();
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
              //  throw ex;
            }
            finally
            {
                
            }
        }

    }
    
}
