using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class UserControl_DynamicDropdownFilter : System.Web.UI.UserControl
{
    SqlCommand cmd = new SqlCommand();
    //string connection = ConfigurationManager.AppSettings["Con_MFEKA"];
    string connection = "Data Source=172.30.0.222\\mfgponl;Initial Catalog=Mmfsl_App_Eka;Persist Security Info=True;uid=mfgp_app_onl;pwd=4321#1234";
    DataTable RightsDtls = null;
    string Err = string.Empty;
  

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ViewState["RightsDtls"] = GetRightsDtls(Session["UserId"].ToString(), ref Err);
            PolpulateZone();
        }

    }
    public DataTable GetRightsDtls(string UserId, ref string Err)
    {
        SqlConnection conn = new SqlConnection(connection);
        RightsDtls = new DataTable();
        try
        {
            cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from [Mmfsl_data_144].[dbo].[rights] where USERNAME=@EntiyID and RIGHTS='yes'";
            cmd.Parameters.Add(new SqlParameter("@EntiyID", UserId));
            cmd.Connection.Open();
            cmd.CommandTimeout = 0;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(RightsDtls);

        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            return null;
        }
        finally
        {
            cmd.Connection.Close();
            cmd.Dispose();
        }
        return RightsDtls;
    }

    public void PolpulateZone()
    {
        ddlZone.Items.Clear();
        RightsDtls = (DataTable)ViewState["RightsDtls"];
        var ZONE = from row in RightsDtls.AsEnumerable()
                   select new
                   {
                       ZONE_DES = row["ZONE_DES"].ToString(),
                       ZONE = row["ZONE"].ToString(),
                   };
        var ZONEARRAY = ZONE.Distinct().ToArray();

        if (ZONEARRAY != null)
        {
            ddlZone.DataSource = ZONEARRAY;
            ddlZone.DataValueField = "ZONE";
            ddlZone.DataTextField = "ZONE_DES";
            ddlZone.DataBind();
            ddlZone.Items.Insert(0, "--Select Zone--");
            //ViewState["BranchDtls"] = dt;
        }
    }

    public void PolpulateState()
    {
        ddlState.Items.Clear();
        RightsDtls = (DataTable)ViewState["RightsDtls"];
        var STATE = from row in RightsDtls.AsEnumerable()
                    select new
                    {
                        ZONE = row["ZONE"].ToString(),
                        STATE_DES = row["STATE_DES"].ToString(),
                        STATE = row["STATE"].ToString(),
                    };
        var STATEARRAY = STATE.Distinct().Where(ZONE => ZONE.ZONE.Equals(ddlZone.SelectedItem.Value)).ToArray();

        if (STATEARRAY != null)
        {
            ddlState.DataSource = STATEARRAY;
            ddlState.DataValueField = "STATE";
            ddlState.DataTextField = "STATE_DES";
            ddlState.DataBind();
            ddlState.Items.Insert(0, "--Select State--");
            //ViewState["BranchDtls"] = dt;
        }
    }
    public void PolpulateRegion() 
    {
        ddlRegion.Items.Clear();
        RightsDtls = (DataTable)ViewState["RightsDtls"];
        var REGION = from row in RightsDtls.AsEnumerable()
                   
                    select new
                    {
                        ZONE = row["ZONE"].ToString(),
                        STATE = row["STATE"].ToString(),
                        RGNDES = row["RGNDES"].ToString(),
                        REGION = row["REGION"].ToString(),
                    };
        var REGIONARRAY = REGION.Distinct().Where(ZONE => ZONE.ZONE.Equals(ddlZone.SelectedItem.Value)).ToArray()
            .Where(STATE => STATE.STATE.Equals(ddlState.SelectedItem.Value)).ToArray();

        if (REGIONARRAY != null) 
        {
            ddlRegion.DataSource = REGIONARRAY;
            ddlRegion.DataValueField = "REGION";
            ddlRegion.DataTextField = "RGNDES";
            ddlRegion.DataBind();
            ddlRegion.Items.Insert(0, "--Select Region--");
            //ViewState["BranchDtls"] = dt;
        }
    }

    public void PolpulateBranch()
    {
        ddlBranch.Items.Clear();
        RightsDtls = (DataTable)ViewState["RightsDtls"];
        var BRANCH = from row in RightsDtls.AsEnumerable()
                     select new
                     {
                         ZONE = row["ZONE"].ToString(),
                         STATE = row["STATE"].ToString(),
                         REGION = row["REGION"].ToString(),
                         BRNDES = row["BRNDES"].ToString(),
                         BRANCH = row["BRANCH"].ToString(),
                     };
        var BRANCHARRAY = BRANCH.Distinct().Where(ZONE => ZONE.ZONE.Equals(ddlZone.SelectedItem.Value)).ToArray()
            .Where(STATE=> STATE.STATE.Equals(ddlState.SelectedItem.Value)).ToArray()
            .Where(REGION => REGION.REGION.Equals(ddlRegion.SelectedItem.Value)).ToArray();

        if (BRANCHARRAY != null)
        {
            ddlBranch.DataSource = BRANCHARRAY;
            ddlBranch.DataValueField = "BRANCH";
            ddlBranch.DataTextField = "BRNDES";
            ddlBranch.DataBind();
            ddlBranch.Items.Insert(0, "--Select Branch--");
            //ViewState["BranchDtls"] = dt;
        }
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        PolpulateState();
    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        PolpulateRegion();
    }
    protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        PolpulateBranch();
    }
   
}