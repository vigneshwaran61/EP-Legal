using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Services.Protocols;
using DatabaseAccess;

namespace AkshPatal
{
    /// <summary>
    /// Summary description for WebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class WebService : System.Web.Services.WebService
    {

        //[WebMethod]
        //public string HelloWorld() {
        //    return "Hello World";
        //}

        string strConn = ConfigurationManager.AppSettings["ConnectionString"].ToString();

        [WebMethod(Description = "Per session Hit Counter", EnableSession = true)]
        public List<string> SearchState(string prefixText, int count)
        {
            DBConnect objDbconnect = new DBConnect();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = strConn;
                //ConfigurationManager.ConnectionStrings["strConn"].ConnectionString;
                string EntityID = Convert.ToString(Session["SapCode"]);

                //  EntityID = "24002012";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_Get_LegalStateHead";
                    cmd.Parameters.AddWithValue("@SearchText", prefixText);
                    cmd.Parameters.AddWithValue("@strentityId", EntityID);
                    cmd.Connection = conn;
                    conn.Open();
                    List<string> States = new List<string>();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string strStatedtl = sdr["StateID"].ToString() + "|" + sdr["StateCode"].ToString();
                                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(sdr["StateName"].ToString(), strStatedtl);
                                States.Add(item);
                            }
                        }
                        else
                        {
                            string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("State not Exsist", "0|0");
                            States.Add(item);
                        }
                    }
                    conn.Close();
                    return States;
                }
            }
        }
        [WebMethod(Description = "Per session Hit Counter", EnableSession = true)]
        public List<string> SearchAllState(string prefixText, int count)
        {
            DBConnect objDbconnect = new DBConnect();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = strConn;
                //ConfigurationManager.ConnectionStrings["strConn"].ConnectionString;
                string EntityID = Convert.ToString(Session["SapCode"]);

                //  EntityID = "24002012";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_Get_AllLegalStateHead";
                    cmd.Parameters.AddWithValue("@SearchText", prefixText);

                    cmd.Connection = conn;
                    conn.Open();
                    List<string> States = new List<string>();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string strStatedtl = sdr["StateID"].ToString() + "|" + sdr["StateCode"].ToString();
                                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(sdr["StateName"].ToString(), strStatedtl);
                                States.Add(item);
                            }
                        }
                        else
                        {
                            string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("State not Exsist", "0|0");
                            States.Add(item);
                        }
                    }
                    conn.Close();
                    return States;
                }
            }
        }
        [WebMethod(Description = "Per session Hit Counter", EnableSession = true)]
        public List<string> SearchBranch(string prefixText, int count)
        {
            DBConnect objDbconnect = new DBConnect();
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                //conn.ConnectionString = objDbconnect.GetConnectionString_legal_Live();
                //  conn = ConfigurationManager.ConnectionStrings["strConn"].ToString();
                using (SqlCommand cmd = new SqlCommand())
                {
                    string strsStateCode = Session["StateCode"].ToString();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_Get_GetBrancheforAutoComplete";
                    cmd.Parameters.AddWithValue("@ParentKey", strsStateCode);
                    cmd.Parameters.AddWithValue("@SearchText", prefixText);
                    cmd.Connection = conn;
                    conn.Open();
                    List<string> Branchs = new List<string>();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {

                                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(sdr["BranchName"].ToString(), sdr["BranchCode"].ToString());
                                Branchs.Add(item);
                            }
                        }
                        else
                        {
                            string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Branch not Exsist", "0|0");
                            Branchs.Add(item);
                        }
                    }
                    conn.Close();
                    return Branchs;
                }
            }
        }
        [WebMethod(Description = "Per session Hit Counter", EnableSession = true)]
        public List<string> SearchBranchByEmp(string prefixText, int count)
        {
            DBConnect objDbconnect = new DBConnect();
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    string strsStateCode = Session["StateCode"].ToString();
                    string strsEmpCode = Convert.ToString(Session["EmpCode"]);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_Get_GetBranchforGrid";
                    cmd.Parameters.AddWithValue("@EmpCode", strsEmpCode);
                    cmd.Parameters.AddWithValue("@ParentKey", strsStateCode);
                    cmd.Parameters.AddWithValue("@SearchCode", prefixText);
                    cmd.Connection = conn;
                    conn.Open();
                    List<string> Branchs = new List<string>();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {

                                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(sdr["BranchName"].ToString(), sdr["BranchCode"].ToString());
                                Branchs.Add(item);
                            }
                        }
                        else
                        {
                            string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Branch not Exsist", "0|0");
                            Branchs.Add(item);
                        }
                    }
                    conn.Close();
                    return Branchs;
                }
            }
        }
    }
}
