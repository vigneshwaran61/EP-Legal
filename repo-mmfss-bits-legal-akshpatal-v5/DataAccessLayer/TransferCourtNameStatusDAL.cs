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
    public class TransferCourtNameStatusDAL
    {
        string strConn;
        public TransferCourtNameStatusDAL()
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

        public DataTable GetTransCourtName(TransferCourtNameStatusBO transcourtnmobj, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@CreatedBy", transcourtnmobj.CreatedBy);
                if (String.IsNullOrEmpty(transcourtnmobj.HdrId))
                {
                    param[1] = new SqlParameter("@HdrId", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@HdrId", transcourtnmobj.HdrId);
                }

                if (String.IsNullOrEmpty(transcourtnmobj.Transfrom))
                {
                    param[2] = new SqlParameter("@Transfrom", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@Transfrom", transcourtnmobj.Transfrom);
                }

                if (String.IsNullOrEmpty(transcourtnmobj.TransTo))
                {
                    param[3] = new SqlParameter("@TransTo", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@TransTo", transcourtnmobj.TransTo);
                }

                if (String.IsNullOrEmpty(transcourtnmobj.TransTo))
                {
                    param[4] = new SqlParameter("@nature_proc", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@nature_proc", transcourtnmobj.nature_proc);
                }
                param[5] = new SqlParameter("@CODE", transcourtnmobj.CODE);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_get_TransferCourtNameDtl", param);
                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        


        public DataTable GetApprDetails(TransferCourtNameStatusBO transcourtnmobj, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CreatedBy", transcourtnmobj.CreatedBy);
                if (String.IsNullOrEmpty(transcourtnmobj.HdrId))
                {
                    param[1] = new SqlParameter("@HdrSeq", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@HdrSeq", transcourtnmobj.HdrId);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_Get_Approval_Details_CourtName", param);
                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetReqContract(TransferCourtNameStatusBO transcourtnmobj, ref string Err)
        {
            try
            {
                //transcourtnmobj.CreatedBy ="24002690";
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CreatedBy", transcourtnmobj.CreatedBy);
                
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_get_requested_transfer_courtname", param);
                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    return null;
                }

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
