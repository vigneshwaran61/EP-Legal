using BusinessObject;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BusinessAnalysis
{
    public class ClassificationMasterBAL
    {
        public ClassificationMasterBAL()
        { }

        ClassificationMasterDAL objClassificationMasterDAL = null;
        public int Save(Classification_Master objClassificationMaster, out string ErrMsg, ref string Err)
        {
            int result = 0;

            try
            {
                objClassificationMasterDAL = new ClassificationMasterDAL();
                result = objClassificationMasterDAL.Save(objClassificationMaster, out ErrMsg, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ErrMsg = "";
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }
        public int Modified(Classification_Master objClassificationMaster, ref string Err)
        {
            int result = 0;
            try
            {
                objClassificationMasterDAL = new ClassificationMasterDAL();
                result = objClassificationMasterDAL.Modified(objClassificationMaster, ref Err);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }
        public DataTable GetClassificationDescription(Classification_Master objClassificationMaster, ref string Err)
        {
            try
            {
                 objClassificationMasterDAL = new ClassificationMasterDAL();
                DataTable dt = objClassificationMasterDAL.GetClassificationDescription(objClassificationMaster, ref Err);
                return dt;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable SearchClassificationMstDescription(Classification_Master objClassificationMaster, ref string Err)
        {
            try
            {
                objClassificationMasterDAL = new ClassificationMasterDAL();
                DataTable dt = objClassificationMasterDAL.SearchClassificationMstDescription(objClassificationMaster, ref Err);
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
