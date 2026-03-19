using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Net.Mail;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
/// <summary>
/// Summary description for SessionBAL
/// </summary>
public class UploadContractDetailBAL
{
    
    UploadContractDetailDAL objUploadContractDetailDAL = null;
   // string ConnLegal =ConfigurationManager.AppSettings["ConnectionString"].ToString();
    public UploadContractDetailBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    // for Confirm contract
    public List<string> GetMailIds()
    {

        List<string> list = new List<string>();
        list.Add("vibhute.ravindra@mahfin.com");
       // list.Add("prajapati.hitesh2@mahfin.com");
        //list.Add("JOSHI.ASHISH3@mahindra.com");
        //list.Add("GARIMA.SUSHMITA@mahindra.com");
        //list.Add("PANDEY.CHHAMA@mahindra.com");
        //list.Add("kumari.swati@mahfin.com");
        return list;

    }
    public void Mailcontaint(string ToMailId, string RefNo, string Branch, string ConfirmBy)
    {

        try
        {

            string MsgBody = string.Empty;
            MsgBody = "<html><head><title>FD Mailer</title>";
            MsgBody += "<style>.tbl{width: 50%;font-family: Times New Roman;font-size: 10pt;cursor: pointer;}";
            MsgBody += ".tbl tr :hover{background-color: #EEEEEE;}</style>";
            MsgBody += "</head><body><table width=\"100%\">";
            MsgBody += "<tr><td><strong><p>Dear Concern,</p><br/></strong></td></tr>";
            MsgBody += "<tr><td><span>This is Notification Mail for 'legal Notice request' confirmed By <strong> " + ConfirmBy + "</strong> for the <strong>" + Branch + "</strong> Branch with reference No is :<strong> " + RefNo + "</strong> </span><br /><br /></td></tr>";
           // MsgBody += "<tr><td><strong><span>This is test massage for Recall Notice, Please Ignor this Mail</span></strong></td></tr>";
            MsgBody += "<tr><td><br /><strong>Regards,<br />Legal Team</p></strong></td></tr></table></body></html>";
            string subject = "Recall Notice Reference";
            SmtpClient server = Mail.SmtpServer("172.30.0.117", 25, "mfin.fd@mahfin.com", "fd123456");
            Mail.SendMail("Legal Notice", "mfin.fd@mahfin.com", ToMailId, subject, MsgBody, server);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
    }
    public DataTable GetYYYYMM()
    {
        DataTable dt = new DataTable();
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_get_YYYYMM";
            dt = DAL.GetDatatable(cmd);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source); 
            //throw ex;
        }
        return dt;
    }

    //public DataTable GetContractSummaryForConfirm(string type, string branch, string refNo, string YYYYMM)
    //{
    //    try
    //    {
    //        DataSet ds = new DataSet();
    //        SqlParameter[] param = new SqlParameter[5];
    //        param[0] = new SqlParameter("@PARA", "SUMMARY");
    //        param[1] = new SqlParameter("@BRANCH", branch);

    //        if (String.IsNullOrEmpty(refNo))
    //        {
    //            param[2] = new SqlParameter("@F_REFERENCE_NO", DBNull.Value);
    //        }
    //        else
    //        {
    //            param[2] = new SqlParameter("@F_REFERENCE_NO", refNo);
    //        }
    //        param[3] = new SqlParameter("@NoticeType", type);
    //        param[4] = new SqlParameter("@YYYYMM", YYYYMM);
    //        ds = SqlHelper.ExecuteDataset(ConnLegal, CommandType.StoredProcedure, "usp_Get_ContractDtl_ForConfirm", param);
    //        return ds.Tables[0];
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}


    public DataTable GetContractDtlForConfirm(string type, string branch, string refNo)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetContractDtlForConfirm(type, branch, refNo);
        return dt;
    }
    public DataTable GetALLContractSummary()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetALLContractSummary();
        return dt;
    }
    public DataTable GetRefNoForConfirm(string branch, ref  string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetRefNoForConfirm(branch, ref Err);
        return dt;
    }
    // Confirm contract
    public int InsertContractDetail(UploadContractDetailBO objBulkRequisitions, ref string Err)
        {
            int Res = 0;
            objUploadContractDetailDAL = new UploadContractDetailDAL();
            try
            {
                
                Res = objUploadContractDetailDAL.InsertContractDetail(objBulkRequisitions, ref Err);
                return Res;
            }
            catch (Exception ex)
            {
               
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return 0;
            }
        }
    public int InsertHdr(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.InsertHdr(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int UpdateCreatedDetails(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.UpdateCreatedDetails(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractDetail_log(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.InsertContractDetail_log(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int InsertContractXML(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.InsertContractXML(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int DeleteContractDetail(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.DeleteContractDetail(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int SortContractDetail(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.SortContractDetail(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public DataTable GetInvalidContracts()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetInvalidContracts();
        return dt;
    }
    public DataTable GetContractType()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetContractType();
        return dt;
    }
    public DataTable Getyyyymm()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.Getyyyymm();
        return dt;
    }
    public DataTable GetyyyymmForUpload()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetyyyymmForUpload();
        return dt;
    }
    //public DataTable GetBranchForConfirm()
    //{
    //    objUploadContractDetailDAL = new UploadContractDetailDAL();
    //    DataTable dt = objUploadContractDetailDAL.GetBranchForConfirm();
    //    return dt;
    //}
    public DataTable GetRefNo( UploadContractDetailBO objbo,ref  string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetRefNo(objbo, ref Err);
        return dt;
    }

    public DataTable GetAvailabilityContract(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetAvailabilityContract(objBulkRequisitions, ref Err);
        return dt;
    }
    public DataTable GetYYYYMMId(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetYYYYMMId(objBulkRequisitions, ref Err);
        return dt;
    }
    public DataTable GetvalidContracts(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetvalidContracts(objbo, ref Err);
        return dt;
    }

    public DataTable GetInvalidContractsNo()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetInvalidContractsNo();
        return dt;
    }
    public DataTable GetvalidContractsNo()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetvalidContractsNo();
        return dt;
    }
   // GetContractNo
    public DataTable GetContractNo(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetContractNo(objbo, ref Err);
        return dt;
    }
    public DataTable GetReceiptReport(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetReceiptReport(objbo, ref Err);
        return dt;
    }
    public DataTable GetDuplicateNo(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetDuplicateNo(objbo, ref Err);
        return dt;
    }
    public int UpdateYYYYMMFlag(UploadContractDetailBO upload_contract_dtl, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.UpdateYYYYMMFlag(upload_contract_dtl, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int UpdateHdr(UploadContractDetailBO upload_contract_dtl, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.UpdateHdr(upload_contract_dtl, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int SendMail(UploadContractDetailBO upload_contract_dtl, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.SendMail(upload_contract_dtl, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetValidInvalidCnt(UploadContractDetailBO objbo, ref  string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetValidInvalidCnt(objbo, ref Err);
        return dt;
    }
    public DataSet GetAllContractNo(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataSet ds = objUploadContractDetailDAL.GetAllContractNo(objbo, ref Err);
        return ds;
    }

    public DataSet GetAllContractNo_Upld(UploadContractDetailBO objbo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataSet ds = objUploadContractDetailDAL.GetAllContractNo_Upld(objbo, ref Err);
        return ds;
    }

    public int lgl_recall_valid_Step1(string refno, ref string Err)
    {
        try
        {
            return new UploadContractDetailDAL().lgl_recall_valid_Step1(refno, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetValidCnt(ref string Err) 
    {
        try
        {
            return new UploadContractDetailDAL().GetValidCnt(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;

           // throw;
        }
    }

    public DataTable GetInvalidCnt(ref string Err)
    {
        try
        {
            return new UploadContractDetailDAL().GetInvalidCnt(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
          //  throw;
        }
    }

    public DataTable GetValidRecallCnt(ref string Err)
    {
        try
        {
            return new UploadContractDetailDAL().GetValidRecallCnt(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
          //  throw;
        }
    }
    public DataTable GetInValidRecallCnt(ref string Err)
    {
        try
        {
            return new UploadContractDetailDAL().GetInValidRecallCnt(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
           // throw;
        }
    }
    public DataTable GetRecallLitigatedCnt(ref string Err)
    {
        try
        {
            return new UploadContractDetailDAL().GetRecallLitigatedCnt(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
          //  throw;
        }
    }
    public int UpdateConfirmContractXML(string XML, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {
            Res = objUploadContractDetailDAL.UpdateConfirmContractXML(XML, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public DataTable GetyyyymmForConfirm()
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetyyyymmForConfirm();
        return dt;
    }
    public DataTable GetRefNoForConfirm(UploadContractDetailBO objbo, ref  string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetRefNoForConfirm(objbo, ref Err);
        return dt;
    }
    public DataTable GetLotNo(ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.GetLotNo(ref Err);
        return dt;
    }
    public DataTable CheckValidContract(string contractNo, ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataTable dt = objUploadContractDetailDAL.CheckValidContract(contractNo, ref Err);
        return dt;
    }

    public DataSet GetAllCurrentNotice_70(ref string Err)
    {
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        DataSet ds = objUploadContractDetailDAL.GetAllCurrentNotice_70( ref Err);
        return ds;
    }
    public int Insert_Recall_XMLManual(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.Insert_Recall_XMLManual(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int Insert_Recall_XMLManualHDR(UploadContractDetailBO objBulkRequisitions, ref string Err)
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {

            Res = objUploadContractDetailDAL.Insert_Recall_XMLManualHDR(objBulkRequisitions, ref Err);
            return Res;
        }
        catch (Exception ex)
        {

            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int InsertContractDetailValidInvalid(ValidInvalidBO ValidInvalidBO, ref string Err) 
    {
        int Res = 0;
        objUploadContractDetailDAL = new UploadContractDetailDAL();
        try
        {
            Res = objUploadContractDetailDAL.InsertContractDetailValidInvalid(ValidInvalidBO, ref Err);
            return Res;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
}
