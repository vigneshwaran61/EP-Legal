using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Data;
using System.IO;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Configuration;
using Ionic.BZip2;
using Ionic.Zip;
using BusinessAnalysis;
using BusinessObject;
using AkshPatal.Transfer;

namespace AkshPatal.UI
{
    public partial class frmNoticeDownload : System.Web.UI.Page
    {
        Notice_GenerationBO objBO = null;
        Notice_GenerationBAL objBAL = null;
        UserLoginBO objUserBO = null;
        frmNoticeDownloadBO objDwnlBO = null;
        string Err = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Green, "");
                if (!IsPostBack)
                {
                    periodBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string dir1 = ConfigurationManager.AppSettings["NoticeDownloadPath"].ToString();
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                int RowId = row.RowIndex;
                Label lblpath = (Label)gvFile.Rows[RowId].FindControl("lblpath");
                if (lblpath.Text != "")
                {
                    Label lblfolderName = (Label)gvFile.Rows[RowId].FindControl("lblBranch");
                    string FolderName = lblfolderName.Text;
                    string fileName = System.IO.Path.GetFileName(lblpath.Text);
                    // string path = System.IO.Path.GetDirectoryName(lblpath.Text);
                    //string sourcePath = lblpath.Text;
                    System.IO.Directory.CreateDirectory(dir1 + "\\" + FolderName);
                    string path1 = dir1 + "\\" + FolderName;

                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                    {
                        File.Copy(lblpath.Text, path1 + "\\" + fileName);
                        using (ZipFile zip = new ZipFile())
                        {
                            zip.AddDirectory(dir1 + "\\" + FolderName);
                            zip.Save(path1 + FolderName + ".zip");
                        }
                    }
                    //File.Copy(lblpath.Text, path1 + "\\" + fileName);
                    //using (ZipFile zip = new ZipFile())
                    //{
                    //    zip.AddDirectory(dir1 + "\\" + FolderName);
                    //    zip.Save(path1 + FolderName + ".zip");
                    //}
                    insert(FolderName);
                    FileInfo file = new FileInfo(path1 + FolderName + ".zip");
                    Response.Clear();
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.AppendHeader("Content-Disposition", "attachment; filename =" + FolderName + ".zip");
                    Response.AppendHeader("Content-Length", file.Length.ToString());
                    Response.ContentType = "application/download";
                    Response.WriteFile(file.FullName);
                    File.SetAttributes(path1, FileAttributes.Normal);
                    System.IO.Directory.Delete(dir1 + "\\" + FolderName, true);
                    Response.Flush();
                    Response.Close();
                    Response.End();
                }
                else
                {
                    MessageUpdate(Color.Red, "Notice Doesn't Exists For this Period.");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        private void insert(string FolderName)
        {
            try
            {
                objUserBO = (UserLoginBO)Session["UserLogin"];
                objDwnlBO = new frmNoticeDownloadBO();
                objBAL = new Notice_GenerationBAL();
                objDwnlBO.F_EntityCode = objUserBO.EntityCode;
                objDwnlBO.F_EntityName = objUserBO.EntityName;
                objDwnlBO.F_EntityType = objUserBO.EntityType;
                objDwnlBO.F_BranchCode = FolderName;
                objDwnlBO.f_CreatedBy = objUserBO.EntityCode;
                objDwnlBO.F_CreatedByUName = objUserBO.EntityName;
                objDwnlBO.F_CreatedIP = objUserBO.LoginIP;
                objDwnlBO.F_SessionID = objUserBO.SessionId;
                objDwnlBO.F_ProcessFlag = "1";
                int i = objBAL.InsertAccessNoticedownload_Log(objDwnlBO, ref Err);
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void MessageUpdate(Color objColor, string msg)
        {
            try
            {
                Label lblErr = (Label)Master.FindControl("lblErrormsg");
                lblErr.ForeColor = objColor;
                lblErr.Text = msg;
                ((UpdatePanel)this.Master.FindControl("update")).Update();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void Btndownload_Click(object sender, EventArgs e)
        {
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                string dir1 = ConfigurationManager.AppSettings["NoticeDownloadPath"].ToString();
                string foldername = ddlRegion.SelectedItem.Text;
                if (gvFile.Rows.Count > 0)
                {
                    System.IO.Directory.CreateDirectory(dir1 + "\\" + foldername);
                    string path1 = dir1 + "\\" + foldername;
                    for (int i = 0; i < gvFile.Rows.Count; i++)
                    {
                        Label lblpath = (Label)gvFile.Rows[i].FindControl("lblpath");
                        if (lblpath.Text != "")
                        {
                            Label lblfolderName = (Label)gvFile.Rows[i].FindControl("lblBranch");
                            string FolderName = lblfolderName.Text;
                            string fileName = System.IO.Path.GetFileName(lblpath.Text);
                            string rootpath = System.IO.Path.GetDirectoryName(lblpath.Text);
                            bool flag = FileExists(rootpath, fileName);
                            if (flag)
                            {
                                File.Copy(lblpath.Text, path1 + "\\" + fileName);
                                insert(FolderName);
                            }
                        }
                        else
                        {
                            MessageUpdate(Color.Red, "Notice Doesn't Exists For this Period.");
                            return;
                        }
                    }
                    using (ZipFile zip = new ZipFile())
                    {

                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                        {
                            zip.AddDirectory(dir1 + "\\" + foldername);
                            zip.Save(path1 + ".zip");
                        }
                        //zip.AddDirectory(dir1 + "\\" + foldername);
                        //zip.Save(path1 + ".zip");
                    }

                    FileInfo file = new FileInfo(path1 + ".zip");
                    Response.Clear();
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.AppendHeader("Content-Disposition", "attachment; filename =" + foldername + ".zip");
                    Response.AppendHeader("Content-Length", file.Length.ToString());
                    Response.ContentType = "application/download";
                    Response.WriteFile(file.FullName);
                    File.SetAttributes(path1, FileAttributes.Normal);
                    System.IO.Directory.Delete(dir1 + "\\" + foldername, true);
                    // System.IO.Directory.Delete(@"H:\Aliasger\DownloadAll.zip", true);
                    Response.Flush();
                    Response.Close();
                    Response.End();
                }
                else
                {
                    MessageUpdate(Color.Red, "No Record Found Unable To Download.");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlRegion.SelectedItem.Text != "--Select--")
                {

                    DataTable dtBranch = (DataTable)Session["dtBranch"];
                    string val = ddlRegion.SelectedValue;
                    DataRow[] drs = dtBranch.Select("REGION='" + val + "'");
                    DataTable dt2 = dtBranch.Clone();

                    foreach (DataRow d in drs)
                    {
                        dt2.ImportRow(d);
                    }
                    if (dt2.Rows.Count > 0)
                    {
                        gvFile.DataSource = dt2;
                        gvFile.DataBind();
                        gvFile.Visible = true;
                        Btndownload.Visible = true;
                    }
                    else
                    {
                        gvFile.Visible = false;
                        Btndownload.Visible = false;
                    }
                    var Branch = from row in dt2.AsEnumerable()
                                 select new
                                 {
                                     Branch = row["BRANCH"].ToString(),
                                     BranchName = row["BranchName"].ToString()
                                 };
                    var BranchArray = Branch.Distinct().ToArray();
                    if (BranchArray != null)
                    {
                        ddlBranch.DataSource = BranchArray;
                        ddlBranch.DataTextField = "BranchName";
                        ddlBranch.DataValueField = "BRANCH";
                        ddlBranch.DataBind();
                        ddlBranch.Items.Insert(0, "--Select--");
                        Btndownload.Visible = true;
                    }
                    Session["dt2"] = dt2;

                }
                else
                {
                    ddlBranch.Items.Clear();
                    Btndownload.Visible = false;
                    gvFile.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlRegion.SelectedItem.Text != "--Select--")
                {
                    if (ddlBranch.SelectedItem.Text != "--Select--")
                    {
                        DataTable dtBranch = (DataTable)Session["dt2"];
                        string val = ddlBranch.SelectedValue;
                        DataRow[] drs = dtBranch.Select("BRANCH='" + val + "'");
                        DataTable dt2 = dtBranch.Clone();

                        foreach (DataRow d in drs)
                        {
                            dt2.ImportRow(d);
                        }
                        if (dt2.Rows.Count > 0)
                        {
                            gvFile.DataSource = dt2;
                            gvFile.DataBind();
                            Btndownload.Visible = true;
                            gvFile.Visible = true;
                        }
                    }
                    else
                    {
                        DataTable dtBranch = (DataTable)Session["dtBranch"];
                        string val = ddlRegion.SelectedValue;
                        DataRow[] drs = dtBranch.Select("REGION='" + val + "'");
                        DataTable dt2 = dtBranch.Clone();
                        foreach (DataRow d in drs)
                        {
                            dt2.ImportRow(d);
                        }
                        if (dt2.Rows.Count > 0)
                        {
                            gvFile.DataSource = dt2;
                            gvFile.DataBind();
                        }
                    }
                }
                else
                {
                    gvFile.Visible = false;
                    Btndownload.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlnotice_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlPeriod.SelectedValue == "--Select--")
                {
                    ((Label)Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Master.FindControl("lblErrormsg")).Text = " Select Date";
                }
                else
                {
                    Check();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        void clear()
        {
            try
            {
                ddlRegion.Items.Clear();
                ddlBranch.Items.Clear();
                gvFile.DataSource = null;
                gvFile.DataBind();
                gvFile.Visible = false;
                Btndownload.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        void Check()
        {
            try
            {
                if (ddlPeriod.SelectedValue == "0")
                {
                    ((Label)Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Master.FindControl("lblErrormsg")).Text = " Select Date";

                }
                else if (ddlnotice_name.SelectedValue == "0")
                {
                    ((Label)Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Master.FindControl("lblErrormsg")).Text = "Select Notice Type";
                    clear();
                }
                else
                {
                    clear();
                    Bind();
                    rigionBind();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        void rigionBind()
        {
            try
            {
                DataTable dtBranch = (DataTable)Session["dtBranch"];
                var region = from row in dtBranch.AsEnumerable()
                             select new
                             {
                                 region = row["region"].ToString(),
                                 rgndes = row["rgndes"].ToString()
                             };
                var regionArray = region.Distinct().ToArray();
                if (regionArray != null)
                {
                    ddlRegion.DataSource = regionArray;
                    ddlRegion.DataTextField = "rgndes";
                    ddlRegion.DataValueField = "region";
                    ddlRegion.DataBind();
                    ddlRegion.Items.Insert(0, "--Select--");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        void Bind()
        {
            try
            {
                objUserBO = (UserLoginBO)Session["UserLogin"];
                objBAL = new Notice_GenerationBAL();
                objBO = new Notice_GenerationBO();
                string id = objUserBO.EntityID;
                string branchName = string.Empty;
                objBO.Notice_Name = ddlnotice_name.SelectedItem.Text;
                objBO.Period = ddlPeriod.SelectedValue;
                objBO.Notice_Type = ddlnotice_name.SelectedValue;
                objBO.Type = "Generate";
                DataTable dtBranch = new DataTable();
                dtBranch.Columns.Add("REGION", typeof(string));
                dtBranch.Columns.Add("RGNDES", typeof(string));
                dtBranch.Columns.Add("BRANCH", typeof(string));
                dtBranch.Columns.Add("FolderName", typeof(string));
                dtBranch.Columns.Add("path", typeof(string));
                dtBranch.Columns.Add("BranchName", typeof(string));
                dtBranch.Columns.Add("RegionDesc", typeof(string));
                dtBranch.Columns.Add("StateDesc", typeof(string));
                DataTable dt = objBAL.GetBranchLinked(id, ref Err);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string dir1 = ConfigurationManager.AppSettings["NOTICEPATH"].ToString(); //HttpContext.Current.Request.ApplicationPath;
                        if (objBO.NoticeAgainst != "C")
                        {
                            if (objBO.Notice_Type == "D")
                                dir1 = dir1 + "\\Demand Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "\\" + objBO.Period + "\\";// + DateTime.Now.ToString("yyyyMM") + "\\";
                            else if (objBO.Notice_Type == "R")
                                dir1 = dir1 + "\\Reminder Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "\\" + objBO.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                            else if (objBO.Notice_Type == "C")
                                dir1 = dir1 + "\\Recall Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "\\" + objBO.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                        }
                        else
                        {
                            if (objBO.Notice_Type == "D")
                                dir1 = dir1 + "\\Demand Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "_CO\\" + objBO.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                            else if (objBO.Notice_Type == "R")
                                dir1 = dir1 + "\\Reminder Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "_CO\\" + objBO.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                            else if (objBO.Notice_Type == "C")
                                dir1 = dir1 + "\\Recall Notices\\" + objBO.Notice_Name + "s_" + objBO.Period + "\\" + objBO.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                        }

                        DataRow dtRow1;
                        dtRow1 = dtBranch.NewRow();

                        branchName = dt.Rows[i]["BRANCH"].ToString();
                        DataTable dt1 = objBAL.GetRegionBranch(branchName, ref Err);
                        string FolderName = dt1.Rows[0]["FolderName"].ToString();
                        string Region = dt1.Rows[0]["REGION"].ToString();
                        string Region_Code = dt1.Rows[0]["RGNDES"].ToString();
                        string Branch_Code = dt1.Rows[0]["BRANCH"].ToString();
                        string BranchName = dt1.Rows[0]["BranchName"].ToString();
                        string RegionDesc = dt1.Rows[0]["RegionDesc"].ToString();
                        string StateDesc = dt1.Rows[0]["StateDesc"].ToString();

                        string fullName = string.Empty;
                        dir1 = dir1 + FolderName;
                        if (Directory.Exists(dir1))
                        {
                            string rootpath = dir1;
                            string filename = string.Empty;
                            string partialName = branchName + "_";
                            DirectoryInfo hdDirectoryInWhichToSearch = new DirectoryInfo(dir1);
                            FileInfo[] filesInDir = hdDirectoryInWhichToSearch.GetFiles("*" + partialName + "*.pdf");
                            foreach (FileInfo foundFile in filesInDir)
                            {
                                fullName = foundFile.FullName;
                                filename = Path.GetFileName(fullName);
                            }
                            bool flag = FileExists(rootpath, filename);
                            if (flag)
                            {
                                dtRow1["REGION"] = Region;
                                dtRow1["RGNDES"] = Region_Code;
                                dtRow1["BRANCH"] = Branch_Code;
                                dtRow1["path"] = fullName;
                                dtRow1["BranchName"] = BranchName;
                                dtRow1["FolderName"] = FolderName;
                                dtRow1["RegionDesc"] = RegionDesc;
                                dtRow1["StateDesc"] = StateDesc;
                                dtBranch.Rows.Add(dtRow1);
                                dir1 = string.Empty;
                            }
                        }
                        else
                        {
                            dtRow1["REGION"] = Region;
                            dtRow1["RGNDES"] = Region_Code;
                            dtRow1["BRANCH"] = Branch_Code;
                            dtRow1["path"] = fullName;
                            dtRow1["BranchName"] = BranchName;
                            dtRow1["FolderName"] = FolderName;
                            dtRow1["RegionDesc"] = RegionDesc;
                            dtRow1["StateDesc"] = StateDesc;
                            dtBranch.Rows.Add(dtRow1);
                            dir1 = string.Empty;
                        }
                    }
                }
                dtBranch.DefaultView.Sort = "REGION ASC";
                // gvFile.DataSource = dtBranch;
                // gvFile.DataBind();
                Session["dtBranch"] = dtBranch;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        void periodBind()
        {
            try
            {
                objBAL = new Notice_GenerationBAL();
                DataTable dt = objBAL.GetNoticePeriod(ref Err);
                if (dt.Rows.Count > 0)
                {
                    ddlPeriod.DataSource = dt;
                    ddlPeriod.DataTextField = "YYYYMM";
                    ddlPeriod.DataValueField = "YYYYMM";
                    ddlPeriod.DataBind();
                    ddlPeriod.Items.Insert(0, "--Select--");
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }

        }
        private bool FileExists(string rootpath, string filename)
        {
            try
            {
                if (File.Exists(Path.Combine(rootpath, filename)))
                    return true;

                foreach (string subDir in Directory.GetDirectories(rootpath, "*", SearchOption.AllDirectories))
                {
                    if (File.Exists(Path.Combine(rootpath, filename)))
                        return true;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return false;
            }

           
        }
        protected void ddlPeriod_SelectedIndexChanged1(object sender, EventArgs e)
        {
            try
            {
                if (ddlPeriod.SelectedValue == "--Select--")
                {
                    clear();
                    // ddlPeriod.SelectedValue = "0";
                    ddlnotice_name.SelectedValue = "0";
                    ((Label)Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Red;
                    ((Label)Master.FindControl("lblErrormsg")).Text = " Select Date";
                }
                else
                {
                    clear();
                    ddlnotice_name.SelectedValue = "0";
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                
            }

        }
    }
}