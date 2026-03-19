using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
using System.Web;


public partial class UI_DownloadContractsNo_New : System.Web.UI.Page
{
    UserLoginBal UBAL = new UserLoginBal();
    UserLoginBO objuserlogin = new UserLoginBO();
    UploadContractDetailBO upload_contract_dtl = null;
    UploadContractDetailBAL upload_contract_dtl_BAL = null;
    string Err = string.Empty;
    int flag = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ((UserControl)Page.Master.FindControl("ucButton1")).Visible = false;
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.imgdownloadValid);
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.imgdownloadInvalid);
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.ImgBtn_Down_Valid);
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.ImgBtn_Down_InValid);
            ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(this.ImgBtn_Down_Litigated);
            if (!Page.IsPostBack)
            {
                Application["ValidInvalidProcess"] = "";
                PopulateAge();
            }
            lbl_status.Text = "";
            ((Label)Page.Master.FindControl("lblErrormsg")).Text = String.Empty;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void fillddlRefNo()
    {
        try
        {
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            ddlRefNo.Items.Clear();
            DataTable dtType = upload_contract_dtl_BAL.GetRefNo(upload_contract_dtl, ref Err);
            if (dtType.Rows.Count > 0)
            {
                ddlRefNo.DataSource = dtType;
                ddlRefNo.DataTextField = "f_Reference_No";
                ddlRefNo.DataValueField = "f_Reference_No";
                ddlRefNo.DataBind();
                ddlRefNo.Items.Insert(0, "Please Select");
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "No Reference No Found For Selected Period.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                ddlRefNo.Items.Clear();
                ddlRefNo.Items.Insert(0, "Please Select");
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void GetValidInvalidCnt()
    {
        try
        {
            string Err = String.Empty;
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text.Trim();

            DataTable dt = upload_contract_dtl_BAL.GetValidInvalidCnt(upload_contract_dtl, ref Err);
            if (dt.Rows.Count > 0)
            {
                lblValidCount.Text = dt.Rows[0]["VALID"].ToString();
                lblInvalidCount.Text = dt.Rows[0]["INVALID"].ToString();
                lblDuplicateCount.Text = dt.Rows[0]["DUPLICATE"].ToString();
                //lblLetigatedCount.Text = dt.Rows[0]["AllLetigated"].ToString();
                //lblAllUplCount.Text = dt.Rows[0]["Uploaded"].ToString();
                pnldownloadContract.Visible = true;
            }
            else
            {
                pnldownloadContract.Visible = false;
            }

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }

   
    protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lbl_status.Text = "";
            if (ddlType.SelectedValue == "0")
            {
                pnlAllDownload.Visible = false;
                trContract.Visible = false;
                trRefno.Visible = false;
                trlotNo.Visible = false;
                GetValidInvalidCnt();
                pnldownloadContract.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
                pnlValidInvalid.Visible = false;
                pnlValidInvalidContract.Visible = false;

            }
            else if (ddlType.SelectedValue == "1")
            {
                trRefno.Visible = true;
                trlotNo.Visible = false;
                trContract.Visible = false;
                pnlAllDownload.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
                downloadDetail();
                pnlValidInvalid.Visible = false;
                pnlValidInvalidContract.Visible = false;

            }
            else if (ddlType.SelectedValue == "2")
            {
                trlotNo.Visible = true;
                bindLotNo();
                trRefno.Visible = false;
                trContract.Visible = false;
                pnlAllDownload.Visible = false;
                pnldownloadContract.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
                pnlValidInvalid.Visible = false;
                pnlValidInvalidContract.Visible = false;

            }
            else if (ddlType.SelectedValue == "3")
            {
                trContract.Visible = true;
                trRefno.Visible = false;
                trlotNo.Visible = false;
                pnlAllDownload.Visible = false;
                pnldownloadContract.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
                txtContractNo.Text = string.Empty;
                pnlValidInvalid.Visible = false;
                pnlValidInvalidContract.Visible = false;

            }
            else if (ddlType.SelectedValue == "4")
            {
                pnlAllDownload.Visible = true;

                trContract.Visible = false;
                trRefno.Visible = false;
                trlotNo.Visible = false;
                getAllCount();
                pnldownloadContract.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
                pnlValidInvalid.Visible = false;
                pnlValidInvalidContract.Visible = false;

            }

            else if (ddlType.SelectedValue == "5")
            {
                pnlValidInvalid.Visible = true;
                pnlAllDownload.Visible = false;
                trContract.Visible = false;
                trRefno.Visible = false;
                trlotNo.Visible = false;
                GetValidInvalidCnt();
                pnldownloadContract.Visible = false;
                pnlLot.Visible = false;
                pnlContract.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }

    private void getAllCount()
    {
        try
        {
           upload_contract_dtl_BAL = new UploadContractDetailBAL();
           DataTable dtValidRecall = upload_contract_dtl_BAL.GetValidRecallCnt(ref Err);
           DataTable dtINValidRecall = upload_contract_dtl_BAL.GetInValidRecallCnt(ref Err);
           DataTable dtLitigated = upload_contract_dtl_BAL.GetRecallLitigatedCnt(ref Err);
           if (dtValidRecall.Rows.Count > 0 && dtValidRecall != null)
           {
               lblvalidCnt.Text = dtValidRecall.Rows.Count.ToString();
           }
           if (dtINValidRecall.Rows.Count > 0 && dtINValidRecall != null)
           {
               lblInvalidCnt.Text = dtINValidRecall.Rows.Count.ToString();
           }
           if (dtLitigated.Rows.Count > 0 && dtLitigated != null)
           {
               lblLetigatedCount.Text = dtLitigated.Rows.Count.ToString();
           }
           
           
            //upload_contract_dtl = new UploadContractDetailBO();
            //DataSet ds = upload_contract_dtl_BAL.GetAllContractNo_Upld(upload_contract_dtl, ref Err);
            //DataSet ds1 = upload_contract_dtl_BAL.GetAllContractNo(upload_contract_dtl, ref Err);
            //DataSet dsAll = upload_contract_dtl_BAL.GetAllCurrentNotice_70(ref Err);
           
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    private void bindLotNo()
    {
        try
        {
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            //upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
            upload_contract_dtl.IsValid = flag;
            DataTable dt = upload_contract_dtl_BAL.GetLotNo(ref Err);
            if (dt.Rows.Count > 0)
            {
                ddllotno.DataSource = dt;
                ddllotno.DataTextField = "LOTDESC";
                ddllotno.DataValueField = "LOTNO";
                ddllotno.DataBind();
                ddllotno.Items.Insert(0, "Select LotNo");
            }
            else if (Err != null)
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = Err.ToString();
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    private void downloadDetail()
    {
        try
        {
            fillddlRefNo();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void ddlRefNo_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            if (ddlRefNo.SelectedItem.Text != "Please Select")
            {
                GetValidInvalidCnt();
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Select Reference No.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
                pnldownloadContract.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void DownloadContractsNo(int flag)
    {
        try
        {
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
            upload_contract_dtl.IsValid = flag;
            DataTable dt = upload_contract_dtl_BAL.GetContractNo(upload_contract_dtl, ref Err);
            if (dt.Rows.Count > 0)
            {
                if (flag == 1)
                {
                    Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Valid.xls", Page.Response);
                }
                else
                {
                    #region make table For Description
                    DataTable description = new DataTable();
                    description.Columns.Add("ValidType", typeof(string));
                    description.Columns.Add("Description", typeof(string));
                    DataRow dr = description.NewRow();
                    dr["ValidType"] = "BULK RECALL - Invalid";
                    dr["Description"] = "Invalid Contract exists in bulk Recall";
                    description.Rows.Add(dr);

                    DataRow dr1 = description.NewRow();
                    description.NewRow();
                    dr1["ValidType"] = "BULK RECALL - Valid";
                    dr1["Description"] = "Valid Contract Does NOT exists in bulk Recall ";
                    description.Rows.Add(dr1);

                    dr = description.NewRow();
                    dr["ValidType"] = "Manual _RECALL - Invalid";
                    dr["Description"] = "Invalid Due Contract exists in Manual Upload Recall list";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Manual _RECALL - Valid";
                    dr["Description"] = "Valid Due Contract NOT  exists in Manual Upload Recall list";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Pincode - Invalid";
                    dr["Description"] = "ContractNo doesn't have proper Pincode OR Guarantor Pincode";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Pincode - Valid";
                    dr["Description"] = "ContractNo have proper Pincode OR Guarantor Pincode";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Eng_RegNo_ChsNo-Invalid";
                    dr["Description"] = "Invalid Due to ContractNo doesnot have EngineNo OR ChaisisNo OR RegNo";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Eng_RegNo_ChsNo-Valid";
                    dr["Description"] = "valid Due to ContractNo have EngineNo OR ChaisisNo OR RegNo";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Status-Invalid";
                    dr["Description"] = "Invalid Due Status is NOT IN (L,R,U)";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Status-Valid";
                    dr["Description"] = "Valid Due Status is IN  (L,R,U)";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Age-Invalid";
                    dr["Description"] = "Invalid Due to Age is 0 or 1";
                    description.Rows.Add(dr);

                    dr = description.NewRow();
                    dr["ValidType"] = "Age-Valid";
                    dr["Description"] = "Valid Due to Age is greater than 1";
                    description.Rows.Add(dr);
                    description.AcceptChanges();
                    #endregion
                    DataSet ds = new DataSet();
                    DataTable ValidStatus = dt.Copy();
                    ds.Tables.Add(ValidStatus);
                    ds.Tables.Add(description);
                    ds.Tables[0].TableName = "ValidStatus";
                    ds.Tables[1].TableName = "description";
                    ExcelHelper.ToExcel(ds, ddlRefNo.SelectedItem.Text + "_Invalid.xls", Page.Response);
                    // Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Invalid.xls", Page.Response);
                }
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }

        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    private void DownloadDuplicateNo()
    {
        try
        {
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            upload_contract_dtl.RefNo = ddlRefNo.SelectedItem.Text;
            upload_contract_dtl.IsValid = flag;
            DataTable dt = upload_contract_dtl_BAL.GetDuplicateNo(upload_contract_dtl, ref Err);
            if (dt.Rows.Count > 0)
            {
                Export2Excel.DataTableToExcel(dt, ddlRefNo.SelectedItem.Text + "_Duplicate.xls", Page.Response);
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }

        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void imgdownload_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            flag = 1;
            DownloadContractsNo(flag);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void imgbtnInvalid_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            flag = 0;
            DownloadContractsNo(flag);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void imgbtnDup_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            DownloadDuplicateNo();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
   
  
    protected void ddllotno_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddllotno.SelectedValue != "0")
            {
                CompanyLevelReportBal objbal = new CompanyLevelReportBal();
                string lotno = ddllotno.SelectedValue;
                DataTable dt = objbal.Get_LotWiseRecall_Dtl(lotno, ref Err);
                if (dt.Rows.Count > 0)
                {
                    lbllotNo.Text = "Lot No Is " + ddllotno.SelectedItem.Text;
                    lbllotcount.Text = Convert.ToString(dt.Rows.Count);
                    Session["LotDt"] = dt;
                    pnlLot.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void imgbtnLot_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (Session["LotDt"] != null)
            {
                DataTable dt = (DataTable)Session["LotDt"];
                Export2Excel.DataTableToExcel(dt, ddllotno.SelectedItem.Text + "_Dtl", ddllotno.SelectedItem.Text, Page.Response);
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void txtContractNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtContractNo.Text))
            {
                CheckContractNO();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void CheckContractNO()
    {
        try
        {
            upload_contract_dtl_BAL = new UploadContractDetailBAL();
            upload_contract_dtl = new UploadContractDetailBO();
            DataTable dt = upload_contract_dtl_BAL.CheckValidContract(txtContractNo.Text, ref Err);
            if (dt.Rows.Count > 0)
            {
                grvContract.DataSource = dt;
                grvContract.DataBind();
                pnlContract.Visible = true;
            }
            else
            {
                ((Label)Page.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                ((Label)Page.Master.FindControl("lblErrormsg")).Text = "Records not found.";
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void lnkcontract_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            int RowId = row.RowIndex;
            LinkButton lnkContract = (LinkButton)grvContract.Rows[RowId].FindControl("lnkcontract");
            Response.Redirect("http://172.30.0.224:9070/AccQ/WebForms/CustomerCareEnq.aspx?userid=HOSUN&hpano=" + lnkContract.Text, false);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void imgcurrent_70_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            DataSet ds = (DataSet)Session["dsAll"];
            if (ds != null)
            {
                Export2Excel.DataTableToExcel(ds.Tables[0], "All_Current_Contracts", Page.Response);
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void ddlAgeCondition_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    public void PopulateAge()
    {
        try
        {
            ddlAge.Items.Clear();
            ddlAge.Items.Add("--Select Age--");
            for (int age = 0; age < 25; age++)
            {
                ddlAge.Items.Add(age.ToString());
            }
            ddlAge.SelectedIndex = 7;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);

        }
    }


    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        
        if (chkStatus.Checked && ddlStatus.SelectedIndex == 0)
        {
            lbl_status.Text = "Please select Status...";
        }
        else if (ddlAge.SelectedIndex == 0 || ddlAgeCondition.SelectedIndex == 0)
        {
            lbl_status.Text = "Please select correct Age criteria...";
        }
        else
        {
            if (Application["ValidInvalidProcess"].ToString() == "Started")
            {
                lbl_status.Text = "Please wait for sometime...";
            }
            else
            {
                try
                {
                    //ListBox1.Visible = true;
                    ListBox1.Items.Clear();
                    ValidInvalidBO ValidInvalidBO = new ValidInvalidBO();

                    foreach (Control child in pnlValidInvalid.Controls)
                    {
                        if (!(child is CheckBox))
                            continue;

                        if ((child as CheckBox).Checked)
                        {
                            if (child.ID == "chkAge" && ddlAgeCondition.SelectedIndex > 0 && ddlAge.SelectedIndex > 0)
                            {
                                ValidInvalidBO.Age = true;
                                ValidInvalidBO.AgeVal = ((System.Web.UI.WebControls.CheckBox)(child)).Text + " " + ddlAgeCondition.SelectedItem.Text + " " + ddlAge.SelectedItem.Text;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text + " " + ddlAgeCondition.SelectedItem.Text + " " + ddlAge.SelectedItem.Text);
                                continue;
                            }
                            if (child.ID == "chkStatus" && ddlStatus.SelectedIndex > 0)
                            {
                                ValidInvalidBO.Status = true;
                                ValidInvalidBO.StatusVal = "Status in (" + ddlStatus.SelectedItem.Value + ")";
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text + ":" + ddlStatus.SelectedItem.Value);
                                continue;
                            }
                            if (child.ID == "chkPIN")
                            {
                                ValidInvalidBO.PIN = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }
                            if (child.ID == "chkEngNo")
                            {
                                ValidInvalidBO.EngNo = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }
                            if (child.ID == "chkgu_Pincode")
                            {
                                ValidInvalidBO.gu_Pincode = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }
                            if (child.ID == "chkRecallContract")
                            {
                                ValidInvalidBO.RecallContract = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }
                            if (child.ID == "chkGoldLoan")
                            {
                                ValidInvalidBO.GoldLoan = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }
                            if (child.ID == "chkPersonalLoan")
                            {
                                ValidInvalidBO.PersonalLoan = true;
                                ListBox1.Items.Add(((System.Web.UI.WebControls.CheckBox)(child)).Text);
                                continue;
                            }

                        }
                        else
                        {
                            if (child.ID == "chkAge")
                            {
                                ValidInvalidBO.Age = false;
                                ValidInvalidBO.AgeVal = "";
                                continue;
                            }
                            if (child.ID == "chkStatus")
                            {
                                ValidInvalidBO.Status = false;
                                ValidInvalidBO.StatusVal = "";
                                continue;
                            }
                            if (child.ID == "chkPIN")
                            {
                                ValidInvalidBO.PIN = false;

                                continue;
                            }
                            if (child.ID == "chkEngNo")
                            {
                                ValidInvalidBO.EngNo = false;

                                continue;
                            }
                            if (child.ID == "chkgu_Pincode")
                            {
                                ValidInvalidBO.gu_Pincode = false;

                                continue;
                            }
                            if (child.ID == "chkRecallContract")
                            {
                                ValidInvalidBO.RecallContract = false;

                                continue;
                            }
                            if (child.ID == "chkGoldLoan")
                            {
                                ValidInvalidBO.GoldLoan = false;

                                continue;
                            }
                            if (child.ID == "chkPersonalLoan")
                            {
                                ValidInvalidBO.PersonalLoan = false;

                                continue;
                            }
                        }
                    }

                    objuserlogin = new UserLoginBO();
                    objuserlogin = (UserLoginBO)Session["UserLogin"];
                    ValidInvalidBO.Created_By = objuserlogin.EntityID;
                    upload_contract_dtl_BAL = new UploadContractDetailBAL();
                    Application["ValidInvalidProcess"] = "Started";
                    if (upload_contract_dtl_BAL.InsertContractDetailValidInvalid(ValidInvalidBO, ref Err) > 0)
                    {
                        lbl_status.Text = "";
                        Application["ValidInvalidProcess"] = "Completed";
                        pnlValidInvalidContract.Visible = true;
                        lblValidCount0.Text = upload_contract_dtl_BAL.GetValidCnt(ref Err).Rows.Count.ToString();
                        lblInvalidCount0.Text = upload_contract_dtl_BAL.GetInvalidCnt(ref Err).Rows.Count.ToString();
                    }
                }
                catch(Exception ex)
                {
                    Application["ValidInvalidProcess"] = "";

                    ExceptionLog.LogException(ex, ex.Source);

                  //  throw ex;
                }
            }
        }
    }
    protected void imgdownloadValid_Click(object sender, ImageClickEventArgs e)
    {
        upload_contract_dtl_BAL = new UploadContractDetailBAL();
        DataTable dt = upload_contract_dtl_BAL.GetValidCnt(ref Err);
        try
        {
            if (ddlExportTypeValid.SelectedIndex > -1)
            {
                if (dt.Rows.Count > 0)
                {
                    DataTable tbl = (DataTable)this.Session["dt"];
                    Export2Excel.DataTableToExcel(dt, "Valid", this.Page.Response,ddlExportTypeValid.SelectedItem.Value);
                }
                else
                {
                    lbl_status.Text = "No data found to download.";
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    protected void imgdownloadInvalid_Click(object sender, ImageClickEventArgs e)
    {
       
        upload_contract_dtl_BAL = new UploadContractDetailBAL();
        DataTable dt = upload_contract_dtl_BAL.GetInvalidCnt(ref Err);
        try
        {
            if (ddlExportTypeValid.SelectedIndex > -1)
            {
                if (dt.Rows.Count > 0)
                {
                    DataTable tbl = (DataTable)this.Session["dt"];
                    Export2Excel.DataTableToExcel(dt, "Invalid", this.Page.Response, ddlExportTypeInvalid.SelectedItem.Value);
                }
                else
                {
                    lbl_status.Text = "No data found to download.";
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }

        //upload_contract_dtl_BAL = new UploadContractDetailBAL();
        //DataTable dt = upload_contract_dtl_BAL.GetInvalidCnt(ref Err);
        //Export2Excel.DataTableToExcel(dt, "Invalid", Page.Response);
    }

    protected void ImgBtn_Down_Valid_Click(object sender, ImageClickEventArgs e)
    {
        upload_contract_dtl_BAL = new UploadContractDetailBAL();
        DataTable dt = upload_contract_dtl_BAL.GetValidRecallCnt(ref Err);
        try
        {
            if (ddl_ExportType_valid.SelectedIndex > -1)
            {
                if (dt.Rows.Count > 0)
                {
                    Export2Excel.DataTableToExcel(dt, "Valid", this.Page.Response, ddl_ExportType_valid.SelectedItem.Value);
                }
                else
                {
                    lbl_status.Text = "No data found to download.";
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }
    }

    protected void ImgBtn_Down_InValid_Click(object sender, ImageClickEventArgs e)
    {
        upload_contract_dtl_BAL = new UploadContractDetailBAL();
        DataTable dt = upload_contract_dtl_BAL.GetInValidRecallCnt(ref Err);
        try
        {
            if (ddl_ExportType_Invalid.SelectedIndex > -1)
            {
                if (dt.Rows.Count > 0)
                {
                    Export2Excel.DataTableToExcel(dt, "InValid", this.Page.Response, ddl_ExportType_Invalid.SelectedItem.Value);
                }
                else
                {
                    lbl_status.Text = "No data found to download.";
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }
    }

    protected void ImgBtn_Down_Litigated_Click(object sender, ImageClickEventArgs e)
    {
        upload_contract_dtl_BAL = new UploadContractDetailBAL();
        DataTable dt = upload_contract_dtl_BAL.GetRecallLitigatedCnt(ref Err);
        try
        {
            if (ddl_ExportType_Litigated.SelectedIndex > -1)
            {
                if (dt.Rows.Count > 0)
                {
                    Export2Excel.DataTableToExcel(dt, "Litigated", this.Page.Response, ddl_ExportType_Litigated.SelectedItem.Value);
                }
                else
                {
                    lbl_status.Text = "No data found to download.";
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
}