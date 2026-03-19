using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class CourtTypes
    {
        public CourtTypes()
        { }


        string _Code = string.Empty;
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
        string _Name = string.Empty;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _Description = string.Empty;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }


        string _CourtTypeCode = string.Empty;
        public string CourtTypeCode
        {
            get { return _CourtTypeCode; }
            set { _CourtTypeCode = value; }
        }


        string _CourtTypeDesc = string.Empty;
        public string CourtTypeDesc
        {
            get { return _CourtTypeDesc; }
            set { _CourtTypeDesc = value; }
        }


        string _CityTypeCode = string.Empty;
        public string CityTypeCode
        {
            get { return _CityTypeCode; }
            set { _CityTypeCode = value; }
        }


        string _CityTypeDesc = string.Empty;
        public string CityTypeDesc
        {
            get { return _CityTypeDesc; }
            set { _CityTypeDesc = value; }
        }


        string _CreatedBy = string.Empty;
        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        string _CreatedIP = string.Empty;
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

        string _FormCode = string.Empty;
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

        string _UpdatedIP = string.Empty;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }

        int _SearchType;
        public int SearchType
        {
            get { return _SearchType; }
            set { _SearchType = value; }
        }

        string _SearchText = string.Empty;
        public string SearchText
        {
            get { return _SearchText; }
            set { _SearchText = value; }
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

        string _NatureProceedingCode = string.Empty;
        public string NatureProceedingCode
        {
            get { return _NatureProceedingCode; }
            set { _NatureProceedingCode = value; }
        }

        string _CourtLevelCode = string.Empty;
        public string CourtLevelCode
        {
            get { return _CourtLevelCode; }
            set { _CourtLevelCode = value; }
        }

        string _CourtLevelDesc = string.Empty;
        public string CourtLevelDesc
        {
            get { return _CourtLevelDesc; }
            set { _CourtLevelDesc = value; }
        }
        
        string _CaseDescriptionCode = string.Empty;
        public string CaseDescriptionCode
        {
            get { return _CaseDescriptionCode; }
            set { _CaseDescriptionCode = value; }
        }

        string _Court_Level_Code = string.Empty;
        public string Court_Level_Code
        {
            get { return _Court_Level_Code; }
            set { _Court_Level_Code = value; }
        }

        string _Court_Level_Desc = string.Empty;
        public string Court_Level_Desc
        {
            get { return _Court_Level_Desc; }
            set { _Court_Level_Desc = value; }
        }
    }
}
