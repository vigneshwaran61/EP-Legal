using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ExceptionUtility
{
    public class ExceptionLogBO
    {
        #region Properties
        private string _App_Name;
        public string App_Name
        {
            get { return _App_Name; }
            set { _App_Name = value; }
        }

        private string _MainModule;
        public string MainModule
        {
            get { return _MainModule; }
            set { _MainModule = value; }
        }
        private string _SubModule;
        public string SubModule
        {
            get { return _SubModule; }
            set { _SubModule = value; }
        }

        private string _Err_Type;
        public string Err_Type
        {
            get { return _Err_Type; }
            set { _Err_Type = value; }
        }

        private string _Err_Execp;
        public string Err_Execp
        {
            get { return _Err_Execp; }
            set { _Err_Execp = value; }
        }

        private DateTime _Err_Date;
        public DateTime Err_Date
        {
            get { return _Err_Date; }
            set { _Err_Date = value; }
        }

        private string _Err_Source;
        public string Err_Source
        {
            get { return _Err_Source; }
            set { _Err_Source = value; }
        }
        #endregion
    }

}