using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class MonthWiseBranchAlloc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    //ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                    //ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                    GetMonthYear();
                    // GetReportDetails();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        void GetReportDetails()
        {
            try
            {
                panBranch.Visible = true;
                panEmployee.Visible = true;
                ReportBO rbo = new ReportBO();
                rbo.MonthId = ddlMonth.SelectedValue.ToString();
                rbo.Year = ddlYear.SelectedValue.ToString();
                ReportBAL objBAL = new ReportBAL();
                string Err = string.Empty;
                DataSet ds = new DataSet();
                ds = objBAL.GetDetailsForReport(rbo, ref Err);
                if (ds.Tables.Count > 0)
                {
                    //panBranch.Width = Unit.Pixel(450);
                    //panBranch.Width = Unit.Pixel(600);
                    //panBranch.BackColor = System.Drawing.Color.Silver; // .FromName("#00B300");
                    grvBranches.DataSource = ds.Tables[0];
                    grvBranches.DataBind();

                    //panEmployee.Width = Unit.Pixel(490);
                    //panEmployee.Width = Unit.Pixel(600);
                    //panEmployee.BackColor = System.Drawing.Color.Silver;
                    grvEmployees.DataSource = ds.Tables[1];
                    grvEmployees.DataBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlMonth.SelectedIndex != 0 && ddlYear.SelectedIndex != 0)
                {
                    GetReportDetails();
                }
                else
                {
                    Label lblErr = (Label)Master.FindControl("lblErrormsg");
                    lblErr.ForeColor = Color.Red;
                    lblErr.Text = "Select Month And Year Both.";
                    ((UpdatePanel)this.Master.FindControl("update")).Update();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        void GetMonthYear()
        {
            try
            {
                DataSet dsmonth = new DataSet();
                ReportBAL rbal = new ReportBAL();
                string Err = string.Empty;
                dsmonth = rbal.GetMonthYear(ref Err);
                if (dsmonth.Tables.Count > 0)
                {
                    ddlMonth.DataValueField = "f_MonthID";
                    ddlMonth.DataTextField = "f_Month";
                    ddlMonth.DataSource = dsmonth.Tables[0];
                    ddlMonth.DataBind();
                    ddlMonth.Items.Insert(0, "--Please Select--");

                    ddlYear.DataValueField = "f_Year";
                    ddlYear.DataTextField = "f_Year";
                    ddlYear.DataSource = dsmonth.Tables[1];
                    ddlYear.DataBind();
                    ddlYear.Items.Insert(0, "--Please Select--");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
    }
}