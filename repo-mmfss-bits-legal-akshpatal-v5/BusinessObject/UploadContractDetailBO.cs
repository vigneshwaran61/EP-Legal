using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for MonthlyProcessBO
/// </summary>
public class UploadContractDetailBO
{
    public UploadContractDetailBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string f_source { get; set; }

    private string _Contract_No = string.Empty;
    public string Contract_No
    {
        get { return _Contract_No; }
        set { _Contract_No = value; }
    }


    private string _ContractTypeCode = string.Empty;
    public string ContractTypeCode
    {
        get { return _ContractTypeCode; }
        set { _ContractTypeCode = value; }
    }

    private string _ContractTypeID = string.Empty;
    public string ContractTypeId
    {
        get { return _ContractTypeID; }
        set { _ContractTypeID = value; }
    }

    private string _CreatedID = string.Empty;
    public string CreatedID
    {
        get { return _CreatedID; }
        set { _CreatedID = value; }
    }

    private string _CreatedType = string.Empty;
    public string CreatedType
    {
        get { return _CreatedType; }
        set { _CreatedType = value; }
    }

    private string _CreatedBy = string.Empty;
    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    private string _CreatedIP = string.Empty;
    public string CreatedIP
    {
        get { return _CreatedIP; }
        set { _CreatedIP = value; }
    }

    private string _CreatedDate = string.Empty;
    public string CreatedDate
    {
        get { return _CreatedDate; }
        set { _CreatedDate = value; }
    }

    private string _SessionID = string.Empty;
    public string SessionID
    {
        get { return _SessionID; }
        set { _SessionID = value; }
    }

    private string _FormIDCode = string.Empty;
    public string FormIDCode
    {
        get { return _FormIDCode; }
        set { _FormIDCode = value; }
    }

    private string _CreatedByUName = string.Empty;
    public string CreatedByUName
    {
        get { return _CreatedByUName; }
        set { _CreatedByUName = value; }
    }

    private string _RefNo = string.Empty;
    public string RefNo
    {
        get { return _RefNo; }
        set { _RefNo = value; }
    }

    private string _yyyymm = string.Empty;
    public string yyyymm
    {
        get { return _yyyymm; }
        set { _yyyymm = value; }
    }

    private int _IsValid = 0;
    public int IsValid
    {
        get { return _IsValid; }
        set { _IsValid = value; }
    }

    private string _EntityID = string.Empty;
    public string EntityID
    {
        get { return _EntityID; }
        set { _EntityID = value; }
    }

    private string _ContractXML= string.Empty;
    public string ContractXML
    {
        get { return _ContractXML; }
        set { _ContractXML = value; }
    }

    private string _FileName = string.Empty;
    public string FileName
    {
        get { return _FileName; }
        set { _FileName = value; }
    }

    private string _ConfirmedDate = string.Empty;
    public string ConfirmedDate
    {
        get { return _ConfirmedDate; }
        set { _ConfirmedDate = value; }
    }


    private string _ConfirmedBy = string.Empty;
    public string ConfirmedBy
    {
        get { return _ConfirmedBy; }
        set { _ConfirmedBy = value; }
    }

    private DateTime _sTime;
    public DateTime sTime
    {
        get { return _sTime; }
        set { _sTime = value; }
    }

    private DateTime _eTime;
    public DateTime eTime
    {
        get { return _eTime; }
        set { _eTime = value; }
    }

    private string _yyyymmFrom = string.Empty;
    public string yyyymmFrom
    {
        get { return _yyyymmFrom; }
        set { _yyyymmFrom = value; }
    }

    private string _yyyymmTo = string.Empty;
    public string yyyymmTo
    {
        get { return _yyyymmTo; }
        set { _yyyymmTo = value; }
    }

    private string _MonthId = string.Empty;
    public string MonthId
    {
        get { return _MonthId; }
        set { _MonthId = value; }
    }

    private string _YearId = string.Empty;
    public string YearId
    {
        get { return _YearId; }
        set { _YearId = value; }
    }
}