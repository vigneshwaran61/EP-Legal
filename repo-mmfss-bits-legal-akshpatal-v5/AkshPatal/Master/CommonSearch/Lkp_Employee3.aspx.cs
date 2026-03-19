using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.SessionState;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.MasterPage;
using System.Globalization;
using System.Web.Services;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;

namespace AkshPatal.Master.CommonSearch
{
    public partial class Lkp_Employee3 : System.Web.UI.Page
    {
        UserLoginBal UserLoginBal = new UserLoginBal();
        string Code = string.Empty;
        string Name = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["Code"] == null)
            {
                lblSearchType.Visible = true;
                hdnPageName.Value = "";
            }
            else
            {
                lblSearchType.Visible = false;
                hdnPageName.Value = Request.QueryString["Code"];
            }
            //lblSearchType.Text = "";
            //if (!string.IsNullOrEmpty(Convert.ToString(Session["SearchEmpType"])))
            //{
            //    lblSearchType.Visible = true;
            //    lblSearchType.Text = "Selected Entity Type :- " + Convert.ToString(Session["SearchEmpType"]);
            //}
            //else
            //{
            //    lblSearchType.Visible = false;
            //}
        }

        public bool Validate()
        {
            bool Res = true;
            try
            {
                if (ddlSearchType.SelectedValue == "2" && txtSearchText.Text == "" || txtSearchText.Text == null)
                {
                    lblMsg.Text = "Please Enter Name";
                    Res = false;
                }
                else if (ddlSearchType.SelectedValue == "1" && txtSearchText.Text == "" || txtSearchText.Text == null)
                {
                    lblMsg.Text = "Please Enter Code";
                    Res = false;
                }
                else if (ddlSearchType.SelectedValue == "0" && txtSearchText.Text == "" || txtSearchText.Text == null)
                {
                    lblMsg.Text = "Please Select Search Type";
                    Res = false;
                }
            }
            catch (Exception ee)
            {
                lblMsg.Text = ee.Message.ToString();
            }
            return Res;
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

                    if (Request.QueryString["Code"] == null)
                    {
                        DataTable dt = UserLoginBal.GetEmpList(Code, Name, ref Err);

                        if (dt.Rows.Count > 0 && dt != null)
                        {
                            lblMsg.Text = "";
                            gvEmpList.Visible = true;
                            gvEmpList.DataSource = dt;
                            gvEmpList.DataBind();

                            DataTable dt1 = UserLoginBal.GetRights(Code, ref Err);
                            Session["DTShowGrdVw"] = dt1;
                            DataTable dt2 = UserLoginBal.GetBranches(Code, ref Err);
                            Session["DTShowBranch"] = dt2;
                            DataTable dt3 = UserLoginBal.GetResourceBranches(Code, ref Err);
                            Session["DTShowResourceBranch"] = dt3;
                        }
                        else
                        {
                            lblMsg.Text = "Data Not Found for your input.";
                            gvEmpList.DataSource = null;
                            gvEmpList.Visible = false;
                        }
                    }
                    else
                    {
                        string TypeCode = Convert.ToString(Request.QueryString["Code"]);
                        DataTable dt = UserLoginBal.GetArbitratorList(Code, Name, TypeCode, ref Err);
                        if (dt.Rows.Count > 0 && dt != null)
                        {
                            lblMsg.Text = "";
                            gvEmpList.Visible = true;
                            gvEmpList.DataSource = dt;
                            gvEmpList.DataBind();
                        }
                        else
                        {
                            lblMsg.Text = "Data Not Found for your input.";
                            gvEmpList.DataSource = null;
                            gvEmpList.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}