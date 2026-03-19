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
    public class TransferContractDAL
    {
        string strConn;
        public TransferContractDAL()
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

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        
        public DataTable GetCaseList(string strnatureproc, string strAdvocateSeq, string nature_Seq, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@natureproc", strnatureproc);
                param[1] = new SqlParameter("@AdvocateSeq", strAdvocateSeq);
                param[2] = new SqlParameter("@nature_Seq", nature_Seq);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Lgl_Trans_Case_Dtl",param);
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

        public DataTable GetValidContracts(TransferContractBO obj, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@ContractNo", obj.ContractNo);
                param[1] = new SqlParameter("@CaseNo", obj.SysCaseNo);
                param[2] = new SqlParameter("@CategoryName", obj.nature_proc);
                param[3] = new SqlParameter("@AdvocateCode1", obj.FromAdvSeq);
                param[4] = new SqlParameter("@AdvocateCode2", obj.ToAdvSeq);
                param[5] = new SqlParameter("@Code", obj.code);
                if(obj.code == "B")
                {
                    param[6] = new SqlParameter("@TransferDate", obj.TransferDate);
                }
                else
                {
                    param[6] = new SqlParameter("@TransferDate", DBNull.Value);

                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_validate_Trans_Contract", param);
                if(ds.Tables.Count > 0)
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

        public DataSet InsertTransferContract(TransferContractBO objTransCont, ref string Err, String XmlContType)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
                param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
                param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
                param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
                param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
                param[5] = new SqlParameter("@Xml", XmlContType);

                if (!String.IsNullOrEmpty(objTransCont.LotFileFullPath1))
                {
                    param[6] = new SqlParameter("@LotFileFullPath", objTransCont.LotFileFullPath1);
                }
                else
                {
                    param[6] = new SqlParameter("@LotFileFullPath", null);
                }
                if (!String.IsNullOrEmpty(objTransCont.LotFileName1))
                {
                    param[7] = new SqlParameter("@LotFileName", objTransCont.LotFileName1);
                }
                else
                {
                    param[7] = new SqlParameter("@LotFileName", null);
                }
                //param[14] = new SqlParameter("@XmlBranType", XmlBranType);
                //param[15] = new SqlParameter("@TransConSeq", SqlDbType.VarChar, 500);
                //param[15].Direction = ParameterDirection.Output;
                //DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Transfer_Contract_Insert", param);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_SaveTransConRequest_V4", param);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }


        public int InsertTransferContractStatus(TransferContractBO objTransCont, ref string Err, String Xml)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[15];
                param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
                param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
                param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
                param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
                param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
                param[5] = new SqlParameter("@Xml", Xml);
                //param[6] = new SqlParameter("@TransferDate", objTransCont.TransferDate);
                param[6] = new SqlParameter("@TransferDate", DBNull.Value);
                param[7] = new SqlParameter("@TransformFrom", objTransCont.TransformFrom);
                param[8] = new SqlParameter("@TransformTo", objTransCont.TransformTo);
                param[9] = new SqlParameter("@CreatedType", DBNull.Value);
                param[10] = new SqlParameter("@FromAdvSeq", objTransCont.FromAdvSeq);
                param[11] = new SqlParameter("@ToAdvSeq", objTransCont.ToAdvSeq);
                param[12] = new SqlParameter("@Status", objTransCont.Status);
                param[13] = new SqlParameter("@HdrSeq", objTransCont.HdrSeq);
                param[14] = new SqlParameter("@Remarks", objTransCont.Remark);
                

                int result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Transfer_Contract_Insert_V4", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
    }
}
