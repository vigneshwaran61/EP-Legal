using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserLoginBO
/// </summary>
public class UserLoginBO
{
    public UserLoginBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #region Variables

    int m_userid = 0;
    int m_pollId = 0;
    int m_pollOptionId = 0;
    string m_username = string.Empty;
    string m_appcode = string.Empty;
    string m_password = string.Empty;
    bool m_logged = false;
    string m_Sys_RandomNo = string.Empty;
    string m_polloption = string.Empty;
    string m_branchcode = string.Empty;
    string m_empcode = string.Empty;
    string m_createdip = string.Empty;
    string m_createdby = string.Empty;
    string m_sessionId = string.Empty;
    string m_loginIP = string.Empty;
    int m_FormId = 0;
    string m_createdbyUname = string.Empty;
    string m_FormCode = string.Empty;
    string m_EntityName = string.Empty;
    string m_EntityType = string.Empty;
    string m_EntityCode = string.Empty;
    string m_Mobile = string.Empty;
    string m_EmailID = string.Empty;
    string m_EntityCompanyCode = string.Empty;
    string m_EntityCompanyDesc = string.Empty;
    string m_EntityID = string.Empty;




    #endregion Variables

    #region Propertiers
    public string LoginIP
    {
        get { return m_loginIP; }
        set { m_loginIP = value; }
    }
    public string EntityID
    {
        get { return m_EntityID; }
        set { m_EntityID = value; }
    }
    public string EntityCompanyDesc
    {
        get { return m_EntityCompanyDesc; }
        set { m_EntityCompanyDesc = value; }
    }
    public string EntityCompanyCode
    {
        get { return m_EntityCompanyCode; }
        set { m_EntityCompanyCode = value; }
    }
    public string EmailID
    {
        get { return m_EmailID; }
        set { m_EmailID = value; }
    }
    public string Mobile
    {
        get { return m_Mobile; }
        set { m_Mobile = value; }
    }
    public string EntityType
    {
        get { return m_EntityType; }
        set { m_EntityType = value; }
    }
    public string EntityCode
    {
        get { return m_EntityCode; }
        set { m_EntityCode = value; }
    }
    public string EntityName
    {
        get { return m_EntityName; }
        set { m_EntityName = value; }
    }

    public int PollId
    {
        get { return m_pollId; }
        set { m_pollId = value; }
    }
    public int PollOptionId
    {
        get { return m_pollOptionId; }
        set { m_pollOptionId = value; }
    }
    public string Sys_RandomNo
    {
        get { return m_Sys_RandomNo; }
        set { m_Sys_RandomNo = value; }
    }
    public int userid
    {
        get { return m_userid; }
        set { m_userid = value; }
    }
    public string username
    {
        get { return m_username; }
        set { m_username = value; }
    }
    public string AppCode
    {
        get { return m_appcode; }
        set { m_appcode = value; }
    }
    public string password
    {
        get { return m_password; }
        set { m_password = value; }
    }

    public bool logged
    {
        get { return m_logged; }
        set { m_logged = value; }
    }
    public string PollOption
    {
        get { return m_polloption; }
        set { m_polloption = value; }
    }
    public string BranchCode
    {
        get { return m_branchcode; }
        set { m_branchcode = value; }
    }
    public string CreatedBy
    {
        get { return m_createdby; }
        set { m_createdby = value; }
    }
    public string CreatedIp
    {
        get { return m_createdip; }
        set { m_createdip = value; }
    }
    public string SessionId
    {
        get { return m_sessionId; }
        set { m_sessionId = value; }
    }
    public int FormID
    {
        get { return m_FormId; }
        set { m_FormId = value; }
    }
    public string CreatedByUname
    {
        get { return m_createdbyUname; }
        set { m_createdbyUname = value; }
    }
    public string FormCode
    {
        get { return m_FormCode; }
        set { m_FormCode = value; }
    }
    public string EmpCode
    {
        get { return m_empcode; }
        set { m_empcode = value; }
    }
    #endregion Properties


    public string WorkingBaseCompName { get; set; }
}