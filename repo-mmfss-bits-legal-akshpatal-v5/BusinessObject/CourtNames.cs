using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class CourtNames
    {

        public CourtNames()
        { }

        string _DistrictID = string.Empty;
        public string DistrictID
        {
            get { return _DistrictID; }
            set { _DistrictID = value; }
        }

        int _CourtTypeID = 0;

        public int CourtTypeID
        {
            get { return _CourtTypeID; }
            set { _CourtTypeID = value; }
        }


        string _CourtType;

        public string CourtType
        {
            get { return _CourtType; }
            set { _CourtType = value; }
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
        string _CTSECQODE;

        public string CTSECQODE
        {
            get { return _CTSECQODE; }
            set { _CTSECQODE = value; }
        }
        string _StateID = string.Empty;
        public string StateID
        {
            get { return _StateID; }
            set { _StateID = value; }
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
        string _TalukaID = string.Empty;
        public string TalukaID
        {
            get { return _TalukaID; }
            set { _TalukaID = value; }
        }

        string _ValSetID = string.Empty;
        public string ValSetID
        {
            get { return _ValSetID; }
            set { _ValSetID = value; }
        }

        string _Code = string.Empty;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        string _CityID = string.Empty;
        public string CityID
        {
            get { return _CityID; }
            set { _CityID = value; }
        }

        string _VillageID = string.Empty;
        public string VillageID
        {
            get { return _VillageID; }
            set { _VillageID = value; }
        }

        string _Name = string.Empty;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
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

        string _CreatedBy;
        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        string _CreatedByUname = string.Empty;
        public string CreatedByuname
        {
            get { return _CreatedByUname; }
            set { _CreatedByUname = value; }
        }

        string _CreatedIP = string.Empty;
        public string CreatedIP
        {
            get { return _CreatedIP; }
            set { _CreatedIP = value; }
        }

        int _sessionID;
        public int SessionID
        {
            get { return _sessionID; }
            set { _sessionID = value; }
        }
        bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }
        string _FormIDCode = string.Empty;
        public string FormIDCode
        {
            get { return _FormIDCode; }
            set { _FormIDCode = value; }
        }

        string _StateGeoID = string.Empty;
        public string StateGeoID
        {
            get { return _StateGeoID; }
            set { _StateGeoID = value; }
        }

        string _StateMapCode = string.Empty;
        public string StateMapCode
        {
            get { return _StateMapCode; }
            set { _StateMapCode = value; }
        }

        string _StateDescription = string.Empty;
        public string StateDescription
        {
            get { return _StateDescription; }
            set { _StateDescription = value; }
        }

        string _StateMmflCode = string.Empty;
        public string StateMmflCode
        {
            get { return _StateMmflCode; }
            set { _StateMmflCode = value; }
        }

        string _SateGeoCode = string.Empty;
        public string SateGeoCode
        {
            get { return _SateGeoCode; }
            set { _SateGeoCode = value; }
        }

        string _TalukaGeoCode = string.Empty;
        public string TalukaGeoCode
        {
            get { return _TalukaGeoCode; }
            set { _TalukaGeoCode = value; }
        }

        string _DistrictGeoCode = string.Empty;
        public string DistrictGeoCode
        {
            get { return _DistrictGeoCode; }
            set { _DistrictGeoCode = value; }
        }

        string _VillageGeoCode = string.Empty;
        public string VillageGeoCode
        {
            get { return _VillageGeoCode; }
            set { _VillageGeoCode = value; }
        }

        int _Sell1;
        public int Sell1
        {
            get { return _Sell1; }
            set { _Sell1 = value; }
        }

        int _Sell2;
        public int Sell2
        {
            get { return _Sell2; }
            set { _Sell2 = value; }
        }

        string _DistrictMapCode = string.Empty;
        public string DistrictMapCode
        {
            get { return _DistrictMapCode; }
            set { _DistrictMapCode = value; }
        }

        string _DistrictGeoID = string.Empty;
        public string DistrictGeoID
        {
            get { return _DistrictGeoID; }
            set { _DistrictGeoID = value; }
        }

        string _DistrictDescription = string.Empty;
        public string DistrictDescription
        {
            get { return _DistrictDescription; }
            set { _DistrictDescription = value; }
        }

        string _TalukaGeoID = string.Empty;
        public string TalukaGeoID
        {
            get { return _TalukaGeoID; }
            set { _TalukaGeoID = value; }
        }

        string _TalukaMapCode = string.Empty;
        public string TalukaMapCode
        {
            get { return _TalukaMapCode; }
            set { _TalukaMapCode = value; }
        }

        string _talukaDescription = string.Empty;
        public string TalukaDescription
        {
            get { return _talukaDescription; }
            set { _talukaDescription = value; }
        }

        string _VillageMapCode = string.Empty;
        public string VillageMapCode
        {
            get { return _VillageMapCode; }
            set { _VillageMapCode = value; }
        }

        string _VillageGeoID = string.Empty;
        public string VillageGeoID
        {
            get { return _VillageGeoID; }
            set { _VillageGeoID = value; }
        }

        string _VillageDescription = string.Empty;
        public string VillageDescription
        {
            get { return _VillageDescription; }
            set { _VillageDescription = value; }
        }

        string _PostOfficeName = string.Empty;
        public string PostOfficeName
        {
            get { return _PostOfficeName; }
            set { _PostOfficeName = value; }
        }

        string _LandMark = string.Empty;
        public string LandMark
        {
            get { return _LandMark; }
            set { _LandMark = value; }
        }

        string _RoadName = string.Empty;
        public string RoadName
        {
            get { return _RoadName; }
            set { _RoadName = value; }
        }

        string _PinCode = string.Empty;
        public string PinCode
        {
            get { return _PinCode; }
            set { _PinCode = value; }
        }

        string _CourtTypeCode = string.Empty;
        public string CourtTypeCode
        {
            get { return _CourtTypeCode; }
            set { _CourtTypeCode = value; }
        }

        int _CourtNameID;
        public int CourtNameID
        {
            get { return _CourtNameID; }
            set { _CourtNameID = value; }
        }

        string _JuridictionID = string.Empty;
        public string JuridictionID
        {
            get { return _JuridictionID; }
            set { _JuridictionID = value; }
        }

        string _JuridictionDescription = string.Empty;
        public string JuridictionDescription
        {
            get { return _JuridictionDescription; }
            set { _JuridictionDescription = value; }
        }

        string _UpdatedBy;
        public string UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }

        string _UpdatedByUname = string.Empty;
        public string UpdatedByUname
        {
            get { return _UpdatedByUname; }
            set { _UpdatedByUname = value; }
        }

        string _UpdatedIP = string.Empty;
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }

        string _NatureProceedingCode = string.Empty;
        public string NatureProceedingCode
        {
            get { return _NatureProceedingCode; }
            set { _NatureProceedingCode = value; }
        }

        string __CaseDescriptionCode = string.Empty;
        public string CaseDescriptionCode
        {
            get { return __CaseDescriptionCode; }
            set { __CaseDescriptionCode = value; }
        }
        public string CourtName_Seq { get; set; }
    }
}
