using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class CaseStages
    {

        int _CaseStageID;
        public int CaseStageID
        {
            get { return _CaseStageID; }
            set { _CaseStageID = value; }
        }

        int _JudgeID;

        public int JudgeID
        {
            get { return _JudgeID; }
            set { _JudgeID = value; }
        }
        string _Code;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _NatureProceedingID;
        public string NatureProceedingID
        {
            get { return _NatureProceedingID; }
            set { _NatureProceedingID = value; }
        }
        string _NatureProceedingCode = string.Empty;

        public string NatureProceedingCode
        {
            get { return _NatureProceedingCode; }
            set { _NatureProceedingCode = value; }
        }


        string _CaseDescriptionID;
        public string CaseDescriptionID
        {
            get { return _CaseDescriptionID; }
            set { _CaseDescriptionID = value; }
        }

        string _CaseDescriptionCode = string.Empty;

        public string CaseDescriptionCode
        {
            get { return _CaseDescriptionCode; }
            set { _CaseDescriptionCode = value; }
        }

        string _Details;
        public string Details
        {
            get { return _Details; }
            set { _Details = value; }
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

        bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }

        string _CreatedBy;
        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        string _UpdatedBy;
        public string UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }

        string _CreatedIP;
        public string CreatedIP
        {
            get { return _CreatedIP; }
            set { _CreatedIP = value; }
        }

        string _UpdatedIP;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set
            { _UpdatedIP = value; }
        }

        string _FormCode;
        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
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
        int _SessionID;
        public int SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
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

        int Seq;

        public int Seq1
        {
            get { return Seq; }
            set { Seq = value; }
        }

        string _NP_Sequence = string.Empty;

        public string NP_Sequence
        {
            get { return _NP_Sequence; }
            set { _NP_Sequence = value; }
        }

        string _CD_Sequence = string.Empty;

        public string CD_Sequence
        {
            get { return _CD_Sequence; }
            set { _CD_Sequence = value; }
        }

        string _CreatedByUName = string.Empty;

        public string CreatedByUName
        {
            get { return _CreatedByUName; }
            set { _CreatedByUName = value; }
        }
        string _UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return _UpdatedByUName; }
            set { _UpdatedByUName = value; }
        }

        string f_MstCaseStage_Seq = string.Empty;

        public string MstCaseStage_Seq
        {
            get { return f_MstCaseStage_Seq; }
            set { f_MstCaseStage_Seq = value; }
        }

    }
}
