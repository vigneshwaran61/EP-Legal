using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

namespace DataAccessLayer
{
    public class DLNoticeDAL
    {
        string strconn;
        public DLNoticeDAL()
        {
            try 
            {
                strconn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch(Exception ex)
            {       
            ExceptionLog.LogException(ex, ex.Source);
            }
        }
         

        public DataSet GetDLNotice()
        {
            try
            {
                SqlConnection conn = new SqlConnection(strconn);
                DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "USP_LGL_Get_DL_Notice_Contracts");
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw;
            }
        }

    }
}
