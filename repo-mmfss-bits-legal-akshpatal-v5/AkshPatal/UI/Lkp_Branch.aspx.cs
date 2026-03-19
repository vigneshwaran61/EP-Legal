using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;

namespace AkshPatal.UI
{
    public partial class Lkp_Branch : System.Web.UI.Page
    {
        string Code = string.Empty;
        string Name = string.Empty;
        string NCLoginURL;
        CSOA_RecallBAL objbal = new CSOA_RecallBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Browser.Type.Contains("IE"))
            {
                if (Session["SysCode"] == null)
                {
                    NCLoginURL = ConfigurationManager.AppSettings["NCLoginURL"].ToString();
                    Response.Redirect(NCLoginURL);
                }
            }
            else
            {
                ViewState["PreviousPage"] = Request.UrlReferrer;
                if (ViewState["PreviousPage"] == null)
                {
                    Response.Redirect("~/Error/ErrorPage.aspx", false);
                    //CHANGES - 28-11-2022
                    //ExceptionLog.DefaultRoutes();
                    //Response.RedirectToRoute("Error");
                    return;
                }
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string Err = string.Empty;
                if (Validate())
                {
                    if (ddlSearchType.SelectedItem.Text == "Code")
                    {
                        Code = txtSearchText.Text;
                        Name = "";
                    }
                    else if (ddlSearchType.SelectedItem.Text == "Name")
                    {
                        Name = txtSearchText.Text;
                        Code = "";
                    }
                    else
                    {
                        Code = "";
                        Name = "";
                    }
                    DataTable dt = objbal.GetBranchesByState(Code, Name, ref Err);

                    if (dt.Rows.Count > 0)
                    {
                        lblMsg.Text = "";

                        gvEmpList.DataSource = dt;
                        gvEmpList.DataBind();
                    }
                    else
                    {
                        lblMsg.Text = "Data Not Found for your input.";
                    }
                }
            }
            catch (Exception ex)
            {


                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public bool Validate()
        {
            bool Res = true;
            try
            {
                if (ddlSearchType.SelectedValue == "2" && string.IsNullOrEmpty(txtSearchText.Text.Trim()))
                {
                    lblMsg.Text = "Please Enter Name";
                    Res = false;
                }
                else if (ddlSearchType.SelectedValue == "1" && string.IsNullOrEmpty(txtSearchText.Text.Trim()))
                {
                    lblMsg.Text = "Please Enter Code";
                    Res = false;
                }
                else if (ddlSearchType.SelectedValue == "0")
                {
                    lblMsg.Text = "Please Select Search Type";
                    Res = false;
                }
            }
            catch (Exception ee)
            {
                lblMsg.Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
            return Res;
        }
    }
}