using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
////using Microsoft.ApplicationBlocks.Data;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class ValidContract : System.Web.UI.Page
    {
        UserLoginBAL2 UBAL = new UserLoginBAL2();
        UserLoginBO objuserlogin = new UserLoginBO();
        UploadContractDetailBO upload_contract_dtl = null;
        UploadContractDetailBAL upload_contract_dtl_BAL = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "";
                if (!IsPostBack)
                {
                    BindDropDown2();
                }
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        protected void BindDropDown2()
        {
            try
            {
                upload_contract_dtl_BAL = new UploadContractDetailBAL();
                upload_contract_dtl = new UploadContractDetailBO();
                DataTable dtType = upload_contract_dtl_BAL.Getyyyymm();

                if (dtType.Rows.Count > 0)
                {
                    ddlyyyymm.DataSource = dtType;
                    ddlyyyymm.DataTextField = "YYYYMM";
                    ddlyyyymm.DataValueField = "ID";
                    ddlyyyymm.DataBind();
                }

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
        protected void btn_Upload_Click(object sender, EventArgs e)
        {
            string Err = string.Empty;
            upload_contract_dtl = new UploadContractDetailBO();
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            try
            {
                if (ddlyyyymm.SelectedIndex != 0)
                {
                    upload_contract_dtl.yyyymm = ddlyyyymm.SelectedItem.Text;
                    DataTable dt = new DataTable();
                    dt = upload_contract_dtl_BAL.GetvalidContracts(upload_contract_dtl, ref Err);
                    if (dt.Rows.Count > 0)
                    {
                        //Create a dummy GridView
                        GridView GridView1 = new GridView();
                        GridView1.AllowPaging = false;
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                        Response.Clear();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition",
                            "attachment;filename=ValidContracts.xls");
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.ms-excel";
                        StringWriter sw = new StringWriter();
                        HtmlTextWriter hw = new HtmlTextWriter(sw);
                        GridView1.RenderControl(hw);
                        Response.Output.Write(sw.ToString());
                        Response.Flush();
                        Response.End();
                    }
                    else
                    {
                        ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                        ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                        ((UpdatePanel)this.Master.FindControl("update")).Update();
                    }
                }
                else
                {
                    ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Year.";
                }
            }

            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
               // throw ex;
            }
        }
    }
}