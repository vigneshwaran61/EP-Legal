using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Xml.Linq;
/// <summary>
/// Summary description for NoticeRequestBAL
/// </summary>
public class ValidNoticeRequestBAL
{
    SqlCommand cmd;
  
     public ValidNoticeRequestBAL()
    {
       
    }

   
    public DataSet Get_valid_Invalid_contract(DynamicFilterBO ddlObjBo, string ContractNo, string SearchBy, ref string Err)
    {
        DataSet ds = new DataSet();
        try
        {
            cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_get_Recall_Valid_Invlid_Contract";
            cmd.Parameters.Add(new SqlParameter("@ZONE", ddlObjBo.Zone));
            cmd.Parameters.Add(new SqlParameter("@STATE", ddlObjBo.State));
            cmd.Parameters.Add(new SqlParameter("@REGION", ddlObjBo.Region));
            cmd.Parameters.Add(new SqlParameter("@branch", ddlObjBo.Branch));
            cmd.Parameters.Add(new SqlParameter("@ContractNo", ContractNo));
            cmd.Parameters.Add(new SqlParameter("@SearchBy", SearchBy));
            ds = DAL.GetDataSet(cmd);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        return ds;
    }
    public int InsertContractXML(string xml, string refno, ref string Err)
    {
        int Res = 0;
        try
        {
            cmd = new SqlCommand();
            cmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_Recall_XMLLegal_system";
            cmd.Parameters.Add(new SqlParameter("@XmlDocument", xml.ToString()));
            Res = DAL.ExicuteNonQuery(cmd);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
        return Res;
    }
    


    public void Mailcontaint(string ToMailId, string RefNo, string Branch, string CreatedBy,string CreatedByName, string ContractTot)
    {
        try
        {
            string MsgBody = string.Empty;
            MsgBody = "<html><head><title>FD Mailer</title>";
            MsgBody += "<style>.tbl{width: 50%;font-family: Times New Roman;font-size: 10pt;cursor: pointer;}";
            MsgBody += ".tbl tr :hover{background-color: #EEEEEE;}</style>";
            MsgBody += "</head><body><table width=\"100%\">";
            MsgBody += "<tr><td><strong>Dear Concern,<br/><br/></strong></td></tr>";
            MsgBody += "<tr><td><span>Recall Notice requests of (" + ContractTot + ") contracts is received from " + CreatedByName + "(" + CreatedBy + "). </span><br /></td></tr>";
            MsgBody += "<tr><td><span>The request has now been forwarded to you for 1st Level Approval. Kindly approve/reject so that it can be processed further. The reference number is  " + RefNo + ".</span></td></tr>";
            MsgBody += "<tr><td><br /><strong>Regards,<br />Legal Team</p></strong></td></tr></table></body></html>";
            string subject = "Recall Notice Request";
            SmtpClient server = Mail.SmtpServer("172.30.0.117", 25, "mfin.fd@mahfin.com", "fd123456");
            Mail.SendMail("Legal Notice", "mfin.fd@mahfin.com", ToMailId, subject, MsgBody, server);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
    }

    public string GetContractForUploadXML(DataTable dt)
    {
        try
        {
            XDocument LegalString = new XDocument(new XDeclaration("1.0", "utf-8", "true"),
            new XElement("NEWDATASET", from cust in dt.AsEnumerable()
                                                       select new XElement("XLDATA",
                                                       new XElement("CONTRACTNO", cust["CONTRACTNO"]),
                                                       new XElement("REFERENCENO", cust["REFERENCENO"]),
                                                       new XElement("YYYYMM", cust["YYYYMM"]),
                                                       new XElement("Branch", cust["Branch"]),
                                                       new XElement("NoticeType", cust["NoticeType"]),
                                                        new XElement("CreatedID", cust["CreatedID"]),
                                                        new XElement("CreatedType", cust["CreatedType"]),
                                                        new XElement("CreatedBy", cust["CreatedBy"]),
                                                        new XElement("CreatedIP", cust["CreatedIP"]),
                                                        new XElement("SessionID", cust["SessionID"]),
                                                        new XElement("FormIDCode", cust["FormIDCode"]),
                                                        new XElement("CreatedByUName", cust["CreatedByUName"]),
                                                        new XElement("f_IsRequest", cust["f_IsRequest"])
                                                        )
                                            ));

            return LegalString.ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return string.Empty;

           // throw ex;
        }
    }
   


}
