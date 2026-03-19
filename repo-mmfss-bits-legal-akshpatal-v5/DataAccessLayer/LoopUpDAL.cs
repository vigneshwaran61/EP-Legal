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
    public class LoopUpDAL
    {
        string strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();

        public DataTable GetCaseStage(string Code, string Name, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(Code))
                {
                    param[0] = new SqlParameter("@Code", Code);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(Name))
                {
                    param[1] = new SqlParameter("@Name", Name);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_GetCaseStagesFor_Arbitrator", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                return null;
            }
        }
    }
}
