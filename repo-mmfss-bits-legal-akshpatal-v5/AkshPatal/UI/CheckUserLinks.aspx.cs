using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccessLayer;
using BusinessAnalysis;
using System.Data;
using BusinessObject;
using System.Drawing;

namespace AkshPatal.UI
{
    public partial class CheckUserLinks : System.Web.UI.Page
    {
        CheckUserLinksDAL CULDAL = new CheckUserLinksDAL();
        CheckUserLinksBAL CULBAL = new CheckUserLinksBAL();


        protected void Page_Load(object sender, EventArgs e)
        {
            try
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

                if (!IsPostBack)
                {
                    BindApplicationddl();
                    pnlLinkDetails.Visible = false;

                }
            }
            catch (Exception ex)
            {

                ExceptionLog.LogException(ex, ex.Source);
            }

        }



        public void BindApplicationddl()
        {
            try
            {
                ddlApplication.DataSource = CULBAL.ComboBind_CallCategory();
                ddlApplication.DataTextField = "AppName";
                ddlApplication.DataValueField = "AppCode";
                ddlApplication.DataBind();
                ddlApplication.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void ddlApplication_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                tvMenues.Nodes.Clear();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }


        public void BindTree()
        {
            try
            {
                tvMenues.Nodes.Clear();

                Label _SapCode = ((Label)Page.Master.FindControl("lblcode"));
                string SapCode = _SapCode.Text;

                DataSet dsMainModule = CULBAL.GetModuleName(ddlApplication.SelectedValue, hdn_Code.Value);

                if (dsMainModule.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsMainModule.Tables[0].Rows.Count; i++)
                    {
                        TreeNode ParentNode = new TreeNode();
                        ParentNode.Text = dsMainModule.Tables[0].Rows[i]["MainModName"].ToString();

                        string MainModCode = dsMainModule.Tables[0].Rows[i]["MainModCode"].ToString();
                        tvMenues.Nodes.Add(ParentNode);

                        DataSet dsLinkDetails = CULBAL.GetLinkDetails(MainModCode, hdn_Code.Value);
                        for (int j = 0; j < dsLinkDetails.Tables[0].Rows.Count; j++)
                        {
                            TreeNode ChildNode = new TreeNode();
                            ChildNode.Text = "> " + dsLinkDetails.Tables[0].Rows[j]["SubModName"].ToString(); ;
                            ParentNode.ChildNodes.Add(ChildNode);
                        }
                    }
                    tvMenues.ExpandAll();
                    pnlLinkDetails.Visible = true;
                }
                else
                {
                    Response.Write("<script>alert('User does not have Menus for this Application!!')</script>");
                    pnlLinkDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                BindTree();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void lnkSelect_Click(object sender, EventArgs e)
        {
            try
            {
                tvMenues.Nodes.Clear();
                pnlLinkDetails.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }






    }
}