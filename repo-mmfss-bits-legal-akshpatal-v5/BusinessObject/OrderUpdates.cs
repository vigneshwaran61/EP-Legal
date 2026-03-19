using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class OrderUpdates
    {
        string _userName;
        string _JuridictionId = string.Empty;
        string _caseNo = string.Empty;
        string _CourtNumber = "0";
        string _ContractNumber = "0";
        DateTime _StartDate;
        DateTime _EndDate;
        string _OrderRefNo = string.Empty;
        int _JudgementID;
        string _validationDT = string.Empty;
        int _validationVAL;
        DateTime _next_HearingDate = Convert.ToDateTime("01-01-1980");
        int _caseTransactionID;
        string _CaseTransactionCode = string.Empty;
        string _NpCODE = string.Empty;
        string _CDCODE = string.Empty;
        int _OrderID;
        int _ContractNo;
        DateTime _CaseDate;
        int _HearingID;
        int _HearingCount;
        int _CaseStageID;
        string _OrderFavorTo = string.Empty;
        DateTime _OrderDate;
        long _DecreadeAmount;
        string _Description = string.Empty;
        string _CreatedIP = string.Empty;
        string _CreatedBy;
        int _SessionID;
        string _CreatedByUname = string.Empty;
        char _Tran_Type;
        int _FormID;
        string _FormIDCode = string.Empty;
        string _UpdatedBy;
        string _UpdatedByUname = string.Empty;
        string _UpdatedIP = string.Empty;
        string _SFromDate = string.Empty;
        string _SToDate = string.Empty;
        string _Hearing_Ref_No = string.Empty;
        string _judgementCode = string.Empty;
        int _OrderCount = 0;
        string _SequenceNo = string.Empty;
        int _Seq;
        string _OrderSeq = string.Empty;

        string _CreatedID = string.Empty;
        string _CaseStatusCode = string.Empty;
        string _CaseStatusName = string.Empty;
        string _DocFileName = string.Empty;
        string _DocFilePath = string.Empty;
        string _DocUploadId = string.Empty;
        string _Doc_DMS_URL = string.Empty;


        public string Doc_DMS_URL
        {
            get { return _Doc_DMS_URL; }
            set { _Doc_DMS_URL = value; }
        }
        public string DocUploadId
        {
            get { return _DocUploadId; }
            set { _DocUploadId = value; }
        }
        public string DocFileName
        {
            get { return _DocFileName; }
            set { _DocFileName = value; }
        }

        public string DocFilePath
        {
            get { return _DocFilePath; }
            set { _DocFilePath = value; }
        }
        public string CaseStatusCode
        {
            get { return _CaseStatusCode; }
            set { _CaseStatusCode = value; }
        }

        public string CaseStatusName
        {
            get { return _CaseStatusName; }
            set { _CaseStatusName = value; }
        }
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
        string _CustomerName = string.Empty;

        public string CustomerName
        {
            get { return _CustomerName; }
            set { _CustomerName = value; }
        }
        public string OrderSeq
        {
            get { return _OrderSeq; }
            set { _OrderSeq = value; }
        }
        string _Hearing_Seq = string.Empty;
        public string Hearing_Seq
        {
            get { return _Hearing_Seq; }
            set { _Hearing_Seq = value; }
        }


        string _CaseStageName = string.Empty;

        public string CaseStageName
        {
            get { return _CaseStageName; }
            set { _CaseStageName = value; }
        }
        string _CaseTransaction_seq = string.Empty;

        string _CaseStageSequence = string.Empty;

        public string CaseStageSequence
        {
            get { return _CaseStageSequence; }
            set { _CaseStageSequence = value; }
        }
        public string CaseTransaction_seq
        {
            get { return _CaseTransaction_seq; }
            set { _CaseTransaction_seq = value; }
        }

        public int Seq
        {
            get { return _Seq; }
            set { _Seq = value; }
        }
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

        public int OrderCount
        {
            get { return _OrderCount; }
            set { _OrderCount = value; }
        }

        public string JudgementCode
        {
            get { return _judgementCode; }
            set { _judgementCode = value; }
        }

        public string Hearing_Ref_No
        {
            get { return _Hearing_Ref_No; }
            set { _Hearing_Ref_No = value; }
        }
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }
        public string JuridictionID
        {
            get { return _JuridictionId; }
            set { _JuridictionId = value; }
        }
        public string CaseNo
        {
            get { return _caseNo; }
            set { _caseNo = value; }
        }
        public string CourtNumber
        {
            get { return _CourtNumber; }
            set { _CourtNumber = value; }
        }

        public string ContractNumber
        {
            get { return _ContractNumber; }
            set { _ContractNumber = value; }
        }
        public DateTime StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value; }
        }
        public DateTime EndDate
        {
            get { return _EndDate; }
            set { _EndDate = value; }
        }
        public string OredrRefNo
        {
            get { return _OrderRefNo; }
            set { _OrderRefNo = value; }
        }
        public int JudgementID
        {
            get { return _JudgementID; }
            set { _JudgementID = value; }
        }
        public string ValidationDT
        {
            get { return _validationDT; }
            set { _validationDT = value; }
        }
        public int ValidationVAL
        {
            get { return _validationVAL; }
            set { _validationVAL = value; }
        }
        public DateTime Next_Hearing_Date
        {
            get { return _next_HearingDate; }
            set { _next_HearingDate = value; }
        }
        public int Case_TransactionID
        {
            get { return _caseTransactionID; }
            set { _caseTransactionID = value; }
        }
        string _EntityID = string.Empty;

        public string EntityID
        {
            get { return _EntityID; }
            set { _EntityID = value; }
        }
        public string CaseTransactionCode
        {
            get { return _CaseTransactionCode; }
            set { _CaseTransactionCode = value; }
        }
        public string CD_CODE
        {
            get { return _CDCODE; }
            set { _CDCODE = value; }
        }
        public string NP_CODE
        {
            get { return _NpCODE; }
            set { _NpCODE = value; }
        }
        public int OrderID
        {
            get { return _OrderID; }
            set { _OrderID = value; }
        }
        public int ContractNo
        {
            get { return _ContractNo; }
            set { _ContractNo = value; }
        }
        public DateTime CaseDate
        {
            get { return _CaseDate; }
            set { _CaseDate = value; }
        }
        public int HearingID
        {
            get { return _HearingID; }
            set { _HearingID = value; }
        }
        public int HearingCount
        {
            get { return _HearingCount; }
            set { _HearingCount = value; }
        }
        public int CaseStageID
        {
            get { return _CaseStageID; }
            set { _CaseStageID = value; }
        }
        public string OrderFavorTO
        {
            get { return _OrderFavorTo; }
            set { _OrderFavorTo = value; }
        }

        private string _OrderFavorName;
        public string OrderFavorName
        {
            get { return _OrderFavorName; }
            set { _OrderFavorName = value; }
        }
        public DateTime OrderDate
        {
            get { return _OrderDate; }
            set { _OrderDate = value; }
        }
        public long DecreadeAmount
        {
            get { return _DecreadeAmount; }
            set { _DecreadeAmount = value; }
        }
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        public string CreatedIP
        {
            get { return _CreatedIP; }
            set { _CreatedIP = value; }
        }
        public string CreatedBY
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }
        public int SessionID
        {
            get { return _SessionID; }
            set { _SessionID = value; }
        }
        public string CreatedByUname
        {
            get { return _CreatedByUname; }
            set { _CreatedByUname = value; }
        }
        public char Tran_Type
        {
            get { return _Tran_Type; }
            set { _Tran_Type = value; }
        }
        public int FormID
        {
            get { return _FormID; }
            set { _FormID = value; }
        }
        public string FormIDCode
        {
            get { return _FormIDCode; }
            set { _FormIDCode = value; }
        }
        public string UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }
        public string UpdatedByUname
        {
            get { return _UpdatedByUname; }
            set { _UpdatedByUname = value; }
        }
        public string UpdatedIP
        {
            get { return _UpdatedIP; }
            set { _UpdatedIP = value; }
        }
        public string SFromDate
        {
            get { return _SFromDate; }
            set { _SFromDate = value; }
        }
        public string SToDate
        {
            get { return _SToDate; }
            set { _SToDate = value; }
        }

        string _CaseStageCode = string.Empty;

        public string CaseStageCode
        {
            get { return _CaseStageCode; }
            set { _CaseStageCode = value; }
        }




        string m_SearchText = string.Empty;

        public string SearchText
        {
            get { return m_SearchText; }
            set { m_SearchText = value; }
        }

        string _AdvocateSeq;

        public string AdvocateSeq
        {
            get { return _AdvocateSeq; }
            set { _AdvocateSeq = value; }
        }

        string _AdvocateName;

        public string AdvocateName
        {
            get { return _AdvocateName; }
            set { _AdvocateName = value; }
        }

        string _CourtTypeSEQCode;
        public string CourtTypeSEQCode
        {
            get { return _CourtTypeSEQCode; }
            set { _CourtTypeSEQCode = value; }
        }

        string _CourtTypeName;
        public string CourtTypeName
        {
            get { return _CourtTypeName; }
            set { _CourtTypeName = value; }
        }

        string _CourtNameSEQCode;
        public string CourtNameSEQCode
        {
            get { return _CourtNameSEQCode; }
            set { _CourtNameSEQCode = value; }
        }

        string _CourtName;
        public string CourtName
        {
            get { return _CourtName; }
            set { _CourtName = value; }
        }

        string _JuridictionSEQCode;
        public string JuridictionSEQCode
        {
            get { return _JuridictionSEQCode; }
            set { _JuridictionSEQCode = value; }
        }


        string _NatureProceeding;
        public string NatureProceeding
        {
            get { return _NatureProceeding; }
            set { _NatureProceeding = value; }
        }

        string _AwardQueue_Dtl_Abr;
        public string AwardQueue_Dtl_Abr
        {
            get { return _AwardQueue_Dtl_Abr; }
            set { _AwardQueue_Dtl_Abr = value; }
        }

        string _AwardQueue_Dtl_Seq;
        public string AwardQueue_Dtl_Seq
        {
            get { return _AwardQueue_Dtl_Seq; }
            set { _AwardQueue_Dtl_Seq = value; }
        }

        string _AwardQueue_DtlSeq;
        public string AwardQueue_DtlSeq
        {
            get { return _AwardQueue_DtlSeq; }
            set { _AwardQueue_DtlSeq = value; }
        }

        string _Transaction_Id;
        public string Transaction_Id
        {
            get { return _Transaction_Id; }
            set { _Transaction_Id = value; }
        }

        string _Award_UserCd;
        public string Award_UserCd
        {
            get { return _Award_UserCd; }
            set { _Award_UserCd = value; }
        }

        string _AllocationHdrSeq;
        public string AllocationHdrSeq
        {
            get { return _AllocationHdrSeq; }
            set { _AllocationHdrSeq = value; }
        }

        string _JudgementName;
        public string JudgementName
        {
            get { return _JudgementName; }
            set { _JudgementName = value; }
        }

        string _NatureProceedingName;
        public string NatureProceedingName
        {
            get { return _NatureProceedingName; }
            set { _NatureProceedingName = value; }
        }

        string _CaseDescription_Name;
        public string CaseDescription_Name
        {
            get { return _CaseDescription_Name; }
            set { _CaseDescription_Name = value; }
        }

        string _ProceedingRemark;
        public string ProceedingRemark
        {
            get { return _ProceedingRemark; }
            set { _ProceedingRemark = value; }
        }

        string _AwardFileName;
        public string AwardFileName
        {
            get { return _AwardFileName; }
            set { _AwardFileName = value; }
        }

        string _AwardFileFullPath;
        public string AwardFileFullPath
        {
            get { return _AwardFileFullPath; }
            set { _AwardFileFullPath = value; }
        }

        string _FileType;
        public string FileType
        {
            get { return _FileType; }
            set { _FileType = value; }
        }

        int _Pk_AwardQueue_Dtl_Id;
        public int Pk_AwardQueue_Dtl_Id
        {
            get { return _Pk_AwardQueue_Dtl_Id; }
            set { _Pk_AwardQueue_Dtl_Id = value; }
        }

        string _Type;
        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }
    }
}
