// -----------------------------------------------------------------------
// <copyright file="DisplayInfoInHTML_DAL.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace DataAccessLayer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Data;
    using System.Data.SqlClient;
    //using Microsoft.ApplicationBlocks.Data;
    using System.Configuration;


    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class DisplayInfoInHTML_DAL
    {
        string conn;
        public DisplayInfoInHTML_DAL()
        {
            try
            {
                conn = ConfigurationManager.AppSettings["ConnectionString_LAMP"].ToString();
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }
        
        public string DisplayInfoInHTML(string TABLENAME, string TBL_STYLE, string HDR_STYLE, string f_AdvocateSeq)
        {
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[5];

                paramsToStore[0] = new SqlParameter("@TABLENAME", SqlDbType.NVarChar);
                paramsToStore[0].Value = TABLENAME;
                paramsToStore[0].Size = 1000;

                paramsToStore[1] = new SqlParameter("@OUTPUT", SqlDbType.NVarChar);
                paramsToStore[1].Direction = ParameterDirection.Output;
                paramsToStore[1].Size = -1;

                paramsToStore[2] = new SqlParameter("@TBL_STYLE", SqlDbType.NVarChar);
                paramsToStore[2].Value = TBL_STYLE;
                paramsToStore[2].Size = 2048;

                paramsToStore[3] = new SqlParameter("@HDR_STYLE", SqlDbType.NVarChar);
                paramsToStore[3].Value = HDR_STYLE;
                paramsToStore[3].Size = 2048;


                paramsToStore[4] = new SqlParameter("@f_AdvocateSeq", SqlDbType.NVarChar);
                paramsToStore[4].Value = f_AdvocateSeq;
                paramsToStore[4].Size = 1000;


                string s = "";
                SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_DisplayInfoInHTML", paramsToStore).ToString();

                return paramsToStore[1].Value.ToString();

            }
            catch (Exception excp)
            {
                ExceptionLog.LogException(excp, excp.Source);
                return "";
            }

        }
    }


}





