using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class NatureProceedings
    {
        
        
        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _Description;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        DateTime _StartDate;
        public DateTime StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value; }
        }

        DateTime _EndDate;
        public DateTime EndDate
        {
            get { return _EndDate; }
            set { _EndDate = value; }
        }

        string _Code;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        string _ABR;

        public string ABR
        {
            get { return _ABR; }
            set { _ABR = value; }
        }
        int _SEQ;

        public int SEQ
        {
            get { return _SEQ; }
            set { _SEQ = value; }
        }

        string _SEQCODE;

        public string SEQCODE
        {
            get { return _SEQCODE; }
            set { _SEQCODE = value; }
        }
        string _CreatedBy;
        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        string _CreatedIP;
        public string CreatedIP
        {
            get { return _CreatedIP; }
            set { _CreatedIP = value; }
        }

        bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }

        int _SessionID;
        public int SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
        }

        string _FormCode;
        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
        }

        string _UpdatedBy;
        public string UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }

        string _UpdatedIP;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }
        private string m_CreatedByUName = string.Empty;

        public string CreatedByUName
        {
            get { return m_CreatedByUName; }
            set { m_CreatedByUName = value; }
        }
        private string m_UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return m_UpdatedByUName; }
            set { m_UpdatedByUName = value; }
        }

        string _Val = string.Empty;

        public string Val
        {
            get { return _Val; }
            set { _Val = value; }
        }

        // Coded by Vinayak Pevekar 12 mar 2012

        string _CreatedID;
        public string CreatedID
        {
            get { return _CreatedID; }
            set { _CreatedID = value; }
        }

        string _CreatedType;
        public string CreatedType
        {
            get { return _CreatedType; }
            set { _CreatedType = value; }
        }

        string _UpdatedID;
        public string UpdatedID
        {
            get { return _UpdatedID; }
            set { _UpdatedID = value; }
        }

        string _UpdatedType;
        public string UpdatedType
        {
            get { return _UpdatedType; }
            set { _UpdatedType = value; }
        }
    }
}
