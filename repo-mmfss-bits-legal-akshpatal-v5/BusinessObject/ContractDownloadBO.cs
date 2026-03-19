using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ContractDownloadBO
/// </summary>
public class ContractDownloadBO
{
	public ContractDownloadBO()
	{
	}

    private string _MonthCode = string.Empty;

    public string MonthCode
    {
        get { return _MonthCode; }
        set { _MonthCode = value; }
    }
    private string _YearCode = string.Empty;

    public string YearCode
    {
        get { return _YearCode; }
        set { _YearCode = value; }
    }

    private string _BranchCode = string.Empty;

    public string BranchCode
    {
        get { return _BranchCode; }
        set { _BranchCode = value; }
    }
    private string _SapCode = string.Empty;

    public string SapCode
    {
        get { return _SapCode; }
        set { _SapCode = value; }
    }

    private string _StateCode = string.Empty;

    public string StateCode
    {
        get { return _StateCode; }
        set { _StateCode = value; }
    }

    private string _Year = string.Empty;

    public string Year
    {
        get { return _Year; }
        set { _Year = value; }
    }

    private int _BatchCode;

    public int BatchCode
    {
        get { return _BatchCode; }
        set { _BatchCode = value; }
    }

    private string _StateName = string.Empty;

    public string StateName
    {
        get { return _StateName; }
        set { _StateName = value; }
    }

    private string _MonthName = string.Empty;

    public string MonthName
    {
        get { return _MonthName; }
        set { _MonthName = value; }
    }

    private string _CreatedBy = string.Empty;

    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    private string _CreatedByUname = string.Empty;

    public string CreatedByUname
    {
        get { return _CreatedByUname; }
        set { _CreatedByUname = value; }
    }

    private string _CreatedIP = string.Empty;

    public string CreatedIP
    {
        get { return _CreatedIP; }
        set { _CreatedIP = value; }
    }

    private string _ContractNo = string.Empty;

    public string ContractNo
    {
        get { return _ContractNo; }
        set { _ContractNo = value; }
    }

    private string _ProcessFlag = string.Empty;

    public string ProcessFlag
    {
        get { return _ProcessFlag; }
        set { _ProcessFlag = value; }
    }

    private int _SessionID;

    public int SessionID
    {
        get { return _SessionID; }
        set { _SessionID = value; }
    }
}