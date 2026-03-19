using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RecallNoticeText
/// </summary>
public class RecallNoticeText
{
	public RecallNoticeText()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    string _Month = string.Empty;

    public string Month
    {
        get { return _Month; }
        set { _Month = value; }
    }

    string _State = string.Empty;

    public string State
    {
        get { return _State; }
        set { _State = value; }
    }

    int _Year;

    public int Year
    {
        get { return _Year; }
        set { _Year = value; }
    }
}