using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for NoticeRequestBO
/// </summary>
public class ValidNoticeRequestBO
{
    public ValidNoticeRequestBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public string Notice_Name{ get; set; }
    public string Period{ get; set; }
    public string NoticeAgainst { get; set; }
    public string SessionId{ get; set; }
    public DateTime NoticeDate{ get; set; }
    public string Type{ get; set; }
    public string Notice_Type{ get; set; }
    public string ContractNo { get; set; }
    public string EngineNo { get; set; }
    public string ChasisNo { get; set; }
    public string RegNo { get; set; }
    public string Age { get; set; }
    public string state { get; set; }
    public string branch { get; set; }
    public string YYYYMM { get; set; }
    public string New_hpano { get; set; }
    public object CreatedBy { get; set; }

    public object rem_notice_no { get; set; }

    public object Branch { get; set; }

}