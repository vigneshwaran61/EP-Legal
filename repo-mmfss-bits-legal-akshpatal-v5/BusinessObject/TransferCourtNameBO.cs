using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessObject
{
    public class TransferCourtNameBO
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
        public string FromCourtName { get; set; }
        public string ToCourtName { get; set; }
        public string LotFileName1 { get; set; }
        public string LotFileFullPath1 { get; set; }
        public string FromCourtNmSeq { get; set; }
        public string ToCourtNmSeq { get; set; }
        public string ContractNo { get; set; }
        public string SysCaseNo { get; set; }
        public string nature_proc1 { get; set; }
        public string nature_proc_seq { get; set; }
        public string code { get; set; }
        public string CODE { get; set; }
        public string Status { get; set; }
        public string HdrSeq { get; set; }
        public string Remark { get; set; }
        public string EntityID { get; set; }
        public string UserName { get; set; }
        public object CourtTypeSEQCode { get; set; }
        public object JurisdicationCode { get; set; }
        public object CaseDescription { get; set; }
        public object CourtType { get; set; }
        public object CourtName { get; set; }
        public string HdrId { get; set; }
    }
}
