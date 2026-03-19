using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Collections.Generic;
using System.Web.UI;
using System.Configuration;
/// <summary>
/// Summary description for ExcelHelper
/// </summary>
public class Export2Excel
{
    public Export2Excel()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    static string FilePath = "";// ConfigurationManager.AppSettings["NoticeDownloadPath"].ToString();

    public static void DataTableToExcel(DataTable tbl, string filename, HttpResponse response)
    {
        try
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("ReminderNotice");

                //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                ws.Cells["A1"].LoadFromDataTable(tbl, true);

                //Format the header for column 1-3
                using (ExcelRange rng = ws.Cells["A1:FZ1"])
                {
                    rng.Style.Font.Bold = true;
                    // rng.Style.Fill.PatternType = ExcelFillStyle.Solid;

                    // //Set Pattern for the background to Solid
                    //// rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));

                    // //Set color to dark blue
                    // rng.Style.Font.Color.SetColor(Color.White);
                }

                //Example how to Format Column 1 as numeric
                using (ExcelRange col = ws.Cells[2, 1, 2 + tbl.Rows.Count, 1])
                {
                    col.Style.Numberformat.Format = "#";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }


                //Write it back to the client
                response.Clear();
                response.AddHeader("content-disposition", "attachment; filename=" + filename + ".xlsx");
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.BinaryWrite(pck.GetAsByteArray());
                response.End();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 

    }



    public static void DataTableToExcel_V1(DataTable tbl, string filename, HttpResponse response)
    {
        try
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("RemainderData");

                //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                ws.Cells["A1"].LoadFromDataTable(tbl, true);

                //Format the header for column 1-3
                using (ExcelRange rng = ws.Cells["A1:FZ1"])
                {
                    rng.Style.Font.Bold = true;
                    // rng.Style.Fill.PatternType = ExcelFillStyle.Solid;

                    // //Set Pattern for the background to Solid
                    //// rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));

                    // //Set color to dark blue
                    // rng.Style.Font.Color.SetColor(Color.White);
                }

                //Example how to Format Column 1 as numeric
                using (ExcelRange col = ws.Cells[2, 1, 2 + tbl.Rows.Count, 1])
                {
                    col.Style.Numberformat.Format = "#";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }


                //Write it back to the client
                response.Clear();
                response.AddHeader("content-disposition", "attachment; filename=" + filename + ".xlsx");
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.BinaryWrite(pck.GetAsByteArray());
                //response.TransmitFile(FilePath+"\\" + filename);
                response.End();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 

    }

    private bool ExportToExcel(DataTable dt, ref string Err)
    {
        try
        {
            string path=FilePath;

            using (ExcelPackage p = new ExcelPackage())
            {
                //set the workbook properties and add a default sheet in it
                //SetWorkbookProperties(p);
                //Create a sheet
                ExcelWorksheet ws = CreateSheet(p, "Sheet1");
                // DataTable dt = CreateDataTable(); //My Function which generates DataTable

                //Merging cells and create a center heading for out table
                //ws.Cells[1, 1].Value = "EMPLOYEE LIST";
                //ws.Cells[1, 1, 1, dt.Columns.Count].Merge = true;
                //ws.Cells[1, 1, 1, dt.Columns.Count].Style.Font.Bold = true;
                //ws.Cells[1, 1, 1, dt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                int rowIndex = 1;

                CreateHeader(ws, ref rowIndex, dt);
                CreateData(ws, ref rowIndex, dt);
                //CreateFooter(ws, ref rowIndex, dt);

                //AddComment(ws, 5, 10, "Sunil's comment", "Sunil Gautam");

                //string path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Application.StartupPath)), "Zeeshan Umar.jpg");
                //AddImage(ws, 10, 0, path);

                //AddCustomShape(ws, 10, 7, eShapeStyle.Ellipse, "Text inside Ellipse.");

                Byte[] bin = p.GetAsByteArray();
                string file = path;
                File.WriteAllBytes(file, bin);
            }
            return true;
        }
        catch (Exception ex)
        {
            Err = ex.Message.ToString();
            ExceptionLog.LogException(ex, ex.Source);
            return false;
        }
    }

    private static ExcelWorksheet CreateSheet(ExcelPackage p, string sheetName)
    {
        try
        {
            p.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet ws = p.Workbook.Worksheets[1];
            ws.Name = sheetName; //Setting Sheet's name
            return ws;
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return null;
        } 

    }

    private static void CreateData(ExcelWorksheet ws, ref int rowIndex, DataTable dt)
    {
        try
        {
            int colIndex = 0;
            foreach (DataRow dr in dt.Rows) // Adding Data into rows
            {
                colIndex = 1;
                rowIndex++;
                foreach (DataColumn dc in dt.Columns)
                {
                    var cell = ws.Cells[rowIndex, colIndex];

                    //Setting Value in cell
                    cell.Value = dr[dc.ColumnName];

                    //Setting borders of cell
                    var border = cell.Style.Border;
                    border.Left.Style = border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    colIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 
    }

    private static void CreateHeader(ExcelWorksheet ws, ref int rowIndex, DataTable dt)
    {
        try
        {
            int colIndex = 1;
            foreach (DataColumn dc in dt.Columns) //Creating Headings
            {
                var cell = ws.Cells[rowIndex, colIndex];

                //Setting the background color of header cells to Gray
                //var fill = cell.Style.Fill;
                //fill.PatternType = ExcelFillStyle.Solid;
                //fill.BackgroundColor.SetColor(Color.Gray);

                //Setting Top/left,right/bottom borders.
                var border = cell.Style.Border;
                //border.Bottom.Style = border.Top.Style = border.Left.Style = border.Right.Style = ExcelBorderStyle.Thin;

                //Setting Value in cell
                cell.Value = dc.ColumnName;

                colIndex++;
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 
    }
    /// <summary>
    /// This Method is used for passing Sheet Name also.
    /// </summary>
    /// <param name="tbl"></param>
    /// <param name="filename"></param>
    /// <param name="response"></param>
    public static void DataTableToExcel(DataTable tbl, string filename,string sheetname, HttpResponse response)
    {
        try
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add(sheetname);

                //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                ws.Cells["A1"].LoadFromDataTable(tbl, true);

                //Format the header for column 1-3
                using (ExcelRange rng = ws.Cells["A1:FZ1"])
                {
                    rng.Style.Font.Bold = true;
                    // rng.Style.Fill.PatternType = ExcelFillStyle.Solid;

                    // //Set Pattern for the background to Solid
                    //// rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));

                    // //Set color to dark blue
                    // rng.Style.Font.Color.SetColor(Color.White);
                }

                //Example how to Format Column 1 as numeric
                using (ExcelRange col = ws.Cells[2, 1, 2 + tbl.Rows.Count, 1])
                {
                    col.Style.Numberformat.Format = "#";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }


                //Write it back to the client
                response.Clear();
                response.AddHeader("content-disposition", "attachment; filename=" + filename + ".xlsx");
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.BinaryWrite(pck.GetAsByteArray());
                response.End();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 

    }

    public static void DataTableToExcel(DataTable tbl, string filename, HttpResponse response, string contentType)
    {
        try
        {
            if (contentType == "xlsx" || contentType == "xls")
            {
                using (ExcelPackage pck = new ExcelPackage())
                {
                    //Create the worksheet
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");

                    //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                    ws.Cells["A1"].LoadFromDataTable(tbl, true);

                    //Format the header for column 1-3
                    using (ExcelRange rng = ws.Cells["A1:ZZ1"])
                    {
                        rng.Style.Font.Bold = true;
                        // rng.Style.Fill.PatternType = ExcelFillStyle.Solid;

                        // //Set Pattern for the background to Solid
                        //// rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));

                        // //Set color to dark blue
                        // rng.Style.Font.Color.SetColor(Color.White);
                    }

                    //Example how to Format Column 1 as numeric
                    using (ExcelRange col = ws.Cells[2, 1, 2 + tbl.Rows.Count, 1])
                    {
                        col.Style.Numberformat.Format = "#";
                        col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }

                    //Write it back to the client
                    response.Clear();
                    response.AddHeader("content-disposition", "attachment; filename=" + filename + "." + contentType);
                    response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    response.BinaryWrite(pck.GetAsByteArray());
                    response.End();
                }

            }
            else if (contentType == "txt" || contentType == "TSV")
            {
                var text = GetTextFromDataTable(tbl);  //Export in TSV          
                response.Clear();
                response.AddHeader("content-disposition", "attachment;filename=" + filename + "." + contentType);
                response.Charset = "";
                response.Cache.SetCacheability(HttpCacheability.NoCache);
                response.ContentType = "application/vnd.text";
                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                response.Write(text.ToString());
                response.End();
            }
            else if (contentType == "CSV")
            {
                var text = GetCSVfromDatatable(tbl);  //Export in CSV          
                response.Clear();
                response.AddHeader("content-disposition", "attachment;filename=" + filename + "." + contentType);
                response.Charset = "";
                response.Cache.SetCacheability(HttpCacheability.NoCache);
                response.ContentType = "application/vnd.text";
                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                response.Write(text.ToString());
                response.End();
            }
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
        } 
    }

    /// <summary>
    /// Data Export to CSV format
    /// </summary>
    /// <param name="dt">pass datatable parameter</param>
    /// <returns></returns>
    private static string GetCSVfromDatatable(DataTable dt)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            IEnumerable<string> columnNames = dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames));

            foreach (DataRow row in dt.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join(",", fields));
            }
            return sb.ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return "";
        } 
    }

    /// <summary>
    /// Data Export to TSV or Text Format
    /// </summary>
    /// <param name="dataTable">pass datatable parameter</param>
    /// <returns></returns>
    private static string GetTextFromDataTable(DataTable dataTable)
    {
        try
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(string.Join("\t", dataTable.Columns.Cast<DataColumn>().Select(arg => arg.ColumnName)));
            foreach (DataRow dataRow in dataTable.Rows)
                stringBuilder.AppendLine(string.Join("\t", dataRow.ItemArray.Select(arg => arg.ToString())));
            return stringBuilder.ToString();
        }
        catch (Exception ex)
        {
            ExceptionLog.LogException(ex, ex.Source);
            return "";
        } 
    }

    /// <summary>
    /// This Method is used for passing Sheet Name also.
    /// </summary>
    /// <param name="tbl"></param>
    /// <param name="filename"></param>
    /// <param name="response"></param>
}
