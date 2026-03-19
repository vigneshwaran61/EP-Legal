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
    public partial class TransferCourtNameStatus : System.Web.UI.Page
    {
        UserLogin objUserLogin = new UserLogin();
        TransferCourtNameStatus objTransferCourtNameStatus = null;
        TransferCourtNameStatusBAL objTransferCourtNameStatusBAL = null;
        DataTable dt = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            BindGrid();
            objUserLogin = (UserLogin)Session["objUserLogin"];
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnEdit")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnSave")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnAdd")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnReport")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnCancel")).Enabled = false;
            ((LinkButton)Page.Master.FindControl("ucButton1").FindControl("BtnHelp")).Enabled = false;
            ((AkshPatal.MasterPage.AkshPatal)this.Master).SearchBtnClicked += new AkshPatal.MasterPage.AkshPatal.MstActionBtnClick(Master_SearchBtnClicked);
        }


        protected void BindGrid()
        {
            System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
            TransferCourtNameStatusBO transcourtnmobj = new TransferCourtNameStatusBO();
            if(txtSearch.Text!="" && ddlSearch.SelectedIndex.ToString() == "1")
            {
                transcourtnmobj.HdrId = txtSearch.Text.Trim();
            }
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "2")
            {
                transcourtnmobj.nature_proc = txtSearch.Text.Trim();
            }     
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "3")
            {
                transcourtnmobj.Transfrom = txtSearch.Text.Trim();
            }
            if (txtSearch.Text != "" && ddlSearch.SelectedIndex.ToString() == "4")
            {
                transcourtnmobj.TransTo = txtSearch.Text.Trim();
            }
            transcourtnmobj.CreatedBy = ((UserLogin)Session["objUserLogin"]).EntityID;
            transcourtnmobj.CODE = "hdr";
            objTransferCourtNameStatusBAL = new TransferCourtNameStatusBAL();
            String Err = String.Empty;
            dt = objTransferCourtNameStatusBAL.GetTransCourtName(transcourtnmobj, ref Err);
            if(dt!=null)
            {
                gvDataContract.DataSource = dt;
                gvDataContract.DataBind();
            }
            else
            {
                gvDataContract.EmptyDataText = "No data found";
                lblMsg.Text = "Data Not Found for your input.";

            }
        }

        protected void lnkBtn_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)(sender);
            string transCode = btn.CommandArgument;

            //string PageName = HttpContext.Current.Session["PageName"].ToString();

            //if (Debugger.IsAttached)
            //    PageName = PageName.Replace("/AkshPatal/", "/");
                //PageName = PageName.Replace("TransferCourtNameStatus", "TransferCourtName");

            Response.Redirect("TransferCourtName.aspx?SeqCode=" + transCode);
        }

        protected void Master_SearchBtnClicked(object sender, EventArgs e)
        {
            try
            {
                if (Validate())
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        protected bool Validate()
        {
            System.Web.UI.WebControls.Label lblMsg = ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg"));
            if (ddlSearch.SelectedIndex.ToString() == "0")
            {
                lblMsg.Text = "Please select type";
                return false;
            }
            if(txtSearch.Text == "")
            {
                lblMsg.Text = "Please give input";
                return false;
            }
            return true;
        }

        protected void OnDataBound(object sender, EventArgs e)
        {
            GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

            for (int i = 0; i < gvDataContract.Columns.Count; i++)
            {
                TableHeaderCell cell = new TableHeaderCell();
                TextBox txtSearch = new TextBox();
                txtSearch.Attributes["placeholder"] = gvDataContract.Columns[i].HeaderText;
                txtSearch.Attributes["id"] = gvDataContract.Columns[i].HeaderText;
                txtSearch.CssClass = "search_textbox";
                cell.Controls.Add(txtSearch);
                row.Controls.Add(cell);
            }
            gvDataContract.HeaderRow.Parent.Controls.AddAt(1, row);
        }

        protected void gvDataContract_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDataContract.DataSource = dt;
            gvDataContract.PageIndex = e.NewPageIndex;

            gvDataContract.DataBind();
        }
    }
}