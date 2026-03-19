using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class AdvocateMasters
    {
        public AdvocateMasters()
        { }

        string _StateCode = string.Empty;
        public string StateCode
        {
            get { return _StateCode; }
            set { _StateCode = value; }
        }

        string _DistrictCode = string.Empty;
        public string DistrictCode
        {
            get { return _DistrictCode; }
            set { _DistrictCode = value; }
        }

        string _TalukaCode = string.Empty;
        public string TalukaCode
        {
            get { return _TalukaCode; }
            set { _TalukaCode = value; }
        }

        string _Var = string.Empty;
        public string Var
        {
            get { return _Var; }
            set { _Var = value; }
        }

        string _code = string.Empty;
        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        string _Name = string.Empty;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _CreatedBy = string.Empty;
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

        string _UpdateBy = string.Empty;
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

        bool _IsEMPRel;
        public bool IsEMPRel
        {
            get { return _IsEMPRel; }
            set { _IsEMPRel = value; }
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


        string _AdvocateFirstName = string.Empty;
        public string AdvocateFirstName
        {
            get { return _AdvocateFirstName; }
            set { _AdvocateFirstName = value; }
        }

        string _AdvocateLastName = string.Empty;
        public string AdvocateLastName
        {
            get { return _AdvocateLastName; }
            set { _AdvocateLastName = value; }
        }

        string _AdvocateMiddleName = string.Empty;
        public string AdvocateMiddleName
        {
            get { return _AdvocateMiddleName; }
            set { _AdvocateMiddleName = value; }
        }

        string _Constitution = string.Empty;
        public string Constitution
        {
            get { return _Constitution; }
            set { _Constitution = value; }
        }

        string _ConstitutionCode = string.Empty;
        public string ConstitutionCode
        {
            get { return _ConstitutionCode; }
            set { _ConstitutionCode = value; }
        }

        string _LandMark = string.Empty;
        public string LandMark
        {
            get { return _LandMark; }
            set { _LandMark = value; }
        }

        string _PostOfficeName = string.Empty;
        public string PostOfficeName
        {
            get { return _PostOfficeName; }
            set { _PostOfficeName = value; }
        }
        string _Premises = string.Empty;
        public string Premises
        {
            get { return _Premises; }
            set { _Premises = value; }
        }

        string _RoadName = string.Empty;
        public string RoadName
        {
            get { return _RoadName; }
            set { _RoadName = value; }
        }

        string _MobileNo = string.Empty;
        public string MobileNo
        {
            get { return _MobileNo; }
            set { _MobileNo = value; }
        }

        string _EmailId = string.Empty;
        public string EmailId
        {
            get { return _EmailId; }
            set { _EmailId = value; }
        }


        string _PinCode = string.Empty;
        public string PinCode
        {
            get { return _PinCode; }
            set { _PinCode = value; }
        }

        string _ResidencePhone = string.Empty;
        public string ResidencePhone
        {
            get { return _ResidencePhone; }
            set { _ResidencePhone = value; }
        }


        string _PanNo = string.Empty;
        public string PanNo
        {
            get { return _PanNo; }
            set { _PanNo = value; }
        }

        string _CstNo = string.Empty;
        public string CstNo
        {
            get { return _CstNo; }
            set { _CstNo = value; }
        }

        string _StNo = string.Empty;
        public string StNo
        {
            get { return _StNo; }
            set { _StNo = value; }
        }

        string _CompanyContactPerson = string.Empty;
        public string CompanyContactPerson
        {
            get { return _CompanyContactPerson; }
            set { _CompanyContactPerson = value; }
        }

        string _StateGeoID = string.Empty;

        public string StateGeoID
        {
            get { return _StateGeoID; }
            set { _StateGeoID = value; }
        }

        string _SateMapCode = string.Empty;

        public string SateMapCode
        {
            get { return _SateMapCode; }
            set { _SateMapCode = value; }
        }

        string _StateDescription = string.Empty;

        public string StateDescription
        {
            get { return _StateDescription; }
            set { _StateDescription = value; }
        }

        string _StatemmflCode = string.Empty;

        public string StatemmflCode
        {
            get { return _StatemmflCode; }
            set { _StatemmflCode = value; }
        }

        string _StateGeoCode = string.Empty;

        public string StateGeoCode
        {
            get { return _StateGeoCode; }
            set { _StateGeoCode = value; }
        }

        string _DistrictGeoCode = string.Empty;

        public string DistrictGeoCode
        {
            get { return _DistrictGeoCode; }
            set { _DistrictGeoCode = value; }
        }

        string _TalukaGeoCode = string.Empty;

        public string TalukaGeoCode
        {
            get { return _TalukaGeoCode; }
            set { _TalukaGeoCode = value; }
        }

        string _VillageGeoCode = string.Empty;

        public string VillageGeoCode
        {
            get { return _VillageGeoCode; }
            set { _VillageGeoCode = value; }
        }

        int _sell1;

        public int Sell1
        {
            get { return _sell1; }
            set { _sell1 = value; }
        }

        int _sell2;

        public int Sell2
        {
            get { return _sell2; }
            set { _sell2 = value; }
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

        string _TalukaDescription = string.Empty;

        public string TalukaDescription
        {
            get { return _TalukaDescription; }
            set { _TalukaDescription = value; }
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

        string _GLCode = string.Empty;

        public string GLCode
        {
            get { return _GLCode; }
            set { _GLCode = value; }
        }

        string _SubGLCode = string.Empty;

        public string SubGLCode
        {
            get { return _SubGLCode; }
            set { _SubGLCode = value; }
        }

        string _JurisdictionID = string.Empty;

        public string JurisdictionID
        {
            get { return _JurisdictionID; }
            set { _JurisdictionID = value; }
        }

        string _JurisdictionDesc = string.Empty;

        public string JurisdictionDesc
        {
            get { return _JurisdictionDesc; }
            set { _JurisdictionDesc = value; }
        }

        int _AdvocateID;

        public int AdvocateID
        {
            get { return _AdvocateID; }
            set { _AdvocateID = value; }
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

        string _UpdatedByUname = string.Empty;

        public string UpdatedByUname
        {
            get { return _UpdatedByUname; }
            set { _UpdatedByUname = value; }
        }

        string _Abr = string.Empty;

        public string Abr
        {
            get { return _Abr; }
            set { _Abr = value; }
        }

        int _Seq;

        public int Seq
        {
            get { return _Seq; }
            set { _Seq = value; }
        }
        string _SequenceNo = string.Empty;

        public string SequenceNo
        {
            get { return _SequenceNo; }
            set { _SequenceNo = value; }
        }

        string _AdvocateType = string.Empty;
        public string AdvocateType
        {
            get { return _AdvocateType; }
            set { _AdvocateType = value; }
        }

        string _AdvocateCode = string.Empty;
        public string AdvocateCode
        {
            get { return _AdvocateCode; }
            set { _AdvocateCode = value; }
        }

        string _AdvocateDesc = string.Empty;
        public string AdvocateDesc
        {
            get { return _AdvocateDesc; }
            set { _AdvocateDesc = value; }
        }

        string _FirmDesc = string.Empty;
        public string FirmDesc
        {
            get { return _FirmDesc; }
            set { _FirmDesc = value; }
        }

        string _FirmSeq = string.Empty;
        public string FirmSeq
        {
            get { return _FirmSeq; }
            set { _FirmSeq = value; }
        }

        string _FirmType = string.Empty;
        private string _PassPortNo;

        public string PassPortNo
        {
            get { return _PassPortNo; }
            set { _PassPortNo = value; }
        }

        public string FirmType
        {
            get { return _FirmType; }
            set { _FirmType = value; }
        }

        public string BarCounsilNo { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }

        public string FileExtension { get; set; }

        public string RegState { get; set; }

        public string AadharNo { get; set; }
        public string Vendor_Code { get; set; }
        public string BPMvendorcode { get; set; }

    }
}
