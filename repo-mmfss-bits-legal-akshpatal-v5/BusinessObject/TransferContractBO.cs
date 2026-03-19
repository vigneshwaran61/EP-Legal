using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class TransferContractBO
    {
        public string nature_proc;

        public string CreatedBy { get; set; }
        public string CreatedByUName { get; set; }
        public string CreatedID { get; set; }
        public string CreatedIP { get; set; }
        public string CreatedType { get; set; }
        public string FormCode { get; set; }
        public string TransformFrom { get; set; }
        public DateTime TransferDate { get; set; }
        public int SessionID { get; set; }
        public string TransformTo { get; set; }
        public string FromAdvSeq { get; set; }
        public string ToAdvSeq { get; set; }
        public string LotFileName1 { get; set; }
        public string LotFileFullPath1 { get; set; }
        public string FromAdvSeq1 { get; set; }
        public string FromAdvSeq2 { get; set; }
        public string ContractNo { get; set; }
        public string SysCaseNo { get; set; }
        public string nature_proc1 { get; set; }
        public string nature_proc_seq { get; set; }
        public string code { get; set; }
        public string Status { get; set; }
        public string HdrSeq { get; set; }
        public string Remark { get; set; }
        public string TransferReason { get; set; }
    }
}
