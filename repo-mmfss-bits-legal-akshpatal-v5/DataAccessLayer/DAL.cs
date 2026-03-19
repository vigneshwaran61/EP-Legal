
using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for DAL
/// </summary>
public class DAL
{
	public DAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// ExicuteNonQuery
    /// </summary>
    /// <param name="cmd">Pass command Including Connection,CommandType,CommandText,Parameters are Optional </param>
    /// <returns>if Method return 1 Or >1 then success else failure </returns>
    public static int ExicuteNonQuery(SqlCommand cmd)
    {
        int result = 0;
        try
        {
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            result = cmd.ExecuteNonQuery();
            if (result == -1 || result > 0)
            {
                result = 1;
            }
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return result;
    }
    /// <summary>
    /// ExecuteReader
    /// </summary>
    /// <param name="cmd">Pass command Including Connection,CommandType,CommandText,Parameters are Optional </param>
    /// <returns>SqlDataReader</returns>
    public static SqlDataReader ExecuteReader(SqlCommand cmd)
    {
        SqlDataReader dr = null;
        try
        {
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            dr = cmd.ExecuteReader();
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return dr;
    }

    /// <summary>
    /// ExecuteScalar
    /// </summary>
    /// <param name="cmd">Pass command Including Connection,CommandType,CommandText,Parameters are Optional </param>
    /// <returns>object</returns>
    public static object ExecuteScalar(SqlCommand cmd)
    {
        object a = null;
        try
        {
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            a = cmd.ExecuteScalar();

        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return a;
    }

    /// <summary>
    /// GetDataSet
    /// </summary>
    /// <param name="cmd">Pass command Including Connection,CommandType,CommandText,Parameters are Optional </param>
    /// <returns>DataSet</returns>
    public static DataSet GetDataSet(SqlCommand cmd)
    {
        DataSet ds = new DataSet();
        try
        {
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DA.Fill(ds);
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return ds;
    }

    /// <summary>
    /// GetDatatable
    /// </summary>
    /// <param name="cmd">Pass command Including Connection,CommandType,CommandText,Parameters are Optional </param>
    /// <returns>Datatable</returns>
    public static DataTable GetDatatable(SqlCommand cmd)
    {
        DataTable dt = new DataTable();
        try
        {
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DA.Fill(dt);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return dt;
    }
}