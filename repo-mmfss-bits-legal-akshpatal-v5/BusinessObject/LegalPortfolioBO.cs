using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class LegalPortfolioBO
{
	public LegalPortfolioBO()
	{
		
	}
    private string _CountryDesc = string.Empty;

    public string CountryDesc
    {
        get { return _CountryDesc; }
        set { _CountryDesc = value; }
    }
    private string _Zone = string.Empty;

    public string Zone
    {
        get { return _Zone; }
        set { _Zone = value; }
    }

    private string _SapCode = string.Empty;

    public string SapCode
    {
        get { return _SapCode; }
        set { _SapCode = value; }
    }

    private string _ContractNo = string.Empty;

    public string ContractNo
    {
        get { return _ContractNo; }
        set { _ContractNo = value; }
    }

    private string f_Visited = string.Empty;

    public string Visited
    {
        get { return f_Visited; }
        set { f_Visited = value; }
    }
    private string f_VehicleAvailable = string.Empty;

    public string VehicleAvailable
    {
        get { return f_VehicleAvailable; }
        set { f_VehicleAvailable = value; }
    }
    private string f_BorrowerAvailable = string.Empty;

    public string BorrowerAvailable
    {
        get { return f_BorrowerAvailable; }
        set { f_BorrowerAvailable = value; }
    }

    private string f_AddressChanged = string.Empty;

    public string AddressChanged
    {
        get { return f_AddressChanged; }
        set { f_AddressChanged = value; }
    }
    private string f_BorrowerAddress = string.Empty;

    public string BorrowerAddress
    {
        get { return f_BorrowerAddress; }
        set { f_BorrowerAddress = value; }
    }
    private string f_GuarantorAddress = string.Empty;

    public string GuarantorAddress
    {
        get { return f_GuarantorAddress; }
        set { f_GuarantorAddress = value; }
    }
    private string f_Potential = string.Empty;

     public string Potential
    {
        get { return f_Potential; }
        set { f_Potential = value; }
    }
     private string f_ImmovableProperty = string.Empty;

     public string ImmovableProperty
    {
        get { return f_ImmovableProperty; }
        set { f_ImmovableProperty = value; }
    }
     private string f_Gender = string.Empty;

     public string Gender
     {
         get { return f_Gender; }
         set { f_Gender = value; }
     }
     private string f_SourceOfIncome = string.Empty;

     public string SourceOfIncome
     {
         get { return f_SourceOfIncome; }
         set { f_SourceOfIncome = value; }
     }
     private string f_AwardPassed = string.Empty;

     public string AwardPassed
     {
         get { return f_AwardPassed; }
         set { f_AwardPassed = value; }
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

}