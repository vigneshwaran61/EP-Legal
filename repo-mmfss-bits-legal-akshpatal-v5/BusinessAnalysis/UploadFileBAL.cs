using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccessLayer;
using System.Data;

namespace BusinessAnalysis
{
    public class UploadFileBAL
    {
        public DataTable GetDMSFileUploadInfo(string contractNo, string type, string caseNo, string courtCode, ref string Err)
        {
            DataTable dt = new UploadFileDAL().GetDMSFileUploadInfo(contractNo, type, caseNo, courtCode, ref Err);
            return dt;
        }
        public int InsertDMSFileLog(string ContractNo, string Status, string CaseNo, string CourtCode, string DMSDoc_Id, string docType, string CreatedId, string CreatedBy, string CreatedByUName, string filePath, string fileExtension, string Remark, ref string Err)
        {
            int i = new UploadFileDAL().InsertDMSFileLog(ContractNo, Status, CaseNo, CourtCode, DMSDoc_Id, docType, CreatedId, CreatedBy, CreatedByUName, filePath, fileExtension, Remark, ref Err);
            return i;
        }
        public DataTable GetContractTransactInfo(string contractNo, ref string err)
        {
            DataTable dt = new UploadFileDAL().GetContractTransactInfo(contractNo, ref err);
            return dt;
        }
        public DataTable GetContractCourtDetails(string contractNo, string caseNo, ref string err)
        {
            DataTable dt = new UploadFileDAL().GetContractCourtDetails(contractNo, caseNo, ref err);
            return dt;
        }
    }
}
