using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BusinessAnalysis;
using BusinessObject;


namespace AkshPatal.UI
{
    public partial class viewContractdetails : System.Web.UI.Page
    {
        clsLegal objclsLegalBal = new clsLegal();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
               ExceptionLog.LogException(ex, ex.Source);
            }
           
        }
        public void BindGrid()
        {
            try
            {
                int Status = Convert.ToInt16(Session["Status"]);
                string strStateCode = Convert.ToString(Session["StateCode"]);
                string strStateName = Convert.ToString(Session["StateName"]);
                string strBranchCode = Convert.ToString(Session["BranchCode"]);
                DataSet ds = new DataSet();
                ds = objclsLegalBal.GetCountDetails(strStateCode.Trim(), strStateName.Trim(), strBranchCode.Trim());
                if (Status == 1)
                {
                    lblHeader.Text = "Age greate then 12";
                    gvContractdtl.DataSource = ds.Tables[0];
                    gvContractdtl.DataBind();
                }
                else if (Status == 2)
                {
                    lblHeader.Text = "BD";
                    gvContractdtl.DataSource = ds.Tables[1];
                    gvContractdtl.DataBind();
                }
                else if (Status == 3)
                {
                    lblHeader.Text = "DL";
                    gvContractdtl.DataSource = ds.Tables[2];
                    gvContractdtl.DataBind();
                }


            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
    }
}