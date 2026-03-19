using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Configuration;
//using BITSBindDatatoGrid;
using DatabaseAccess;
using System.Text;
using System.Drawing;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class LegalPortfolioEntry : System.Web.UI.Page
    {
        LegalPortfolioBAL objLegalPortfolioBAL = new LegalPortfolioBAL();
        UserLoginBO objUserLoginBO = null;
        LegalPortfolioBO objLegalPortfolioBO = new LegalPortfolioBO();
        string Err = string.Empty;
        string MasterType = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                MaserEventDefination();
                SetMenuBarButtons(false, false, true, false, false, false, false);
                if (!IsPostBack)
                {
                    BindVisited();
                    BindVehichle();
                    BindBorrowerAvailable();
                    BindPotential();
                    BindImmovableProperty();
                    BindGender();
                    BindSourceOfIncome();
                    BindAwardPassed();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        void SetMenuBarButtons(bool btnEdit, bool btnReport, bool btnSave, bool btnCancel, bool btnHelp, bool btnAdd, bool btnSearch)
        {
            try
            {
                ((LinkButton)Page.Master.FindControl("uc").FindControl("BtnEdit")).Enabled = btnEdit;
                ((LinkButton)Page.Master.FindControl("uc").FindControl("BtnSave")).Enabled = btnSave;
                ((LinkButton)Page.Master.FindControl("uc").FindControl("BtnCancel")).Enabled = btnCancel;
                ((LinkButton)Page.Master.FindControl("uc").FindControl("BtnAdd")).Enabled = btnAdd;
                ((LinkButton)Page.Master.FindControl("uc").FindControl("BtnSearch")).Enabled = btnSearch;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public void MaserEventDefination()
        {
            try
            {
                MasterPage.LegalMaster2 master = (MasterPage.LegalMaster2)this.Master;
                //MasterPage2_LegalMaster2 master = (Master).this.Master;
                master.SaveBtnClicked += new MasterPage.LegalMaster2.MstActionBtnClick(master_SaveBtnClicked);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        public void BindVisited()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "VISIT";
                dTable = objLegalPortfolioBAL.GetVisited(MasterType);
                ddlVisited.DataSource = dTable;
                ddlVisited.DataTextField = "ValueName";
                ddlVisited.DataValueField = "ValueCode";
                ddlVisited.DataBind();

                // ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindVehichle()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "VEHI";
                dTable = objLegalPortfolioBAL.GetVehichle(MasterType);

                ddlVehicleAvailable.DataSource = dTable;
                ddlVehicleAvailable.DataTextField = "ValueName";
                ddlVehicleAvailable.DataValueField = "ValueCode";
                ddlVehicleAvailable.DataBind();

                // ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindBorrowerAvailable()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "BROW";
                dTable = objLegalPortfolioBAL.GetBorrower(MasterType);

                ddlBorrowerAvailable.DataTextField = "ValueName";
                ddlBorrowerAvailable.DataValueField = "ValueCode";
                ddlBorrowerAvailable.DataSource = dTable;
                ddlBorrowerAvailable.DataBind();
                //ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindPotential()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "POTN";
                dTable = objLegalPortfolioBAL.GetPotential(MasterType);
                ddlPotential.DataSource = dTable;
                ddlPotential.DataTextField = "ValueName";
                ddlPotential.DataValueField = "ValueCode";

                ddlPotential.DataBind();
                //  ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindImmovableProperty()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "IMMO";
                dTable = objLegalPortfolioBAL.GetImmovableProperty(MasterType);
                ddlImmovableProperty.DataSource = dTable;
                ddlImmovableProperty.DataTextField = "ValueName";
                ddlImmovableProperty.DataValueField = "ValueCode";

                ddlImmovableProperty.DataBind();
                // ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindGender()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "GEN";
                dTable = objLegalPortfolioBAL.GetGender(MasterType);

                ddlGender.DataSource = dTable;
                ddlGender.DataTextField = "ValueName";
                ddlGender.DataValueField = "ValueCode";
                ddlGender.DataBind();

                //ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindSourceOfIncome()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "SOI";
                dTable = objLegalPortfolioBAL.GetSourceOfIncome(MasterType);

                ddlSourceOfIncome.DataSource = dTable;
                ddlSourceOfIncome.DataTextField = "ValueName";
                ddlSourceOfIncome.DataValueField = "ValueCode";

                ddlSourceOfIncome.DataBind();
                ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        public void BindAwardPassed()
        {
            string Err = string.Empty;
            DataTable dTable = new DataTable();

            try
            {
                MasterType = "AWD";
                dTable = objLegalPortfolioBAL.GetAwardPassed(MasterType);

                ddlAwardPassed.DataSource = dTable;
                ddlAwardPassed.DataTextField = "ValueName";
                ddlAwardPassed.DataValueField = "ValueCode";
                ddlAwardPassed.DataBind();
                //ddlSourceOfIncome.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ee)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ee.Message.ToString();

                ExceptionLog.LogException(ee, ee.Source);
            }
        }

        protected void master_SaveBtnClicked(object sender, EventArgs e)
        {
            try
            {
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                bool res = Valid();
                if (res)
                {
                    objLegalPortfolioBO.ContractNo = txtContractNo.Text.ToString().Trim();
                    objLegalPortfolioBO.Visited = ddlVisited.SelectedItem.Text;//ddlVisited.SelectedValue;
                    objLegalPortfolioBO.VehicleAvailable = ddlVehicleAvailable.SelectedItem.Text;//ddlVehicleAvailable.SelectedValue;
                    objLegalPortfolioBO.BorrowerAvailable = ddlBorrowerAvailable.SelectedItem.Text;//ddlBorrowerAvailable.SelectedValue;
                    objLegalPortfolioBO.AddressChanged = "";//ddlAddress.SelectedValue;
                    //if (ddlAddress.SelectedValue == "Borrower")
                    //{
                    //    if (txtBorrowerAddress.Text == "")
                    //    {
                    //        MessageUpdate(Color.Blue, "Please enter New Address Of Borrower");
                    //        return;
                    //    }
                    //    else
                    //    {
                    //        objLegalPortfolioBO.BorrowerAddress = txtBorrowerAddress.Text.ToString().Trim();
                    //        objLegalPortfolioBO.GuarantorAddress = "";
                    //    }
                    //}
                    //if (ddlAddress.SelectedValue == "Guarantor")
                    //{
                    //    if (txtGuarantorAddress.Text == "")
                    //    {
                    //        MessageUpdate(Color.Blue, "Please enter New Address Of Guarantor");
                    //        return;
                    //    }
                    //    else
                    //    {
                    //        objLegalPortfolioBO.BorrowerAddress = "";
                    //        objLegalPortfolioBO.GuarantorAddress = txtGuarantorAddress.Text.ToString().Trim();
                    //    }
                    //}
                    objLegalPortfolioBO.BorrowerAddress = txtBorrowerAddress.Text.ToString().Trim();
                    objLegalPortfolioBO.GuarantorAddress = txtGuarantorAddress.Text.ToString().Trim();
                    objLegalPortfolioBO.Potential = ddlPotential.SelectedItem.Text;//ddlPotential.SelectedValue;
                    objLegalPortfolioBO.ImmovableProperty = ddlImmovableProperty.SelectedItem.Text;//ddlImmovableProperty.SelectedValue;
                    objLegalPortfolioBO.Gender = ddlGender.SelectedItem.Text; //ddlGender.SelectedValue;
                    objLegalPortfolioBO.SourceOfIncome = ddlSourceOfIncome.SelectedItem.Text;
                    objLegalPortfolioBO.AwardPassed = ddlAwardPassed.SelectedItem.Text; //ddlAwardPassed.SelectedValue;

                    objLegalPortfolioBO.CreatedID = objUserLoginBO.EntityCode;
                    objLegalPortfolioBO.CreatedType = objUserLoginBO.EntityType;
                    objLegalPortfolioBO.CreatedBy = objUserLoginBO.CreatedBy;
                    objLegalPortfolioBO.CreatedByUName = objUserLoginBO.CreatedByUname;
                    objLegalPortfolioBO.CreatedIP = Request.UserHostAddress;

                    objLegalPortfolioBO.SessionID = objUserLoginBO.SessionId;
                    objLegalPortfolioBO.FormIDCode = HttpContext.Current.Session["FormIDCode"].ToString();

                    int result = objLegalPortfolioBAL.Insert_LegalPortfolio_Entry(objLegalPortfolioBO, ref Err);
                    if (result != 0)
                    {
                        MessageUpdate(Color.Blue, "Portfolio for the Contract " + txtContractNo.Text.ToString().Trim() + "  saved successfully");
                        Reset();

                    }
                    else
                    {
                        MessageUpdate(Color.Blue, Err);

                    }

                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }


        protected void MessageUpdate(Color objColor, string msg)
        {
            try
            {
                Label lblErr = (Label)Master.FindControl("lblErrormsg");
                lblErr.ForeColor = objColor;
                lblErr.Text = msg;
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        public bool Valid()
        {
            try
            {
                bool res = true;
                if (txtContractNo.Text == "")
                {
                    MessageUpdate(Color.Blue, "Please enter Contract No.");
                    return false;
                }
                DataTable dtExists = objLegalPortfolioBAL.CheckContractExists(txtContractNo.Text.Trim());

                if (Convert.ToString(dtExists.Rows[0][0]) == "0")
                {
                    MessageUpdate(Color.Blue, "Contract No does not exists");
                    return false;

                }
                if (ddlVisited.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Visited");
                    return false;
                }
                if (ddlVehicleAvailable.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Vehicle Available");
                    return false;
                }
                if (ddlBorrowerAvailable.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Borrower Available on the same");
                    return false;
                }
                //if (ddlAddress.SelectedValue == "0")
                //{
                //    MessageUpdate(Color.Blue, "Please If Address changed");
                //    res = false;
                //}
                if (ddlPotential.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Potential");
                    //res = false;
                    return false;
                }
                if (ddlImmovableProperty.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Immovable Property");
                    return false;
                }
                if (ddlGender.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Gender");
                    return false;
                }
                if (ddlSourceOfIncome.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Source Of Income");
                    return false;
                }
                if (ddlAwardPassed.SelectedValue == "0")
                {
                    MessageUpdate(Color.Blue, "Please select Award Passed");
                    return false;
                }
                return res;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;

            }
        }
        protected void ddlAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlAddress.SelectedValue == "0")
            //{
            //    TRBorrowerAddress.Visible = false;
            //    TRGuarantorAddress.Visible = false;
            //}
            //if (ddlAddress.SelectedValue == "Borrower")
            //{
            //    TRBorrowerAddress.Visible = true;
            //    TRGuarantorAddress.Visible = false;
            //}
            //if (ddlAddress.SelectedValue == "Guarantor")
            //{
            //    TRBorrowerAddress.Visible = false;
            //    TRGuarantorAddress.Visible = true;
            //}
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objUserLoginBO = (UserLoginBO)Session["UserLogin"];
                bool res = Valid();
                if (res)
                {
                    objLegalPortfolioBO.ContractNo = txtContractNo.Text.ToString().Trim();
                    objLegalPortfolioBO.Visited = ddlVisited.SelectedValue;
                    objLegalPortfolioBO.VehicleAvailable = ddlVehicleAvailable.SelectedValue;
                    objLegalPortfolioBO.BorrowerAvailable = ddlBorrowerAvailable.SelectedValue;
                    objLegalPortfolioBO.AddressChanged = ddlAddress.SelectedValue;
                    //if (ddlAddress.SelectedValue == "Borrower")
                    //{
                    //    if (txtBorrowerAddress.Text == "")
                    //    {
                    //        MessageUpdate(Color.Blue, "Please enter New Address Of Borrower");
                    //        return;
                    //    }
                    //    else
                    //    {
                    //        objLegalPortfolioBO.BorrowerAddress = txtBorrowerAddress.Text.ToString().Trim();
                    //        objLegalPortfolioBO.GuarantorAddress = "";
                    //    }
                    //}
                    //if (ddlAddress.SelectedValue == "Guarantor")
                    //{
                    //    if (txtGuarantorAddress.Text == "")
                    //    {
                    //        MessageUpdate(Color.Blue, "Please enter New Address Of Guarantor");
                    //        return;
                    //    }
                    //    else
                    //    {
                    //        objLegalPortfolioBO.BorrowerAddress = "";
                    //        objLegalPortfolioBO.GuarantorAddress = txtGuarantorAddress.Text.ToString().Trim();
                    //    }
                    //}
                    objLegalPortfolioBO.BorrowerAddress = txtBorrowerAddress.Text.ToString().Trim();
                    objLegalPortfolioBO.GuarantorAddress = txtGuarantorAddress.Text.ToString().Trim();
                    objLegalPortfolioBO.Potential = ddlPotential.SelectedValue;
                    objLegalPortfolioBO.ImmovableProperty = ddlImmovableProperty.SelectedValue;
                    objLegalPortfolioBO.Gender = ddlGender.SelectedValue;
                    objLegalPortfolioBO.SourceOfIncome = ddlSourceOfIncome.SelectedItem.Text;
                    objLegalPortfolioBO.AwardPassed = ddlAwardPassed.SelectedValue;

                    objLegalPortfolioBO.CreatedID = objUserLoginBO.EntityCode;
                    objLegalPortfolioBO.CreatedType = objUserLoginBO.EntityType;
                    objLegalPortfolioBO.CreatedBy = objUserLoginBO.CreatedBy;
                    objLegalPortfolioBO.CreatedByUName = objUserLoginBO.CreatedByUname;
                    objLegalPortfolioBO.CreatedIP = Request.UserHostAddress;

                    objLegalPortfolioBO.SessionID = objUserLoginBO.SessionId;
                    objLegalPortfolioBO.FormIDCode = HttpContext.Current.Session["FormIDCode"].ToString();

                    int result = objLegalPortfolioBAL.Insert_LegalPortfolio_Entry(objLegalPortfolioBO, ref Err);
                    if (result != 0)
                    {
                        MessageUpdate(Color.Blue, "Portfolio for the Contract " + txtContractNo.Text.ToString().Trim() + "  saved successfully");
                        Reset();

                    }
                    else
                    {
                        MessageUpdate(Color.Blue, Err);

                    }

                }
            }
            catch (Exception ex)
            {
                MessageUpdate(Color.Red, ex.Message.ToString());

                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        public void Reset()
        {
            try
            {
                txtContractNo.Text = "";
                ddlVisited.ClearSelection();
                ddlVehicleAvailable.ClearSelection();
                ddlBorrowerAvailable.ClearSelection();
                ddlAddress.ClearSelection();
                txtBorrowerAddress.Text = "";
                //TRBorrowerAddress.Visible = false;

                txtGuarantorAddress.Text = "";
                //TRGuarantorAddress.Visible = false;
                ddlPotential.ClearSelection();
                ddlImmovableProperty.ClearSelection();
                ddlGender.ClearSelection();
                ddlSourceOfIncome.ClearSelection();
                ddlAwardPassed.ClearSelection();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
    }
}