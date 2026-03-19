using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for frmNoticeDownloadBO
/// </summary>
public class frmNoticeDownloadBO
{
	public frmNoticeDownloadBO()
	{
    }
    private string _f_noticeID;

    public string F_noticeID
    {
        get { return _f_noticeID; }
        set { _f_noticeID = value; }
    }
    private string _f_EntityCode;
    public string F_EntityCode
    {
        get { return _f_EntityCode; }
        set { _f_EntityCode = value; }
    }
    private string _f_EntityName;

    public string F_EntityName
    {
        get { return _f_EntityName; }
        set { _f_EntityName = value; }
    }
    private string _f_EntityType;

    public string F_EntityType
    {
        get { return _f_EntityType; }
        set { _f_EntityType = value; }
    }
    private DateTime _f_AcessDate;

    public DateTime F_AcessDate
    {
        get { return _f_AcessDate; }
        set { _f_AcessDate = value; }
    }
    private string _f_BranchCode;

    public string F_BranchCode
    {
        get { return _f_BranchCode; }
        set { _f_BranchCode = value; }
    }
    private string _f_ProcessFlag;

    public string F_ProcessFlag
    {
        get { return _f_ProcessFlag; }
        set { _f_ProcessFlag = value; }
    }
    private string _f_CreatedBy;

    public string f_CreatedBy
    {
        get { return _f_CreatedBy; }
        set { _f_CreatedBy = value; }
    }
    private DateTime _f_CreatedOn;

    public DateTime F_CreatedOn
    {
        get { return _f_CreatedOn; }
        set { _f_CreatedOn = value; }
    }
    private string _f_CreatedByUName;

    public string F_CreatedByUName
    {
        get { return _f_CreatedByUName; }
        set { _f_CreatedByUName = value; }
    }
    private string _f_CreatedIP;

    public string F_CreatedIP
    {
        get { return _f_CreatedIP; }
        set { _f_CreatedIP = value; }
    }
    private string _f_UpdatedBy;

    public string F_UpdatedBy
    {
        get { return _f_UpdatedBy; }
        set { _f_UpdatedBy = value; }
    }
    private DateTime _f_UpdatedOn;

    public DateTime F_UpdatedOn
    {
        get { return _f_UpdatedOn; }
        set { _f_UpdatedOn = value; }
    }
    private string _f_UpdatedByUName;

    public string F_UpdatedByUName
    {
        get { return _f_UpdatedByUName; }
        set { _f_UpdatedByUName = value; }
    }
    private string _f_UpdatedIP;

    public string F_UpdatedIP
    {
        get { return _f_UpdatedIP; }
        set { _f_UpdatedIP = value; }
    }
    private string _f_SessionID;

    public string F_SessionID
    {
        get { return _f_SessionID; }
        set { _f_SessionID = value; }
    }
}
