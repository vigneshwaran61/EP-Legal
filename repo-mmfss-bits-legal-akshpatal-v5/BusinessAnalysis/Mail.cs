using System;
using System.Configuration;
using System.IO;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// Summary description for Mail
/// created by Ravnindra
/// </summary>
public class Mail
{
	public Mail()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public static SmtpClient SmtpServer(string host, int port, string Uname, string password)
    {
        SmtpClient smtp = new SmtpClient();
        try
        {
            smtp.Host = host;
            smtp.Port = port;//Specify your port No;
            smtp.EnableSsl = false; //Depending on server SSL Settings true/false
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            NetworkCred.UserName = Uname;
            NetworkCred.Password = password;
            smtp.UseDefaultCredentials = true;
            smtp.Credentials = NetworkCred;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
           // throw ex;
        }
        return smtp;
    }

    public static bool SendMail(string DisplayName, string FromMail, string ToMail, string subject, string MsgBody, SmtpClient SmtpServer)
    {
        bool MailFlag = false;
        MailMessage Mailmsg = new MailMessage();
        try
        {
            if (IsValidEmail(ToMail))
            {
                Mailmsg.From = new MailAddress(FromMail, DisplayName);
                Mailmsg.To.Add(ToMail);
                //msg.CC.Add(MailCC);
                // msg.Attachments.Add(new Attachment(PDFPath));
                Mailmsg.Subject = subject;
                Mailmsg.IsBodyHtml = true;
                Mailmsg.Body = MsgBody;
                SmtpServer.Send(Mailmsg);
                MailFlag = true;
            }

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        finally
        {
            Mailmsg.Dispose();
            SmtpServer = null;
        }
        return MailFlag;
    }

    public static bool IsValidEmail(string emailid)
    {
        if (String.IsNullOrEmpty(emailid))
        {
            return false;
        }
        else
        {
            return Regex.IsMatch(emailid,
             @"\A(?:[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\Z");
        }
    }
}