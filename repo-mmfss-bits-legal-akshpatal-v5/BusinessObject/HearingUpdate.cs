using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class HearingUpdate
    {

        string _Status = string.Empty;

        public string Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        string _Doc_DMS_URL = string.Empty;

        public string Doc_DMS_URL
        {
            get { return _Doc_DMS_URL; }
            set { _Doc_DMS_URL = value; }
        }



        string _f_ReviewerRemark = string.Empty;

        public string f_ReviewerRemark
        {
            get { return _f_ReviewerRemark; }
            set { _f_ReviewerRemark = value; }
        }

        string _f_RequsitionRemark = string.Empty;

        public string f_RequsitionRemark
        {
            get { return _f_RequsitionRemark; }
            set { _f_RequsitionRemark = value; }
        }


        string _DocUploadId = string.Empty;

        public string DocUploadId
        {
            get { return _DocUploadId; }
            set { _DocUploadId = value; }
        }


        string _FormCode = string.Empty;

        public string FormCode
        {
            get { return _FormCode; }
            set { _FormCode = value; }
        }



        string _DocFilePath = string.Empty;

        public string DocFilePath
        {
            get { return _DocFilePath; }
            set { _DocFilePath = value; }
        }
        
        string _DocFileName = string.Empty;

        public string DocFileName
        {
            get { return _DocFileName; }
            set { _DocFileName = value; }
        }

        string _CustName = string.Empty;

        public string CustName
        {
            get { return _CustName; }
            set { _CustName = value; }
        }
        string _UserName;

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        string m_JurisdictionID = string.Empty;
        public string JurisdictionID
        {
            get { return m_JurisdictionID; }
            set { m_JurisdictionID = value; }
        }
        string m_ContractNo = string.Empty;

        public string ContractNo
        {
            get { return m_ContractNo; }
            set { m_ContractNo = value; }
        }
        string m_CaseNo = string.Empty;

        public string CaseNo
        {
            get { return m_CaseNo; }
            set { m_CaseNo = value; }
        }
        DateTime m_StartDt;

        public DateTime StartDt
        {
            get { return m_StartDt; }
            set { m_StartDt = value; }
        }
        DateTime m_EndDt;

        public DateTime EndDt
        {
            get { return m_EndDt; }
            set { m_EndDt = value; }
        }
        DateTime m_fromDate;

        public DateTime FromDate
        {
            get { return m_fromDate; }
            set { m_fromDate = value; }
        }
        DateTime m_toDate;

        public DateTime ToDate
        {
            get { return m_toDate; }
            set { m_toDate = value; }
        }
        string m_CourtCaseNumber = "0";

        public string CourtCaseNumber
        {
            get { return m_CourtCaseNumber; }
            set { m_CourtCaseNumber = value; }
        }
        string m_Hearing_ReferenceNo = string.Empty;

        public string Hearing_ReferenceNo
        {
            get { return m_Hearing_ReferenceNo; }
            set { m_Hearing_ReferenceNo = value; }
        }
        int m_HearingID;

        public int HearingID
        {
            get { return m_HearingID; }
            set { m_HearingID = value; }
        }
        private string m_CaseTransactionID = string.Empty;

        public string CaseTransactionID
        {
            get { return m_CaseTransactionID; }
            set { m_CaseTransactionID = value; }
        }
        private string m_CaseTransactionCode = string.Empty;

        public string CaseTransactionCode
        {
            get { return m_CaseTransactionCode; }
            set { m_CaseTransactionCode = value; }
        }
        private DateTime m_Previous_Hearing_Date;

        public DateTime Previous_Hearing_Date
        {
            get { return m_Previous_Hearing_Date; }
            set { m_Previous_Hearing_Date = value; }
        }
        private DateTime m_Next_Hearing_Date;

        public DateTime Next_Hearing_Date
        {
            get { return m_Next_Hearing_Date; }
            set { m_Next_Hearing_Date = value; }
        }
        private int m_Previous_CaseStageID;

        public int Previous_CaseStageID
        {
            get { return m_Previous_CaseStageID; }
            set { m_Previous_CaseStageID = value; }
        }
        private string m_Previous_CaseStageCode = string.Empty;

        public string Previous_CaseStageCode
        {
            get { return m_Previous_CaseStageCode; }
            set { m_Previous_CaseStageCode = value; }
        }

        private string m_Previous_CaseStageName = string.Empty;

        public string Previous_CaseStageName
        {
            get { return m_Previous_CaseStageName; }
            set { m_Previous_CaseStageName = value; }
        }
        private int m_Next_CaseStageID;

        public int Next_CaseStageID
        {
            get { return m_Next_CaseStageID; }
            set { m_Next_CaseStageID = value; }
        }
        private string m_Next_CaseStageCode = string.Empty;

        public string Next_CaseStageCode
        {
            get { return m_Next_CaseStageCode; }
            set { m_Next_CaseStageCode = value; }
        }
        private string m_Next_CaseStageName = string.Empty;

        public string Next_CaseStageName
        {
            get { return m_Next_CaseStageName; }
            set { m_Next_CaseStageName = value; }
        }
        private string m_Proceeding_Remark = string.Empty;

        public string Proceeding_Remark
        {
            get { return m_Proceeding_Remark; }
            set { m_Proceeding_Remark = value; }
        }
        private char m_Tran_Type;

        public char Tran_Type
        {
            get { return m_Tran_Type; }
            set { m_Tran_Type = value; }
        }
        private string m_CreatedIP = string.Empty;

        public string CreatedIP
        {
            get { return m_CreatedIP; }
            set { m_CreatedIP = value; }
        }
        private string m_CreatedBy = string.Empty;

        public string CreatedBy
        {
            get { return m_CreatedBy; }
            set { m_CreatedBy = value; }
        }
        private int m_SessionID;

        public int SessionID
        {
            get { return m_SessionID; }
            set { m_SessionID = value; }
        }
        private int m_FormID;

        public int FormID
        {
            get { return m_FormID; }
            set { m_FormID = value; }
        }
        private string m_FormIDCode = string.Empty;

        public string FormIDCode
        {
            get { return m_FormIDCode; }
            set { m_FormIDCode = value; }
        }
        private string m_CreatedByUName = string.Empty;

        public string CreatedByUName
        {
            get { return m_CreatedByUName; }
            set { m_CreatedByUName = value; }
        }
        private char m_Tag;

        public char Tag
        {
            get { return m_Tag; }
            set { m_Tag = value; }
        }
        private bool m_Active;

        public bool Active
        {
            get { return m_Active; }
            set { m_Active = value; }
        }
        private string m_HearingCode = string.Empty;

        public string HearingCode
        {
            get { return m_HearingCode; }
            set { m_HearingCode = value; }
        }
        private string m_ValidationDt;

        public string ValidationDt
        {
            get { return m_ValidationDt; }
            set { m_ValidationDt = value; }
        }
        private int m_ValidationVal;

        public int ValidationVal
        {
            get { return m_ValidationVal; }
            set { m_ValidationVal = value; }
        }
        private DateTime m_ContractDt;

        public DateTime ContractDt
        {
            get { return m_ContractDt; }
            set { m_ContractDt = value; }
        }
        private string m_BranchCode = string.Empty;

        public string BranchCode
        {
            get { return m_BranchCode; }
            set { m_BranchCode = value; }
        }
        private string m_SFromDate = string.Empty;

        public string SFromDate
        {
            get { return m_SFromDate; }
            set { m_SFromDate = value; }
        }
        private string m_SToDate = string.Empty;

        public string SToDate
        {
            get { return m_SToDate; }
            set { m_SToDate = value; }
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
        string m_UpdatedByUName = string.Empty;

        public string UpdatedByUName
        {
            get { return m_UpdatedByUName; }
            set { m_UpdatedByUName = value; }
        }
        private DateTime m_UpdatedDate;

        public DateTime UpdatedDate
        {
            get { return m_UpdatedDate; }
            set { m_UpdatedDate = value; }
        }

        string m_SearchText = string.Empty;

        public string SearchText
        {
            get { return m_SearchText; }
            set { m_SearchText = value; }
        }

        string _Hearingupdate_seq = string.Empty;

        public string Hearingupdate_seq
        {
            get { return _Hearingupdate_seq; }
            set { _Hearingupdate_seq = value; }
        }

        string _CaseTransaction_seq = string.Empty;

        public string CaseTransaction_seq
        {
            get { return _CaseTransaction_seq; }
            set { _CaseTransaction_seq = value; }
        }

        int _CaseStage_seq = 0;
        public int CaseStage_seq
        {
            get { return _CaseStage_seq; }
            set { _CaseStage_seq = value; }
        }

        int _SubCaseStage_seq = 0;
        public int SubCaseStage_seq
        {
            get { return _SubCaseStage_seq; }
            set { _SubCaseStage_seq = value; }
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

        string _Order_seq = string.Empty;

        public string Order_seq
        {
            get { return _Order_seq; }
            set { _Order_seq = value; }
        }

        string _PreCaseStage_seq = string.Empty;

        public string PreCaseStage_seq
        {
            get { return _PreCaseStage_seq; }
            set { _PreCaseStage_seq = value; }
        }

        string _NextCaseStage_seq = string.Empty;

        public string NextCaseStage_seq
        {
            get { return _NextCaseStage_seq; }
            set { _NextCaseStage_seq = value; }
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

        string _CaseStageCode = string.Empty;
        public string CaseStageCode
        {
            get { return _CaseStageCode; }
            set { _CaseStageCode = value; }
        }

        string _CaseStageName = string.Empty;
        public string CaseStageName
        {
            get { return _CaseStageName; }
            set { _CaseStageName = value; }
        }

        string _SubCaseStageCode = string.Empty;
        public string SubCaseStageCode
        {
            get { return _SubCaseStageCode; }
            set { _SubCaseStageCode = value; }
        }

        string _SubCaseStageName = string.Empty;
        public string SubCaseStageName
        {
            get { return _SubCaseStageName; }
            set { _SubCaseStageName = value; }
        }

        string _SubCaseStage_Abr = string.Empty;
        public string SubCaseStage_Abr
        {
            get { return _SubCaseStage_Abr; }
            set { _SubCaseStage_Abr = value; }
        }

        string _CaseStage_Abr = string.Empty;
        public string CaseStage_Abr
        {
            get { return _CaseStage_Abr; }
            set { _CaseStage_Abr = value; }
        }

        string _Next_SubCaseStageName = string.Empty;
        public string Next_SubCaseStageName
        {
            get { return _Next_SubCaseStageName; }
            set { _Next_SubCaseStageName = value; }
        }

        string _Next_SubCaseStage_seq = string.Empty;
        public string Next_SubCaseStage_seq
        {
            get { return _Next_SubCaseStage_seq; }
            set { _Next_SubCaseStage_seq = value; }
        }

        string _Pre_SubCaseStage_seq = string.Empty;
        public string Pre_SubCaseStage_seq
        {
            get { return _Pre_SubCaseStage_seq; }
            set { _Pre_SubCaseStage_seq = value; }
        }

        int _Previous_SubCaseStageID = 0;
        public int Previous_SubCaseStageID
        {
            get { return _Previous_SubCaseStageID; }
            set { _Previous_SubCaseStageID = value; }
        }

        string _Previous_SubCaseStageCode = string.Empty;
        public string Previous_SubCaseStageCode
        {
            get { return _Previous_SubCaseStageCode; }
            set { _Previous_SubCaseStageCode = value; }
        }

        string _Previous_SubCaseStageName = string.Empty;
        public string Previous_SubCaseStageName
        {
            get { return _Previous_SubCaseStageName; }
            set { _Previous_SubCaseStageName = value; }
        }

        int _Next_SubCaseStageID = 0;
        public int Next_SubCaseStageID
        {
            get { return _Next_SubCaseStageID; }
            set { _Next_SubCaseStageID = value; }
        }

        string _Next_SubCaseStageCode = string.Empty;
        public string Next_SubCaseStageCode
        {
            get { return _Next_SubCaseStageCode; }
            set { _Next_SubCaseStageCode = value; }
        }


        string _CaseStage_Sequence = string.Empty;
        public string CaseStage_Sequence
        {
            get { return _CaseStage_Sequence; }
            set { _CaseStage_Sequence = value; }
        }

        string _SubCaseStage_Sequence = string.Empty;
        public string SubCaseStage_Sequence
        {
            get { return _SubCaseStage_Sequence; }
            set { _SubCaseStage_Sequence = value; }
        }

        string _CaseStage_Mst = string.Empty;
        public string CaseStage_Mst
        {
            get { return _CaseStage_Mst; }
            set { _CaseStage_Mst = value; }
        }

        string _SubCaseStage_Mst = string.Empty;
        public string SubCaseStage_Mst
        {
            get { return _SubCaseStage_Mst; }
            set { _SubCaseStage_Mst = value; }
        }

        string _CaseStage_Dtl = string.Empty;
        public string CaseStage_Dtl
        {
            get { return _CaseStage_Dtl; }
            set { _CaseStage_Dtl = value; }
        }

        string _NatureProceedingCode = string.Empty;
        public string NatureProceedingCode
        {
            get { return _NatureProceedingCode; }
            set { _NatureProceedingCode = value; }
        }

        string _CaseDescriptionCode = string.Empty;
        public string CaseDescriptionCode
        {
            get { return _CaseDescriptionCode; }
            set { _CaseDescriptionCode = value; }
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

        DateTime f_BatchDate;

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

        private string _CreatedMac = string.Empty;

        public string CreatedMac
        {
            get { return _CreatedMac; }
            set { _CreatedMac = value; }
        }

        private string _MenuCode = string.Empty;

        public string MenuCode
        {
            get { return _MenuCode; }
            set { _MenuCode = value; }
        }

        private string _Note = string.Empty;

        public string Note
        {
            get { return _Note; }
            set { _Note = value; }
        }

        private string _RowCount = string.Empty;

        public string RowCount
        {
            get { return _RowCount; }
            set { _RowCount = value; }
        }

        private string _HearingQueue_Dtl_Abr = string.Empty;

        public string HearingQueue_Dtl_Abr
        {
            get { return _HearingQueue_Dtl_Abr; }
            set { _HearingQueue_Dtl_Abr = value; }
        }

        private string _HearingQueue_Dtl_Seq = string.Empty;

        public string HearingQueue_Dtl_Seq
        {
            get { return _HearingQueue_Dtl_Seq; }
            set { _HearingQueue_Dtl_Seq = value; }
        }

        private string _HearinQueue_DtlSeq = string.Empty;

        public string HearingQueue_DtlSeq
        {
            get { return _HearinQueue_DtlSeq; }
            set { _HearinQueue_DtlSeq = value; }
        }

        private string _Transaction_Id = string.Empty;

        public string Transaction_Id
        {
            get { return _Transaction_Id; }
            set { _Transaction_Id = value; }
        }

        private string _Hearing_UserCd = string.Empty;

        public string Hearing_UserCd
        {
            get { return _Hearing_UserCd; }
            set { _Hearing_UserCd = value; }
        }

        private string _Hearing_Desc = string.Empty;

        public string Hearing_Desc
        {
            get { return _Hearing_Desc; }
            set { _Hearing_Desc = value; }
        }

        DateTime _HearingDate;

        public DateTime HearingDate
        {
            get { return _HearingDate; }
            set { _HearingDate = value; }
        }

        private string _HearingFileName = string.Empty;

        public string HearingFileName
        {
            get { return _HearingFileName; }
            set { _HearingFileName = value; }
        }

        private string _HearingFileFullPath = string.Empty;

        public string HearingFileFullPath
        {
            get { return _HearingFileFullPath; }
            set { _HearingFileFullPath = value; }
        }

        private int _Pk_HearingQueue_Dtl_Id;

        public int Pk_HearingQueue_Dtl_Id
        {
            get { return _Pk_HearingQueue_Dtl_Id; }
            set { _Pk_HearingQueue_Dtl_Id = value; }
        }

        private string _CaseStageQueue_Dtl_Abr = string.Empty;

        public string CaseStageQueue_Dtl_Abr
        {
            get { return _CaseStageQueue_Dtl_Abr; }
            set { _CaseStageQueue_Dtl_Abr = value; }
        }
        private string _CaseStageQueue_DtlSeq = string.Empty;

        public string CaseStageQueue_DtlSeq
        {
            get { return _CaseStageQueue_DtlSeq; }
            set { _CaseStageQueue_DtlSeq = value; }
        }
        private string _CaseStageQueue_Dtl_Seq = string.Empty;

        public string CaseStageQueue_Dtl_Seq
        {
            get { return _CaseStageQueue_Dtl_Seq; }
            set { _CaseStageQueue_Dtl_Seq = value; }
        }
        private string _CaseStage_UserCd = string.Empty;

        public string CaseStage_UserCd
        {
            get { return _CaseStage_UserCd; }
            set { _CaseStage_UserCd = value; }
        }
        private string _CaseStage_Desc = string.Empty;

        public string CaseStage_Desc
        {
            get { return _CaseStage_Desc; }
            set { _CaseStage_Desc = value; }
        }
        private string _CaseStageFileName = string.Empty;

        public string CaseStageFileName
        {
            get { return _CaseStageFileName; }
            set { _CaseStageFileName = value; }
        }
        private string _CaseStageFileFullPath = string.Empty;

        public string CaseStageFileFullPath
        {
            get { return _CaseStageFileFullPath; }
            set { _CaseStageFileFullPath = value; }
        }
        private int _Pk_CaseStageQueue_Dtl_Id;

        public int Pk_CaseStageQueue_Dtl_Id
        {
            get { return _Pk_CaseStageQueue_Dtl_Id; }
            set { _Pk_CaseStageQueue_Dtl_Id = value; }
        }
        //  private string _HearingFileFullPath = string.Empty;

        //public string HearingFileFullPath
        //{
        //    get { return _HearingFileFullPath; }
        //    set { _HearingFileFullPath = value; }
        //}
        //private string _HearingFileFullPath = string.Empty;

        //public string HearingFileFullPath
        //{
        //    get { return _HearingFileFullPath; }
        //    set { _HearingFileFullPath = value; }
        //}
        //private string _HearingFileFullPath = string.Empty;

        //public string HearingFileFullPath
        //{
        //    get { return _HearingFileFullPath; }
        //    set { _HearingFileFullPath = value; }
        //}
        //private string _HearingFileFullPath = string.Empty;

        //public string HearingFileFullPath
        //{
        //    get { return _HearingFileFullPath; }
        //    set { _HearingFileFullPath = value; }
        //}


        private string _casestageseq;

        public string Casestageseq
        {
            get { return _casestageseq; }
            set { _casestageseq = value; }
        }
        private string _subcasestageseq;

        public string Subcasestageseq
        {
            get { return _subcasestageseq; }
            set { _subcasestageseq = value; }
        }

        private string _CaseStageHdrSeq;

        public string CaseStageHdrSeq
        {
            get { return _CaseStageHdrSeq; }
            set { _CaseStageHdrSeq = value; }
        }

        string _BatchHdr_Seq = string.Empty;

        public string BatchHdr_Seq
        {
            get { return _BatchHdr_Seq; }
            set { _BatchHdr_Seq = value; }
        }


        public object FileType { get; set; }

        string _Stage_Doc_Abr = string.Empty;

        public string Stage_Doc_Abr
        {
            get { return _Stage_Doc_Abr; }
            set { _Stage_Doc_Abr = value; }
        }


        string _Stage_Doc_Seq = string.Empty;

        public string Stage_Doc_Seq
        {
            get { return _Stage_Doc_Seq; }
            set { _Stage_Doc_Seq = value; }
        }


        string _Stage_DocSeq = string.Empty;

        public string Stage_DocSeq
        {
            get { return _Stage_DocSeq; }
            set { _Stage_DocSeq = value; }
        }


        int _Pk_Doc_Config_ID;

        public int Pk_Doc_Config_ID
        {
            get { return _Pk_Doc_Config_ID; }
            set { _Pk_Doc_Config_ID = value; }
        }


        string _DocumentName = string.Empty;

        public string DocumentName
        {
            get { return _DocumentName; }
            set { _DocumentName = value; }
        }


        string _TypeOfDoc = string.Empty;

        public string TypeOfDoc
        {
            get { return _TypeOfDoc; }
            set { _TypeOfDoc = value; }
        }


        string _FileName = string.Empty;

        public string FileNameDoc
        {
            get { return _FileName; }
            set { _FileName = value; }
        }


        string _FilePathName = string.Empty;

        public string FilePathNameDoc
        {
            get { return _FilePathName; }
            set { _FilePathName = value; }
        }

        int _Pk_Stage_Doc_ID;

        public int Pk_Stage_Doc_ID
        {
            get { return _Pk_Stage_Doc_ID; }
            set { _Pk_Stage_Doc_ID = value; }
        }

        private string f_MigRateRevHdrSeq = string.Empty;

        public string MigRateRevHdrSeq
        {
            get { return f_MigRateRevHdrSeq; }
            set { f_MigRateRevHdrSeq = value; }
        }

        private string f_MigRateRev_UserCd = string.Empty;

        public string MigRateRev_UserCd
        {
            get { return f_MigRateRev_UserCd; }
            set { f_MigRateRev_UserCd = value; }
        }

        public string GL_Code { get; set; }

        public string Sub_GL_Code { get; set; }

        public string DMS_Status { get; set; }

        public string DMS_UNQ_ID { get; set; }

        public string DMS_Remarks { get; set; }
    }
}
