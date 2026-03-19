using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for Notice_GenerationBAL
/// </summary>
public class Notice_GenerationBAL
{
	public Notice_GenerationBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable GetLegalRemainder(Notice_GenerationBO objBO, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetLegalRemainder(objBO, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetDataToGenerateNotice(int yyyyMM, string notice_Name, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetDataToGenerateNotice(yyyyMM, notice_Name, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetHoDetail(string branch, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetHoDetail(branch, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public int UpdateNoticeReminder(Notice_GenerationBO objBO, ref string Err)
    {
        try
        {
        return new Notice_GenerationDAL().UpdateNoticeReminder(objBO,ref Err);
        }
        catch(Exception ex)
        {
              Err = ex.Message.ToString();
              ExceptionLog.LogException(ex, ex.Source);
              return 0;
        }
    }

    public DataTable  GetCountNoticeGenerated(string NewHPano, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetCountNoticeGenerated(NewHPano, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }


    public DataTable GetRegionBranch(string branch, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetRegionBranch(branch, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetBranchLinked(string Id, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetBranchLinked(Id, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public DataTable GetNoticePeriod(ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().GetNoticePeriod(ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        }
    }
    public int InsertAccessNoticedownload_Log(frmNoticeDownloadBO objBO, ref string Err)
    {
        try
        {
            return new Notice_GenerationDAL().InsertAccessNoticedownload_Log(objBO, ref Err);
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return 0;
        }
    }
}
