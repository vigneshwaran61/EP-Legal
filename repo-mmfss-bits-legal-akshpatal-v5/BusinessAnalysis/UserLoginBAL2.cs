using System.Data;
using System;

/// <summary>
/// Summary description for UserLoginBAL
/// </summary>
public class UserLoginBAL2
{
    public UserLoginBAL2()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable Check(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.Check(UBO);
        }

        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
    public int UpdateLoginStatus(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.UpdateLoginStatus(UBO);
        }

        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;

        }
        finally
        {
            UDAL = null;
        }
    }
    public DataTable Fill_UserMst_LoggedRecords(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.Fill_UserMst_LoggedRecords(UBO);
        }
       catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
    public DataTable fn_GetUserEmailId(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.fn_GetUserEmailId(UBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
    public int Insert_UserUnlockCode(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.Insert_UserUnlockCode(UBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;

        }
        finally
        {
            UDAL = null;
        }
    }
    public DataTable fn_Get_UserUnlockCodeValid(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.fn_Get_UserUnlockCodeValid(UBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
    public int Update_UserUnlockCode(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.Update_UserUnlockCode(UBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return 0;

        }
        finally
        {
            UDAL = null;
        }
    }
    public DataTable GetUserDetails(UserLoginBO UBO)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.GetUserDetails(UBO);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
    public DataTable GetWorkingBaseCompany(string UserCode)
    {
        UserLoginDAL2 UDAL = new UserLoginDAL2();
        try
        {
            return UDAL.GetWorkingBaseCompany(UserCode);
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;

        }
        finally
        {
            UDAL = null;
        }
    }
}
