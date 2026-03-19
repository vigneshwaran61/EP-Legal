using BusinessAnalysis;
using BusinessObject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AkshPatal.Transfer
{
    public partial class TransferCourtNameApproval : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        TransferCourtNameStatus objTransferCourtNameStatus = null;
        TransferCourtNameStatusBAL objTransferCourtNameStatusBAL = null;
        DataTable dt = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["msg"] != null)
            {
                System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
                lblMsg.Text = Convert.ToString(Request.QueryString["msg"]);
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Green;
            }

            BindGrid();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
            //((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);
        }


        protected void BindGrid()
        {
            TransferCourtNameStatusBO transcontractobj = new TransferCourtNameStatusBO();
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "1")
            {
                transcontractobj.HdrId = txtSearch.Text.Trim();
            }
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "2")
            {
                transcontractobj.nature_proc = txtSearch.Text.Trim();
            }
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "3")
            {
                transcontractobj.Transfrom = txtSearch.Text.Trim();
            }
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "4")
            {
                transcontractobj.TransTo = txtSearch.Text.Trim();
            }
            transcontractobj.CreatedBy = ((UserLogin)Session["objUserLogin"]).EntityID;
            //transcontractobj.CODE = "hdr";
            objTransferCourtNameStatusBAL = new TransferCourtNameStatusBAL();
            String Err = String.Empty;
            dt = objTransferCourtNameStatusBAL.GetReqContract(transcontractobj, ref Err);
            if (dt != null)
            {
                gvDataContract1.DataSource = dt;
                gvDataContract1.DataBind();
            }
            else
            {
                gvDataContract1.EmptyDataText = "No data found";
            }
        }

        protected void lnkBtn_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)(sender);
            string transCode = btn.CommandArgument;

            //string PageName = HttpContext.Current.Session["PageName"].ToString();

            //if (Debugger.IsAttached)
            //    PageName = PageName.Replace("/AkshPatal/", "/");
            //    PageName = PageName.Replace("TransferCourtNameApproval", "TransferCourtName");

            Response.Redirect("TransferCourtName.aspx?SeqCode=" + transCode + "&Appr=Approver");
        }

        protected void OnDataBound(object sender, EventArgs e)
        {
            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

            for (int i = 0; i < gvDataContract1.Columns.Count; i++)
            {
                TableHeaderCell cell = new TableHeaderCell();
                TextBox txtSearch = new TextBox();
                txtSearch.Attributes["placeholder"] = gvDataContract1.Columns[i].HeaderText;
                txtSearch.Attributes["id"] = gvDataContract1.Columns[i].HeaderText;
                txtSearch.CssClass = "search_textbox";
                cell.Controls.Add(txtSearch);
                row.Controls.Add(cell);
            }
            gvDataContract1.HeaderRow.Parent.Controls.AddAt(1, row);
        }

        protected void gvDataContract1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDataContract1.DataSource = dt;
            gvDataContract1.PageIndex = e.NewPageIndex;

            gvDataContract1.DataBind();
        }
    }
}