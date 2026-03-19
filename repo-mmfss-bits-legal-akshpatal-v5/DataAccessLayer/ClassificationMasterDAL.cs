using BusinessObject;
//using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DataAccessLayer
{
    public class ClassificationMasterDAL
    {
        string strConn;
        public ClassificationMasterDAL()
        {
            try
            {
                strConn = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public int Save(Classification_Master objClassificationMaster, out string ErrMsg, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[9];
                param[0] = new SqlParameter("@f_classifname", objClassificationMaster.ClassifName);
                param[1] = new SqlParameter("@CreatedBy", objClassificationMaster.CreatedBy);
                param[2] = new SqlParameter("@CreatedIP", objClassificationMaster.CreatedIP);
                param[3] = new SqlParameter("@Active", objClassificationMaster.Active);
                param[4] = new SqlParameter("@SessionID", objClassificationMaster.SessionID);
                param[5] = new SqlParameter("@CreatedByUName", objClassificationMaster.CreatedByUName);
                param[6] = new SqlParameter("@FormIDCode", objClassificationMaster.FormCode);
                param[7] = new SqlParameter("@EndDate", objClassificationMaster.EndDate);
                param[8] = new SqlParameter("@ERROR", SqlDbType.VarChar, 100);
                param[8].Direction = ParameterDirection.Output;
                
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Classification_mst_Insert_V4", param);
                ErrMsg = Convert.ToString(param[8].Value);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                ErrMsg = "";
                return result;
            }
        }
       
        public int Modified(Classification_Master objClassificationMaster, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[10];

                if (objClassificationMaster.ClassificationMstID == 0)
                {
                    param[0] = new SqlParameter("@f_PkClassifId", DBNull.Value);  
                }  
                else
                {
                    param[0] = new SqlParameter("@f_PkClassifId", objClassificationMaster.ClassificationMstID);
                }
              

                param[1] = new SqlParameter("@f_classifname", objClassificationMaster.ClassifName);
                param[2] = new SqlParameter("@UpdatedBy", objClassificationMaster.UpdatedBy);
                param[3] = new SqlParameter("@UpdatedIP", objClassificationMaster.UpdatedIp);
                param[4] = new SqlParameter("@Active", objClassificationMaster.Active);
                param[5] = new SqlParameter("@SessionID", objClassificationMaster.SessionID);
                param[6] = new SqlParameter("@FormIDCode", objClassificationMaster.FormCode);
                param[7] = new SqlParameter("@UpdatedByUName", objClassificationMaster.UpdatedByUName);
                param[8] = new SqlParameter("@EndDate", objClassificationMaster.EndDate);
                param[9] = new SqlParameter("@f_ClassificationMst_Seq", objClassificationMaster.SequenceNo);
                
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Classification_mst_update_V4", param);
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
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@Code", objClassificationMaster.ClassificationMst_Seq);
                DataSet result = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "ClassificationMstDescription_Select_V4", sqlparam);
                return result.Tables[0];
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
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objClassificationMaster.ClassifName))
                {
                    param[0] = new SqlParameter("@Name", objClassificationMaster.ClassifName);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objClassificationMaster.ClassificationMst_Seq))
                {
                    param[1] = new SqlParameter("@Code", objClassificationMaster.ClassificationMst_Seq);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "ClassificationMstDescription_Search_V4", param);
                return ds.Tables[0];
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
