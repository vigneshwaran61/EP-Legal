using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BusinessObject;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class SubAdvocateMasterBAL
    {
        SubAdvocateMasterDAL objSubAdvocateMasterDAL = null;

        public DataTable GetGeography(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.GetGeography(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        public DataTable GetConstitution(ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.GetConstitution(ref Err);
            return dt;
        }

        public DataTable GetAdvocateType(ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.GetAdvocateType(ref Err);
            return dt;
        }

        //public DataTable GetFirmType(ref string Err)
        //{
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    DataTable dt = objSubAdvocateMasterDAL.GetFirmType(ref Err);
        //    return dt;
        //}

        public DataTable GetAdvocateDetails(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.GetAdvocateDetails(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        //public DataTable GetGLAdvocateDetails(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    DataTable dt = objSubAdvocateMasterDAL.GetGLAdvocateDetails(objSubAdvocateMasterBO, ref Err);
        //    return dt;
        //}

        //public DataTable GetJuriAdvocateLink(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    DataTable dt = objSubAdvocateMasterDAL.GetJuriAdvocateLink(objSubAdvocateMasterBO, ref Err);
        //    return dt;
        //}

        public DataTable SearchAdvocate(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.SearchAdvocate(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        //public DataTable GetGLCodeList(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    DataTable dt = objSubAdvocateMasterDAL.GetGLCodeList(objSubAdvocateMasterBO, ref Err);
        //    return dt;
        //}

        //public DataTable GetGLCodeList_UpdateAdvocate(string Name, string AD_Code, string LoginEntityId, ref string Err)
        //{
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    DataTable dt = objSubAdvocateMasterDAL.GetGLCodeList_UpdateAdvocate(Name, AD_Code, LoginEntityId, ref Err);
        //    return dt;
        //}

        public DataTable CheckAdvocateCodeExist(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.CheckAdvocateCodeExist(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        public DataTable GetGeoMapCodes(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.GetGeoMapCodes(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        public DataTable Insert(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            DataTable dt = objSubAdvocateMasterDAL.Insert(objSubAdvocateMasterBO, ref Err);
            return dt;
        }

        //public int InsertJuris(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    int result = 0;
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    result = objSubAdvocateMasterDAL.InsertJuris(objSubAdvocateMasterBO, ref Err);
        //    return result;
        //}

        public int Update(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            int result = 0;
            objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
            result = objSubAdvocateMasterDAL.Update(objSubAdvocateMasterBO, ref Err);
            return result;
        }

        //public int UpdateJuridiction(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    int result = 0;
        //    objSubAdvocateMasterDAL = new SubAdvocateMasterDAL();
        //    result = objSubAdvocateMasterDAL.UpdateJuridiction(objSubAdvocateMasterBO, ref Err);
        //    return result;
        //}
    }
}
