using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for StateWiseContractAllocation
/// </summary>
public class StateWiseContractAllocationBO
{
    public StateWiseContractAllocationBO()
	{
		
	}

    int _MonthID;
    public int MonthId
    {
        get { return _MonthID; }
        set { _MonthID = value; }
    }

    int _StateWiseContractID;
    public int StateWiseContractID
    {
        get { return _StateWiseContractID; }
        set { _StateWiseContractID = value; }
    }

    string _StateID;
    public string StateID
    {
        get { return _StateID; }
        set
        {
            _StateID = value;
        }
    }

    string _StateCode;
    public string StateCode
    {
        get { return _StateCode; }
        set { _StateCode = value; }
    }

    string _StateName;
    public string StateName
    {
        get { return _StateName; }
        set { _StateName = value; }
    }

    string _BranchName;
    public string BranchName
    {
        get { return _BranchName; }
        set { _BranchName = value; }
    }

    string _BranchCode;
    public string BranchCode
    {
        get { return _BranchCode; }
        set { _BranchCode = value; }
    }

    string _EMIID;
    public string EMPID
    {
        get { return _EMIID; }
        set { _EMIID = value; }
    }

    string _EMPCode;
    public string EMPCode
    {
        get { return _EMPCode; }
        set { _EMPCode = value; }
    }

    string _EmpName;
    public string EmpName
    {
        get { return _EmpName; }
        set { _EmpName = value; }
    }

    string _ContractCode;
    public string ContractCode
    {
        get { return _ContractCode; }
        set { _ContractCode = value; }
    }

    string _ContractName;
    public string ContractName
    {
        get { return _ContractName; }
        set { _ContractName = value; }
    }


    string _Month;
    public string Month
    {
        get { return _Month; }
        set { _Month = value; }
    }

    int _Year;
    public int Year
    {
        get { return _Year; }
        set { _Year = value; }
    }

    string _CreatedBy;
    public string CreatedBy
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    string _CreatedIP;
    public string CreatedIP
    {
        get { return _CreatedIP; }
        set { _CreatedIP = value; }
    }

    string _FormID;
    public string FormID
    {
        get { return _FormID; }
        set { _FormID = value; }
    }

    string _FormCode;
    public string FormCode
    {
        get { return _FormCode; }
        set { _FormCode = value; }
    }

    string _SessionID;
    public string SessionID
    {
        get
        {
            return _SessionID;

        }
        set { _SessionID = value; }
    }


}