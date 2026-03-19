using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BusinessAnalysis;

namespace AkshPatal.Master.CommonSearch
{
    public partial class LookUp : System.Web.UI.Page
    {
        string Code = string.Empty;
        string Name = string.Empty;
        LookUpBAL objLookUpBAL = new LookUpBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!IsPostBack)
            //{
            //    Response.AddHeader("Cache-control", "no-store, must-revalidate,private,no-cache");
            //    Response.AddHeader("Pragma", "no-cache");
            //    Response.AddHeader("Expires", "0");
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
                    DataTable dt = objLookUpBAL.GetCaseStage(Code, Name, ref Err);

                    if (dt.Rows.Count > 0 && dt != null)
                    {
                        lblMsg.Text = string.Empty;
                        gvCaseStage.Visible = true;
                        gvCaseStage.DataSource = dt;
                        gvCaseStage.DataBind();
                    }
                    else
                    {
                        lblMsg.Text = "Data Not Found for your input.";
                        gvCaseStage.DataSource = null;
                        gvCaseStage.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = ex.Message.ToString();
            }
        }
    }
}