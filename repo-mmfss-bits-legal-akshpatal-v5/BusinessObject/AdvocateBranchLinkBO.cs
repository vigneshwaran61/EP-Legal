using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class AdvocateBranchLinkBO
{
    private string _EntityType = string.Empty;

    public string EntityType
    {
        get { return _EntityType; }
        set { _EntityType = value; }
    }

    private string _EntityID = string.Empty;

    public string EntityID
    {
        get { return _EntityID; }
        set { _EntityID = value; }
    }
    private string _EntityName = string.Empty;

    public string EntityName
    {
        get { return _EntityName; }
        set { _EntityName = value; }
    }

    private string _HrisCd = string.Empty;

    public string HrisCd
    {
        get { return _HrisCd; }
        set { _HrisCd = value; }
    }

    private string _stateSNCd = string.Empty;

    public string StateSNCd
    {
        get { return _stateSNCd; }
        set { _stateSNCd = value; }
    }

    private string _StateCode = string.Empty;

    public string StateCode
    {
        get { return _StateCode; }
        set { _StateCode = value; }
    }

    private string _StateName = string.Empty;

    public string StateName
    {
        get { return _StateName; }
        set { _StateName = value; }
    }

    private DateTime _ActiveFrom;
    public DateTime ActiveFrom
    {
        get { return _ActiveFrom; }
        set { _ActiveFrom = value; }
    }

    private DateTime _ActiveTill;
    public DateTime ActiveTill
    {
        get { return _ActiveTill; }
        set { _ActiveTill = value; }
    }

    private bool _Active;
    public bool Active
    {
        get { return _Active; }
        set { _Active = value; }
    }
    private string _CreatedType = string.Empty;
    public string CreatedType
    {
        get { return _CreatedType; }
        set { _CreatedType = value; }
    }

    private string _CreatedID = string.Empty;
    public string CreatedID
    {
        get { return _CreatedID; }
        set { _CreatedID = value; }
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

    private string _UpdatedBy = string.Empty;
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }

    private string _UpdatedByUName = string.Empty;
    public string UpdatedByUName
    {
        get { return _UpdatedByUName; }
        set { _UpdatedByUName = value; }
    }

    private string _UpdatedType = string.Empty;
    public string UpdatedType
    {
        get { return _UpdatedType; }
        set { _UpdatedType = value; }
    }

    private string _UpdatedId = string.Empty;
    public string UpdatedId
    {
        get { return _UpdatedId; }
        set { _UpdatedId = value; }
    }

    private string _UpdatedIP = string.Empty;
    public string UpdatedIP
    {
        get { return _UpdatedIP; }
        set { _UpdatedIP = value; }
    }

    private string _FormCode = string.Empty;
    public string FormCode
    {
        get { return _FormCode; }
        set { _FormCode = value; }
    }


    private int _SessionID;

    public int SessionID
    {
        get { return _SessionID; }
        set { _SessionID = value; }
    }

    //Added By Kunal on 02052016
    private string _AD_SequenceNo = string.Empty;
    public string AD_SequenceNo
    {
        get { return _AD_SequenceNo; }
        set { _AD_SequenceNo = value; }
    }

    private int _AD_ID;
    public int AD_ID
    {
        get { return _AD_ID; }
        set { _AD_ID = value; }
    }
    //Added By Kunal on 02052016
}