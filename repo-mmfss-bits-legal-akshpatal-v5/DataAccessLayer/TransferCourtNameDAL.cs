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
    public class TransferCourtNameDAL
    {
        string strConn;
        public TransferCourtNameDAL()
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

        public DataTable GetNaturePreceding()
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseDescriptionByNPCode(TransferCourtNameBO objTransferCourtNm, ref string err)
        {
           try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objTransferCourtNm.nature_proc_seq);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                //Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJurisdictionByUser(TransferCourtNameBO objTransferCourtName, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@username", objTransferCourtName.EntityID);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Jurisdiction_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtName(TransferCourtNameBO objTransferCourtName, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ct_Code", objTransferCourtName.CourtTypeSEQCode);
                param[1] = new SqlParameter("@JurisdictionID", objTransferCourtName.JurisdicationCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_GetCourtNameforTransaction", param);
                return ds.Tables[0];

            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCourtType(TransferCourtNameBO objTransferCourtName, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objTransferCourtName.nature_proc_seq);
                param[1] = new SqlParameter("@CaseDescription_Seq", objTransferCourtName.CaseDescription);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_mst_Select", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetValidContracts(TransferCourtNameBO obj, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@ContractNo", obj.ContractNo);
                param[1] = new SqlParameter("@CaseNo", obj.SysCaseNo);
                param[2] = new SqlParameter("@CategoryName", obj.nature_proc);
                param[3] = new SqlParameter("@FromCourtName", obj.FromCourtName);
                param[4] = new SqlParameter("@ToCourtName", obj.ToCourtName);
                param[5] = new SqlParameter("@Code", obj.code);
                if (obj.code == "B")
                {
                    param[6] = new SqlParameter("@TransferDate", obj.TransferDate);
                }
                else
                {
                    param[6] = new SqlParameter("@TransferDate", DBNull.Value);

                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_validate_Trans_CourtName", param);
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

        public DataTable GetTransCourtName(TransferCourtNameBO objTransferCourtNameBO, ref string err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@CreatedBy", objTransferCourtNameBO.CreatedBy);
                if (String.IsNullOrEmpty(objTransferCourtNameBO.HdrId))
                {
                    param[1] = new SqlParameter("@HdrId", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@HdrId", objTransferCourtNameBO.HdrId);
                }

                if (String.IsNullOrEmpty(objTransferCourtNameBO.FromCourtName))
                {
                    param[2] = new SqlParameter("@Transfrom", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@Transfrom", objTransferCourtNameBO.FromCourtName);
                }

                if (String.IsNullOrEmpty(objTransferCourtNameBO.ToCourtName))
                {
                    param[3] = new SqlParameter("@TransTo", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@TransTo", objTransferCourtNameBO.ToCourtName);
                }

                if (String.IsNullOrEmpty(objTransferCourtNameBO.nature_proc))
                {
                    param[4] = new SqlParameter("@nature_proc", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@nature_proc", objTransferCourtNameBO.nature_proc);
                }
                param[5] = new SqlParameter("@CODE", objTransferCourtNameBO.CODE);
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

        public int InsertTransferCourtNameStatus(TransferCourtNameBO objTransCont, ref string err, string xml)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[15];
                param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
                param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
                param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
                param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
                param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
                param[5] = new SqlParameter("@Xml", xml);
                param[6] = new SqlParameter("@TransferDate", objTransCont.TransferDate);
                param[7] = new SqlParameter("@TransformFrom", objTransCont.TransformFrom);
                param[8] = new SqlParameter("@TransformTo", objTransCont.TransformTo);
                param[9] = new SqlParameter("@CreatedType", DBNull.Value);
                param[10] = new SqlParameter("@FromCrtNmSeq", objTransCont.FromCourtNmSeq);
                param[11] = new SqlParameter("@ToCrtNmSeq", objTransCont.ToCourtNmSeq);
                param[12] = new SqlParameter("@Status", objTransCont.Status);
                param[13] = new SqlParameter("@HdrSeq", objTransCont.HdrSeq);
                param[14] = new SqlParameter("@Remarks", objTransCont.Remark);


                int result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Transfer_CourtName_Insert", param);
                return result;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }

        public DataSet InsertTransferCourtName(TransferCourtNameBO objTransCont, ref string err, string xmlContType)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
                param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
                param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
                param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
                param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
                param[5] = new SqlParameter("@Xml", xmlContType);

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
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_SaveTransCrtNmRequest", param);
                return ds;
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetCaseList(string NatureProc, string CaseDesc, string JuridictionBranch, string CourtType, string CourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@nature_Seq", NatureProc);
                param[1] = new SqlParameter("@CaseDecriptionSeq", CaseDesc);
                param[2] = new SqlParameter("@JurisdictionCode", JuridictionBranch);
                param[3] = new SqlParameter("@CourtType", CourtType);
                param[4] = new SqlParameter("@CourtName", CourtName);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Lgl_Trans_Case_Dtl_ForTrnsferCourtType", param);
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

        //public DataTable GetCaseList(string strnatureproc, string strAdvocateSeq, string nature_Seq, ref string Err)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[3];
        //        param[0] = new SqlParameter("@natureproc", strnatureproc);
        //        param[1] = new SqlParameter("@AdvocateSeq", strAdvocateSeq);
        //        param[2] = new SqlParameter("@nature_Seq", nature_Seq);
        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Lgl_Trans_Case_Dtl",param);
        //        if (ds.Tables.Count > 0)
        //        {
        //            return ds.Tables[0];
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}

        //public DataTable GetValidContracts(TransferContractBO obj, ref string Err)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[7];
        //        param[0] = new SqlParameter("@ContractNo", obj.ContractNo);
        //        param[1] = new SqlParameter("@CaseNo", obj.SysCaseNo);
        //        param[2] = new SqlParameter("@CategoryName", obj.nature_proc);
        //        param[3] = new SqlParameter("@AdvocateCode1", obj.FromAdvSeq);
        //        param[4] = new SqlParameter("@AdvocateCode2", obj.ToAdvSeq);
        //        param[5] = new SqlParameter("@Code", obj.code);
        //        if(obj.code == "B")
        //        {
        //            param[6] = new SqlParameter("@TransferDate", obj.TransferDate);
        //        }
        //        else
        //        {
        //            param[6] = new SqlParameter("@TransferDate", DBNull.Value);

        //        }
        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_validate_Trans_Contract", param);
        //        if(ds.Tables.Count > 0)
        //        {
        //            return ds.Tables[0];
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}

        //public DataSet InsertTransferContract(TransferContractBO objTransCont, ref string Err, String XmlContType)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[8];
        //        param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
        //        param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
        //        param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
        //        param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
        //        param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
        //        param[5] = new SqlParameter("@Xml", XmlContType);

        //        if (!String.IsNullOrEmpty(objTransCont.LotFileFullPath1))
        //        {
        //            param[6] = new SqlParameter("@LotFileFullPath", objTransCont.LotFileFullPath1);
        //        }
        //        else
        //        {
        //            param[6] = new SqlParameter("@LotFileFullPath", null);
        //        }
        //        if (!String.IsNullOrEmpty(objTransCont.LotFileName1))
        //        {
        //            param[7] = new SqlParameter("@LotFileName", objTransCont.LotFileName1);
        //        }
        //        else
        //        {
        //            param[7] = new SqlParameter("@LotFileName", null);
        //        }
        //        //param[14] = new SqlParameter("@XmlBranType", XmlBranType);
        //        //param[15] = new SqlParameter("@TransConSeq", SqlDbType.VarChar, 500);
        //        //param[15].Direction = ParameterDirection.Output;
        //        //DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Transfer_Contract_Insert", param);
        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_SaveTransConRequest_V4", param);
        //        return ds;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }
        //}


        //public int InsertTransferContractStatus(TransferContractBO objTransCont, ref string Err, String Xml)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[15];
        //        param[0] = new SqlParameter("@CreatedBy", objTransCont.CreatedBy);
        //        param[1] = new SqlParameter("@CreatedByUName", objTransCont.CreatedByUName);
        //        param[2] = new SqlParameter("@CreatedIP", objTransCont.CreatedIP);
        //        param[3] = new SqlParameter("@SessionId", objTransCont.SessionID);
        //        param[4] = new SqlParameter("@FormCode", objTransCont.FormCode);
        //        param[5] = new SqlParameter("@Xml", Xml);
        //        param[6] = new SqlParameter("@TransferDate", objTransCont.TransferDate);
        //        param[7] = new SqlParameter("@TransformFrom", objTransCont.TransformFrom);
        //        param[8] = new SqlParameter("@TransformTo", objTransCont.TransformTo);
        //        param[9] = new SqlParameter("@CreatedType", DBNull.Value);
        //        param[10] = new SqlParameter("@FromAdvSeq", objTransCont.FromAdvSeq);
        //        param[11] = new SqlParameter("@ToAdvSeq", objTransCont.ToAdvSeq);
        //        param[12] = new SqlParameter("@Status", objTransCont.Status);
        //        param[13] = new SqlParameter("@HdrSeq", objTransCont.HdrSeq);
        //        param[14] = new SqlParameter("@Remarks", objTransCont.Remark);


        //        int result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_Transfer_Contract_Insert_V4", param);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return 0;
        //    }
        //}
    }
}
