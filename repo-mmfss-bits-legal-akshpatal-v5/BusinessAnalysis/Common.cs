using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
   public class Common
    {
        public string GetCODE(string strCode, ref string Err)
        {
            string[] strIDCode = null;
        try
          {
             strIDCode=strCode.Split('-');
            return strIDCode[1];
           }
       catch(Exception ee)
        {
            ExceptionLog.LogException(ee, ee.Source);
        }
        return "";
        }
        public int GetID(string strCode, ref string Err)
        {
            string[] strIDCode = null;
            try
            {
                strIDCode = strCode.Split('-');
                return Convert.ToInt32(strIDCode[0]);
            }
            catch (Exception ee)
            {
                Err = ee.Message.ToString();
                ExceptionLog.LogException(ee, ee.Source);
            }
            return 0;
        }
    
        public string GetSEQCode(string strCode, ref string Err)
        {
            string[] strIDCode = null;
            try
            {
                strIDCode = strCode.Split('-');
                return strIDCode[2];
            }
            catch (Exception ee)
            {
                ExceptionLog.LogException(ee, ee.Source);
            }
            return null;
        }

        public string GetCaseDescriptionSEQ(string strCode, ref string Err)
        {
            string[] strIDCode = null;
            try
            {
                strIDCode = strCode.Split('-');
                return strIDCode[1];
            }
            catch (Exception ee)
            {
                ExceptionLog.LogException(ee, ee.Source);
                Err = ee.Message.ToString();
            }
            return null;
        }


        public string GetAllegationSEQ(string strCode, ref string Err)
        {
            string[] strIDCode = null;
            try
            {
                strIDCode = strCode.Split('-');
                return strIDCode[1];
            }
            catch (Exception ee)
            {
                ExceptionLog.LogException(ee, ee.Source);
                Err = ee.Message.ToString();
            }
            return null;
        }
    }
}
