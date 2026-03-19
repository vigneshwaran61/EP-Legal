using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
   public class CaseClosureBO
    {
        
        public CaseClosureBO()
        { }

        string _CaseClosureDtlSequence = string.Empty;

        string _DocFileName = string.Empty;
        string _DocFilePath = string.Empty;
        string _DocUploadId = string.Empty;
        string _Doc_DMS_URL = string.Empty;
        string _Status = string.Empty;
        string _CaseNo = string.Empty;
        public string CaseNo
        {
            get { return _CaseNo; }
            set { _CaseNo = value; }
        }
        public string Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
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
        public string CaseClosureDtlSequence
        {
            get { return _CaseClosureDtlSequence; }
            set { _CaseClosureDtlSequence = value; }
        }

        string _CaseClosureDtlSeq = string.Empty;

        public string CaseClosureDtlSeq
        {
            get { return _CaseClosureDtlSeq; }
            set { _CaseClosureDtlSeq = value; }
        }

        string _ContrctNo = string.Empty;

        public string ContrctNo
        {
            get { return _ContrctNo; }
            set { _ContrctNo = value; }
        }

        string _CaseTransaction_Seq = string.Empty;

        public string CaseTransaction_Seq
        {
            get { return _CaseTransaction_Seq; }
            set { _CaseTransaction_Seq = value; }
        }
        string _ABR = string.Empty;

        public string ABR
        {
            get { return _ABR; }
            set { _ABR = value; }
        }

        private string _OrderPassedinCode = string.Empty;

        public string OrderPassedinCode
        {
            get { return _OrderPassedinCode; }
            set { _OrderPassedinCode = value; }
        }
        private string _OrderPassedinName = string.Empty;

        public string OrderPassedinName
        {
            get { return _OrderPassedinName; }
            set { _OrderPassedinName = value; }
        }
        int _SEQ = 0;

        public int SEQ
        {
            get { return _SEQ; }
            set { _SEQ = value; }
        }
       
        
             DateTime _DisposalDate;
        public DateTime DisposalDate
        {
            get { return _DisposalDate; }
            set { _DisposalDate = value; }
        }

        private string _ModeofDisposalCode = string.Empty;

        public string ModeofDisposalCode
        {
            get { return _ModeofDisposalCode; }
            set { _ModeofDisposalCode = value; }
        }
        private string _ModeofDisposalName = string.Empty;

        public string ModeofDisposalName
        {
            get { return _ModeofDisposalName; }
            set { _ModeofDisposalName = value; }
        }
        private string _ALMName = string.Empty;

        public string ALMName
        {
            get { return _ALMName; }
            set { _ALMName = value; }
        }
        private string _SLMRemarks = string.Empty;

        public string SLMRemarks
        {
            get { return _SLMRemarks; }
            set { _SLMRemarks = value; }
        }
        private string _SLMName = string.Empty;

        public string SLMName
        {
            get { return _SLMName; }
            set { _SLMName = value; }
        }
        private string _ALMRemarks = string.Empty;

        public string ALMRemarks
        {
            get { return _ALMRemarks; }
            set { _ALMRemarks = value; }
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

        string _Dummy = string.Empty;

        public string Dummy
        {
            get { return _Dummy; }
            set { _Dummy = value; }
        }
    }
}
