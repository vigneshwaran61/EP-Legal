using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
   public  class NonContractCaseInformationEntryBAL
    {
        
        public DataSet Insert_NonContractCase(string[] _steparMain,ref string Err)
        {
            try
            {
                return new NonContractCaseInformationEntryDAL().Insert_NonContractCase_V2(_steparMain,ref Err);
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
