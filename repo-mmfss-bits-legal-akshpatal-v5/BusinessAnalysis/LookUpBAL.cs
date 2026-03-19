using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class LookUpBAL
    {
        LoopUpDAL objLoopUpDAL = null;

        public DataTable GetCaseStage(string Code, string Name, ref string Err)
        {
            objLoopUpDAL = new LoopUpDAL();
            return objLoopUpDAL.GetCaseStage(Code, Name, ref Err);
        }
    }
}
