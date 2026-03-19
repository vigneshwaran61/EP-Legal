using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAccessLayer;

/// <summary>
/// Summary description for SessionBAL
/// </summary>
public class SessionBAL
{
	public SessionBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
   

    public DataTable Insert(SessionBO SBO)
    {
        SessionDAL SDAL = new SessionDAL();
        try
        {
            return SDAL.Insert(SBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            SDAL = null;
        }
    }

    public DataTable Selectsession(SessionBO SBO)
    {
        SessionDAL SDAL = new SessionDAL();
        try
        {
            return SDAL.Selectsession(SBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            SDAL = null;
        }
    }
    public DataTable SelectsessionUserID(SessionBO SBO)
    {
        SessionDAL SDAL = new SessionDAL();
        try
        {
            return SDAL.SelectsessionUserID(SBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
        finally
        {
            SDAL = null;
        }
    }
    public int Update(SessionBO SBO)
    {
        SessionDAL SDAL = new SessionDAL();
        try
        {
            return SDAL.Update(SBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
        finally
        {
            SDAL = null;
        }
    }
   

}
