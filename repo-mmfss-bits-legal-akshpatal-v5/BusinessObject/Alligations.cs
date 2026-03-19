using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class Alligations
    {
        int _AllegationID;
        public int AllegationID
        {
            get { return _AllegationID; }
            set { _AllegationID = value; }
        }

        string _Code;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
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

        string _AllegationName;
        public string AllegationName
        {
            get { return _AllegationName; }
            set { _AllegationName = value; }
        }

        string _AllegationDesc;
        public string AllegationDesc
        {
            get { return _AllegationDesc; }
            set { _AllegationDesc = value; }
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
        string _CreatedID = string.Empty;

        public string CreatedID
        {
            get { return _CreatedID; }
            set { _CreatedID = value; }
        }
        string _CreatedType = string.Empty;

        public string CreatedType
        {
            get { return _CreatedType; }
            set { _CreatedType = value; }
        }
        string _UpdatedID = string.Empty;

        public string UpdatedID
        {
            get { return _UpdatedID; }
            set { _UpdatedID = value; }
        }
        string _UpdatedType = string.Empty;

        public string UpdatedType
        {
            get { return _UpdatedType; }
            set { _UpdatedType = value; }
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

        string _UpdatedBY = string.Empty;
        public string UpdatedBy
        {
            get { return _UpdatedBY; }
            set { _UpdatedBY = value; }
        }

        string _UpdatedIP;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }
        string _UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return _UpdatedByUName; }
            set { _UpdatedByUName = value; }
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
        string _CreatedByUName = string.Empty;

        public string CreatedByUName
        {
            get { return _CreatedByUName; }
            set { _CreatedByUName = value; }
        }

        string _AllAbr = string.Empty;

        public string AllAbr
        {
            get { return _AllAbr; }
            set { _AllAbr = value; }
        }

        string _AllSequenceNo = string.Empty;

        public string AllSequenceNo
        {
            get { return _AllSequenceNo; }
            set { _AllSequenceNo = value; }
        }

        int _Seq;

        public int Seq
        {
            get { return _Seq; }
            set { _Seq = value; }
        }


        string _NP_Seq = string.Empty;

        public string NP_Seq
        {
            get { return _NP_Seq; }
            set { _NP_Seq = value; }
        }

        string _CD_Seq = string.Empty;

        public string CD_Seq
        {
            get { return _CD_Seq; }
            set { _CD_Seq = value; }
        }


        #region Sub Allegation

        string _SubAllSequenceNo = string.Empty;

        public string SubAllSequenceNo
        {
            get { return _SubAllSequenceNo; }
            set { _SubAllSequenceNo = value; }
        }

        string _SubAllegationName;
        public string SubAllegationName
        {
            get { return _SubAllegationName; }
            set { _SubAllegationName = value; }
        }

        string _SubAllegationDesc;
        public string SubAllegationDesc
        {
            get { return _SubAllegationDesc; }
            set { _SubAllegationDesc = value; }
        }
        #endregion

        bool _IsSubAllegationMandate;
        public bool IsSubAllegationMandate
        {
            get { return _IsSubAllegationMandate; }
            set { _IsSubAllegationMandate = value; }
        }
    }
}
