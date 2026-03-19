using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Notice_GenerationBO
/// </summary>
public class Notice_GenerationBO
{
    public string Notice_Name
    {   get ;set;     }

    public string Period
    { get; set; }

    public string NoticeAgainst
    { get; set; }

    public string SessionId
    { get; set; }
   
    public DateTime NoticeDate
    { get; set; }
   
    public string Type
    { get; set; }

    public string Notice_Type
    { get; set; }


    public object CreatedBy { get; set; }

    public object rem_notice_no { get; set; }

    public object Branch { get; set; }

    public object New_hpano { get; set; }
}