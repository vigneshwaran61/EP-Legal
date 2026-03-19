using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class SubAdvocateLinkBAL
    {
        SubAdvocateLinkDAL objSubAdvocateLinkDAL = null;

        public DataTable GetArbtratorDetils(string ArbtratorCode, ref string Err)
        {
            objSubAdvocateLinkDAL = new SubAdvocateLinkDAL();
            DataTable dt = objSubAdvocateLinkDAL.GetArbtratorDetils(ArbtratorCode, ref Err);
            return dt;
        }

        public DataSet GetSubAdvocates(ref string Err)
        {
            objSubAdvocateLinkDAL = new SubAdvocateLinkDAL();
            DataSet ds = objSubAdvocateLinkDAL.GetSubAdvocates(ref Err);
            return ds;
        }

        public DataSet Get_SubAdv_Lnk(string ArbtratorCode, ref string Err)
        {
            objSubAdvocateLinkDAL = new SubAdvocateLinkDAL();
            DataSet ds = objSubAdvocateLinkDAL.Get_SubAdv_Lnk(ArbtratorCode, ref Err);
            return ds;
        }

        public int InsertSubAdvLnk(SubAdvocateLinkBO objSubAdvocateLinkBO, ref string Err)
        {
            objSubAdvocateLinkDAL = new SubAdvocateLinkDAL();
            return objSubAdvocateLinkDAL.InsertSubAdvLnk(objSubAdvocateLinkBO, ref Err);
        }

        public int UpdateSubAdvLnk(SubAdvocateLinkBO objSubAdvocateLinkBO, ref string Err)
        {
            objSubAdvocateLinkDAL = new SubAdvocateLinkDAL();
            return objSubAdvocateLinkDAL.UpdateSubAdvLnk(objSubAdvocateLinkBO, ref Err);
        }
    }
}
