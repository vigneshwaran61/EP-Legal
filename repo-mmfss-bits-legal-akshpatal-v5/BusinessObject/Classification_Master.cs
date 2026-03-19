using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class Classification_Master
    {
        int _ClassificationMstID;
        public int ClassificationMstID
        {
            get { return _ClassificationMstID; }
            set { _ClassificationMstID = value; }
        }
        string _ClassifCode;

        public string ClassifCode
        {
            get { return _ClassifCode; }
            set { _ClassifCode = value; }
        }

        string _FormCode;

        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
        }
        string _Abr = string.Empty;

        public string Abr
        {
            get { return _Abr; }
            set { _Abr = value; }
        }

        string _SequenceNo;

        public string SequenceNo
        {
            get { return _SequenceNo; }
            set { _SequenceNo = value; }
        }
        string _ClassifName;

        public string ClassifName
        {
            get { return _ClassifName; }
            set { _ClassifName = value; }
        }
        

        string  _ClassificationMst_Seq;
        public string ClassificationMst_Seq
        {
            get { return _ClassificationMst_Seq; }
            set { _ClassificationMst_Seq = value; }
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
        private string m_CreatedIP = string.Empty;

        public string CreatedIP
        {
            get { return m_CreatedIP; }
            set { m_CreatedIP = value; }
        }
        private int m_SessionID;

        public int SessionID
        {
            get { return m_SessionID; }
            set { m_SessionID = value; }
        }
        private bool m_Active;
        public bool Active
        {
            get { return m_Active; }
            set { m_Active = value; }
        }
        private int m_FormID;
        public int FormID
        {
            get { return m_FormID; }
            set { m_FormID = value; }
        }
        private string m_CreatedBy = string.Empty;
        public string CreatedBy
        {
            get { return m_CreatedBy; }
            set { m_CreatedBy = value; }
        }
        private string m_UpdatedIp = string.Empty;
        public string UpdatedIp
        {
            get { return m_UpdatedIp; }
            set { m_UpdatedIp = value; }
        }
        private string m_UpdatedBy = string.Empty;
        public string UpdatedBy
        {
            get { return m_UpdatedBy; }
            set { m_UpdatedBy = value; }
        }



        private string m_CreatedByUName = string.Empty;

        public string CreatedByUName
        {
            get { return m_CreatedByUName; }
            set { m_CreatedByUName = value; }
        }
        string m_UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return m_UpdatedByUName; }
            set { m_UpdatedByUName = value; }
        }
        private DateTime m_CreatedDate;

        public DateTime CreatedDate
        {
            get { return m_CreatedDate; }
            set { m_CreatedDate = value; }
        }

        private DateTime m_UpdatedDate;
        

        public DateTime UpdatedDate
        {
            get { return m_UpdatedDate; }
            set { m_UpdatedDate = value; }
        }

    }
}
