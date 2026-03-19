using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Net.Mail;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Xml.Linq;
using DataAccessLayer;

/// <summary>
/// Summary description for SessionBAL
/// </summary>
public class ConfirmContractBAL_New
{
    public ConfirmContractBAL_New()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void Mailcontaint(string ToMailId, string RefNo, string Branch, string ReqDate, string contractTot, string ConfirmBy, string ConfirmByName, string ApprovalStatus)
    {

        try
        {

            string MsgBody = string.Empty;
            MsgBody = "<html><head><title>FD Mailer</title>";
            MsgBody += "<style>.tbl{width: 50%;font-family: Times New Roman;font-size: 10pt;cursor: pointer;}";
            MsgBody += ".tbl tr :hover{background-color: #EEEEEE;}</style>";
            MsgBody += "</head><body><table width=\"100%\">";
            MsgBody += "<tr><td><strong>Dear Concern,<br/><br/></strong></td></tr>";
            MsgBody += "<tr><td><span>Your reference no." + RefNo + " dated " + ReqDate + " for Recall Notice of " + contractTot + " contracts </span><br /></td></tr>";
            MsgBody += "<tr><td><span> has been " + ApprovalStatus + " by " + ConfirmByName + "(" + ConfirmBy + "). </span></td></tr>";
            MsgBody += "<tr><td><br /><strong>Regards,<br />Legal Team</p></strong></td></tr></table></body></html>";
            string subject = "Recall Notice";
            SmtpClient server = Mail.SmtpServer("172.30.0.117", 25, "mfin.fd@mahfin.com", "fd123456");
            Mail.SendMail("Legal Notice", "mfin.fd@mahfin.com", ToMailId, subject, MsgBody, server);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
          //  throw ex;
        }
    }

    public string GetContractForUploadXML(DataTable dt)
    {
        try
        {
            XDocument LegalString = new XDocument(new XDeclaration("1.0", "utf-8", "true"),
                            new XElement("NEWDATASET", from cust in dt.AsEnumerable()
                                                       select new XElement("XLDATA",
                                                          new XElement("f_ContractCd", cust["f_ContractCd"]),
                                                          new XElement("F_REFERENCE_NO", cust["F_REFERENCE_NO"]),
                                                          new XElement("BRANCH", cust["BRANCH"]),
                                                          new XElement("ConfirmedBy", cust["ConfirmedBy"]),
                                                          new XElement("CreatedDate", cust["CreatedDate"]),
                                                          new XElement("ApprovalStatus", cust["ApprovalStatus"]),
                                                          new XElement("ApprovalRemark", cust["ApprovalRemark"])
            )));

            return LegalString.ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return string.Empty;
            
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

    public DataTable GetContractDetails(string type, string YYYYMM, string branch, string NoticeType, string refNo)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PARA", type));
            cmd.Parameters.Add(new SqlParameter("@YYYYMM", YYYYMM));
            cmd.Parameters.Add(new SqlParameter("@BRANCH", branch));
            cmd.Parameters.Add(new SqlParameter("@NoticeType", NoticeType));
            cmd.Parameters.Add(new SqlParameter("@F_REFERENCE_NO", refNo));
            cmd.CommandText = "usp_Get_ContractDtl_ForConfirm";
            dt = DAL.GetDatatable(cmd);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return dt;
    }

     public DataTable GetRefNoForConfirm(string YYYYMM, ref string Err)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_Get_RefNo_Branch";
            cmd.Parameters.Add(new SqlParameter("@PARA", "BRANCH_REFNO"));
            cmd.Parameters.Add(new SqlParameter("@YYYYMM", YYYYMM));
            dt = DAL.GetDatatable(cmd);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return dt;
    }

    public int UpdateConfirmContractXML(string XML, ref string Err)
    {
        int Res = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_Recall_update_ConfirmContract";
            cmd.Parameters.Add(new SqlParameter("@XmlDocument", XML.ToString()));
            Res = DAL.ExicuteNonQuery(cmd);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return Res;
    }

    public DataTable GetBranchForConfirm(string YYYYMM)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_Get_RefNo_Branch";
            cmd.Parameters.Add(new SqlParameter("@PARA", "BRANCH"));
            cmd.Parameters.Add(new SqlParameter("@YYYYMM", YYYYMM));
            dt = DAL.GetDatatable(cmd);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return dt;

    }


}
