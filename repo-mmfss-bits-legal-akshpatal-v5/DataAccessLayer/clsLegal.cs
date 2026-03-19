using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DatabaseAccess;


/// <summary>
/// Summary description for clsLegal
/// </summary>
public class clsLegal
{
    #region "Private Properties"

    private int intYear;
    private string strf_HrisCd;
    private string strf_SAPCd;
    private string strf_BrnCd;
    private string strf_BrnNm;
    private string strf_StateSNCd;
    private string strf_StateGeoCd;
    private string strf_StateNm;
    private string strf_Month;
    private string strf_MainModNm;
    private bool active;
    private DateTime activefromdate;
    private DateTime activetodate;
    private string createdip;
    private DateTime createdon;
    private string createdby;
    private string updatedip;
    private string updatedby;
    private DateTime updatedon;
    private long sessionid;
    private long formid;
    private string formidcode;
    private string createdbyuname;
    private string updatedbyuname;



    #endregion
    #region "Public Properties"

    string _EmpName;
    public string f_MainModNm
    {
        get { return strf_MainModNm; }
        set { strf_MainModNm = value; }
    }
    public string EmpName
    {
        get { return _EmpName; }
        set { _EmpName = value; }
    }

    public int Year
    {
        get
        {
            return intYear;
        }
        set
        {
            intYear = value;
        }
    }

    public string HrisCd
    {
        get
        {
            return strf_HrisCd;
        }
        set
        {
            strf_HrisCd = value;
        }
    }

    public string SAPCd
    {
        get
        {
            return strf_SAPCd;
        }
        set
        {
            strf_SAPCd = value;
        }
    }
    public string BrnCd
    {
        get
        {
            return strf_BrnCd;
        }
        set
        {
            strf_BrnCd = value;
        }
    }
    public string BrnNm
    {
        get
        {
            return strf_BrnNm;
        }
        set
        {
            strf_BrnNm = value;
        }
    }
    public string StateCd
    {
        get
        {
            return strf_StateGeoCd;
        }
        set
        {
            strf_StateGeoCd = value;
        }
    }
    public string StateSNCd
    {
        get
        {
            return strf_StateSNCd;
        }
        set
        {
            strf_StateSNCd = value;
        }
    }
    public string StateNm
    {
        get
        {
            return strf_StateNm;
        }
        set
        {
            strf_StateNm = value;
        }
    }
    public string Month
    {
        get
        {
            return strf_Month;
        }
        set
        {
            strf_Month = value;
        }
    }

    //

    public bool Active
    {
        get
        {
            return active;
        }
        set
        {
            active = value;
        }
    }
    public DateTime Activefromdate
    {
        get { return activefromdate; }
        set { activefromdate = value; }
    }
    public DateTime Activetodate
    {
        get { return activetodate; }
        set { activetodate = value; }
    }
    string _CreatediD = string.Empty;

    public string CreatediD
    {
        get { return _CreatediD; }
        set { _CreatediD = value; }
    }
    public string Createdip
    {
        get
        {
            return createdip;
        }
        set
        {
            createdip = value;
        }
    }
    string _CreatedType = string.Empty;

    public string CreatedType
    {
        get { return _CreatedType; }
        set { _CreatedType = value; }
    }
    public DateTime Createdon
    {
        get
        {
            return createdon;
        }
        set
        {
            createdon = value;
        }
    }
    string _CreatedbyUname = string.Empty;

    public string CreatedbyUname
    {
        get { return _CreatedbyUname; }
        set { _CreatedbyUname = value; }
    }
    public string Createdby
    {
        get
        {
            return createdby;
        }
        set
        {
            createdby = value;
        }
    }

    string _UpdatedType = string.Empty;

    public string UpdatedType
    {
        get { return _UpdatedType; }
        set { _UpdatedType = value; }
    }
    public string Updatedip
    {
        get
        {
            return updatedip;
        }
        set
        {
            updatedip = value;
        }
    }
    //string _UpdatedbyUname = string.Empty;

    //public string UpdatedbyUname
    //{
    //    get { return _UpdatedbyUname; }
    //    set { _UpdatedbyUname = value; }
    //}
    string _UpdatedID = string.Empty;

    public string UpdatedID
    {
        get { return _UpdatedID; }
        set { _UpdatedID = value; }
    }
    public string Updatedby
    {
        get
        {
            return updatedby;
        }
        set
        {
            updatedby = value;
        }
    }

    public DateTime Updatedon
    {
        get
        {
            return updatedon;
        }
        set
        {
            updatedon = value;
        }
    }

    public long SessionID
    {
        get { return sessionid; }
        set { sessionid = value; }
    }


    public long FormID
    {
        get { return formid; }
        set { formid = value; }
    }


    public string FormIDCode
    {
        get { return formidcode; }
        set { formidcode = value; }
    }


    public string CreatedByUname
    {
        get { return createdbyuname; }
        set { createdbyuname = value; }
    }


    public string UpdatedByUname
    {
        get { return updatedbyuname; }
        set { updatedbyuname = value; }
    }


    int _Day;
    public int Day
    {
        get { return _Day; }
        set { _Day = value; }
    }

    int _MonthID;
    public int MonthId
    {
        get { return _MonthID; }
        set { _MonthID = value; }
    }
    #endregion
     DBConnect objDBConnect = new DBConnect();
	public clsLegal()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public int SaveContractAllocation(StateWiseContractAllocationBO objSWCA)
    {
        int Result = 0;
        try
        {
            Result = objDBConnect.SaveContractAllocation(objSWCA);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return Result;
    }
    public int UpdateContractAllocationAuth1(clsLegal objclsLegal)
    {
        int res = 0;
        try
        {
            res = objDBConnect.UpdateContractAllocationAuth1(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return res;
    }
    public int UpdateContractAllocation(clsLegal objclsLegal)
    {
        int res = 0;
        try
        {
            res = objDBConnect.UpdateContractAllocation(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return res;
    }
    public bool InsertLegalEmployeeLnkBranch(clsLegal objclsLegal,ref string Err)
    {
        bool res = false;
         
        try
        {

            res = objDBConnect.InsertLegalEmployeeLnkBranch(objclsLegal,ref Err);
            
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return false;
        }
        return res;
    }
    public bool UpdateLegalEmployeeLnkBranch(clsLegal objclsLegal)
    {
        bool res = false;
        try
        {
            res = objDBConnect.UpdateLegalEmployeeLnkBranch(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return res;
    }
    public bool UpdateLegalEmployeeLnkBranchAuth1(clsLegal objclsLegal)
    {
        bool res = false;
        try
        {
            res = objDBConnect.UpdateLegalEmployeeLnkBranchAuth1(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return res;
    }
    public int DeleteLegalEmployeeLnkBranch(clsLegal objclsLegal)
    {
        int res = 0;
        try
        {
            res = objDBConnect.DeleteLegalEmployeeLnkBranch(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
           // throw ex;
        }
        return res;
    }
    public DataTable GetLnklegalEmp(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt= objDBConnect.GetlnkLegalEmployee(objclsLegal);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            //throw ex;
        }
        return dt;
    }
    public DataTable GetlegalEmpBranchWise(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetLegalEmployeeDtl(objclsLegal);
        }
        catch (Exception ex)
        {
           // throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetBrancheByStateID(string StateID)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetBrancheByStateID(StateID);
        }
        catch (Exception ex)
        {
           // throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetLnklegalEmpForValidation(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetlnkLegalEmployeeValidation(objclsLegal);
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetPreviousMonth_LnkLegalEmployeeByState(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.Get_PreviousMonth_LnkLegalEmployeeByState(objclsLegal);
        }
        catch (Exception ex)
        {
           // throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetLnklegalEmpByState(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetlnkLegalEmployeeForState(objclsLegal);
        }
        catch (Exception ex)
        {
           // throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetlnkLegalEmployeeForAuth(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetlnkLegalEmployeeForAuth(objclsLegal);
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetlnkLegalEmployeeForAuth1(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetlnkLegalEmployeeForAuth1(objclsLegal);
        }
        catch (Exception ex)
        {
            //throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetValidDate(clsLegal objclsLegal)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetValidDate(objclsLegal);
        }
        catch (Exception ex)
        {
           // throw ex;
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
   


    public DataTable GetBranchEmployeeMapping(string Month, string Year, string StateCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetBranchEmpMappingList(Month, Year, StateCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetStateWiseContractAllocatedEmployeeForAuth1(string Month, string Year, string StateCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetStateWiseContractAllocatedEmployeeForAuth1(Month, Year, StateCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataTable GetStateWiseContractAllocatedEmployeeForAuth2(string Month, string Year, string StateCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetStateWiseContractAllocatedEmployeeForAuth2(Month, Year, StateCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public DataSet GetCountDetails(string strStateCode, string strStateName, string strBranchCode)
    {
        DataSet ds = new DataSet();
        try
        {
            ds = objDBConnect.GetCountDetails(strStateCode, strStateName, strBranchCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return ds;
    }
    public DataTable GeMonth()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GeMonth();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }

    public DataTable GetYear()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GeYear();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }

    public DataTable GetState()
    {
        DataTable dt = new DataTable();
        try
        {
             dt = objDBConnect.GetStateDetails();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }

    public DataSet GetBranchEmpLegalCount(string StateCode, string StateName, string Branch)
    {
        DataSet ds = new DataSet();
        try
        {
            ds = objDBConnect.GetBranchEmpLegalCount(StateCode, StateName, Branch);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return ds;
    }
    public DataTable GetBranchData(string strSearchCode, string strSearchText, string strEmpCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.GetBranchData(strSearchCode, strSearchText, strEmpCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }

    public DataTable GetBranchDetails(string EmpCode, string BranchCode, string MonthID,  ref string Err)
    {
        DataTable dt = new DataTable();
        try 
        {
            dt = objDBConnect.GetBranchDetails(EmpCode, BranchCode, MonthID, ref Err);
            return dt;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }

  
    public DataTable Get_LegalStateHead(string strEntityID, string strSearchText)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objDBConnect.Get_LegalStateHead(strEntityID, strSearchText);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        }
        return dt;
    }
    public object ID { get; set; }
}