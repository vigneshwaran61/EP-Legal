using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.ApplicationBlocks.Data;


public class PentahoDAL
{
    string connStr;
    string conn1;

    public PentahoDAL()
    {
        try
        {
            connStr = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
            conn1 = ConfigurationManager.ConnectionStrings["ConnAkshPatal"].ConnectionString;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }


        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetPentahoParametrs(string SubModCode)
    {
        SqlConnection conn = new SqlConnection(connStr);
        DataSet dSet = new DataSet();
        SqlParameter[] sqlparam = new SqlParameter[1];
        sqlparam[0] = new SqlParameter("@SubModCode", SubModCode);

        dSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_PentahoReportPath", sqlparam);
        try
        {
            return dSet.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw;
        }
        finally
        {
            dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }
    }

    public DataTable GetReport(string all, string nulls)
    {
        //SqlConnection conn = new SqlConnection(conn1);
        //DataSet dSet = new DataSet();
        //SqlParameter[] sqlparam = new SqlParameter[2];
        //sqlparam[0] = new SqlParameter("@type", all);
        //sqlparam[1] = new SqlParameter("@userid", nulls);

        //dSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_lgl_casetransaction_rpt", sqlparam);
        //try
        //{
        //    return dSet.Tables[0];
        //}
        //catch
        //{
        //    throw;
        //}
        //finally
        //{
        //    dSet.Dispose();
        //    conn.Close();
        //    conn.Dispose();
        //}

        SqlConnection conn = new SqlConnection(conn1);
        SqlCommand cmd = new SqlCommand("usp_lgl_casetransaction_rpt", conn);
        SqlParameter[] sqlparam = new SqlParameter[2];
        cmd.Parameters.AddWithValue("@type", all);
        cmd.Parameters.AddWithValue("@userid", nulls);
        cmd.CommandTimeout = 0;
        cmd.CommandType = CommandType.StoredProcedure;
        //cmd.ExecuteNonQuery();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet dSet = new DataSet();
        da.Fill(dSet);

        //dSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "usp_lgl_casetransaction_rpt", sqlparam);
        try
        {
            return dSet.Tables[0];
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
            //throw;
        }
        finally
        {
            dSet.Dispose();
            conn.Close();
            conn.Dispose();
        }
    }
}