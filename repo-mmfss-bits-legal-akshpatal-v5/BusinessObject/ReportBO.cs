using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ReportBO
/// </summary>
public class ReportBO
{
	public ReportBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    string _monthid = string.Empty;

    public string MonthId
    {
        get { return _monthid; }
        set { _monthid = value; }
    }

    string _year = string.Empty;
    public string Year
    {
        get { return _year; }
        set { _year = value; }
    }
}