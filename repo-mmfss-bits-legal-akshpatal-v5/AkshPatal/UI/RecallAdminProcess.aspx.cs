using System;
using System.Data;
using System.Drawing;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Xml.Linq;
using System.Linq;
using System.Collections;


public partial class RecallAdmin_RecallAdminProcess : System.Web.UI.Page
{
    string err = string.Empty;
    RecallAdminProcessBAL objbal = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ((UserControl)Page.Master.FindControl("ucButton1")).Visible = false;
            MessageUpdate(Color.Wheat, "");
            lblCount.Visible = false;
            if (!IsPostBack)
            {
                bindRefno();
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }

    private void bindRefno()
    {
        try
        {
            objbal = new RecallAdminProcessBAL();
            DataTable dt = objbal.GetRefNoProcess(ref err);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlRefNo.DataSource = dt;
                    ddlRefNo.DataTextField = "f_Reference_No";
                    ddlRefNo.DataValueField = "f_Reference_No";
                    ddlRefNo.DataBind();
                    ddlRefNo.Items.Insert(0, "Select ReferenceNo");
                    Session["dt"] = dt;
                }
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    private void MessageUpdate(Color objColor, string msg)
    {
        try
        {
            Label lblErr = (Label)Master.FindControl("lblErrormsg");
            lblErr.ForeColor = objColor;
            lblErr.Text = msg;
            // ((UpdatePanel)this.Master.FindControl("update")).Update();
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void ddlRefNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlRefNo.SelectedValue != "Select ReferenceNo")
            {
                if (Session["dt"] != null)
                {
                    DataTable dt = (DataTable)Session["dt"];
                    DataRow[] dr = dt.Select("f_Reference_No = '" + ddlRefNo.SelectedValue + "'");
                    if (dr != null)
                    {
                        lblCount.Text = "You have To Process " + dr[0]["Records"].ToString() + " Contracts";
                        lblCount.Visible = true;
                    }
                }
            }
            else
            {
                MessageUpdate(Color.Blue, "Select Reference No.");
                lblCount.Visible = false;
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void btnprocess4_Click(object sender, EventArgs e)
    {
        try
        {
            objbal = new RecallAdminProcessBAL();
            if (ddlRefNo.SelectedValue != "Select ReferenceNo")
            {
                int i = objbal.step4();
                if (i > 0)
                {
                    MessageUpdate(Color.Blue, "Step 4 Executed Successfully.");
                    Session["rowcount"] = i;
                }
                else
                {
                    MessageUpdate(Color.Blue, "Step 4 Already Executed");
                }
            }
            else
            {
                MessageUpdate(Color.Blue, "Select Reference No.");
                lblCount.Visible = false;
            }
        }
        catch (Exception ex)
        {

            ExceptionLog.LogException(ex, ex.Source);

        }
    }
    protected void btnprocess6_Click(object sender, EventArgs e)
    {
        try
        {
            objbal = new RecallAdminProcessBAL();
            if (ddlRefNo.SelectedValue != "Select ReferenceNo")
            {
                DataTable dt_144 = objbal.GetREMAINDER_autoCount(ref err);
                DataTable dt_70 = objbal.GetREMAINDER_autoCount_70(ref err);
                if (dt_144.Rows.Count > 0 && dt_70.Rows.Count > 0)
                {
                    if (dt_144.Rows[0][0].ToString() == "0" && dt_70.Rows[0][0].ToString() == "0")
                    {
                        DataTable dt = objbal.GetContractProcess(ddlRefNo.SelectedValue, ref err);
                        dt.Columns[0].ColumnName = "new_hpano";
                        if (dt.Rows.Count > 0)
                        {
                            string kXML = GetContractForUploadXML(dt);
                            int count = objbal.Step6_InsertContractXML(kXML, ref err);
                            if (count > 0)
                            {
                                objbal.UpdateIsprocComplete(ddlRefNo.SelectedValue, ref err);
                                MessageUpdate(Color.Blue, "Process Done Successfully");
                                bindRefno();
                            }
                        }
                    }
                    else
                    {
                        MessageUpdate(Color.Blue, "Kindly Process Step 5.");
                    }
                }
            }
            else
            {
                MessageUpdate(Color.Blue, "Select Reference No.");
                lblCount.Visible = false;
            }
        }
        catch (Exception ex)
        {
            MessageUpdate(Color.Blue, ex.Message.ToString());

            ExceptionLog.LogException(ex, ex.Source);
        }
    }
    public string GetContractForUploadXML(DataTable dt)
    {
        try
        {
            XDocument LegalString = new XDocument(new XDeclaration("1.0", "utf-8", "true"),
                            new XElement("NEWDATASET", from cust in dt.AsEnumerable()
                                                       select new XElement("XLDATA",
                                                       new XElement("new_hpano", cust["new_hpano"])
                                                       )
            ));

            return LegalString.ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return string.Empty;

           // throw ex;
        }
    }

}