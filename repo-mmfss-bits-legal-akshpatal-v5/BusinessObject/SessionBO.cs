using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SessionBO
/// </summary>
public class SessionBO
{
	public SessionBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    int m_SrNo = 0;
    int m_User_ID = 0;
    int m_Session_ID = 0;
    string m_mobile;

   
    string m_emailid;
    string _EntityId;

    public string EntityId
    {
        get { return _EntityId; }
        set { _EntityId = value; }
    }
    
    DateTime m_SignIn_Time;
    DateTime m_SignOut_Time;
    //string m_EmployeeID = string.Empty;
    //string m_EmployeeName = string.Empty;
    string m_Username = string.Empty;
    string m_DomainName = string.Empty;
    string m_MacAddress = string.Empty;
    string m_IPAddress = string.Empty;
    string m_ServerIP = string.Empty;
    string m_DatabaseName = string.Empty;
    string m_InstanceName = string.Empty;
    DateTime m_Start_Date;
    DateTime m_End_Date;
    string m_Active = string.Empty;
    int m_CreatedBy =0;
    int m_UpdatedBy = 0;
    string m_CreatedIP = string.Empty;
    string m_UpdatedIP = string.Empty;
    DateTime m_Created_Date;
    DateTime m_Updated_Date;
    string m_Entity_Name = string.Empty;
    string m_Entity_Code = string.Empty;
    string m_Entity_Type_Code = string.Empty;
    string m_Entity_Company_Code = string.Empty;
    string m_Entity_Company_Desc = string.Empty;

    #region Propertiers

    public int SrNo
    {
        get { return m_SrNo; }
        set { m_SrNo = value; }
    }
    public int User_ID
    {
        get { return m_User_ID; }
        set { m_User_ID = value; }
    }
    public int Session_ID
    {
        get { return m_Session_ID; }
        set { m_Session_ID = value; }
    }
    public DateTime SignIn_Time
    {
        get { return m_SignIn_Time; }
        set { m_SignIn_Time = value; }
    }
    
    public DateTime SignOut_Time
    {
        get { return m_SignOut_Time; }
        set { m_SignOut_Time = value; }
    }
    
    public string Username
    {
        get { return m_Username; }
        set { m_Username = value; }
    }
    public string Emailid
    {
        get { return m_emailid; }
        set { m_emailid = value; }
    }
    public string DomainName
    {
        get { return m_DomainName; }
        set { m_DomainName = value; }
    }
    public string MacAddress
    {
        get { return m_MacAddress; }
        set { m_MacAddress = value; }
    }
    public string IPAddress
    {
        get { return m_IPAddress; }
        set { m_IPAddress = value; }
    }
    public string ServerIP
    {
        get { return m_ServerIP; }
        set { m_ServerIP = value; }
    }
    public string DatabaseName
    {
        get { return m_DatabaseName; }
        set { m_DatabaseName = value; }
    }
    public string InstanceName
    {
        get { return m_InstanceName; }
        set { m_InstanceName = value; }
    }
    public DateTime Start_Date
    {
        get { return m_Start_Date; }
        set { m_Start_Date = value; }
    }

    public DateTime End_Date
    {
        get { return m_End_Date; }
        set { m_End_Date = value; }
    }

    public string Active
    {
        get { return m_Active; }
        set { m_Active = value; }
    }
    public int CreatedBy
    {
        get { return m_CreatedBy; }
        set { m_CreatedBy = value; }
    }

    public int UpdatedBy
    {
        get { return m_UpdatedBy; }
        set { m_UpdatedBy = value; }
    }
    public string CreatedIP
    {
        get { return m_CreatedIP; }
        set { m_CreatedIP = value; }
    }
    public string UpdatedIP
    {
        get { return m_UpdatedIP; }
        set { m_UpdatedIP = value; }
    }
    public DateTime Created_Date
    {
        get { return m_Created_Date; }
        set { m_Created_Date = value; }
    }
    public DateTime Updated_Date
    {
        get { return m_Updated_Date; }
        set { m_Updated_Date = value; }
    }
    public string Mobile
    {
        get { return m_mobile; }
        set { m_mobile = value; }
    }
    public string Entity_Name
    {
        get { return m_Entity_Name; }
        set { m_Entity_Name = value; }
    }
    public string Entity_Code
    {
        get { return m_Entity_Code; }
        set { m_Entity_Code = value; }
    }
    public string Entity_Type_Code
    {
        get { return m_Entity_Type_Code; }
        set { m_Entity_Type_Code = value; }
    }
    public string Entity_Company_Code
    {
        get { return m_Entity_Company_Code; }
        set { m_Entity_Company_Code = value; }
    }
    public string Entity_Company_Desc
    {
        get { return m_Entity_Company_Desc; }
        set { m_Entity_Company_Desc = value; }
    }

    #endregion Properties
}
