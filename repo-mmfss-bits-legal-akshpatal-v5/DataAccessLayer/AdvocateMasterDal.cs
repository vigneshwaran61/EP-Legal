using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using BusinessObject;
//using Microsoft.ApplicationBlocks.Data;


namespace DataAccessLayer
{
    public class AdvocateMasterDal
    {
        string strConn;
        public AdvocateMasterDal()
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



        public DataTable GetGeography(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ValSel", objAdvocateMaster.Var);
                param[1] = new SqlParameter("@ValState", objAdvocateMaster.StateCode);
                param[2] = new SqlParameter("@ValDistrict", objAdvocateMaster.DistrictCode);
                param[3] = new SqlParameter("@ValTaluk", objAdvocateMaster.TalukaCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_GetGeographyIn_V4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable GetConstitution(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetConsitutionMstFT");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetAdvocateType(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetAdvocateType");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetFirmType(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_GetFirmType_LA");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetAdvocateDetails(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Code", objAdvocateMaster.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Advocate_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetGLAdvocateDetails(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@GLCODE", objAdvocateMaster.GLCode);
                param[1] = new SqlParameter("@SubGLCODE", objAdvocateMaster.SubGLCode);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_Get_GLCODE_Details", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetJuriAdvocateLink(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Code", objAdvocateMaster.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_Get_Sys_AdvJuriLink", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetGLCodeList(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", objAdvocateMaster.Name);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "SP_GetGLCodeList", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetGLCodeList_UpdateAdvocate(string Name, string AD_Code, string LoginEntityId, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Name", Name);
                param[1] = new SqlParameter("@AD_SequenceNo", AD_Code);
                param[2] = new SqlParameter("@UserName", LoginEntityId);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "SP_GetGLCodeListForAdvocateUpdateInfo", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable SearchAdvocate(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objAdvocateMaster.Name))
                {
                    param[0] = new SqlParameter("@Name", objAdvocateMaster.Name);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objAdvocateMaster.Code))
                {
                    param[1] = new SqlParameter("@Code", objAdvocateMaster.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "AdvocateMaster_Search", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckAdvocateCodeExist(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@AdvocateCode", objAdvocateMaster.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckAdvocateCodeExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable GetGeoMapCodes(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@state_mmfl_code", objAdvocateMaster.StatemmflCode);
                param[1] = new SqlParameter("@state_geo_code", objAdvocateMaster.StateGeoCode);
                param[2] = new SqlParameter("@district_geo_code", objAdvocateMaster.DistrictGeoCode);
                param[3] = new SqlParameter("@taluka_geo_code", objAdvocateMaster.TalukaGeoCode);
                param[4] = new SqlParameter("@village_geo_code", objAdvocateMaster.VillageGeoCode);
                param[5] = new SqlParameter("@sell1", objAdvocateMaster.Sell1);
                param[6] = new SqlParameter("@sell2", objAdvocateMaster.Sell2);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetGeoMapCodes", param);

                if (ds.Tables.Count >= 1)
                {
                    return ds.Tables[0];
                }
                return null;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        public DataTable Insert(AdvocateMasters objAdvocateMaster, out string ErrMsg, ref string Err)
        {
            try
            {
                //chnages done by nilesh pawar in Proc and code//12-9-2014

                SqlParameter[] param = new SqlParameter[55];
                param[0] = new SqlParameter("@AD_FName", objAdvocateMaster.AdvocateFirstName);
                if (string.IsNullOrEmpty(objAdvocateMaster.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objAdvocateMaster.Constitution);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objAdvocateMaster.LandMark);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objAdvocateMaster.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objAdvocateMaster.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objAdvocateMaster.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objAdvocateMaster.Premises);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objAdvocateMaster.RoadName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaGeoID))
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", objAdvocateMaster.TalukaGeoID);
                }

                if (string.IsNullOrEmpty(objAdvocateMaster.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objAdvocateMaster.MobileNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objAdvocateMaster.PinCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objAdvocateMaster.ResidencePhone);
                }
                if (objAdvocateMaster.StateGeoID == "0" || objAdvocateMaster.StateGeoID == null)
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objAdvocateMaster.StateGeoID);
                }
                if (objAdvocateMaster.DistrictGeoID == "0" || objAdvocateMaster.DistrictGeoID == null)
                {
                    param[13] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@District_Geo_ID", objAdvocateMaster.DistrictGeoID);
                }
                if (objAdvocateMaster.VillageGeoID == "0" || objAdvocateMaster.VillageGeoID == null)
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objAdvocateMaster.VillageGeoID);
                }
                // param[15] = new SqlParameter("@Start_Date", objAdvocateMaster.StartDate);
                // param[16] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[15] = new SqlParameter("@CreatedBy", objAdvocateMaster.CreatedBy);
                param[16] = new SqlParameter("@CreatedIP", objAdvocateMaster.CreatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objAdvocateMaster.Active);
                param[19] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                //param[22] = new SqlParameter("@FormID", objAdvocateMaster.FormID);
                param[20] = new SqlParameter("@CreatedByUName", objAdvocateMaster.CreatedByUname);
                param[21] = new SqlParameter("@FromIDCode", objAdvocateMaster.FormCode);
                if (objAdvocateMaster.StateDescription == "" || objAdvocateMaster.StateDescription == null)
                {
                    param[22] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@State_Desc", objAdvocateMaster.StateDescription);
                }
                if (objAdvocateMaster.DistrictDescription == "" || objAdvocateMaster.DistrictDescription == null)
                {
                    param[23] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@District_Desc", objAdvocateMaster.DistrictDescription);
                }
                if (objAdvocateMaster.TalukaDescription == "" || objAdvocateMaster.TalukaDescription == null)
                {
                    param[24] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Taluka_Desc", objAdvocateMaster.TalukaDescription);
                }
                if (objAdvocateMaster.VillageDescription == "" || objAdvocateMaster.VillageDescription == null)
                {
                    param[25] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[25] = new SqlParameter("@Village_Desc", objAdvocateMaster.VillageDescription);
                }
                if (objAdvocateMaster.ConstitutionCode == "0" || objAdvocateMaster.ConstitutionCode == null)
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", DBNull.Value);
                }
                else
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", objAdvocateMaster.ConstitutionCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objAdvocateMaster.PanNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objAdvocateMaster.CstNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objAdvocateMaster.StNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objAdvocateMaster.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objAdvocateMaster.SateMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objAdvocateMaster.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objAdvocateMaster.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objAdvocateMaster.VillageMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.GLCode))
                {
                    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                }
                else
                {
                    param[35] = new SqlParameter("@GLCode", objAdvocateMaster.GLCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SubGLCode))
                {
                    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                }
                else
                {
                    param[36] = new SqlParameter("@SubGLCode", objAdvocateMaster.SubGLCode);
                }
                param[37] = new SqlParameter("@Abr", objAdvocateMaster.Abr);
                param[38] = new SqlParameter("@Seq", objAdvocateMaster.Seq);
                param[39] = new SqlParameter("@SequenceNo", objAdvocateMaster.SequenceNo);
                param[40] = new SqlParameter("@CreatedID", objAdvocateMaster.CreatedID);
                param[41] = new SqlParameter("@CreatedType", objAdvocateMaster.CreatedType);
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateType))
                {
                    param[42] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[42] = new SqlParameter("@Advocate_Type", objAdvocateMaster.AdvocateType);
                }
                param[43] = new SqlParameter("@EndDate", objAdvocateMaster.EndDate);
                if (string.IsNullOrEmpty(objAdvocateMaster.FirmSeq))
                {
                    param[44] = new SqlParameter("@Firm_Type", DBNull.Value);
                }
                else
                {
                    param[44] = new SqlParameter("@Firm_Type", objAdvocateMaster.FirmSeq);
                }

                param[45] = new SqlParameter("@BarCounsilNo", objAdvocateMaster.BarCounsilNo);
                if (!string.IsNullOrEmpty(objAdvocateMaster.FilePath))
                {
                    param[46] = new SqlParameter("@FileFullPath", objAdvocateMaster.FilePath);
                    param[47] = new SqlParameter("@FileName", objAdvocateMaster.FileName);
                    param[48] = new SqlParameter("@FileExtnsion", objAdvocateMaster.FileExtension);
                }
                else
                {
                    param[46] = new SqlParameter("@FileFullPath", DBNull.Value);
                    param[47] = new SqlParameter("@FileName", DBNull.Value);
                    param[48] = new SqlParameter("@FileExtnsion", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objAdvocateMaster.PassPortNo))
                {
                    param[49] = new SqlParameter("@in_f_PassportNo", objAdvocateMaster.PassPortNo);
                }
                else
                {
                    param[49] = new SqlParameter("@in_f_PassportNo", DBNull.Value);
                }


                //param[50] = new SqlParameter("@f_IsEMPRel", objAdvocateMaster.IsEMPRel);
                //-----------------------------------------------------//
                param[50] = new SqlParameter("@f_RegStateCd", objAdvocateMaster.RegState);
                param[51] = new SqlParameter("@f_AadharNo", objAdvocateMaster.AadharNo);
                //-----------------------------------------------------//
                param[52] = new SqlParameter("@Errormsg", SqlDbType.VarChar, 4000);
                param[52].Direction = ParameterDirection.Output;

                if (string.IsNullOrEmpty(objAdvocateMaster.EmailId))
                {
                    param[53] = new SqlParameter("@EmailId", DBNull.Value);
                }
                else
                {
                    param[53] = new SqlParameter("@EmailId", objAdvocateMaster.EmailId);
                }

                param[54] = new SqlParameter("@Vendor_Code", objAdvocateMaster.Vendor_Code);
                //-----------------------------------------------------//
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Advocate_mst_Insert_V4", param);
                //-----------------------------------------------------//
                ErrMsg = Convert.ToString(param[52].Value);
                //-----------------------------------------------------//
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                ErrMsg = "";
                return null;
            }
        }

        public DataTable InsertTemp(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            try
            {
                //chnages done by nilesh pawar in Proc and code//12-9-2014

                SqlParameter[] param = new SqlParameter[53];
                param[0] = new SqlParameter("@AD_FName", objAdvocateMaster.AdvocateFirstName);
                if (string.IsNullOrEmpty(objAdvocateMaster.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objAdvocateMaster.Constitution);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objAdvocateMaster.LandMark);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objAdvocateMaster.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objAdvocateMaster.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objAdvocateMaster.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objAdvocateMaster.Premises);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objAdvocateMaster.RoadName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaGeoID))
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", objAdvocateMaster.TalukaGeoID);
                }

                if (string.IsNullOrEmpty(objAdvocateMaster.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objAdvocateMaster.MobileNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objAdvocateMaster.PinCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objAdvocateMaster.ResidencePhone);
                }
                if (objAdvocateMaster.StateGeoID == "0" || objAdvocateMaster.StateGeoID == null)
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objAdvocateMaster.StateGeoID);
                }
                if (objAdvocateMaster.DistrictGeoID == "0" || objAdvocateMaster.DistrictGeoID == null)
                {
                    param[13] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@District_Geo_ID", objAdvocateMaster.DistrictGeoID);
                }
                if (objAdvocateMaster.VillageGeoID == "0" || objAdvocateMaster.VillageGeoID == null)
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objAdvocateMaster.VillageGeoID);
                }
                // param[15] = new SqlParameter("@Start_Date", objAdvocateMaster.StartDate);
                // param[16] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[15] = new SqlParameter("@CreatedBy", objAdvocateMaster.CreatedBy);
                param[16] = new SqlParameter("@CreatedIP", objAdvocateMaster.CreatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objAdvocateMaster.Active);
                param[19] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                //param[22] = new SqlParameter("@FormID", objAdvocateMaster.FormID);
                param[20] = new SqlParameter("@CreatedByUName", objAdvocateMaster.CreatedByUname);
                param[21] = new SqlParameter("@FromIDCode", objAdvocateMaster.FormCode);
                if (objAdvocateMaster.StateDescription == "" || objAdvocateMaster.StateDescription == null)
                {
                    param[22] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@State_Desc", objAdvocateMaster.StateDescription);
                }
                if (objAdvocateMaster.DistrictDescription == "" || objAdvocateMaster.DistrictDescription == null)
                {
                    param[23] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@District_Desc", objAdvocateMaster.DistrictDescription);
                }
                if (objAdvocateMaster.TalukaDescription == "" || objAdvocateMaster.TalukaDescription == null)
                {
                    param[24] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Taluka_Desc", objAdvocateMaster.TalukaDescription);
                }
                if (objAdvocateMaster.VillageDescription == "" || objAdvocateMaster.VillageDescription == null)
                {
                    param[25] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[25] = new SqlParameter("@Village_Desc", objAdvocateMaster.VillageDescription);
                }
                if (objAdvocateMaster.ConstitutionCode == "0" || objAdvocateMaster.ConstitutionCode == null)
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", DBNull.Value);
                }
                else
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", objAdvocateMaster.ConstitutionCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objAdvocateMaster.PanNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objAdvocateMaster.CstNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objAdvocateMaster.StNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objAdvocateMaster.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objAdvocateMaster.SateMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objAdvocateMaster.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objAdvocateMaster.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objAdvocateMaster.VillageMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.GLCode))
                {
                    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                }
                else
                {
                    param[35] = new SqlParameter("@GLCode", objAdvocateMaster.GLCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SubGLCode))
                {
                    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                }
                else
                {
                    param[36] = new SqlParameter("@SubGLCode", objAdvocateMaster.SubGLCode);
                }
                param[37] = new SqlParameter("@Abr", objAdvocateMaster.Abr);
                param[38] = new SqlParameter("@Seq", objAdvocateMaster.Seq);
                param[39] = new SqlParameter("@SequenceNo", objAdvocateMaster.SequenceNo);
                param[40] = new SqlParameter("@CreatedID", objAdvocateMaster.CreatedID);
                param[41] = new SqlParameter("@CreatedType", objAdvocateMaster.CreatedType);
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateType))
                {
                    param[42] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[42] = new SqlParameter("@Advocate_Type", objAdvocateMaster.AdvocateType);
                }
                param[43] = new SqlParameter("@EndDate", objAdvocateMaster.EndDate);
                if (string.IsNullOrEmpty(objAdvocateMaster.FirmSeq))
                {
                    param[44] = new SqlParameter("@Firm_Type", DBNull.Value);
                }
                else
                {
                    param[44] = new SqlParameter("@Firm_Type", objAdvocateMaster.FirmSeq);
                }

                param[45] = new SqlParameter("@BarCounsilNo", objAdvocateMaster.BarCounsilNo);
                if (!string.IsNullOrEmpty(objAdvocateMaster.FilePath))
                {
                    param[46] = new SqlParameter("@FileFullPath", objAdvocateMaster.FilePath);
                    param[47] = new SqlParameter("@FileName", objAdvocateMaster.FileName);
                    param[48] = new SqlParameter("@FileExtnsion", objAdvocateMaster.FileExtension);
                }
                else
                {
                    param[46] = new SqlParameter("@FileFullPath", DBNull.Value);
                    param[47] = new SqlParameter("@FileName", DBNull.Value);
                    param[48] = new SqlParameter("@FileExtnsion", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objAdvocateMaster.PassPortNo))
                {
                    param[49] = new SqlParameter("@in_f_PassportNo", objAdvocateMaster.PassPortNo);
                }
                else
                {
                    param[49] = new SqlParameter("@in_f_PassportNo", DBNull.Value);
                }


                param[50] = new SqlParameter("@f_IsEMPRel", objAdvocateMaster.IsEMPRel);

                param[51] = new SqlParameter("@f_RegStateCd", objAdvocateMaster.RegState);
                param[52] = new SqlParameter("@f_AadharNo", objAdvocateMaster.AadharNo);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Advocate_Mst_Insert_Temp", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int InsertJuris(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[12];
                param[0] = new SqlParameter("@JurisdictionID", objAdvocateMaster.JurisdictionID);
                param[1] = new SqlParameter("@AD_ID", objAdvocateMaster.AdvocateID);
                param[2] = new SqlParameter("@AD_Code", DBNull.Value);
                param[3] = new SqlParameter("@CreatedBy", objAdvocateMaster.CreatedBy);
                param[4] = new SqlParameter("@CreatedIP", objAdvocateMaster.CreatedIP);
                param[5] = new SqlParameter("@Active", objAdvocateMaster.Active);
                param[6] = new SqlParameter("@JurisdictionDesc", objAdvocateMaster.JurisdictionDesc);
                param[7] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                param[8] = new SqlParameter("@AD_SequenceNo", objAdvocateMaster.SequenceNo);
                param[9] = new SqlParameter("@CreatedByUname", objAdvocateMaster.CreatedByUname);
                param[10] = new SqlParameter("@CreatedID", objAdvocateMaster.CreatedID);
                param[11] = new SqlParameter("@CreatedType", objAdvocateMaster.CreatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Insert_Sys_AdvJuriLink", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }


        }

        public int Update(AdvocateMasters objAdvocateMaster,out string outMsg, ref string Err)
        {
            int result = 0;
            try
            {
                //chnages done by nilesh pawar in Proc and code //12-9-2014

                SqlParameter[] param = new SqlParameter[53];
                // param[0] = new SqlParameter("@AD_ID", objAdvocateMaster.AD_ID);
                param[0] = new SqlParameter("@AD_FName", objAdvocateMaster.AdvocateFirstName);
                if (string.IsNullOrEmpty(objAdvocateMaster.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objAdvocateMaster.Constitution);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objAdvocateMaster.LandMark);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objAdvocateMaster.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objAdvocateMaster.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objAdvocateMaster.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objAdvocateMaster.Premises);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objAdvocateMaster.RoadName);
                }

                //sqlparam[9] = new SqlParameter("@AD_Title", ABO.AD_Title);
                //sqlparam[10] = new SqlParameter("@City_ID", ABO.City_ID);
                //   sqlparam[11] = new SqlParameter("@Country_ID", ABO.Country_ID);
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictGeoID))
                {
                    param[8] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@District_Geo_ID", objAdvocateMaster.DistrictGeoID);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objAdvocateMaster.MobileNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objAdvocateMaster.PinCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objAdvocateMaster.ResidencePhone);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StateGeoID))
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objAdvocateMaster.StateGeoID);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaGeoID))
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", objAdvocateMaster.TalukaGeoID);
                }

                //  sqlparam[18] = new SqlParameter("@Town_ID", ABO.Town_ID);
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageGeoID))
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objAdvocateMaster.VillageGeoID);
                }

                // param[15] = new SqlParameter("@Start_Date", objAdvocateMaster.StartDate);
                //   param[16] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[15] = new SqlParameter("@UpdatedBy", objAdvocateMaster.UpdateBy);
                param[16] = new SqlParameter("@UpdatedIP", objAdvocateMaster.UpdatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objAdvocateMaster.Active);
                param[19] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                //param[23] = new SqlParameter("@FormID", objAdvocateMaster.FormID);
                param[20] = new SqlParameter("@UpdatedByUName", objAdvocateMaster.UpdatedByUname);
                if (string.IsNullOrEmpty(objAdvocateMaster.StateDescription))
                {
                    param[21] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[21] = new SqlParameter("@State_Desc", objAdvocateMaster.StateDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictDescription))
                {
                    param[22] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@District_Desc", objAdvocateMaster.DistrictDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaDescription))
                {
                    param[23] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@Taluka_Desc", objAdvocateMaster.TalukaDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageDescription))
                {
                    param[24] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Village_Desc", objAdvocateMaster.VillageDescription);
                }

                param[25] = new SqlParameter("@FormIDCode", objAdvocateMaster.FormCode);
                param[26] = new SqlParameter("@AD_ConstitutionCd", objAdvocateMaster.ConstitutionCode);
                if (string.IsNullOrEmpty(objAdvocateMaster.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objAdvocateMaster.PanNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objAdvocateMaster.CstNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objAdvocateMaster.StNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objAdvocateMaster.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objAdvocateMaster.SateMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objAdvocateMaster.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objAdvocateMaster.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objAdvocateMaster.VillageMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.GLCode))
                {
                    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                }
                else
                {
                    param[35] = new SqlParameter("@GLCode", objAdvocateMaster.GLCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SubGLCode))
                {
                    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                }
                else
                {
                    param[36] = new SqlParameter("@SubGLCode", objAdvocateMaster.SubGLCode);
                }

                param[37] = new SqlParameter("@Advocate_Seq", objAdvocateMaster.SequenceNo);
                param[38] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[39] = new SqlParameter("@UpdatedID", objAdvocateMaster.UpdatedID);
                param[40] = new SqlParameter("@UpdatedType", objAdvocateMaster.UpdatedType);

                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateType))
                {
                    param[41] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[41] = new SqlParameter("@Advocate_Type", objAdvocateMaster.AdvocateType);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.FirmSeq))
                {
                    param[42] = new SqlParameter("@Firm_Type", DBNull.Value);
                }
                else
                {
                    param[42] = new SqlParameter("@Firm_Type", objAdvocateMaster.FirmSeq);
                }

                param[43] = new SqlParameter("@BarCounsilNo", objAdvocateMaster.BarCounsilNo);
                if (!string.IsNullOrEmpty(objAdvocateMaster.FilePath))
                {
                    param[44] = new SqlParameter("@FileFullPath", objAdvocateMaster.FilePath);
                    param[45] = new SqlParameter("@FileName", objAdvocateMaster.FileName);
                    param[46] = new SqlParameter("@FileExtnsion", objAdvocateMaster.FileExtension);
                }
                else
                {
                    param[44] = new SqlParameter("@FileFullPath", DBNull.Value);
                    param[45] = new SqlParameter("@FileName", DBNull.Value);
                    param[46] = new SqlParameter("@FileExtnsion", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objAdvocateMaster.PassPortNo))
                {
                    param[47] = new SqlParameter("@in_f_PassportNo", objAdvocateMaster.PassPortNo);
                }
                else
                {
                    param[47] = new SqlParameter("@in_f_PassportNo", DBNull.Value);
                }

                //param[48] = new SqlParameter("@f_IsEMPRel", objAdvocateMaster.IsEMPRel);
                param[48] = new SqlParameter("@RegState", objAdvocateMaster.RegState);
                param[49] = new SqlParameter("@AadharNo", objAdvocateMaster.AadharNo);
                param[50] = new SqlParameter("@Errormsg", SqlDbType.VarChar, 4000);
                param[50].Direction = ParameterDirection.Output;
                if (string.IsNullOrEmpty(objAdvocateMaster.EmailId))
                {
                    param[51] = new SqlParameter("@EmailId", DBNull.Value);
                }
                else
                {
                    param[51] = new SqlParameter("@EmailId", objAdvocateMaster.EmailId);
                }
                param[52] = new SqlParameter("@Vendor_Code", objAdvocateMaster.Vendor_Code);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Advocate_mst_Update_V4", param);
                outMsg = Convert.ToString(param[50].Value);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                outMsg = "";
                return result;
            }
        }

        public int UpdateTemp(AdvocateMasters objAdvocateMaster, ref string Err)
        {
            int result = 0;
            try
            {
                //chnages done by nilesh pawar in Proc and code //12-9-2014

                SqlParameter[] param = new SqlParameter[49];
                // param[0] = new SqlParameter("@AD_ID", objAdvocateMaster.AD_ID);
                param[0] = new SqlParameter("@AD_FName", objAdvocateMaster.AdvocateFirstName);
                if (string.IsNullOrEmpty(objAdvocateMaster.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objAdvocateMaster.Constitution);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objAdvocateMaster.LandMark);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objAdvocateMaster.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objAdvocateMaster.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objAdvocateMaster.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objAdvocateMaster.Premises);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objAdvocateMaster.RoadName);
                }

                //sqlparam[9] = new SqlParameter("@AD_Title", ABO.AD_Title);
                //sqlparam[10] = new SqlParameter("@City_ID", ABO.City_ID);
                //   sqlparam[11] = new SqlParameter("@Country_ID", ABO.Country_ID);
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictGeoID))
                {
                    param[8] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@District_Geo_ID", objAdvocateMaster.DistrictGeoID);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objAdvocateMaster.MobileNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objAdvocateMaster.PinCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objAdvocateMaster.ResidencePhone);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StateGeoID))
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objAdvocateMaster.StateGeoID);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaGeoID))
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", objAdvocateMaster.TalukaGeoID);
                }

                //  sqlparam[18] = new SqlParameter("@Town_ID", ABO.Town_ID);
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageGeoID))
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objAdvocateMaster.VillageGeoID);
                }

                // param[15] = new SqlParameter("@Start_Date", objAdvocateMaster.StartDate);
                //   param[16] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[15] = new SqlParameter("@UpdatedBy", objAdvocateMaster.UpdateBy);
                param[16] = new SqlParameter("@UpdatedIP", objAdvocateMaster.UpdatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objAdvocateMaster.Active);
                param[19] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                //param[23] = new SqlParameter("@FormID", objAdvocateMaster.FormID);
                param[20] = new SqlParameter("@UpdatedByUName", objAdvocateMaster.UpdatedByUname);
                if (string.IsNullOrEmpty(objAdvocateMaster.StateDescription))
                {
                    param[21] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[21] = new SqlParameter("@State_Desc", objAdvocateMaster.StateDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictDescription))
                {
                    param[22] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@District_Desc", objAdvocateMaster.DistrictDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaDescription))
                {
                    param[23] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@Taluka_Desc", objAdvocateMaster.TalukaDescription);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageDescription))
                {
                    param[24] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Village_Desc", objAdvocateMaster.VillageDescription);
                }

                param[25] = new SqlParameter("@FormIDCode", objAdvocateMaster.FormCode);
                param[26] = new SqlParameter("@AD_ConstitutionCd", objAdvocateMaster.ConstitutionCode);
                if (string.IsNullOrEmpty(objAdvocateMaster.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objAdvocateMaster.PanNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objAdvocateMaster.CstNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objAdvocateMaster.StNo);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objAdvocateMaster.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objAdvocateMaster.SateMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objAdvocateMaster.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objAdvocateMaster.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objAdvocateMaster.VillageMapCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.GLCode))
                {
                    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                }
                else
                {
                    param[35] = new SqlParameter("@GLCode", objAdvocateMaster.GLCode);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.SubGLCode))
                {
                    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                }
                else
                {
                    param[36] = new SqlParameter("@SubGLCode", objAdvocateMaster.SubGLCode);
                }

                param[37] = new SqlParameter("@Advocate_Seq", objAdvocateMaster.SequenceNo);
                param[38] = new SqlParameter("@End_Date", objAdvocateMaster.EndDate);
                param[39] = new SqlParameter("@UpdatedID", objAdvocateMaster.UpdatedID);
                param[40] = new SqlParameter("@UpdatedType", objAdvocateMaster.UpdatedType);

                if (string.IsNullOrEmpty(objAdvocateMaster.AdvocateType))
                {
                    param[41] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[41] = new SqlParameter("@Advocate_Type", objAdvocateMaster.AdvocateType);
                }
                if (string.IsNullOrEmpty(objAdvocateMaster.FirmSeq))
                {
                    param[42] = new SqlParameter("@Firm_Type", DBNull.Value);
                }
                else
                {
                    param[42] = new SqlParameter("@Firm_Type", objAdvocateMaster.FirmSeq);
                }

                param[43] = new SqlParameter("@BarCounsilNo", objAdvocateMaster.BarCounsilNo);
                if (!string.IsNullOrEmpty(objAdvocateMaster.FilePath))
                {
                    param[44] = new SqlParameter("@FileFullPath", objAdvocateMaster.FilePath);
                    param[45] = new SqlParameter("@FileName", objAdvocateMaster.FileName);
                    param[46] = new SqlParameter("@FileExtnsion", objAdvocateMaster.FileExtension);
                }
                else
                {
                    param[44] = new SqlParameter("@FileFullPath", DBNull.Value);
                    param[45] = new SqlParameter("@FileName", DBNull.Value);
                    param[46] = new SqlParameter("@FileExtnsion", DBNull.Value);
                }

                if (!string.IsNullOrEmpty(objAdvocateMaster.PassPortNo))
                {
                    param[47] = new SqlParameter("@in_f_PassportNo", objAdvocateMaster.PassPortNo);
                }
                else
                {
                    param[47] = new SqlParameter("@in_f_PassportNo", DBNull.Value);
                }

                param[48] = new SqlParameter("@f_IsEMPRel", objAdvocateMaster.IsEMPRel);

                //param[49] = new SqlParameter("@RegState", objAdvocateMaster.RegState);
                //param[50] = new SqlParameter("@AadharNo", objAdvocateMaster.AadharNo);

                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Advocate_Mst_Update_Temp", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        public int UpdateJuridiction(AdvocateMasters objAdvocateMaster, ref string Err)
        {

            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[10];
                param[0] = new SqlParameter("@JurisdictionID", objAdvocateMaster.JurisdictionID);
                param[1] = new SqlParameter("@Code", DBNull.Value);
                param[2] = new SqlParameter("@UpdatedBy", objAdvocateMaster.UpdateBy);
                param[3] = new SqlParameter("@UpdatedIP", objAdvocateMaster.UpdatedIP);
                param[4] = new SqlParameter("@Active", objAdvocateMaster.Active);
                // param[5] = new SqlParameter("@FormID", objAdvocateMaster.FormID);
                param[5] = new SqlParameter("@SessionID", objAdvocateMaster.SessionID);
                param[6] = new SqlParameter("@Sequence", objAdvocateMaster.SequenceNo);
                param[7] = new SqlParameter("@UpdatedByUname", objAdvocateMaster.UpdatedByUname);
                param[8] = new SqlParameter("@UpdatedID", objAdvocateMaster.UpdatedID);
                param[9] = new SqlParameter("@UpdatedType", objAdvocateMaster.UpdatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Update_Sys_AdvJuriLink", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }


        }


        //NIlesh Pawar :10062017
        public DataTable GetVendorDetails(AdvocateMasters objAdvocateMaster,string SearchText,ref int TotalRecord,int pageSize_,int StartPageIndex, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@UserName", objAdvocateMaster.CreatedID);

                param[1] = new SqlParameter("@PageStartIndex", StartPageIndex);
                param[2] = new SqlParameter("@PageSize", pageSize_);


                param[3] = new SqlParameter();
                param[3].ParameterName = "@RecordCount";
                param[3].Direction = ParameterDirection.Output;
                param[3].Size = 500;

                param[4] = new SqlParameter("@SearchText", SearchText);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_LGL_GET_VendorDetail_v4", param);
                TotalRecord = Convert.ToInt32(string.IsNullOrEmpty(param[4].Value.ToString()) ? "0" : param[3].Value.ToString());
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }



        //NIlesh Pawar :10062017
        public bool UpdateAdvocateACountInfo(AdvocateMasters objAdvocateMaster,ref string Msg)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@AdvCode", objAdvocateMaster.AdvocateCode);
                param[1] = new SqlParameter("@GLCode", objAdvocateMaster.GLCode);
                param[2] = new SqlParameter("@SubGLCode", objAdvocateMaster.SubGLCode);
                param[3] = new SqlParameter("@Vendor_Code", objAdvocateMaster.Code);
                param[4] = new SqlParameter("@UpdatedBy", objAdvocateMaster.CreatedID);
                param[5] = new SqlParameter("@UpdatedIP", objAdvocateMaster.CreatedIP);



                param[6] = new SqlParameter();
                param[6].ParameterName = "@Result";
                param[6].Direction = ParameterDirection.Output;
                param[6].Size = 500;


                SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "usp_LGL_UpdateAdvocate_Vendor", param);
                int result = Convert.ToInt32(string.IsNullOrEmpty(param[6].Value.ToString()) ? "0" : param[6].Value.ToString());
                return result > 0 ? true : false;

            }
            catch (Exception ex)
            {
                Msg = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

        }


        //public DataTable Chk_Duplication(string PanNo, string RegState, string BarCounsilNo, string AadharNo, ref string Err)
        //{
        //    DataTable dt = new DataTable();
        //    SqlConnection conn = new SqlConnection(strConn);
        //    SqlCommand cmd = new SqlCommand();
        //    try
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "USP_Advocate_Chk_Duplication";
        //        cmd.CommandTimeout = 0;
        //        cmd.Connection = conn;
        //        cmd.Parameters.AddWithValue("@PanNo", PanNo);
        //        cmd.Parameters.AddWithValue("@RegStateCd", RegState);
        //        cmd.Parameters.AddWithValue("", BarCounsilNo);
        //        cmd.Parameters.AddWithValue("", AadharNo);
        //        cmd.Connection.Open();
        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        da.Fill(dt);

        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //    }
        //    finally
        //    {
        //        cmd.Connection.Close();
        //        cmd.Connection.Dispose();
        //        cmd.Dispose();
        //    }
        //    return dt;
        //}

    }
}
