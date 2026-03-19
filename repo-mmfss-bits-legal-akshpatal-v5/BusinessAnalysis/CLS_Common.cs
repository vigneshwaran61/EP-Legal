using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer;

/// <summary>
/// Summary description for CLS_Common
/// </summary>
public class CLS_Common
{
    private static SqlCommand Sqlcmd;
    public CLS_Common()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static List<string> GetMailIdsForRequest(string SapCode)
    {
        List<string> list = new List<string>();
        DataTable dt = new DataTable();
        try
        {
            Sqlcmd = new SqlCommand();
            Sqlcmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            Sqlcmd.CommandType = CommandType.StoredProcedure;
            Sqlcmd.CommandText = "usp_get_lgl_EmailsId";
            Sqlcmd.Parameters.Add(new SqlParameter("@SapCode", SapCode));
            Sqlcmd.Parameters.Add(new SqlParameter("@Flag", "R"));// R : Request
            dt = DAL.GetDatatable(Sqlcmd);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                  //  list.Add(dr["EMAILID"].ToString());
                }
            }
            //Legal Team//
            list.Add("GARIMA.SUSHMITA@mahindra.com");
            list.Add("PANDEY.CHHAMA@mahindra.com");
            list.Add("kumari.swati@mahfin.com");
            //End Legal Team//

            //IT Team//
            //list.Add("vibhute.ravindra@mahfin.com");
            //list.Add("prajapati.hitesh2@mahfin.com");
            //list.Add("JOSHI.ASHISH3@mahindra.com");
            //End IT Team//
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return list;

    }

    public static List<string> GetMailIdsForConfirm(string SapCode, string CreatedBy)
    {
        List<string> list = new List<string>();
        DataTable dt = new DataTable();
        try
        {
            Sqlcmd = new SqlCommand();
            Sqlcmd.Connection = Connection.Conn_MMFSL_APP_LEGAL_PROCESS;
            Sqlcmd.CommandType = CommandType.StoredProcedure;
            Sqlcmd.CommandText = "usp_get_lgl_EmailsId";
            Sqlcmd.Parameters.Add(new SqlParameter("@SapCode", SapCode));
            Sqlcmd.Parameters.Add(new SqlParameter("@CreatedBy", CreatedBy));
            Sqlcmd.Parameters.Add(new SqlParameter("@Flag", "C"));// C: Confirm
            dt = DAL.GetDatatable(Sqlcmd);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["EMAILID"].ToString());
                }
            }
            //IT Team//
            list.Add("vibhute.ravindra@mahfin.com");
            list.Add("prajapati.hitesh2@mahfin.com");
            list.Add("JOSHI.ASHISH3@mahindra.com");
            //End IT Team//

            //Legal Team//
            list.Add("GARIMA.SUSHMITA@mahindra.com");
            list.Add("PANDEY.CHHAMA@mahindra.com");
            list.Add("kumari.swati@mahfin.com");
            //End Legal Team//

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return list;
    }
}