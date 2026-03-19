using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;
using BusinessObject;

namespace BusinessAnalysis
{
   public class NatureProceedingBal
    {
       public NatureProceedingBal()
       { }

       NatureProceedingDal objNatureProceedingDal = null;

       public int SaveNatureProceeding(NatureProceedings objNatureProceeding, ref string Err, ref string strSeq)
       {
           int Result = 0;
           try
           {
               objNatureProceedingDal = new NatureProceedingDal();
               Result = objNatureProceedingDal.SaveNatureProceeding(objNatureProceeding, ref Err,ref strSeq);
               return Result;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return Result;
           }
       }


       public int ModifiedNatureProceeding(NatureProceedings objNatureProceeding, ref string Err)
       {
           int Result = 0;
           try 
           {
               objNatureProceedingDal = new NatureProceedingDal();
               Result = objNatureProceedingDal.ModifiedNatureProceeding(objNatureProceeding, ref Err);
               return Result;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return Result;
           }
       }


       public DataTable IsExistNatureProceeding(NatureProceedings objNatureProceeding, ref string Err)
       {
           try
           {
               objNatureProceedingDal = new NatureProceedingDal();
               DataTable dt = objNatureProceedingDal.IsExistNatureProceeding(objNatureProceeding, ref Err);
               return dt;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }
       }
       public DataTable SearchNatureProceeding(NatureProceedings objNatureProceeding, ref string Err)
       {
           try
           {
               objNatureProceedingDal = new NatureProceedingDal();
               DataTable dt = objNatureProceedingDal.SearchNatureProceeding(objNatureProceeding, ref Err);
               return dt;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }
       }

     
       public DataTable GetNPBYCode(NatureProceedings objNatureProceeding, ref string Err)
       {
           try
           {
               objNatureProceedingDal = new NatureProceedingDal();
               DataTable dt = objNatureProceedingDal.GetNPBYCode(objNatureProceeding, ref Err);
               return dt;
           }
           catch (Exception ex)
           {
               Err = ex.Message.ToString();
               ExceptionLog.LogException(ex, ex.Source);
               return null;
           }
       }
       public DataTable CheckDependency(NatureProceedings objNatureProceeding, ref string Err)
       {
           try
           {
               objNatureProceedingDal = new NatureProceedingDal();
               DataTable dt = objNatureProceedingDal.CheckDependency(objNatureProceeding, ref Err);
               return dt;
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
