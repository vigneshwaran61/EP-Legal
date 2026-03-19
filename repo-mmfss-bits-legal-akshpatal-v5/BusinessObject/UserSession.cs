using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
   public class UserSession
    {
      

       DateTime _SignInTime;
       public DateTime SignInTime
       {
           get { return _SignInTime; }
           set { _SignInTime = value; }
       }

       string _SessionEntityID = string.Empty;

       public string SessionEntityID
       {
           get { return _SessionEntityID; }
           set { _SessionEntityID = value; }
       }
       int _SessionUserID;
       public int SessionUserID
       {
           get { return _SessionUserID; }
           set { _SessionUserID = value; }
       }

       string _SessionUserName;
       public string SessionUserName
       {
           get { return _SessionUserName; }
           set { _SessionUserName = value; }
       }

       string _SessionDomainName;
       public string SessionDomainName
       {
           get { return _SessionDomainName; }
           set { _SessionDomainName = value; }
       }

       string _SessionDatabaseName;
       public string SessionDatabaseName
       {
           get { return _SessionDatabaseName; }
           set { _SessionDatabaseName = value; }
       }

       string _SessionIPAddress;
       public string SessionIPAddress
       {
           get { return _SessionIPAddress; }
           set { _SessionIPAddress = value; }
       }

       string _SessionMacAddress;
       public string SessionMacAddress
       {
           get { return _SessionMacAddress; }
           set { _SessionMacAddress = value; }
       }

       string _SessionInstanceName;
       public string SessionInstanceName
       {
           get { return _SessionInstanceName; }
           set { _SessionInstanceName = value; }
       }

       string _SessionServerIP;
       public string SessionServerIP
       {
           get { return _SessionServerIP; }
           set { _SessionServerIP = value; }
       }


       string _SessionEntityCode;
       public string SessionEntityCode
       {
           get { return _SessionEntityCode; }
           set { _SessionEntityCode = value; }
       }

       string _SessionEntityName;
       public string SessionEntityName
       {
           get { return _SessionEntityName; }
           set { _SessionEntityName = value; }
       }

       string _SessionEntityTypeCode;
       public string SessionEntityTypeCode
       {
           get { return _SessionEntityTypeCode; }
           set { _SessionEntityTypeCode = value; }
       }

       string _SessionCompanyCode;
       public string SessionCompanyCode
       {
           get { return _SessionCompanyCode; }
           set { _SessionCompanyCode = value; }
       }


       string _SessionCompanyDesc;
       public string SessionCompanyDesc
       {
           get { return _SessionCompanyDesc; }
           set { _SessionCompanyDesc = value; }
       }

       string _SessionCreatedBy;
       public string SessionCreatedBy
       {
           get { return _SessionCreatedBy; }
           set { _SessionCreatedBy = value; }
       }

       string _SessionUserMobileNo;
       public string SessionUserMobileNo
       {
           get { return _SessionUserMobileNo; }
           set { _SessionUserMobileNo = value; }
       }

       string _SessionUserEmailID;
       public string SessionUserEmailID
       {
           get { return _SessionUserEmailID; }
           set { _SessionUserEmailID = value; }
       }


    }
}
