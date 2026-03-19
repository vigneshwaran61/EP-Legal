
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DomainClass
/// </summary>
public class DomainClass
{
	public DomainClass()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public string GetDom(System.Web.HttpRequest Request)
    {
        try
        {
            string domainName = Request.Url.Host.ToLower();
            return (domainName);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return "";
        }
    }
}