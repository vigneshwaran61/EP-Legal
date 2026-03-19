using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BusinessObject;
using System.Data;
//using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class CourtNameDal
    {
        string strConn;
        public CourtNameDal()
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

        public DataTable GetCourtType(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@NatureProceeding_Seq", objCourtName.NatureProceedingCode);
                param[1] = new SqlParameter("@CaseDescription_Seq", objCourtName.CaseDescriptionCode);
                DataSet dSet = new DataSet();
                dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtType_mst_Select", param);
                return dSet.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }

        //public DataTable GetCourtLevel(CourtNames objCourtName, ref string Err)
        //{
        //    try
        //    {
        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@Name", objCourtName.CourtType);
        //        DataSet dSet = new DataSet();
        //        dSet = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtLevel_mst_Get", param);
        //        return dSet.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        Err = ex.Message.ToString();
        //        ExceptionLog.LogException(ex, ex.Source);
        //        return null;
        //    }

        //}

        public DataTable GetState(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ValSel", objCourtName.ValSetID);
                param[1] = new SqlParameter("@ValState", objCourtName.StateID);
                param[2] = new SqlParameter("@ValDistrict", objCourtName.DistrictID);
                param[3] = new SqlParameter("@ValTaluk", objCourtName.TalukaID);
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
        public DataTable CourtDetail(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SEQCode", objCourtName.SEQCODE);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtView", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetJuriCourtLink(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] sqlparam = new SqlParameter[1];
                sqlparam[0] = new SqlParameter("@SEQCODE", objCourtName.SEQCODE);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_Get_Sys_JuriCourtLink", sqlparam);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable CheckCourtExist(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CountName", objCourtName.Name);
                param[1] = new SqlParameter("@CountCode", objCourtName.Code);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "sp_CheckCourtExist", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetGeoMapCodes(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@state_mmfl_code", objCourtName.StateMmflCode);
                param[1] = new SqlParameter("@state_geo_code", objCourtName.SateGeoCode);
                param[2] = new SqlParameter("@district_geo_code", objCourtName.DistrictGeoCode);
                param[3] = new SqlParameter("@taluka_geo_code", objCourtName.TalukaGeoCode);
                param[4] = new SqlParameter("@village_geo_code", objCourtName.VillageGeoCode);
                param[5] = new SqlParameter("@sell1", objCourtName.Sell1);
                param[6] = new SqlParameter("@sell2", objCourtName.Sell2);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "Sp_GetGeoMapCodes", param);
                DataTable dt = new DataTable();
                if (ds.Tables.Count > 0)
                    return ds.Tables[0];
                else
                    return dt;

            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public DataTable GetSearchCourtName(CourtNames objCourtName, ref string Err)
        {

            try
            {
                SqlParameter[] param = new SqlParameter[2];
                if (!string.IsNullOrEmpty(objCourtName.Code))
                {
                    param[0] = new SqlParameter("@Code", objCourtName.Code);
                }
                else
                {
                    param[0] = new SqlParameter("@Code", DBNull.Value);
                }
                if (!string.IsNullOrEmpty(objCourtName.Name))
                {
                    param[1] = new SqlParameter("@Name", objCourtName.Name);
                }
                else
                {
                    param[1] = new SqlParameter("@Name", objCourtName.Name);

                }
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_SearchCourtName", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Insert(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[34];
                param[0] = new SqlParameter("@CN_Name", objCourtName.Name);
                param[1] = new SqlParameter("@f_Abr", objCourtName.ABR);
                param[2] = new SqlParameter("@f_Seq", objCourtName.SEQ);
                param[3] = new SqlParameter("@f_CourtType_Seq", objCourtName.SEQCODE);
                param[4] = new SqlParameter("@Start_Date", objCourtName.StartDate);
                param[5] = new SqlParameter("@End_Date", objCourtName.EndDate);
                param[6] = new SqlParameter("@CreatedBy", objCourtName.CreatedBy);
                param[7] = new SqlParameter("@CreatedIP", objCourtName.CreatedIP);
                param[8] = new SqlParameter("@Code", DBNull.Value);
                param[9] = new SqlParameter("@Active", objCourtName.Active);
                param[10] = new SqlParameter("@SessionID", objCourtName.SessionID);
                //  param[8] = new SqlParameter("@FormID", objCourtName.FormID);
                param[11] = new SqlParameter("@FormIDCode", objCourtName.FormIDCode);
                param[12] = new SqlParameter("@CreatedByUName", objCourtName.CreatedByuname);
                param[13] = new SqlParameter("@CT_ID", DBNull.Value);
                param[14] = new SqlParameter("@CourtTypeSEQCode", objCourtName.CTSECQODE);
                if (string.IsNullOrEmpty(objCourtName.VillageGeoID))
                {
                    param[15] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[15] = new SqlParameter("@Village_Geo_ID", objCourtName.VillageGeoID);
                }
                //sqlparam[14] = new SqlParameter("@Country_ID", ABO.Country_ID);
                if (string.IsNullOrEmpty(objCourtName.StateGeoID))
                {
                    param[16] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[16] = new SqlParameter("@State_Geo_ID", objCourtName.StateGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictGeoID))
                {
                    param[17] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[17] = new SqlParameter("@District_Geo_ID", objCourtName.DistrictGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaGeoID))
                {
                    param[18] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[18] = new SqlParameter("@Taluka_Geo_ID", objCourtName.TalukaGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.PostOfficeName))
                {
                    param[19] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[19] = new SqlParameter("@AD_PostOfficeName", objCourtName.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objCourtName.RoadName))
                {
                    param[20] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[20] = new SqlParameter("@AD_RoadName", objCourtName.RoadName);
                }
                if (string.IsNullOrEmpty(objCourtName.LandMark))
                {
                    param[21] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[21] = new SqlParameter("@AD_LandMark", objCourtName.LandMark);
                }
                if (string.IsNullOrEmpty(objCourtName.PinCode))
                {
                    param[22] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@Pincode", objCourtName.PinCode);
                }

                //sqlpa8am[22] = new SqlParameter("@Town_ID", ABO.Town_ID);
                if (string.IsNullOrEmpty(objCourtName.StateDescription))
                {
                    param[23] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@State_Desc", objCourtName.StateDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictDescription))
                {
                    param[24] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@District_Desc", objCourtName.DistrictDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaDescription))
                {
                    param[25] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[25] = new SqlParameter("@Taluka_Desc", objCourtName.TalukaDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.VillageDescription))
                {
                    param[26] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[26] = new SqlParameter("@Village_Desc", objCourtName.VillageDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.StateMapCode))
                {
                    param[27] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@State_Map_Code", objCourtName.StateMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictMapCode))
                {
                    param[28] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@District_Map_Code", objCourtName.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaMapCode))
                {
                    param[29] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[29] = new SqlParameter("@Taluk_Map_Code", objCourtName.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.VillageMapCode))
                {
                    param[30] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[30] = new SqlParameter("@Village_Map_Code", objCourtName.VillageMapCode);
                }

                param[31] = new SqlParameter("@CourtTypeCode", DBNull.Value);

                param[32] = new SqlParameter("@CreatedID", objCourtName.CreatedID);
                param[33] = new SqlParameter("@CreatedType", objCourtName.CreatedType);
                //DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtName_mst_Insert", param);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CourtName_mst_Insert_v4", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }
        public int InsertJuridiction(CourtNames objCourtName, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[11];
                param[0] = new SqlParameter("@JurisdictionID", objCourtName.JuridictionID);
                param[1] = new SqlParameter("@CN_ID", DBNull.Value);
                param[2] = new SqlParameter("@CreatedBy", objCourtName.CreatedBy);
                param[3] = new SqlParameter("@CreatedIP", objCourtName.CreatedIP);
                param[4] = new SqlParameter("@Active", objCourtName.Active);
                param[5] = new SqlParameter("@JurisdictionDesc", objCourtName.JuridictionDescription);
                param[6] = new SqlParameter("@CN_SEQ", objCourtName.Code);
                param[7] = new SqlParameter("@SessionID", objCourtName.SessionID);
                param[8] = new SqlParameter("@CreatedByUName", objCourtName.CreatedByuname);
                param[9] = new SqlParameter("@CreatedID", objCourtName.CreatedID);
                param[10] = new SqlParameter("@CreatedType", objCourtName.CreatedType);

                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Insert_Sys_JuriCourtLink", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }


        }
        public int Update(CourtNames objCourtName, ref string Err)
        {
            int result = 0;
            try
            {

                SqlParameter[] param = new SqlParameter[31];
                //param[0] = new SqlParameter("@Cde", objCourtName.CourtNameID);
                param[0] = new SqlParameter("@CN_Name", objCourtName.Name);
                param[1] = new SqlParameter("@Start_Date", objCourtName.StartDate);
                param[2] = new SqlParameter("@End_Date", objCourtName.EndDate);
                param[3] = new SqlParameter("@UpdatedBy", objCourtName.UpdatedBy);
                param[4] = new SqlParameter("@UpdatedIP", objCourtName.UpdatedIP);
                param[5] = new SqlParameter("@SEQCode", objCourtName.SEQCODE);
                param[6] = new SqlParameter("@Active", objCourtName.Active);
                param[7] = new SqlParameter("@SessionID", objCourtName.SessionID);
                //param[9] = new SqlParameter("@FormID", CBO.FormID);
                param[8] = new SqlParameter("@FormIDCode", objCourtName.FormIDCode);
                param[9] = new SqlParameter("@UpdatedByUName", objCourtName.UpdatedByUname);
                param[10] = new SqlParameter("@CT_ID", DBNull.Value);
                param[11] = new SqlParameter("@CT_Code", DBNull.Value);
                param[12] = new SqlParameter("@f_CourtType_SEQ", objCourtName.CTSECQODE);
                //sqlparam[13] = new SqlParameter("@City_ID", ABO.City_ID);
                if (string.IsNullOrEmpty(objCourtName.VillageGeoID))
                {
                    param[13] = new SqlParameter("@Village_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[13] = new SqlParameter("@Village_Geo_ID", objCourtName.VillageGeoID);
                }
                //sqlparam[15] = new SqlParameter("@Country_ID", ABO.Country_ID);
                if (string.IsNullOrEmpty(objCourtName.StateGeoID))
                {
                    param[14] = new SqlParameter("@State_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[14] = new SqlParameter("@State_Geo_ID", objCourtName.StateGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictGeoID))
                {
                    param[15] = new SqlParameter("@District_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[15] = new SqlParameter("@District_Geo_ID", objCourtName.DistrictGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaGeoID))
                {
                    param[16] = new SqlParameter("@Taluka_Geo_ID", DBNull.Value);
                }
                else
                {
                    param[16] = new SqlParameter("@Taluka_Geo_ID", objCourtName.TalukaGeoID);
                }
                if (string.IsNullOrEmpty(objCourtName.PostOfficeName))
                {
                    param[17] = new SqlParameter("@AD_PostOfficeName", DBNull.Value);
                }
                else
                {
                    param[17] = new SqlParameter("@AD_PostOfficeName", objCourtName.PostOfficeName);
                }
                if (string.IsNullOrEmpty(objCourtName.RoadName))
                {
                    param[18] = new SqlParameter("@AD_RoadName", DBNull.Value);
                }
                else
                {
                    param[18] = new SqlParameter("@AD_RoadName", objCourtName.RoadName);
                }
                if (string.IsNullOrEmpty(objCourtName.LandMark))
                {
                    param[19] = new SqlParameter("@AD_LandMark", DBNull.Value);
                }
                else
                {
                    param[19] = new SqlParameter("@AD_LandMark", objCourtName.LandMark);
                }
                if (string.IsNullOrEmpty(objCourtName.PinCode))
                {
                    param[20] = new SqlParameter("@Pincode", DBNull.Value);
                }
                else
                {
                    param[20] = new SqlParameter("@Pincode", objCourtName.PinCode);
                }
                if (string.IsNullOrEmpty(objCourtName.StateDescription))
                {
                    param[21] = new SqlParameter("@State_Desc", DBNull.Value);
                }
                else
                {
                    param[21] = new SqlParameter("@State_Desc", objCourtName.StateDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictDescription))
                {
                    param[22] = new SqlParameter("@District_Desc", DBNull.Value);
                }
                else
                {
                    param[22] = new SqlParameter("@District_Desc", objCourtName.DistrictDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaDescription))
                {
                    param[23] = new SqlParameter("@Taluka_Desc", DBNull.Value);
                }
                else
                {
                    param[23] = new SqlParameter("@Taluka_Desc", objCourtName.TalukaDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.VillageDescription))
                {
                    param[24] = new SqlParameter("@Village_Desc", DBNull.Value);
                }
                else
                {
                    param[24] = new SqlParameter("@Village_Desc", objCourtName.VillageDescription);
                }
                if (string.IsNullOrEmpty(objCourtName.StateMapCode))
                {
                    param[25] = new SqlParameter("@State_Map_Code", DBNull.Value);
                }
                else
                {
                    param[25] = new SqlParameter("@State_Map_Code", objCourtName.StateMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.DistrictMapCode))
                {
                    param[26] = new SqlParameter("@District_Map_Code", DBNull.Value);
                }
                else
                {
                    param[26] = new SqlParameter("@District_Map_Code", objCourtName.DistrictMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.TalukaMapCode))
                {
                    param[27] = new SqlParameter("@Taluk_Map_Code", DBNull.Value);
                }
                else
                {
                    param[27] = new SqlParameter("@Taluk_Map_Code", objCourtName.TalukaMapCode);
                }
                if (string.IsNullOrEmpty(objCourtName.VillageMapCode))
                {
                    param[28] = new SqlParameter("@Village_Map_Code", DBNull.Value);
                }
                else
                {
                    param[28] = new SqlParameter("@Village_Map_Code", objCourtName.VillageMapCode);
                }


                param[29] = new SqlParameter("@UpdatedID", objCourtName.UpdatedID);
                param[30] = new SqlParameter("@UpdatedType", objCourtName.UpdatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "CourtName_mst_Update", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }
        public int UpdateJuridiction(CourtNames objCourtName, ref string Err)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[9];

                param[0] = new SqlParameter("@JurisdictionID", objCourtName.JuridictionID);
                param[1] = new SqlParameter("@SEQCode", objCourtName.SEQCODE);
                param[2] = new SqlParameter("@UpdatedBy", objCourtName.UpdatedBy);
                param[3] = new SqlParameter("@UpdatedIP", objCourtName.UpdatedIP);
                param[4] = new SqlParameter("@Active", objCourtName.Active);
                // param[5] = new SqlParameter("@FormID", objCourtName.FormID);
                param[5] = new SqlParameter("@SessionID", objCourtName.SessionID);
                param[6] = new SqlParameter("@UpdatedByUname", objCourtName.UpdatedByUname);

                param[7] = new SqlParameter("@UpdatedID", objCourtName.UpdatedID);
                param[8] = new SqlParameter("@UpdatedType", objCourtName.UpdatedType);
                result = SqlHelper.ExecuteNonQuery(strConn, CommandType.StoredProcedure, "Sp_Update_Sys_JuriCourtLink", param);
                return result;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return result;
            }

        }

        public DataTable GetNaturePreceding(ref string Err)
        {
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable GetCaseDescription(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@NP_Code", objCourtName.NatureProceedingCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "CaseDescription_mst_SelectID", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataTable Get_NPCD_CourtName(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CourtType_Seq", objCourtName.CourtTypeCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "USP_Get_NPCD_CourtName", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }

        }


        /*public DataTable GetCourtRelatedDetails(CourtNames objCourtName, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CourtType_Seq", objCourtName.CourtTypeCode);
                DataSet ds = SqlHelper.ExecuteDataset(strConn, CommandType.StoredProcedure, "usp_lgl_GetCourtRelatedDetails", param);
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }*/
    }
}
