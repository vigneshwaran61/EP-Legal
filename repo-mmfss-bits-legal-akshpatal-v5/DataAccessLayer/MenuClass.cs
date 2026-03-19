using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.SessionState;
using System.Net.NetworkInformation;
using System.Data.OleDb;
using System.Configuration;
using System.Collections;
//using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for MenuClass
/// </summary>
public class MenuClass
{
    string connStr1;

    HttpSessionState objsession = HttpContext.Current.Session;

	public MenuClass()
	{
        try
        {
            connStr1 = ConfigurationManager.AppSettings["ConnectionString_User_Master"].ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
		//
		// TODO: Add constructor logic here
		//
	}

    private void PopulateRootLevel()
    {

        DataTable dt = new DataTable();
        DataTable PrSet = GetMenu("Usp_GetMenuListTemp", 1, 0, 9);
        // 6 =asset management as per the applicationmst
        // PopulateNodes(PrSet, Menu1.Items);
    }


    private void PopulateSubLevel(int parentid, MenuItem parentMenu)
    {


        DataTable dt = new DataTable();
        DataTable PrSet = GetMenu("Usp_GetMenuListTemp", 2, parentid, 9);


        PopulateSubNodes(PrSet, parentMenu.ChildItems);
    }


    private void PopulateNodes(DataTable dt, MenuItemCollection items)
    {
        foreach (DataRow dr in dt.Rows)
        {
            MenuItem mi = new MenuItem();

            mi.Text = dr["MainMenuName"].ToString();
            mi.Value = dr["MainMenuId"].ToString();
            items.Add(mi);
            menuCreate(mi);

        }
    }


    private void PopulateSubNodes(DataTable dt, MenuItemCollection items)
    {

        foreach (DataRow dr in dt.Rows)
        {
            MenuItem mi = new MenuItem();

            mi.Text = dr["SubMenuName"].ToString();
            mi.Value = dr["SubMenuId"].ToString();
            items.Add(mi);
            //menuCreate(mi);

        }
    }

    private void menuCreate(MenuItem m)
    {


        MenuEventArgs e = new MenuEventArgs(m);
        PopulateSubLevel(Int32.Parse(e.Item.Value), e.Item);
    }


    //protected void Menu1_Click(object sender, MenuEventArgs e)
    //{
    //    DataTable dt = new DataTable();
    //    DataTable Dtable = GetURL(Convert.ToInt32(e.Item.Value));
    //    objsession["FormID"] = e.Item.Value;
    //    //if (Dtable.Rows[0]["Page_Int_Ext_Flag"].ToString() == "I")
    //    //{
    //    string URL = Dtable.Rows[0]["PageName"].ToString();
    //    objsession["FormIDCode"] = Dtable.Rows[0]["FormCode"].ToString();
    //    objsession["PageName"] = Dtable.Rows[0]["PageName"].ToString();
    //    Response.Redirect(URL);

    //    if (e.Item.Text == "Two Fields")
    //    {
    //        Response.Redirect("Form2.aspx");
    //    }
    //    else if (e.Item.Text == "Three Fields")
    //    {
    //        Response.Redirect("Form3.aspx");
    //    }
    //    else if (e.Item.Text == "Converter")
    //    {
    //        Response.Redirect("SqlNameConverter.aspx");
    //    }
    //    else if (e.Item.Text == "Report")
    //    {
    //        Response.Redirect("ReportPage.aspx");
    //    }

    //}


    protected DataTable PDataset(string select_statement)
    {
        SqlConnection conn = new SqlConnection(connStr1);

        Hashtable ht = new Hashtable();

        DataTable dt = new DataTable();

        DataSet ds = new DataSet();

        ht.Add("@SQL", select_statement);

        ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, select_statement);

        return ds.Tables[0];

    }


    protected DataTable GetMenu(string select_statement, int getmenu, int mainmenu, int AppID)
    {
        SqlConnection conn = new SqlConnection(connStr1);

        Hashtable ht = new Hashtable();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        int UserID = Convert.ToInt32(ConfigurationManager.AppSettings["UserID"].ToString());
        ht.Add("@SQL", select_statement);
        SqlParameter[] sqlparam = new SqlParameter[4];
        sqlparam[0] = new SqlParameter("@getmenu", getmenu);
        sqlparam[1] = new SqlParameter("@mainmenu", mainmenu);
        sqlparam[2] = new SqlParameter("@UserId", UserID);
        sqlparam[3] = new SqlParameter("@AppID", AppID);
        ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, select_statement, sqlparam);

        return ds.Tables[0];
        
    }


    public DataTable GetURL(int SubModID)
    {
        SqlConnection conn = new SqlConnection(connStr1);
        Hashtable ht = new Hashtable();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        SqlParameter[] sqlparam = new SqlParameter[1];
        sqlparam[0] = new SqlParameter("@SubModID", SubModID);
        ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "Sp_GetPageLocationName", sqlparam);
        return ds.Tables[0];

    }


}