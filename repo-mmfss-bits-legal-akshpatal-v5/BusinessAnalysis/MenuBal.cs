using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DataAccessLayer;

namespace BusinessAnalysis
{
    public class MenuBal
    {
        public MenuBal()
        { }

        MenuDal objMenuDal = null;

        public DataSet GetParentMenu(string Type, string AppCode, string UserName, ref string Err)
        {
            try 
            {
                objMenuDal = new MenuDal();
                DataSet ds = objMenuDal.GetParentMenu(Type, AppCode, UserName, ref Err);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetHomeLink(string SysCode, string SysType, ref string Err)
        {
            try
            {
                objMenuDal = new MenuDal();
                DataSet ds = objMenuDal.GetHomeLink(SysCode, SysType, ref Err);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
        public DataSet GetHomeLink_Test(string SysCode, string SysType, string ServerIP,ref string Err)
        {
            try
            {
                objMenuDal = new MenuDal();
                DataSet ds = objMenuDal.GetHomeLink_Test(SysCode, SysType, ServerIP);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }

        public DataSet GetSystemActivation(string SysCode, string SysType, ref string Err)
        {
            try
            {
                objMenuDal = new MenuDal();
                DataSet ds = objMenuDal.GetSystemActivation(SysCode, SysType, ref Err);
                return ds;
            }
            catch (Exception ex)
            {
                Err = ex.Message.ToString();
                ExceptionLog.LogException(ex, ex.Source);
                return null;
            }
        }
    }
}
