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
    public class SubAdvocateMasterDAL
    {
        string strConn;

        public SubAdvocateMasterDAL()
        {
            try
            {
                strConn= ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        public DataTable GetGeography(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ValSel", objSubAdvocateMasterBO.Var);
                param[1] = new SqlParameter("@ValState", objSubAdvocateMasterBO.StateCode);
                param[2] = new SqlParameter("@ValDistrict", objSubAdvocateMasterBO.DistrictCode);
                param[3] = new SqlParameter("@ValTaluk", objSubAdvocateMasterBO.TalukaCode);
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

        //public DataTable GetFirmType(ref string Err)
        //{
        //    try
        //    {
        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_GetFirmType_LA");
        //        return ds.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        return null;
        //    }
        //}

        public DataTable GetAdvocateDetails(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Code", objSubAdvocateMasterBO.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_SubAdvocate_Mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        //public DataTable GetJuriAdvocateLink(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@Code", objSubAdvocateMasterBO.Code);
        //        DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_Get_Sys_AdvJuriLink_LA", param);
        //        return ds.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        return null;
        //    }
        //}

        public DataTable SearchAdvocate(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objSubAdvocateMasterBO.Name))
                {
                    param[0] = new SqlParameter("@Name", objSubAdvocateMasterBO.Name);
                }
                else
                {
                    param[0] = new SqlParameter("@Name", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objSubAdvocateMasterBO.Code))
                {
                    param[1] = new SqlParameter("@Code", objSubAdvocateMasterBO.Code);
                }
                else
                {
                    param[1] = new SqlParameter("@Code", DBNull.Value);
                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_SubAdvocateMaster_Search_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable CheckAdvocateCodeExist(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SubAdvocateCode", objSubAdvocateMasterBO.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_CheckSubAdvocateCodeExist_LA", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataTable GetGeoMapCodes(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@state_mmfl_code", objSubAdvocateMasterBO.StatemmflCode);
                param[1] = new SqlParameter("@state_geo_code", objSubAdvocateMasterBO.StateGeoCode);
                param[2] = new SqlParameter("@district_geo_code", objSubAdvocateMasterBO.DistrictGeoCode);
                param[3] = new SqlParameter("@taluka_geo_code", objSubAdvocateMasterBO.TalukaGeoCode);
                param[4] = new SqlParameter("@village_geo_code", objSubAdvocateMasterBO.VillageGeoCode);
                param[5] = new SqlParameter("@sell1", objSubAdvocateMasterBO.Sell1);
                param[6] = new SqlParameter("@sell2", objSubAdvocateMasterBO.Sell2);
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

        public DataTable Insert(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[42];
                param[0] = new SqlParameter("@AD_FName", objSubAdvocateMasterBO.AdvocateFirstName);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objSubAdvocateMasterBO.Constitution);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objSubAdvocateMasterBO.LandMark);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objSubAdvocateMasterBO.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objSubAdvocateMasterBO.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objSubAdvocateMasterBO.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objSubAdvocateMasterBO.Premises);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objSubAdvocateMasterBO.RoadName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.TalukaGeoID))
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@Taluka_Geo_ID", objSubAdvocateMasterBO.TalukaGeoID);
                }

                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objSubAdvocateMasterBO.MobileNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objSubAdvocateMasterBO.PinCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objSubAdvocateMasterBO.ResidencePhone);
                }
                if (objSubAdvocateMasterBO.StateGeoID == "0" || objSubAdvocateMasterBO.StateGeoID == null)
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objSubAdvocateMasterBO.StateGeoID);
                }
                if (objSubAdvocateMasterBO.DistrictGeoID == "0" || objSubAdvocateMasterBO.DistrictGeoID == null)
                {
                    param[13] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@District_Geo_ID", objSubAdvocateMasterBO.DistrictGeoID);
                }
                if (objSubAdvocateMasterBO.VillageGeoID == "0" || objSubAdvocateMasterBO.VillageGeoID == null)
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objSubAdvocateMasterBO.VillageGeoID);
                }
                // param[15] = new SqlParameter("@Start_Date", objSubAdvocateMasterBO.StartDate);
                // param[16] = new SqlParameter("@End_Date", objSubAdvocateMasterBO.EndDate);
                param[15] = new SqlParameter("@CreatedBy", objSubAdvocateMasterBO.CreatedBy);
                param[16] = new SqlParameter("@CreatedIP", objSubAdvocateMasterBO.CreatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objSubAdvocateMasterBO.Active);
                param[19] = new SqlParameter("@SessionID", objSubAdvocateMasterBO.SessionID);
                //param[22] = new SqlParameter("@FormID", objSubAdvocateMasterBO.FormID);
                param[20] = new SqlParameter("@CreatedByUName", objSubAdvocateMasterBO.CreatedByUname);
                param[21] = new SqlParameter("@FromIDCode", objSubAdvocateMasterBO.FormCode);
                if (objSubAdvocateMasterBO.StateDescription == "" || objSubAdvocateMasterBO.StateDescription == null)
                {
                    param[22] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@State_Desc", objSubAdvocateMasterBO.StateDescription);
                }
                if (objSubAdvocateMasterBO.DistrictDescription == "" || objSubAdvocateMasterBO.DistrictDescription == null)
                {
                    param[23] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@District_Desc", objSubAdvocateMasterBO.DistrictDescription);
                }
                if (objSubAdvocateMasterBO.TalukaDescription == "" || objSubAdvocateMasterBO.TalukaDescription == null)
                {
                    param[24] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Taluka_Desc", objSubAdvocateMasterBO.TalukaDescription);
                }
                if (objSubAdvocateMasterBO.VillageDescription == "" || objSubAdvocateMasterBO.VillageDescription == null)
                {
                    param[25] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[25] = new SqlParameter("@Village_Desc", objSubAdvocateMasterBO.VillageDescription);
                }
                if (objSubAdvocateMasterBO.ConstitutionCode == "0" || objSubAdvocateMasterBO.ConstitutionCode == null)
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", DBNull.Value);
                }
                else
                {
                    param[26] = new SqlParameter("@AD_ConstitutionCd", objSubAdvocateMasterBO.ConstitutionCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objSubAdvocateMasterBO.PanNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objSubAdvocateMasterBO.CstNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objSubAdvocateMasterBO.StNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objSubAdvocateMasterBO.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objSubAdvocateMasterBO.SateMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objSubAdvocateMasterBO.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objSubAdvocateMasterBO.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objSubAdvocateMasterBO.VillageMapCode);
                }
                //if (string.IsNullOrEmpty(objSubAdvocateMasterBO.GLCode))
                //{
                //    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                //}
                //else
                //{
                //    param[35] = new SqlParameter("@GLCode", objSubAdvocateMasterBO.GLCode);
                //}
                //if (string.IsNullOrEmpty(objSubAdvocateMasterBO.SubGLCode))
                //{
                //    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                //}
                //else
                //{
                //    param[36] = new SqlParameter("@SubGLCode", objSubAdvocateMasterBO.SubGLCode);
                //}
                param[35] = new SqlParameter("@Abr", objSubAdvocateMasterBO.Abr);
                param[36] = new SqlParameter("@Seq", objSubAdvocateMasterBO.Seq);
                param[37] = new SqlParameter("@SequenceNo", objSubAdvocateMasterBO.SequenceNo);
                param[38] = new SqlParameter("@CreatedID", objSubAdvocateMasterBO.CreatedID);
                param[39] = new SqlParameter("@CreatedType", objSubAdvocateMasterBO.CreatedType);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateType))
                {
                    param[40] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[40] = new SqlParameter("@Advocate_Type", objSubAdvocateMasterBO.AdvocateType);
                }
                param[41] = new SqlParameter("@EndDate", objSubAdvocateMasterBO.EndDate);

                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_LGL_SubAdvocate_mst_Insert", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public int Update(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[40];
                // param[0] = new SqlParameter("@AD_ID", objSubAdvocateMasterBO.AD_ID);
                param[0] = new SqlParameter("@AD_FName", objSubAdvocateMasterBO.AdvocateFirstName);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.Constitution))
                {
                    param[1] = new SqlParameter("@AD_Constitution", DBNull.Value);
                }
                else
                {
                    param[1] = new SqlParameter("@AD_Constitution", objSubAdvocateMasterBO.Constitution);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.LandMark))
                {
                    param[2] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[2] = new SqlParameter("@AD_LandMark", objSubAdvocateMasterBO.LandMark);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateMiddleName))
                {
                    param[3] = new SqlParameter("@AD_MName", DBNull.Value);
                }
                else
                {
                    param[3] = new SqlParameter("@AD_MName", objSubAdvocateMasterBO.AdvocateMiddleName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateLastName))
                {
                    param[4] = new SqlParameter("@AD_LName", DBNull.Value);
                }
                else
                {
                    param[4] = new SqlParameter("@AD_LName", objSubAdvocateMasterBO.AdvocateLastName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PostOfficeName))
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[5] = new SqlParameter("@AD_PostOfficeName", objSubAdvocateMasterBO.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.Premises))
                {
                    param[6] = new SqlParameter("@AD_Premise", DBNull.Value);
                }
                else
                {
                    param[6] = new SqlParameter("@AD_Premise", objSubAdvocateMasterBO.Premises);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.RoadName))
                {
                    param[7] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[7] = new SqlParameter("@AD_RoadName", objSubAdvocateMasterBO.RoadName);
                }

                //sqlparam[9] = new SqlParameter("@AD_Title", ABO.AD_Title);
                //sqlparam[10] = new SqlParameter("@City_ID", ABO.City_ID);
                //   sqlparam[11] = new SqlParameter("@Country_ID", ABO.Country_ID);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.DistrictGeoID))
                {
                    param[8] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[8] = new SqlParameter("@District_Geo_ID", objSubAdvocateMasterBO.DistrictGeoID);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.MobileNo))
                {
                    param[9] = new SqlParameter("@Mobileno", DBNull.Value);
                }
                else
                {
                    param[9] = new SqlParameter("@Mobileno", objSubAdvocateMasterBO.MobileNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PinCode))
                {
                    param[10] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[10] = new SqlParameter("@Pincode", objSubAdvocateMasterBO.PinCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.ResidencePhone))
                {
                    param[11] = new SqlParameter("@ResidencePhno", DBNull.Value);
                }
                else
                {
                    param[11] = new SqlParameter("@ResidencePhno", objSubAdvocateMasterBO.ResidencePhone);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.StateGeoID))
                {
                    param[12] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[12] = new SqlParameter("@State_Geo_ID", objSubAdvocateMasterBO.StateGeoID);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.TalukaGeoID))
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@Taluka_Geo_ID", objSubAdvocateMasterBO.TalukaGeoID);
                }

                //  sqlparam[18] = new SqlParameter("@Town_ID", ABO.Town_ID);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.VillageGeoID))
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@Village_Geo_ID", objSubAdvocateMasterBO.VillageGeoID);
                }

                // param[15] = new SqlParameter("@Start_Date", objSubAdvocateMasterBO.StartDate);
                //   param[16] = new SqlParameter("@End_Date", objSubAdvocateMasterBO.EndDate);
                param[15] = new SqlParameter("@UpdatedBy", objSubAdvocateMasterBO.UpdateBy);
                param[16] = new SqlParameter("@UpdatedIP", objSubAdvocateMasterBO.UpdatedIP);
                param[17] = new SqlParameter("@Code", DBNull.Value);
                param[18] = new SqlParameter("@Active", objSubAdvocateMasterBO.Active);
                param[19] = new SqlParameter("@SessionID", objSubAdvocateMasterBO.SessionID);
                //param[23] = new SqlParameter("@FormID", objSubAdvocateMasterBO.FormID);
                param[20] = new SqlParameter("@UpdatedByUName", objSubAdvocateMasterBO.UpdatedByUname);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.StateDescription))
                {
                    param[21] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[21] = new SqlParameter("@State_Desc", objSubAdvocateMasterBO.StateDescription);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.DistrictDescription))
                {
                    param[22] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@District_Desc", objSubAdvocateMasterBO.DistrictDescription);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.TalukaDescription))
                {
                    param[23] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@Taluka_Desc", objSubAdvocateMasterBO.TalukaDescription);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.VillageDescription))
                {
                    param[24] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Village_Desc", objSubAdvocateMasterBO.VillageDescription);
                }

                param[25] = new SqlParameter("@FormIDCode", objSubAdvocateMasterBO.FormCode);
                param[26] = new SqlParameter("@AD_ConstitutionCd", objSubAdvocateMasterBO.ConstitutionCode);
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.PanNo))
                {
                    param[27] = new SqlParameter("@AD_PanNo", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@AD_PanNo", objSubAdvocateMasterBO.PanNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.CstNo))
                {
                    param[28] = new SqlParameter("@AD_CstNo", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@AD_CstNo", objSubAdvocateMasterBO.CstNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.StNo))
                {
                    param[29] = new SqlParameter("@AD_StNo", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@AD_StNo", objSubAdvocateMasterBO.StNo);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.CompanyContactPerson))
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@AD_CompanyContactPerson", objSubAdvocateMasterBO.CompanyContactPerson);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.SateMapCode))
                {
                    param[31] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[31] = new SqlParameter("@State_Map_Code", objSubAdvocateMasterBO.SateMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.DistrictMapCode))
                {
                    param[32] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[32] = new SqlParameter("@District_Map_Code", objSubAdvocateMasterBO.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.TalukaMapCode))
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[33] = new SqlParameter("@Taluk_Map_Code", objSubAdvocateMasterBO.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.VillageMapCode))
                {
                    param[34] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[34] = new SqlParameter("@Village_Map_Code", objSubAdvocateMasterBO.VillageMapCode);
                }
                //if (string.IsNullOrEmpty(objSubAdvocateMasterBO.GLCode))
                //{
                //    param[35] = new SqlParameter("@GLCode", DBNull.Value);
                //}
                //else
                //{
                //    param[35] = new SqlParameter("@GLCode", objSubAdvocateMasterBO.GLCode);
                //}
                //if (string.IsNullOrEmpty(objSubAdvocateMasterBO.SubGLCode))
                //{
                //    param[36] = new SqlParameter("@SubGLCode", DBNull.Value);
                //}
                //else
                //{
                //    param[36] = new SqlParameter("@SubGLCode", objSubAdvocateMasterBO.SubGLCode);
                //}

                param[35] = new SqlParameter("@SubAdvocate_Seq", objSubAdvocateMasterBO.SequenceNo);
                param[36] = new SqlParameter("@End_Date", objSubAdvocateMasterBO.EndDate);
                param[37] = new SqlParameter("@UpdatedID", objSubAdvocateMasterBO.UpdatedID);
                param[38] = new SqlParameter("@UpdatedType", objSubAdvocateMasterBO.UpdatedType);

                if (string.IsNullOrEmpty(objSubAdvocateMasterBO.AdvocateType))
                {
                    param[39] = new SqlParameter("@Advocate_Type", DBNull.Value);
                }
                else
                {
                    param[39] = new SqlParameter("@Advocate_Type", objSubAdvocateMasterBO.AdvocateType);
                }
                //if (string.IsNullOrEmpty(objSubAdvocateMasterBO.FirmSeq))
                //{
                //    param[42] = new SqlParameter("@Firm_Type", DBNull.Value);
                //}
                //else
                //{
                //    param[42] = new SqlParameter("@Firm_Type", objSubAdvocateMasterBO.FirmSeq);
                //}
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "USP_LGL_SubAdvocate_Mst_Update", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }
        }

        //public int InsertJuris(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    int result = 0;
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[12];
        //        param[0] = new SqlParameter("@JurisdictionID", objSubAdvocateMasterBO.JurisdictionID);
        //        param[1] = new SqlParameter("@AD_ID", objSubAdvocateMasterBO.AdvocateID);
        //        param[2] = new SqlParameter("@AD_Code", DBNull.Value);
        //        param[3] = new SqlParameter("@CreatedBy", objSubAdvocateMasterBO.CreatedBy);
        //        param[4] = new SqlParameter("@CreatedIP", objSubAdvocateMasterBO.CreatedIP);
        //        param[5] = new SqlParameter("@Active", objSubAdvocateMasterBO.Active);
        //        param[6] = new SqlParameter("@JurisdictionDesc", objSubAdvocateMasterBO.JurisdictionDesc);
        //        param[7] = new SqlParameter("@SessionID", objSubAdvocateMasterBO.SessionID);
        //        param[8] = new SqlParameter("@AD_SequenceNo", objSubAdvocateMasterBO.SequenceNo);
        //        param[9] = new SqlParameter("@CreatedByUname", objSubAdvocateMasterBO.CreatedByUname);
        //        param[10] = new SqlParameter("@CreatedID", objSubAdvocateMasterBO.CreatedID);
        //        param[11] = new SqlParameter("@CreatedType", objSubAdvocateMasterBO.CreatedType);
        //        result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Insert_Sys_AdvJuriLink", param);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        return result;
        //    }
        //}

        //public int UpdateJuridiction(SubAdvocateMasterBO objSubAdvocateMasterBO, ref string Err)
        //{
        //    int result = 0;
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[10];
        //        param[0] = new SqlParameter("@JurisdictionID", objSubAdvocateMasterBO.JurisdictionID);
        //        param[1] = new SqlParameter("@Code", DBNull.Value);
        //        param[2] = new SqlParameter("@UpdatedBy", objSubAdvocateMasterBO.UpdateBy);
        //        param[3] = new SqlParameter("@UpdatedIP", objSubAdvocateMasterBO.UpdatedIP);
        //        param[4] = new SqlParameter("@Active", objSubAdvocateMasterBO.Active);
        //        // param[5] = new SqlParameter("@FormID", objSubAdvocateMasterBO.FormID);
        //        param[5] = new SqlParameter("@SessionID", objSubAdvocateMasterBO.SessionID);
        //        param[6] = new SqlParameter("@Sequence", objSubAdvocateMasterBO.SequenceNo);
        //        param[7] = new SqlParameter("@UpdatedByUname", objSubAdvocateMasterBO.UpdatedByUname);
        //        param[8] = new SqlParameter("@UpdatedID", objSubAdvocateMasterBO.UpdatedID);
        //        param[9] = new SqlParameter("@UpdatedType", objSubAdvocateMasterBO.UpdatedType);
        //        result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Update_Sys_AdvJuriLink", param);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        return result;
        //    }
        //}
    }
}
