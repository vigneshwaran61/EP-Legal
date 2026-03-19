using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.SessionState;
using BusinessObject;

namespace AkshPatal.App_Code.DAL
{
    public class NonContractCaseDAL
    {
        string ConStr = string.Empty;
        public NonContractCaseDAL()
        {
            ConStr = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ToString();
        }
        public DataSet Get_Jurisdictionbranch()
        {
            return SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "usp_LGLDD_GetJurisdictionbranch");
        }

        public DataSet Insert_NonContractCase(string[] Data)
        {
            SqlParameter[] SqlParam = new SqlParameter[15];
            SqlParam[0] = new SqlParameter("@CustomerName", Data[0].ToString());
            SqlParam[1] = new SqlParameter("@PRDCTY", Data[1].ToString());
            SqlParam[2] = new SqlParameter("@Guarantor_Name", Data[2].ToString());
            SqlParam[3] = new SqlParameter("@Branch", Data[3].ToString());
            SqlParam[4] = new SqlParameter("@BranchDec", Data[4].ToString());
            SqlParam[5] = new SqlParameter("@Age", Data[5].ToString());
            SqlParam[6] = new SqlParameter("@NP_Indicator", Data[6].ToString());
            SqlParam[7] = new SqlParameter("@LoanAmount", Data[7].ToString());
            SqlParam[8] = new SqlParameter("@ContractDate", DateTime.ParseExact(Data[8].ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture));
            SqlParam[9] = new SqlParameter("@Outstanding", Data[9].ToString());
            SqlParam[10] = new SqlParameter("@MarketingExe", Data[10].ToString());
            SqlParam[11] = new SqlParameter("@AssetDescription", Data[11].ToString());
            SqlParam[12] = new SqlParameter("@CustomerCellNo", Data[12].ToString());
            SqlParam[13] = new SqlParameter("@CustomerLanLine", Data[13].ToString());
            SqlParam[14] = new SqlParameter("@Dealer", Data[14].ToString());
            return SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "usp_LGLDD_AKSH_InsertNonContractCase", SqlParam);
        }
        public DataSet Insert_NonContractCase1(ContractDetails contractDetails)
        {

            SqlParameter[] SqlParam = new SqlParameter[25];
            SqlParam[0] = new SqlParameter("@CaseTitle",contractDetails.CaseTitle);
            SqlParam[1] = new SqlParameter("@CaseNo", contractDetails.CaseNo);
            SqlParam[2] = new SqlParameter("@FBy_Code", contractDetails.FBy_Code);
            SqlParam[3] = new SqlParameter("@FB_Name", contractDetails.FB_Name);
            SqlParam[4] = new SqlParameter("@CourtName", contractDetails.CourtName);
            SqlParam[5] = new SqlParameter("@CourtPlace", contractDetails.CourtPlace);
            SqlParam[6] = new SqlParameter("@State", contractDetails.State);
            SqlParam[7] = new SqlParameter("@DateOfFilling", contractDetails.DateOfFilling);
            SqlParam[8] = new SqlParameter("@f_PartyName",contractDetails.f_PartyName);
            SqlParam[9] = new SqlParameter("@f_PartyAddress", contractDetails.f_PartyAddress);
            UserLogin objUserLogin = new UserLogin();
            objUserLogin = (UserLogin)HttpContext.Current.Session["objUserLogin"];
            SqlParam[10] = new SqlParameter("@CreatedID", objUserLogin.EntityCode);
            SqlParam[11] = new SqlParameter("@CreatedType", objUserLogin.EntityType);
            SqlParam[12] = new SqlParameter("@CreatedBy", objUserLogin.EntityName);
            SqlParam[13] = new SqlParameter("@CreatedIP", objUserLogin.LoginIP);
            SqlParam[14] = new SqlParameter("@SessionID", objUserLogin.SessionID);
            SqlParam[15] = new SqlParameter("@FormID", objUserLogin.FormID);
            SqlParam[16] = new SqlParameter("@CRNNumber", contractDetails.CRNNumber);
            SqlParam[17] = new SqlParameter("@BranchCode",contractDetails.BranchCode);
            SqlParam[18] = new SqlParameter("@BranchName", contractDetails.BranchName);
            SqlParam[19] = new SqlParameter("@f_NatureOfCode", contractDetails.f_NatureOfCode);
            SqlParam[20] = new SqlParameter("@f_NatureOfName", contractDetails.f_NatureOfName);
            SqlParam[21] = new SqlParameter("@Complainant", contractDetails.Complainant);
            SqlParam[22] = new SqlParameter("@Complainant_Code",contractDetails.Complainant_Code);
            SqlParam[23] = new SqlParameter("@Respondent", contractDetails.Respondent);
            SqlParam[24] = new SqlParameter("@Respondent_Code", contractDetails.Respondent_Code);
            return SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "usp_LGLDD_InsertNonContractCase_V4", SqlParam);
        }


        public DataSet GetNonContractCase(string _steparMain, ref string Err)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CaseNo", _steparMain);
                DataSet ds = SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "Get_NonContractCaseInformationEntry_V4", param);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }


        }


        public int Update_NonContractCase1(ContractDetails contractDetails)
        {

            SqlParameter[] SqlParam = new SqlParameter[26];
            SqlParam[0] = new SqlParameter("@CaseTitle", contractDetails.CaseTitle);
            SqlParam[1] = new SqlParameter("@CaseNo", contractDetails.CaseNo);
            SqlParam[2] = new SqlParameter("@FBy_Code",contractDetails.FBy_Code);
            SqlParam[3] = new SqlParameter("@FB_Name", contractDetails.FB_Name);
            SqlParam[4] = new SqlParameter("@CourtName", contractDetails.CourtName);
            SqlParam[5] = new SqlParameter("@CourtPlace", contractDetails.CourtPlace);
            SqlParam[6] = new SqlParameter("@State", contractDetails.State);
            SqlParam[7] = new SqlParameter("@DateOfFilling", contractDetails.DateOfFilling);
            SqlParam[8] = new SqlParameter("@f_PartyName", contractDetails.f_PartyName);
            SqlParam[9] = new SqlParameter("@f_PartyAddress", contractDetails.f_PartyAddress);
            UserLogin objUserLogin = new UserLogin();
            objUserLogin = (UserLogin)HttpContext.Current.Session["objUserLogin"];
            SqlParam[10] = new SqlParameter("@UpdatedID", objUserLogin.EntityCode);
            SqlParam[11] = new SqlParameter("@UpdatedType", objUserLogin.EntityType);
            SqlParam[12] = new SqlParameter("@UpdatedByUName", objUserLogin.EntityName);
            SqlParam[13] = new SqlParameter("@UpdatedIP", objUserLogin.LoginIP);
            SqlParam[14] = new SqlParameter("@SessionID", objUserLogin.SessionID);
            SqlParam[15] = new SqlParameter("@FormID", objUserLogin.FormID);
            SqlParam[16] = new SqlParameter("@CRNNumber", contractDetails.CRNNumber);
            SqlParam[17] = new SqlParameter("@BranchCode", contractDetails.BranchCode);
            SqlParam[18] = new SqlParameter("@BranchName", contractDetails.BranchName);
            SqlParam[19] = new SqlParameter("@f_NatureOfCode", contractDetails.f_NatureOfCode);
            SqlParam[20] = new SqlParameter("@f_NatureOfName", contractDetails.f_NatureOfName);
            SqlParam[21] = new SqlParameter("@Complainant", contractDetails.Complainant);
            SqlParam[22] = new SqlParameter("@Complainant_Code", contractDetails.Complainant_Code);
            SqlParam[23] = new SqlParameter("@Respondent", contractDetails.Respondent);
            SqlParam[24] = new SqlParameter("@Respondent_Code", contractDetails.Respondent_Code);
            SqlParam[25] = new SqlParameter("@f_NonContractCaseHdr_sequence", contractDetails.f_NonContractCaseHdr_sequence);


            return SqlHelper.ExecuteNonQuery(ConStr, CommandType.StoredProcedure, "Usp_NonContractCase_Update_v4", SqlParam);
        }
        public DataSet GetNatureProceeding()
        {
            return SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "NatureProceeding_mst_Select");
        }

        public DataSet GetCaseFiledBy()
        {
            return SqlHelper.ExecuteDataset(ConStr, CommandType.StoredProcedure, "Filled_mst_Select");
        }
    }
}