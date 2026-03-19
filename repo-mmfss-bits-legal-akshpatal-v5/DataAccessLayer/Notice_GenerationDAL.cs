using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;

/// <summary>
/// Summary description for Notice_GenerationDAL
/// </summary>
public class Notice_GenerationDAL
{
    string ConnLegalLive;

    public Notice_GenerationDAL()
    {
        try
        {
            ConnLegalLive = ConfigurationManager.AppSettings["ConnectionString"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable GetLegalRemainder(Notice_GenerationBO objBO, ref string Err)
    {
        try
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@noticeType", objBO.Notice_Type);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_GetLegalRemainder", param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetDataToGenerateNotice(int yyyyMM, string notice_Type, ref string Err)
    {
        DataSet ds = new DataSet();
        //demo();
        try
        {
            if (notice_Type == "C")
            {
                SqlParameter[] Param = new SqlParameter[2];
                Param[0] = new SqlParameter("@yyyyMM", yyyyMM);
                Param[1] = new SqlParameter("@Notice_Name", notice_Type);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_Recall_GetDataToGenerate", Param);
                DataTable dt = ds.Tables[0];
            }
            else
            {
                SqlParameter[] Param = new SqlParameter[2];
                Param[0] = new SqlParameter("@yyyyMM", yyyyMM);
                Param[1] = new SqlParameter("@Notice_Name", notice_Type);
                ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_GetDataToGenerateNotice", Param);
                DataTable dt = ds.Tables[0];
            }
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        return ds.Tables[0];
    }
    public DataTable GetHoDetail(string branch, ref string Err)
    {
        try
        {
            SqlParameter[] Param = new SqlParameter[1];
            if (!string.IsNullOrEmpty(branch))
                Param[0] = new SqlParameter("@Branch", branch);
            else
                Param[0] = new SqlParameter("@Branch", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_GetHoDetail", Param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public int UpdateNoticeReminder(Notice_GenerationBO objBO, ref string Err)
    {

        try
        {
            SqlParameter[] Param = new SqlParameter[6];

            Param[0] = new SqlParameter("@notice_name", objBO.Notice_Name.Substring(0, 1));
            Param[1] = new SqlParameter("@rem_notice_gen_by", objBO.CreatedBy);
            Param[2] = new SqlParameter("@rem_notice_no", "G");
            Param[3] = new SqlParameter("@branch", objBO.Branch);
            Param[4] = new SqlParameter("@yyyymm", Convert.ToInt32(objBO.Period));
            Param[5] = new SqlParameter("@gen_date", objBO.NoticeDate);
            int i = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "usp_UpdateNoticeReminder", Param);
            return i;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }

    }
    public DataTable GetCountNoticeGenerated(string NewHpano, ref string Err)
    {
        try
        {
            SqlParameter[] Param = new SqlParameter[1];
            Param[0] = new SqlParameter("@New_Hpano", NewHpano);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_GetTotalnoticeGenerated", Param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetRegionBranch(string branch, ref string Err)
    {
        try
        {
            SqlParameter[] Param = new SqlParameter[1];
            if (!string.IsNullOrEmpty(branch))
                Param[0] = new SqlParameter("@BRANCH", branch);
            else
                Param[0] = new SqlParameter("@BRANCH", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_GetRegionBranch", Param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetBranchLinked(string Id, ref string Err)
    {
        try
        {
            SqlParameter[] Param = new SqlParameter[1];
            if (!string.IsNullOrEmpty(Id))
                Param[0] = new SqlParameter("@EntiyID", Id);
            else
                Param[0] = new SqlParameter("@EntiyID", DBNull.Value);
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "Usp_GetBranchLinked", Param);
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    void demo()
    {

        SqlConnection con = new SqlConnection(ConnLegalLive);
        SqlDataAdapter da = new SqlDataAdapter("Usp_ToTest", con);
        da.SelectCommand.CommandType = CommandType.StoredProcedure;
        da.SelectCommand.Parameters.Add("@yyyymm", SqlDbType.Int).Value = 201212;
        da.SelectCommand.Parameters.Add("@Notice_Name", SqlDbType.NVarChar, 20).Value = "R";
        DataSet ds = new DataSet();
        da.Fill(ds);
        ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["new_hpano"] };
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            dr["Recall_misc"] = 10.0;
        }
        SqlCommandBuilder cmb = new SqlCommandBuilder(da);

        // cmb.DataAdapter.Update(ds.Tables[0]);
        da.Update(ds);
        // dt.Columns["Recall_misc"].DefaultValue = 10.0;
    }
    public DataTable GetNoticePeriod(ref string Err)
    {
        try
        {
            DataSet ds = SqlHelper.ExecuteDataset(ConnLegalLive, CommandType.StoredProcedure, "usp_GetPeriod");
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public int InsertAccessNoticedownload_Log(frmNoticeDownloadBO objBO, ref string Err)
    {
        try
        {
            SqlParameter[] Param = new SqlParameter[9];
            Param[0] = new SqlParameter("@EntityCode", objBO.F_EntityCode);
            Param[1] = new SqlParameter("@EntityName", objBO.F_EntityName);
            Param[2] = new SqlParameter("@EntityType", objBO.F_EntityType);
            Param[3] = new SqlParameter("@BranchCode", objBO.F_BranchCode);
            Param[4] = new SqlParameter("@CreatedBy", objBO.f_CreatedBy);
            Param[5] = new SqlParameter("@CreatedByUName", objBO.F_CreatedByUName);
            Param[6] = new SqlParameter("@CreatedIP", objBO.F_CreatedIP);
            Param[7] = new SqlParameter("@SessionID", objBO.F_SessionID);
            Param[8] = new SqlParameter("@ProcessFlag", objBO.F_ProcessFlag);
            int i = SqlHelper.ExecuteNonQuery(ConnLegalLive, CommandType.StoredProcedure, "Usp_InsertAccessNoticedownload_Log", Param);
            return i;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }

    }
}