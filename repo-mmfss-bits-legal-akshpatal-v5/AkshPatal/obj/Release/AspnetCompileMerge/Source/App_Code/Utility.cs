using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using AkshPatal.App_Code;

namespace AkshPatal
{
    public class Utility
    {
        public static List<DDLCommonBO> BindDDL(DataTable dt)
        {
            List<DDLCommonBO> ListDDLCommonBO = new List<DDLCommonBO>();
            foreach (DataRow dr in dt.Rows)
            {
                DDLCommonBO objDDLCommonBO = new DDLCommonBO();
                objDDLCommonBO.Code = dr[0].ToString();
                objDDLCommonBO.Dec = dr[1].ToString();
                ListDDLCommonBO.Add(objDDLCommonBO);
            }

            return ListDDLCommonBO;
        }
    }
    public class DDLCommonBO
    {
        public string Code;
        public string Dec;
    }
}