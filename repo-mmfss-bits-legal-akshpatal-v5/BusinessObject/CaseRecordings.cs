using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class CaseRecordings
    {
        public CaseRecordings()
        { }

        string f_XmlCaseSubTypes = string.Empty;
        public string XmlCaseSubTypes
        {
            get { return f_XmlCaseSubTypes; }
            set { f_XmlCaseSubTypes = value; }
        }
        string f_XmlCaseAgainst = string.Empty;
        public string XmlCaseAgainst
        {
            get { return f_XmlCaseAgainst; }
            set { f_XmlCaseAgainst = value; }
        }
        string f_XmlCaseParties = string.Empty;
        public string XmlCaseParties
        {
            get { return f_XmlCaseParties; }
            set { f_XmlCaseParties = value; }
        }

        string f_XmlAllegation = string.Empty;
        public string XmlAllegation
        {
            get { return f_XmlAllegation; }
            set { f_XmlAllegation = value; }
        } 

        string f_XmlSubAllegation = string.Empty;
        public string XmlSubAllegation
        {
            get { return f_XmlSubAllegation; }
            set { f_XmlSubAllegation = value; }
        }

        string f_XmlJurisdiction = string.Empty;
        public string XmlJurisdiction
        {
            get { return f_XmlJurisdiction; }
            set { f_XmlJurisdiction = value; }
        }

        string f_XmlTranAmount = string.Empty;
        public string XmlTranAmount
        {
            get { return f_XmlTranAmount; }
            set { f_XmlTranAmount = value; }
        }

        string _Action = string.Empty;

        public string strAction
        {
            get { return _Action; }
            set { _Action = value; }
        }
        string _ABR = string.Empty;

        public string ABR
        {
            get { return _ABR; }
            set { _ABR = value; }
        }
         string f_FIRNumber = string.Empty;
        public string FIRNumber
        {
            get { return f_FIRNumber; }
            set { f_FIRNumber = value; }
        }
         string f_StationName = string.Empty;
        public string StationName
        {
            get { return f_StationName; }
            set { f_StationName = value; }
        }

        string f_POAApplicable = string.Empty;
        public string POAApplicable
        {
            get { return f_POAApplicable; }
            set { f_POAApplicable = value; }
        }
        string f_ProdVerticle = string.Empty;
        public string ProdVerticle
        {
            get { return f_ProdVerticle; }
            set { f_ProdVerticle = value; }
        }

        string ProductVerticlecd = string.Empty;
        public string ProductVerticle_cd
        {
            get { return ProductVerticlecd; }
            set { ProductVerticlecd = value; }
        }
        string f_LegalVerticle = string.Empty;
        public string LegalVerticle
        {
            get { return f_LegalVerticle; }
            set { f_LegalVerticle = value; }
        }

        string LegalVerticlecd = string.Empty;
        public string LegalVerticle_cd
        {
            get { return LegalVerticlecd; }
            set { LegalVerticlecd = value; }
        }
        string f_NONCNatureOfContract = string.Empty;
        public string NONCNatureOfContract
        {
            get { return f_NONCNatureOfContract; }
            set { f_NONCNatureOfContract = value; }
        }

        string fCase_NatureOfContract_cd = string.Empty;
        public string f_Case_NatureOfContract_cd
        {
            get { return fCase_NatureOfContract_cd; }
            set { fCase_NatureOfContract_cd = value; }
        }

        private string _OutStandingAmount = string.Empty;

        public string OutStandingAmount
        {
            get { return _OutStandingAmount; }
            set { _OutStandingAmount = value; }
        }
        private string _ToOutStandingAmount = string.Empty;

        public string ToOutStandingAmount
        {
            get { return _ToOutStandingAmount; }
            set { _ToOutStandingAmount = value; }
        }
        int _SEQ = 0;

        public int SEQ
        {
            get { return _SEQ; }
            set { _SEQ = value; }
        }
        string _CaseTransactionSEQ = string.Empty;

        public string CaseTransactionSEQ
        {
            get { return _CaseTransactionSEQ; }
            set { _CaseTransactionSEQ = value; }
        }

        int _FiledByID = 0;
        public int FiledByID
        {
            get { return _FiledByID; }
            set { _FiledByID = value; }
        }

        string _FiledByName = string.Empty;
        public string FiledByName
        {
            get { return _FiledByName; }
            set { _FiledByName = value; }
        }

        int _CompanyID = 0;
        public int CompanyID
        {
            get { return _CompanyID; }
            set { _CompanyID = value; }
        }
        string _CompanyCode = string.Empty;

        public string CompanyCode
        {
            get { return _CompanyCode; }
            set { _CompanyCode = value; }
        }
        string _CompanyName = string.Empty;
        public string CompanyName
        {
            get { return _CompanyName; }
            set { _CompanyName = value; }
        }


        string _ContractNo = string.Empty;

        public string ContractNo
        {
            get { return _ContractNo; }
            set { _ContractNo = value; }
        }

        string _IsRefContractNo = string.Empty;

        public string IsRefContractNo
        {
            get { return _IsRefContractNo; }
            set { _IsRefContractNo = value; }
        }


        string _CustName = string.Empty;
        public string CustName
        {
            get { return _CustName; }
            set { _CustName = value; }
        }

        string _EntityType = string.Empty;
        public string EntityType
        {
            get { return _EntityType; }
            set { _EntityType = value; }
        }

        string _GurantorName = string.Empty;
        public string GurantorName
        {
            get { return _GurantorName; }
            set { _GurantorName = value; }
        }

        string _CoApplicantName = string.Empty;
        public string CoApplicantName
        {
            get { return _CoApplicantName; }
            set { _CoApplicantName = value; }
        }

        string _ContractBranch = string.Empty;
        public string ContractBranch
        {
            get { return _ContractBranch; }
            set { _ContractBranch = value; }
        }

        string _ContractStatus = string.Empty;
        public string ContractStatus
        {
            get { return _ContractStatus; }
            set { _ContractStatus = value; }
        }

        string _Aging = string.Empty;
        public string Aging
        {
            get { return _Aging; }
            set { _Aging = value; }
        }

        string _NatureOfContract = string.Empty;
        public string NatureOfContract
        {
            get { return _NatureOfContract; }
            set { _NatureOfContract = value; }
        }

        string _NPAIndicator = string.Empty;
        public string NPAIndicator
        {
            get { return _NPAIndicator; }
            set { _NPAIndicator = value; }
        }

        decimal _LegalAmount;
        public decimal LegalAmount
        {
            get { return _LegalAmount; }
            set { _LegalAmount = value; }
        }

        string _CollectAmtPreNotice = string.Empty;
        public string CollectAmtPreNotice
        {
            get { return _CollectAmtPreNotice; }
            set { _CollectAmtPreNotice = value; }
        }

        string _CollectAmtPostNotice = string.Empty;
        public string CollectAmtPostNotice
        {
            get { return _CollectAmtPostNotice; }
            set { _CollectAmtPostNotice = value; }
        }

        int _ProceedingID = 0;
        public int ProceedingID
        {
            get { return _ProceedingID; }
            set { _ProceedingID = value; }
        }

        string _ProceedingCode = string.Empty;

        public string ProceedingCode
        {
            get { return _ProceedingCode; }
            set { _ProceedingCode = value; }
        }

        string _ProceedingSEQCode = string.Empty;

        public string ProceedingSEQCode
        {
            get { return _ProceedingSEQCode; }
            set { _ProceedingSEQCode = value; }
        }
        string _ProceedingName = string.Empty;
        public string ProceedingName
        {
            get { return _ProceedingName; }
            set { _ProceedingName = value; }
        }

        int _CaseDescriptionID = 0;
        public int CaseDescriptionID
        {
            get { return _CaseDescriptionID; }
            set { _CaseDescriptionID = value; }
        }

        string _CaseDescriptionSEQCODE = string.Empty;

        public string CaseDescriptionSEQCODE
        {
            get { return _CaseDescriptionSEQCODE; }
            set { _CaseDescriptionSEQCODE = value; }
        }
        string _CaseDescriptionName = string.Empty;
        public string CaseDescriptionName
        {
            get { return _CaseDescriptionName; }
            set { _CaseDescriptionName = value; }
        }

        DateTime _DateFiling;
        public DateTime DateFiling
        {
            get { return _DateFiling; }
            set { _DateFiling = value; }
        }
        DateTime f_LstDateOfHearing;
        public DateTime LstDateOfHearing
        {
            get { return f_LstDateOfHearing; }
            set { f_LstDateOfHearing = value; }
        }

        DateTime f_DateOfFIR;
        public DateTime DateOfFIR
        {
            get { return f_DateOfFIR; }
            set { f_DateOfFIR = value; }
        }

        int _AdvocateID = 0;
        public int AdvocateID
        {
            get { return _AdvocateID; }
            set { _AdvocateID = value; }
        }
        string _AdvocateCode = string.Empty;

        public string AdvocateCode
        {
            get { return _AdvocateCode; }
            set { _AdvocateCode = value; }
        }

        string f_AdvocateContact = string.Empty;

        public string AdvocateContact
        {
            get { return f_AdvocateContact; }
            set { f_AdvocateContact = value; }
        }
        string f_AdvocateEmail = string.Empty;

        public string AdvocateEmail
        {
            get { return f_AdvocateEmail; }
            set { f_AdvocateEmail = value; }
        }

        string _AdvocateSEQCode = string.Empty;

        public string AdvocateSEQCode
        {
            get { return _AdvocateSEQCode; }
            set { _AdvocateSEQCode = value; }
        }

        string _AdvocateName = string.Empty;
        public string AdvocateName
        {
            get { return _AdvocateName; }
            set { _AdvocateName = value; }
        }

        string _CaseNo = string.Empty;
        public string CaseNo
        {
            get { return _CaseNo; }
            set { _CaseNo = value; }
        }

        string _CourtSEQCODE = string.Empty;

        public string CourtSEQCODE
        {
            get { return _CourtSEQCODE; }
            set { _CourtSEQCODE = value; }
        }

        string _CourtName = string.Empty;
        public string CourtName
        {
            get { return _CourtName; }
            set { _CourtName = value; }
        }

        string _JurisdictionName = string.Empty;
        public string JurisdicationName
        {
            get { return _JurisdictionName; }
            set { _JurisdictionName = value; }
        }

        int _CaseStageID = 0;
        public int CaseStageID
        {
            get { return _CaseStageID; }
            set { _CaseStageID = value; }
        }
        string m_CaseStageCode = string.Empty;

        public string CaseStageCode
        {
            get { return m_CaseStageCode; }
            set { m_CaseStageCode = value; }
        }

        string m_CaseStageSEQCode = string.Empty;

        public string CaseStageSEQCode
        {
            get { return m_CaseStageSEQCode; }
            set { m_CaseStageSEQCode = value; }
        }

        string _CaseStageName = string.Empty;
        public string CaseStageName
        {
            get { return _CaseStageName; }
            set { _CaseStageName = value; }

        }

        int _CourtID = 0;
        public int CourtID
        {
            get { return _CourtID; }
            set { _CourtID = value; }
        }
        string _CourtCode = string.Empty;

        public string CourtCode
        {
            get { return _CourtCode; }
            set { _CourtCode = value; }
        }

        string _CourtSEQCode = string.Empty;

        public string CourtSEQCode
        {
            get { return _CourtSEQCode; }
            set { _CourtSEQCode = value; }
        }

        string _CourtTypeCode = string.Empty;

        public string CourtTypeCode
        {
            get { return _CourtTypeCode; }
            set { _CourtTypeCode = value; }
        }

        string _CourtTypeSEQCode = string.Empty;

        public string CourtTypeSEQCode
        {
            get { return _CourtTypeSEQCode; }
            set { _CourtTypeSEQCode = value; }
        }

        string _CourtTypeName = string.Empty;
        public string CourtTypeName
        {
            get { return _CourtTypeName; }
            set { _CourtTypeName = value; }
        }



        string _NatureProceedingSEQCode = string.Empty;

        public string NatureProceedingSEQCode
        {
            get { return _NatureProceedingSEQCode; }
            set { _NatureProceedingSEQCode = value; }
        }

        string _CaseDescriptionCode = string.Empty;
        public string CaseDescriptionCode
        {
            get { return _CaseDescriptionCode; }
            set { _CaseDescriptionCode = value; }
        }


        string _UserName = string.Empty;

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }

        string _JurisdicationID = string.Empty;
        public string JurisdictionID
        {
            get { return _JurisdicationID; }
            set { _JurisdicationID = value; }
        }
        string _JurisdicationCode = string.Empty;

        public string JurisdicationCode
        {
            get { return _JurisdicationCode; }
            set { _JurisdicationCode = value; }
        }
        int _CourtTypeID = 0;
        public int CourtTypeID
        {
            get { return _CourtTypeID; }
            set { _CourtTypeID = value; }
        }

        string _Location = string.Empty;
        public string Location
        {
            get { return _Location; }
            set { _Location = value; }
        }

        string _Address = string.Empty;
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        string _CreatedBy = string.Empty;
        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        string _UpdatedBy = string.Empty;

        public string UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }
        string _CreatedIP = string.Empty;
        public string CreatedIP
        {
            get { return _CreatedIP; }
            set { _CreatedIP = value; }
        }

        string _UpdatedIP = string.Empty;

        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }
        long _SessionID;
        public long SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
        }

        string _FormCode = string.Empty;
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
        string _UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return _UpdatedByUName; }
            set { _UpdatedByUName = value; }
        }
        DateTime _CaseTranDate;
        public DateTime CaseTranDate
        {
            get { return _CaseTranDate; }
            set { _CaseTranDate = value; }
        }

        string _CustLandline = string.Empty;
        public string CustLandLine
        {
            get { return _CustLandline; }
            set { _CustLandline = value; }
        }

        string _CustMobile = string.Empty;
        public string CustMobile
        {
            get { return _CustMobile; }
            set { _CustMobile = value; }
        }

        string _CustAddress = string.Empty;
        public string CustAddress
        {
            get { return _CustAddress; }
            set { _CustAddress = value; }
        }

        string _CustTalukaCode = string.Empty;
        public string CustTalukaCode
        {
            get { return _CustTalukaCode; }
            set { _CustTalukaCode = value; }
        }

        string _CustTalukaDesc = string.Empty;
        public string CustTalukaDesc
        {
            get { return _CustTalukaDesc; }
            set { _CustTalukaDesc = value; }
        }

        string _CustCityCode = string.Empty;
        public string CustCityCode
        {
            get { return _CustCityCode; }
            set { _CustCityCode = value; }
        }

        string _CustCityDesc = string.Empty;
        public string CustCityDesc
        {
            get { return _CustCityDesc; }
            set { _CustCityDesc = value; }
        }

        string _CustBranchCode = string.Empty;
        public string CustBranchCode
        {
            get { return _CustBranchCode; }
            set { _CustBranchCode = value; }
        }

        string _CustBranchDesc = string.Empty;
        public string CustBranchDesc
        {
            get { return _CustBranchDesc; }
            set { _CustBranchDesc = value; }
        }

        string _CustRegionCode = string.Empty;

        public string CustRegionCode
        {
            get { return _CustRegionCode; }
            set { _CustRegionCode = value; }
        }
        string _CustRegionDesc = string.Empty;

        public string CustRegionDesc
        {
            get { return _CustRegionDesc; }
            set { _CustRegionDesc = value; }
        }
        string _CustStateCode = string.Empty;

        public string CustStateCode
        {
            get { return _CustStateCode; }
            set { _CustStateCode = value; }
        }
        string _CustStateDesc = string.Empty;

        public string CustStateDesc
        {
            get { return _CustStateDesc; }
            set { _CustStateDesc = value; }
        }
        string _CustZoneCode = string.Empty;

        public string CustZoneCode
        {
            get { return _CustZoneCode; }
            set { _CustZoneCode = value; }
        }
        string _CustZoneDesc = string.Empty;

        public string CustZoneDesc
        {
            get { return _CustZoneDesc; }
            set { _CustZoneDesc = value; }
        }
        string _MarketingExecutiveCode = string.Empty;

        public string MarketingExecutiveCode
        {
            get { return _MarketingExecutiveCode; }
            set { _MarketingExecutiveCode = value; }
        }
        string _MarketingExecutiveDesc = string.Empty;

        public string MarketingExecutiveDesc
        {
            get { return _MarketingExecutiveDesc; }
            set { _MarketingExecutiveDesc = value; }
        }
        string _ManufacturerCode = string.Empty;

        public string ManufacturerCode
        {
            get { return _ManufacturerCode; }
            set { _ManufacturerCode = value; }
        }
        string _ManufacturerDesc = string.Empty;

        public string ManufacturerDesc
        {
            get { return _ManufacturerDesc; }
            set { _ManufacturerDesc = value; }
        }
        string _SectorOfLoan = string.Empty;

        public string SectorOfLoan
        {
            get { return _SectorOfLoan; }
            set { _SectorOfLoan = value; }
        }
        float _BranchIRR = 0;

        public float BranchIRR
        {
            get { return _BranchIRR; }
            set { _BranchIRR = value; }
        }
        float _CompanyIRR = 0;

        public float CompanyIRR
        {
            get { return _CompanyIRR; }
            set { _CompanyIRR = value; }
        }
        float _FirstLoanOutstandingAmt = 0;

        public float FirstLoanOutstandingAmt
        {
            get { return _FirstLoanOutstandingAmt; }
            set { _FirstLoanOutstandingAmt = value; }
        }
        float _MovingLoanOutstandingAmt;

        public float MovingLoanOutstandingAmt
        {
            get { return _MovingLoanOutstandingAmt; }
            set { _MovingLoanOutstandingAmt = value; }
        }
        float _InstallmentsNo;

        public float InstallmentsNo
        {
            get { return _InstallmentsNo; }
            set { _InstallmentsNo = value; }
        }

        int _FirstAging;

        public int FirstAging
        {
            get { return _FirstAging; }
            set { _FirstAging = value; }
        }

        int _MovingAging;

        public int MovingAging
        {
            get { return _MovingAging; }
            set { _MovingAging = value; }
        }

        char _FirstNPA;

        public char FirstNPA
        {
            get { return _FirstNPA; }
            set { _FirstNPA = value; }
        }

        char? _MovingNPA = null;

        public char? MovingNPA
        {
            get { return _MovingNPA; }
            set { _MovingNPA = value; }
        }

        float _LoanInvoiceValue;

        public float LoanInvoiceValue
        {
            get { return _LoanInvoiceValue; }
            set { _LoanInvoiceValue = value; }
        }
        float _LoanFinanceAmt;

        public float LoanFinanceAmt
        {
            get { return _LoanFinanceAmt; }
            set { _LoanFinanceAmt = value; }
        }
        float _LoanFinanceCharge;

        public float LoanFinanceCharge
        {
            get { return _LoanFinanceCharge; }
            set { _LoanFinanceCharge = value; }
        }

        char _ReFinanceIndecator;

        public char ReFinanceIndecator
        {
            get { return _ReFinanceIndecator; }
            set { _ReFinanceIndecator = value; }
        }

        string _Asset_Sector_Code = string.Empty;

        public string Asset_Sector_Code
        {
            get { return _Asset_Sector_Code; }
            set { _Asset_Sector_Code = value; }
        }

        string _Asset_Sector_Desc = string.Empty;

        public string Asset_Sector_Desc
        {
            get { return _Asset_Sector_Desc; }
            set { _Asset_Sector_Desc = value; }
        }
        float _LoanTenure;

        public float LoanTenure
        {
            get { return _LoanTenure; }
            set { _LoanTenure = value; }
        }

        string _AssetCode = string.Empty;

        public string AssetCode
        {
            get { return _AssetCode; }
            set { _AssetCode = value; }
        }
        string _AssetDesc = string.Empty;

        public string AssetDesc
        {
            get { return _AssetDesc; }
            set { _AssetDesc = value; }
        }
        string _DealerCode = string.Empty;

        public string DealerCode
        {
            get { return _DealerCode; }
            set { _DealerCode = value; }
        }

        string _DealerName = string.Empty;

        public string DealerName
        {
            get { return _DealerName; }
            set { _DealerName = value; }
        }
        char _C_Code;

        public char C_Code
        {
            get { return _C_Code; }
            set { _C_Code = value; }
        }
        char _CT_Code;

        public char CT_Code
        {
            get { return _CT_Code; }
            set { _CT_Code = value; }
        }
        string _FBy_Code = string.Empty;

        public string FBy_Code
        {
            get { return _FBy_Code; }
            set { _FBy_Code = value; }
        }

        char _CN_Code;

        public char CN_Code
        {
            get { return _CN_Code; }
            set { _CN_Code = value; }
        }

        DateTime _ContractDt;

        public DateTime ContractDt
        {
            get { return _ContractDt; }
            set { _ContractDt = value; }
        }

        char _CaseSysType;

        public char CaseSysType
        {
            get { return _CaseSysType; }
            set { _CaseSysType = value; }
        }

        long _CaseTransactionID;

        public long CaseTransactionID
        {
            get { return _CaseTransactionID; }
            set { _CaseTransactionID = value; }
        }

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private string m_startDate = string.Empty;

        public string StartDate
        {
            get { return m_startDate; }
            set { m_startDate = value; }
        }
        private string m_EndDate = string.Empty;

        public string EndDate
        {
            get { return m_EndDate; }
            set { m_EndDate = value; }
        }
        int m_AllegationID;

        public int AllegationID
        {
            get { return m_AllegationID; }
            set { m_AllegationID = value; }
        }
        string m_AllegationCode = string.Empty;

        public string AllegationCode
        {
            get { return m_AllegationCode; }
            set { m_AllegationCode = value; }
        }

        string m_AllegationSEQCode = string.Empty;

        public string AllegationSEQCode
        {
            get { return m_AllegationSEQCode; }
            set { m_AllegationSEQCode = value; }
        }

        string m_AllegationName = string.Empty;

        public string AllegationName
        {
            get { return m_AllegationName; }
            set { m_AllegationName = value; }
        }
        string m_CaseTranType = string.Empty;

        public string CaseTranType
        {
            get { return m_CaseTranType; }
            set { m_CaseTranType = value; }
        }
        string m_CourtCaseNo = "0";

        public string CourtCaseNo
        {
            get { return m_CourtCaseNo; }
            set { m_CourtCaseNo = value; }
        }
        string m_JurisdictionToCode = string.Empty;

        public string JurisdictionToCode
        {
            get { return m_JurisdictionToCode; }
            set { m_JurisdictionToCode = value; }
        }
        string m_JurisdictionToName = string.Empty;

        public string JurisdictionToName
        {
            get { return m_JurisdictionToName; }
            set { m_JurisdictionToName = value; }
        }
        string m_JurisdictionFromCode = string.Empty;

        public string JurisdictionFromCode
        {
            get { return m_JurisdictionFromCode; }
            set { m_JurisdictionFromCode = value; }
        }
        string m_JurisdictionFromName = string.Empty;

        public string JurisdictionFromName
        {
            get { return m_JurisdictionFromName; }
            set { m_JurisdictionFromName = value; }
        }
        DateTime m_ToDate = Convert.ToDateTime("01/01/1980");

        public DateTime ToDate
        {
            get { return m_ToDate; }
            set { m_ToDate = value; }
        }
        DateTime m_FromDate = Convert.ToDateTime("01/01/1980");

        public DateTime FromDate
        {
            get { return m_FromDate; }
            set { m_FromDate = value; }
        }
        string m_Tag = string.Empty;

        public string Tag
        {
            get { return m_Tag; }
            set { m_Tag = value; }
        }
        private string m_SFromDate = string.Empty;

        public string SFromDate
        {
            get { return m_SFromDate; }
            set { m_SFromDate = value; }
        }
        private string m_SToDate = string.Empty;
        private int m_SrNo = 0;

        public int SrNo
        {
            get { return m_SrNo; }
            set { m_SrNo = value; }
        }
        string _EntityID = string.Empty;

        public string EntityID
        {
            get { return _EntityID; }
            set { _EntityID = value; }
        }
        public string SToDate
        {
            get { return m_SToDate; }
            set { m_SToDate = value; }
        }
        int m_No = 0;
        private int m_CaseTranTransferID = 0;

        public int CaseTranTransferID
        {
            get { return m_CaseTranTransferID; }
            set { m_CaseTranTransferID = value; }
        }

        public int No
        {
            get { return m_No; }
            set { m_No = value; }
        }
        string m_SearchText = string.Empty;

        public string SearchText
        {
            get { return m_SearchText; }
            set { m_SearchText = value; }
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

        string _AllegationSeq = string.Empty;
        public string AllegationSeq
        {
            get { return _AllegationSeq; }
            set { _AllegationSeq = value; }
        }

        string _SubAllegationSEQCode;
        public string SubAllegationSEQCode
        {
            get { return _SubAllegationSEQCode; }
            set { _SubAllegationSEQCode = value; }
        }

        string _SubAllegationName;
        public string SubAllegationName
        {
            get { return _SubAllegationName; }
            set { _SubAllegationName = value; }
        }

        int _AlgHdrTranID;
        public int AlgHdrTranID
        {
            get { return _AlgHdrTranID; }
            set { _AlgHdrTranID = value; }
        }

        string _CaseOwnerID = string.Empty;

        public string CaseOwnerID
        {
            get { return _CaseOwnerID; }
            set { _CaseOwnerID = value; }
        }

        string _CaseOwnerType = string.Empty;

        public string CaseOwnerType
        {
            get { return _CaseOwnerType; }
            set { _CaseOwnerType = value; }
        }

        string _CaseOwnerName = string.Empty;

        public string CaseOwnerName
        {
            get { return _CaseOwnerName; }
            set { _CaseOwnerName = value; }
        }

        string _SubAllegationSeq = string.Empty;
        public string SubAllegationSeq
        {
            get { return _SubAllegationSeq; }
            set { _SubAllegationSeq = value; }
        }
        string _Allegation_Dtl = string.Empty;
        public string Allegation_Dtl
        {
            get { return _Allegation_Dtl; }
            set { _Allegation_Dtl = value; }
        }
        string _LotSeqNo = string.Empty;

        public string LotSeqNo
        {
            get { return _LotSeqNo; }
            set { _LotSeqNo = value; }
        }

        string _Lotcode = string.Empty;

        public string Lotcode
        {
            get { return _Lotcode; }
            set { _Lotcode = value; }
        }

        string f_CaseType = string.Empty;

        public string CaseType
        {
            get { return f_CaseType; }
            set { f_CaseType = value; }
        }

        string _BatchSeq = string.Empty;

        public string BatchSeq
        {
            get { return _BatchSeq; }
            set { _BatchSeq = value; }
        }

        string _Batchcode = string.Empty;

        public string Batchcode
        {
            get { return _Batchcode; }
            set { _Batchcode = value; }
        }

        string f_CustomerClusterId = string.Empty;

        public string CustomerClusterId
        {
            get { return f_CustomerClusterId; }
            set { f_CustomerClusterId = value; }
        }

        string f_RecallCode = string.Empty;

        public string RecallCode
        {
            get { return f_RecallCode; }
            set { f_RecallCode = value; }
        }

        DateTime f_RecallDate;

        public DateTime RecallDate
        {
            get { return f_RecallDate; }
            set { f_RecallDate = value; }
        }

        DateTime f_Lotdate;

        public DateTime Lotdate
        {
            get { return f_Lotdate; }
            set { f_Lotdate = value; }
        }

        DateTime f_BatchDate ;

        public DateTime BatchDate
        {
            get { return f_BatchDate; }
            set { f_BatchDate = value; }
        }

        string f_AllocationHdrSeq = string.Empty;

        public string AllocationHdrSeq
        {
            get { return f_AllocationHdrSeq; }
            set { f_AllocationHdrSeq = value; }
        }

        string f_AllocationHdrCode = string.Empty;

        public string AllocationHdrCode
        {
            get { return f_AllocationHdrCode; }
            set { f_AllocationHdrCode = value; }
        }

        string f_AllocationDtlCode = string.Empty;

        public string AllocationDtlCode
        {
            get { return f_AllocationDtlCode; }
            set { f_AllocationDtlCode = value; }
        }

        DateTime f_AllocationDate;

        public DateTime AllocationDate
        {
            get { return f_AllocationDate; }
            set { f_AllocationDate = value; }
        }

        int f_ContractCanc;

        public int ContractCanc
        {
            get { return f_ContractCanc; }
            set { f_ContractCanc = value; }
        }

        
        DateTime f_ContractCancdate;

        public DateTime ContractCancdate
        {
            get { return f_ContractCancdate; }
            set { f_ContractCancdate = value; }
        }

        string f_ContractCancduid = string.Empty;
        public string ContractCancduid
        {
            get { return f_ContractCancduid; }
            set { f_ContractCancduid = value; }
        }

        string f_CaseTitle = string.Empty;
        public string CaseTitle
        {
            get { return f_CaseTitle; }
            set { f_CaseTitle = value; }
        }

        string f_BenefitTypeCode = string.Empty;
        public string BenefitTypeCode
        {
            get { return f_BenefitTypeCode; }
            set { f_BenefitTypeCode = value; }
        }
        string f_BenefitTypeName = string.Empty;
        public string BenefitTypeName
        {
            get { return f_BenefitTypeName; }
            set { f_BenefitTypeName = value; }
        }

        string f_BenefitRemarks = string.Empty;
        public string BenefitRemarks
        {
            get { return f_BenefitRemarks; }
            set { f_BenefitRemarks = value; }
        }

        string f_ImpactAnalysis = string.Empty;
        public string ImpactAnalysis
        {
            get { return f_ImpactAnalysis; }
            set { f_ImpactAnalysis = value; }
        }
        decimal f_ImpactValue = 0;
        public decimal ImpactValue
        {
            get { return f_ImpactValue; }
            set { f_ImpactValue = value; }
        }
        string f_CaseDescription = string.Empty;
        public string CaseDescription
        {
            get { return f_CaseDescription; }
            set { f_CaseDescription = value; }
        }
        decimal f_ProvisioningAmount = 0;
        public decimal ProvisioningAmount
        {
            get { return f_ProvisioningAmount; }
            set { f_ProvisioningAmount = value; }
        }
        string f_ProvisioningReasoning = string.Empty;
        public string ProvisioningReasoning
        {
            get { return f_ProvisioningReasoning; }
            set { f_ProvisioningReasoning = value; }
        }
        string f_PlaceofFiling = string.Empty;
        public string PlaceofFiling
        {
            get { return f_PlaceofFiling; }
            set { f_PlaceofFiling = value; }
        }

        string f_CNRNumber = string.Empty;
        public string CNRNumber
        {
            get { return f_CNRNumber; }
            set { f_CNRNumber = value; }
        }
        string f_RiskType_Code = string.Empty;
        public string RiskType_Code
        {
            get { return f_RiskType_Code; }
            set { f_RiskType_Code = value; }
        }
        string f_RiskType_Name = string.Empty;
        public string RiskType_Name
        {
            get { return f_RiskType_Name; }
            set { f_RiskType_Name = value; }
        }
        string f_WinningProbability = string.Empty;
        public string WinningProbability
        {
            get { return f_WinningProbability; }
            set { f_WinningProbability = value; }
        }
        DateTime f_NoticeReceipt;
        public DateTime NoticeReceipt
        {
            get { return f_NoticeReceipt; }
            set { f_NoticeReceipt = value; }
        }
        string f_DocFileName = string.Empty;
        public string DocFileName
        {
            get { return f_DocFileName; }
            set { f_DocFileName = value; }
        }
        string f_DocFilePath = string.Empty;
        public string DocFilePath
        {
            get { return f_DocFilePath; }
            set { f_DocFilePath = value; }
        }
        string f_DocUploadId = string.Empty;
        public string DocUploadId
        {
            get { return f_DocUploadId; }
            set { f_DocUploadId = value; }
        }
        List<CaseSubType> f_CaseSubType = new List<CaseSubType>();
        public List<CaseSubType> CaseSubType
        {
            get { return f_CaseSubType; }
            set { f_CaseSubType = value; }
        }

        List<CaseParties> f_CaseParties = new List<CaseParties>();
        public List<CaseParties> CaseParties
        {
            get { return f_CaseParties; }
            set { f_CaseParties = value; }
        }

        List<CaseAgainst> f_CaseAgainstLst = new List<CaseAgainst>();
        public List<CaseAgainst> CaseAgainstLst
        {
            get { return f_CaseAgainstLst; }
            set { f_CaseAgainstLst = value; }
        }

        string f_ClassificationCode = string.Empty;
        public string ClassificationCode
        {
            get { return f_ClassificationCode; }
            set { f_ClassificationCode = value; }
        }
        string f_ClassificationName = string.Empty;
        public string ClassificationName
        {
            get { return f_ClassificationName; }
            set { f_ClassificationName = value; }
        }

        public string Doc_DMS_URL { get; set; }

        public string XmlDocType { get; set; }
    }
    public class CaseSubType
    {
        string f_CaseSuTypeID = string.Empty;
        public string CaseSuTypeID
        {
            get { return f_CaseSuTypeID; }
            set { f_CaseSuTypeID = value; }
        }
        string f_Name = string.Empty;
        public string Name
        {
            get { return f_Name; }
            set { f_Name = value; }
        }

        string f_Code = string.Empty;
        public string Code
        {
            get { return f_Code; }
            set { f_Code = value; }
        }
    }

    public class CaseParties
    {
        string f_CasePartiesID = string.Empty;
        public string CasePartiesID
        {
            get { return f_CasePartiesID; }
            set { f_CasePartiesID = value; }
        }
        string f_Name = string.Empty;
        public string Name
        {
            get { return f_Name; }
            set { f_Name = value; }
        }

        string f_Code = string.Empty;
        public string Code
        {
            get { return f_Code; }
            set { f_Code = value; }
        } 
    }

    public class CaseAgainst
    {
        string f_CaseAgainstID = string.Empty;
        public string CaseAgainstID
        {
            get { return f_CaseAgainstID; }
            set { f_CaseAgainstID = value; }
        }
        string f_Name = string.Empty;
        public string Name
        {
            get { return f_Name; }
            set { f_Name = value; }
        }

        string f_Code = string.Empty;
        public string Code
        {
            get { return f_Code; }
            set { f_Code = value; }
        }
    }
}
