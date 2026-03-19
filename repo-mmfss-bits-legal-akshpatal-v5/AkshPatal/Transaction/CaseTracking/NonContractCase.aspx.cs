using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using BusinessAnalysis;
using BusinessObject;
using System.Web.UI;
using System.Web.UI.WebControls;
using AkshPatal.App_Code.DAL;
using AkshPatal.App_Code;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class NonContractCase : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                //CHANGES - 28-11-2022
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                Response.Redirect("~/Error/ErrorPage.aspx");
                return;
            }
        }
        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
        public static string Get_Jurisdictionbranch()
        {
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();
            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.Get_Jurisdictionbranch())
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {

                        res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Success", Data = Utility.BindDDL(dataSet.Tables[0]) });
                    }
                    else
                    {
                        res = new JavaScriptSerializer().Serialize(new { Status = "0", Message = "Fail", Data = string.Empty });
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                res = new JavaScriptSerializer().Serialize(new { Status = "0", Message = "Some thing went wrong", Language_Code = string.Empty });
            }
            return res;
        }

        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = false, ResponseFormat = ResponseFormat.Json)]
        public static string Insert_NonContractCase(string[] _steparMain)
        {
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();

            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.Insert_NonContractCase(_steparMain))
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0][0].ToString() == "1")
                        {
                            res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Created Successfully, Code : ", Data = dataSet.Tables[0].Rows[0][1].ToString() });
                        }
                        else
                        {
                            throw new Exception(dataSet.Tables[0].Rows[0][1].ToString());
                        }
                    }
                    else
                    {
                        throw new Exception("Something went wrong");
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                res = new JavaScriptSerializer().Serialize(new { Status = "0", Message = "Something went wrong", Language_Code = string.Empty });
            }
            return res;
        }


        public class Utility
        {
            public static List<DDLCommonBO> BindDDL(DataTable dt)
            {
                List<DDLCommonBO> ListDDLCommonBO = new List<DDLCommonBO>();
                foreach (DataRow dr in dt.Rows)
                {
                    DDLCommonBO objDDLCommonBO = new DDLCommonBO();
                    objDDLCommonBO.Code = dr[0].ToString();
                    objDDLCommonBO.Dec = dr[1].ToString();
                    ListDDLCommonBO.Add(objDDLCommonBO);
                }

                return ListDDLCommonBO;
            }
        }
        public class DDLCommonBO
        {
            public string Code;
            public string Dec;
        }
    }
}