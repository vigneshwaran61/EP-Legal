using System;
using System.Collections.Generic;
using System.Data;
using BusinessObject;
using System.Web.Services;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using AkshPatal.App_Code.DAL;
using System.Web;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using BusinessAnalysis;

namespace AkshPatal.Transaction.CaseTracking
{
    public partial class NonContractCaseInformationEntry : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        Common objCommon = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            MaserEventDefination();
            ViewState["PreviousPage"] = Request.UrlReferrer;
            if (ViewState["PreviousPage"] == null)
            {
                Response.Redirect("~/Error/ErrorPage.aspx");
                //ExceptionLog.DefaultRoutes();
                //Response.RedirectToRoute("Error");
                return;
            }
            Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["Event"]) == " : Add")
                {
                    hdnAction.Value = "Add";
                    lblFormName.Text = "Non Contract Case - Add";
                }
                else if (Convert.ToString(Session["Event"]) == " : Edit")
                {
                    hdnAction.Value = "Edit";
                    Session["CaseNo"] = Request.QueryString["SeqCode"];
                    string Err = string.Empty;
                    lblFormName.Text = "Non Contract Case - Add";
                    UserLogin objUserLogin = new UserLogin();
                    objUserLogin = (UserLogin)Session["objUserLogin"];
                    string RowId = Convert.ToString(Session["CaseNo"]);
                    //Bind_noncasedtl(RowId);
                }
                else
                {
                    Session["Event"] = "";
                    Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                }
                //try
                //{
                //    Session["Event"] = "";
                //    ExceptionLog.DefaultRoutes();
                //    Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
                //}
                //catch (Exception ex)
                //{
                //    ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                //    ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message.ToString();
                //    ExceptionLog.LogException(ex, ex.Source);
                //}
            }
        }

        private static List<DDLCommonBO> BindDDLBranch(DataTable dt)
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



        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
        public static string Get_Jurisdictionbranch1()
        {

            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();
            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.Get_Jurisdictionbranch())
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {

                        res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Success", Data = BindDDLBranch(dataSet.Tables[0]) });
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
        public static string Insert_NonContractCase(ContractDetails contractDetails)
        {
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();

            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.Insert_NonContractCase1(contractDetails))
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0][0].ToString() == "1")
                        {
                            res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Created Successfully : ", Data = dataSet.Tables[0].Rows[0][1].ToString() });
                        }
                        else if (dataSet.Tables[0].Rows[0][0].ToString() == "2")
                        {
                            res = new JavaScriptSerializer().Serialize(new { Status = "2", Message = "Already Exist", Data = dataSet.Tables[0].Rows[0][1].ToString() });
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

        [WebMethod]
        public static string GetCustomers()
        {
            string RowId = Convert.ToString(HttpContext.Current.Session["CaseNo"]);

            string Err = string.Empty;
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();
            try
            {
                using (DataSet ds = objNonContractCaseDAL.GetNonContractCase(RowId, ref Err))
                {
                    return ds.GetXml();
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
        public static string Update_NonContractCase(ContractDetails contractDetails)
        {
            string RowId = Convert.ToString(HttpContext.Current.Session["CaseNo"]);
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();

            try
            {
                int result = 0;
                result = objNonContractCaseDAL.Update_NonContractCase1(contractDetails);


                if (result > 0)
                {
                    res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Updated Successfully", Data = HttpContext.Current.Session["CaseNo"] });
                }
                else
                {
                    throw new Exception("Something went wrong");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                res = new JavaScriptSerializer().Serialize(new { Status = "0", Message = "Something went wrong", Language_Code = string.Empty });
            }
            return res;
        }


        public void MaserEventDefination()
        {
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;

            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSearch")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
        }

        protected void Master_AddBtnClicked(object sender, EventArgs e)
        {
            try
            {
                Label lblFormName = Page.Master.FindControl("lblFormName") as Label;
                lblFormName.Text = "Hearing Details - Add";
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }

        }

        public List<DDLCommonBO> BindDDL(DataTable dt)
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
        public class DDLCommonBO
        {
            public string Code;
            public string Dec;
        }

        private static List<DDLCommonBO> BindNature(DataTable dt)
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

        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
        public static string Get_NatureProceeding()
        {
            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();
            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.GetNatureProceeding())
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {

                        res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Success", Data = BindNature(dataSet.Tables[0]) });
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

        public static List<DDLCommonBO> BindCaseFiledBy(DataTable dt)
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

        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
        public static string Get_CaseFiledBy()
        {
            

            string res = string.Empty;
            NonContractCaseDAL objNonContractCaseDAL = new NonContractCaseDAL();
            try
            {
                using (DataSet dataSet = objNonContractCaseDAL.GetCaseFiledBy())
                {
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {

                        res = new JavaScriptSerializer().Serialize(new { Status = "1", Message = "Success", Data = BindCaseFiledBy(dataSet.Tables[0]) });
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Session["Event"] = "";
            Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
            //ExceptionLog.DefaultRoutes();
            //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["Event"] = "";
            //changes - 28-11-2022
            Response.Redirect("~/Master/CommonSearchs.aspx?msg=" + ((Label)Page.Master.FindControl("lblErrormsg")).Text, false);
            //ExceptionLog.DefaultRoutes();
            //Response.RedirectToRoute("CommonSearch", new { msg = ((Label)Page.Master.FindControl("lblErrormsg")).Text });
        }
    }
}