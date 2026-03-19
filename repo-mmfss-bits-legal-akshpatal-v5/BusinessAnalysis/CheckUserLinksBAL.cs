using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class CheckUserLinksBAL
    {
        CheckUserLinksDAL CULDAL = new CheckUserLinksDAL();

        public DataSet ComboBind_CallCategory()
        {
            
            try
            {
                return CULDAL.Bind_ApplicationList();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;
                //throw;
            }
            finally
            {
                //nothing to do
            }
        }



        public DataSet GetModuleName(string AppCode, string UserName)
        {
            try
            {
                
                DataSet ds = CULDAL.GetModuleName(AppCode, UserName);
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //Err = ex.Message.ToString();
                return null;
            }
        }


        public DataSet GetLinkDetails(string AppCode, string UserName)
        {
            try
            {

                DataSet ds = CULDAL.GetLinkDetails(AppCode, UserName);
                return ds;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                //Err = ex.Message.ToString();
                return null;
            }
        }

    }
}
