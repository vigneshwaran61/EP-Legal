using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class UserLogin
    {

        string _SessionID;
        public string SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
        }

        string _UserName;

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        
        string _UserPassword;
        public string UserPassword
        {
            get { return _UserPassword; }
            set { _UserPassword = value; }
        }

        int _UserId;
        public int UserId
        {
            get { return _UserId; }
            set { _UserId = value; }
        }

        bool _UserLogged;
        public bool UserLoggeds
        {
            get { return _UserLogged; }
            set { _UserLogged = value; }
        }

        string _EntityType;
        public string EntityType
        {
            get { return _EntityType; }
            set { _EntityType = value; }
        }

        string _EntityName;
        public string EntityName
        {
            get { return _EntityName; }
            set { _EntityName = value; }
        }
        
        string _EntityCode;
        public string EntityCode
        {
            get { return _EntityCode; }
            set { _EntityCode = value; }
        }

        string _Mobile;
        public string Mobile
        {
            get { return _Mobile; }
            set { _Mobile = value; }
        }

        string _EmailID;
        public string EmailID
        {
            get { return _EmailID; }
            set { _EmailID = value; }
        }

        string _EntityCompanyCode;
        public string EntityCompanyCode
        {
            get { return _EntityCompanyCode; }
            set { _EntityCompanyCode = value; }
        }

        string _EntityCompanyDesc;
        public string EntityCompanyDesc
        {
            get { return _EntityCompanyDesc; }
            set { _EntityCompanyDesc = value; }
        }

        string _EntityID;
        public string EntityID
        {
            get { return _EntityID; }
            set { _EntityID = value; }
        }

        DateTime _UserLoggedDateTime;
        public DateTime UserLoggedDateTime
        {
            get { return _UserLoggedDateTime; }
            set { _UserLoggedDateTime = value; }
        }

        string _LoginIP;
        public string LoginIP
        {
            get { return _LoginIP; }
            set { _LoginIP = value; }
        }

        string _LoginHost;
        public string LoginHost
        {
            get { return _LoginHost; }
            set { _LoginHost = value; }
        }
        private string m_FormIDCode = string.Empty;

        public string FormIDCode
        {
            get { return m_FormIDCode; }
            set { m_FormIDCode = value; }
        }
        private int m_FormID;

        public int FormID
        {
            get { return m_FormID; }
            set { m_FormID = value; }
        }

        public string WorkingBaseCompName { get; set; }
    }
}
