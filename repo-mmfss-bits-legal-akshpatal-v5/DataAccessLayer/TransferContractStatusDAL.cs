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
    public class TransferContractStatusDAL
    {
        string strConn;
        public TransferContractStatusDAL()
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
        public DataTable GetTransContract(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@CreatedBy", transcontractobj.CreatedBy);
                if(String.IsNullOrEmpty(transcontractobj.HdrId))
                {
                    param[1] = new SqlParameter("@HdrId", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@HdrId", transcontractobj.HdrId);
                }

                if (String.IsNullOrEmpty(transcontractobj.Transfrom))
                {
                    param[2] = new SqlParameter("@Transfrom", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@Transfrom", transcontractobj.Transfrom);
                }

                if (String.IsNullOrEmpty(transcontractobj.TransTo))
                {
                    param[3] = new SqlParameter("@TransTo", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@TransTo", transcontractobj.TransTo);
                }

                if (String.IsNullOrEmpty(transcontractobj.TransTo))
                {
                    param[4] = new SqlParameter("@nature_proc", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@nature_proc", transcontractobj.nature_proc);
                }
                param[5] = new SqlParameter("@CODE", transcontractobj.CODE);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_get_TransferContract",param);
                if(ds.Tables.Count>0)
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


        public DataTable GetApprDetails(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CreatedBy", transcontractobj.CreatedBy);
                if (String.IsNullOrEmpty(transcontractobj.HdrId))
                {
                    param[1] = new SqlParameter("@HdrSeq", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@HdrSeq", transcontractobj.HdrId);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_Get_Approval_Details", param);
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

        public DataTable GetReqContract(TransferContractStatusBO transcontractobj, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CreatedBy", transcontractobj.CreatedBy);
                
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_get_requested_transfer_contracts", param);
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
