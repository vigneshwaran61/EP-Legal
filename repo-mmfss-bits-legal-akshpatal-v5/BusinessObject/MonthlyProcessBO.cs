using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for MonthlyProcessBO
/// </summary>
public class MonthlyProcessBO
{
	public MonthlyProcessBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _Month = string.Empty;

    private string _MonthName = string.Empty;

    public string MonthName
    {
        get { return _MonthName; }
        set { _MonthName = value; }
    }
    private string _Year = string.Empty;

    public string Year
    {
        get { return _Year; }
        set { _Year = value; }
    }
    private string _Type = string.Empty;

    public string Type
    {
        get { return _Type; }
        set { _Type = value; }
    }
    private string _ID = string.Empty;

    public string ID
    {
        get { return _ID; }
        set { _ID = value; }
    }
    private string _UserCode = string.Empty;

    public string UserCode
    {
        get { return _UserCode; }
        set { _UserCode = value; }
    }
    private string _SPName = string.Empty;

    public string SPName
    {
        get { return _SPName; }
        set { _SPName = value; }
    }


    public string Month
    {
        get { return _Month; }
        set { _Month = value; }
    }


  


}