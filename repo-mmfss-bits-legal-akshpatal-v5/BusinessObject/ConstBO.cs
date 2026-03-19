using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ConstBO
/// </summary>
public class ConstBO
{
	public ConstBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public const string Reminder = "R";
    public const string Demand = "D";
    public const string Recall = "RC";

    ////////for Request Module////////
    public const string GetValid = "GetValid";
    public const string GetInValid = "GetInValid";
    public const string ValidDataNotFound = "ValidDataNotFound";
    public const string InValidDataNotFound = "InValidDataNotFound";
    public const string SubmitContract = "SubmitContract";
    public const string SelectContract = "SelectContract";
    public const string ResetFields = "ResetFields";
    public const string RdoBranchWise = "BranchWise";
    public const string RdoContractWise = "ContractWise";
    ///////////// End //////////////

   /////////////For Confirm Module///////////
    public const string GetSummary = "Summary";
    public const string GetAll = "All";
    public const string GetDetails = "DETAIL";
   ////////////////End///////////////////
}

