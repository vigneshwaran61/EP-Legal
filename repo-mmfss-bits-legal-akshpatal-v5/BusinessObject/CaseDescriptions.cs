using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class CaseDescriptions
    {
        int _CaseDescriptionID;
        public int CaseDescriptionID
        {
            get { return _CaseDescriptionID; }
            set { _CaseDescriptionID = value; }
        }

        string _CaseDescriptionCode;
        public string CaseDescriptionCode
        {
            get { return _CaseDescriptionCode; }
            set { _CaseDescriptionCode = value; }
        }

        int _NatureProceedingID;
        public int NatureProceedingID
        {
            get { return _NatureProceedingID; }
            set { _NatureProceedingID = value; }
        }

        string _NatureProceedingCode;
        public string NatureProceedingCode
        {
            get { return _NatureProceedingCode; }
            set { _NatureProceedingCode = value; }
        }

        string _CaseDiscriptionName;
        public string CaseDiscriptionName
        {
            get { return _CaseDiscriptionName; }
            set { _CaseDiscriptionName = value; }
        }

        string _CaseDiscriptionDetail;
        public string CaseDiscriptionDetail
        {
            get { return _CaseDiscriptionDetail; }
            set { _CaseDiscriptionDetail = value; }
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


        string _CreatedBy=string.Empty;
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

        DateTime _CreatedDate;
        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }


        string _UpdateBy=string.Empty;
        public string UpdateBy
        {
            get { return _UpdateBy; }
            set { _UpdateBy = value; }
        }

        string _UpdatedIP;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }

        DateTime _UpdatedDate;
        public DateTime UpdatedDate
        {
            get { return _UpdatedDate; }
            set { _UpdatedDate = value; }
        }
        
        int _SessionID;
        public int SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
        }

        bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }

        string _FormCode;
        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
        }

        string _CreatedByUname = string.Empty;

        public string CreatedByUname
        {
            get { return _CreatedByUname; }
            set { _CreatedByUname = value; }
        }


        string _SequenceNo = string.Empty;

        public string SequenceNo
        {
            get { return _SequenceNo; }
            set { _SequenceNo = value; }
        }

        string _Abr = string.Empty;

        public string Abr
        {
            get { return _Abr; }
            set { _Abr = value; }
        }

        int _seq;

        public int Seq
        {
            get { return _seq; }
            set { _seq = value; }
        }

        string _natureProceedinseq = string.Empty;

        public string NatureProceedinseq
        {
            get { return _natureProceedinseq; }
            set { _natureProceedinseq = value; }
        }

        string _UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return _UpdatedByUName; }
            set { _UpdatedByUName = value; }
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
