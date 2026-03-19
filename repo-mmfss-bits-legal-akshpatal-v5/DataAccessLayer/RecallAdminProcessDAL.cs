using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;


/// <summary>
/// Summary description for RecallAdminProcessDAL
/// </summary>
public class RecallAdminProcessDAL
{
  

	public RecallAdminProcessDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetRefNoProcess(ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_recall_GetRefNoProcess", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
            }
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    #region Backup & Truncate 144
    public int step4()
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_144_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_backup_Step4", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                if (i != 0)
                {
                   i= step4_70();
                  
                }
            }
            return i;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int step5()
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_144_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_truncate_Step5", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                if (i != 0)
                {
                   i= step5_70();
                }
            }
            return i;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    #endregion

    /// <summary>
    /// this methods take backup & truncate the tables from 144 server
    /// </summary>
    /// 

    #region Backup & Truncate 70
    public int step4_70()
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_70_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_backup_Step4_70", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                i = cmd.ExecuteNonQuery();
                if (i != 0)
                {
                   i= step5();
                }
            }
            return i;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    public int step5_70()
    {
        int i = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_70_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_truncate_Step5_70", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
               i= cmd.ExecuteNonQuery();
               return i;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
    #endregion

    public  DataTable GetContractProcess(string refno, ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_recall_GetContractNo", con))
            {
                con.Open();
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.Parameters.AddWithValue("@IsValid", 1);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
            }
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public int Step6_InsertContractXML(string xml, ref string err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_Step6", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@XmlDocument", xml.ToString());
                Res = cmd.ExecuteNonQuery();
                if (Res != 0)
                {
                    Step6_InsertContractXML_70(xml, ref err);
                }
                con.Close();
                return Res;
            }
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int Step6_InsertContractXML_70(string xml, ref string err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_70_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lgl_recall_Step6_70", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@XmlDocument", xml.ToString());
                Res = cmd.ExecuteNonQuery();
                con.Close();
                return Res;
            }
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public int UpdateIsprocComplete(string refno, ref string err)
    {
        int Res = 0;
        try
        {
            SqlConnection con = new SqlConnection(Connection.Conn_MMFSL_APP_LEGAL_PROCESS.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_recall_UpdateIsprocComplete", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@refno", refno);
                Res = cmd.ExecuteNonQuery();
                con.Close();
                return Res;
            }
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }

    public DataTable GetREMAINDER_autoCount_70(ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_70_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lglNotice_CheckStep5_70", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
            }
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

    public DataTable GetREMAINDER_autoCount(ref string err)
    {
        try
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(Connection.Conn_144_BussTarget.ConnectionString);
            using (SqlCommand cmd = new SqlCommand("usp_lglNotice_CheckStep5", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                con.Close();
            }
            return ds.Tables[0];
        }
        catch (Exception ex)
        {
            err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
}