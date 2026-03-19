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
using System.Globalization;
using BusinessAnalysis;
using BusinessObject;

namespace AkshPatal.UI
{
    public partial class Notice_Generation : System.Web.UI.Page
    {
        Notice_GenerationBO objBO = null;
        Notice_GenerationBAL objBAL = null;
        UserLoginBO objUserBO = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Red, "");
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Blue, string.Empty);
                bool isVaildDate = false;
                if (!string.IsNullOrEmpty(txtnotice_date.Text))
                {
                    DateTime dt = DateTime.ParseExact(txtnotice_date.Text, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("en-US"));
                    DateTime dtNow = DateTime.Now;
                    if (dtNow.CompareTo(dt) > 0)
                        isVaildDate = true;
                    else
                        isVaildDate = false;
                }
                if (ddlnotice_name.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Please select Notice name.");
                    ddlnotice_name.Focus();
                    return;
                }
                else if (ddlPeriod.SelectedIndex == 0)
                {
                    MessageUpdate(Color.Blue, "Please select Notice Period.");
                    ddlPeriod.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(rdbApplicant.SelectedValue))
                {
                    MessageUpdate(Color.Blue, "Please select Applicant/Guarantor or Co-applicant.");
                    rdbApplicant.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtnotice_date.Text))
                {
                    MessageUpdate(Color.Blue, "Please specify notice date.");
                    txtnotice_date.Focus();
                    return;
                }
                else if (!isVaildDate)
                {
                    MessageUpdate(Color.Blue, "Notice Date should be less than or equal to current date.");
                    txtnotice_date.Focus();
                    return;
                }
                else if (ddlnotice_name.SelectedValue != "C" && rdbApplicant.SelectedValue == "C")
                {
                    MessageUpdate(Color.Blue, "Notice for Co-Applicant will be printed for only Recall notices. Not required for Reminder notice/ Demand.");
                    rdbApplicant.Focus();
                    return;
                }
                else
                {
                    objBO = new Notice_GenerationBO();
                    objBO = setProperties();
                    string Err = string.Empty;
                    objBAL = new Notice_GenerationBAL();
                    processRemider(objBO, ref Err);
                    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "Cox", "MyJSFunction();", true);
                    this.ShowPopup.Hide();
                    Clear();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        //This Method Set properties of Business Object
        public Notice_GenerationBO setProperties()
        {
            try
            {
                objBO = new Notice_GenerationBO();
                objBO.Notice_Name = ddlnotice_name.SelectedItem.Text;
                objBO.Period = ddlPeriod.SelectedItem.Text;
                objBO.NoticeAgainst = rdbApplicant.SelectedValue;
                objBO.NoticeDate = DateTime.ParseExact(txtnotice_date.Text, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("en-US"));
                objBO.Notice_Type = ddlnotice_name.SelectedValue;
                objBO.Type = "Generate";
                return objBO;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }
        //General Method to Show the Error on Page.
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

        //Fill Period according to Notice Name
        protected void ddlnotice_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Blue, string.Empty);
                objBAL = new Notice_GenerationBAL();
                objBO = new Notice_GenerationBO();
                string Err = string.Empty;
                if (ddlnotice_name.SelectedIndex == 0)
                {
                    ddlPeriod.Items.Clear();
                    MessageUpdate(Color.Red, "Select Notice Type");
                }
                if (ddlnotice_name.SelectedIndex > 0)
                {
                    objBO.Notice_Type = ddlnotice_name.SelectedValue;
                    DataTable dt = objBAL.GetLegalRemainder(objBO, ref Err);
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            ddlPeriod.DataSource = dt;
                            ddlPeriod.DataTextField = "yyyymm";
                            ddlPeriod.DataValueField = "yyyymm";
                            ddlPeriod.DataBind();
                        }
                        else
                        {
                            MessageUpdate(Color.Blue, "Period not found for selected Notice Name.");
                        }
                    }
                    else
                    {
                        MessageUpdate(Color.Red, Err);
                    }
                }
                else
                {
                    MessageUpdate(Color.Blue, "Please Select Notice Name.");
                    ddlnotice_name.Focus();
                }

                ddlPeriod.Items.Insert(0, "--Please Select--");
                ddlPeriod.Focus();
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        // This Method use to Generate Notice
        public void processRemider(Notice_GenerationBO objBO1, ref string Err)
        {
            try
            {
                objUserBO = (UserLoginBO)Session["UserLogin"];
                objBAL = new Notice_GenerationBAL();
                string branchCode = string.Empty;
                string branchAddress = string.Empty;
                string dir1 = ConfigurationManager.AppSettings["NOTICEPATH"].ToString(); //HttpContext.Current.Request.ApplicationPath;
                if (objBO.NoticeAgainst != "C")
                {
                    if (objBO.Notice_Type == "D")
                        dir1 = dir1 + "\\Demand Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "\\" + objBO1.Period + "\\";// + DateTime.Now.ToString("yyyyMM") + "\\";
                    else if (objBO.Notice_Type == "R")
                        dir1 = dir1 + "\\Reminder Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "\\" + objBO1.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                    else if (objBO.Notice_Type == "C")
                        dir1 = dir1 + "\\Recall Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "\\" + objBO1.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                }
                else
                {
                    if (objBO.Notice_Type == "D")
                        dir1 = dir1 + "\\Demand Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "_CO\\" + objBO1.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                    else if (objBO.Notice_Type == "R")
                        dir1 = dir1 + "\\Reminder Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "_CO\\" + objBO1.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                    else if (objBO.Notice_Type == "C")
                        dir1 = dir1 + "\\Recall Notices\\" + objBO1.Notice_Name + "s_" + objBO1.Period + "\\" + objBO1.Period + "\\"; // + DateTime.Now.ToString("yyyyMM") + "\\";
                }
                if (!Directory.Exists(dir1))
                {
                    try
                    {
                        DataTable dtNotice = objBAL.GetDataToGenerateNotice(Convert.ToInt32(objBO.Period), objBO.Notice_Type, ref Err);
                        if (dtNotice != null)
                        {
                            if (dtNotice.Rows.Count > 0)
                            {
                                //Get values from region column from datatable.
                                var region = from row in dtNotice.AsEnumerable()
                                             select new
                                             {
                                                 region = row["region"].ToString(),
                                                 rgndes = row["rgndes"].ToString()
                                             };
                                //Get distinct region codes from values.
                                var regionArray = region.Distinct().ToArray();
                                //foreach (string reg in regionArray)
                                foreach (var r1 in regionArray)
                                {
                                    string reg = r1.region;
                                    string dir = dir1 + reg + "_" + GetRegionName(r1.rgndes) + "\\";
                                    //Get values from branch column from datatable.
                                    var branch = from row in dtNotice.Select("region = '" + reg + "'").AsEnumerable()
                                                 select row.Field<string>(0);
                                    //Get distinct branch codes from values.

                                    var branchArray = branch.Distinct().ToArray();
                                    DirectoryInfo dirInfo = Directory.CreateDirectory(dir);
                                    foreach (string br in branchArray)
                                    {
                                        string pdfFile = string.Empty;
                                        string filename = string.Empty;
                                        branchCode = br;
                                        Document pdfDocument = new Document();//(iTextSharp.text.PageSize.LEDGER, 35f, 35f, 35f, 15f);
                                        if (objBO1.Notice_Type == "R")
                                        {
                                            pdfFile = dir + branchCode + "_R1_" + objBO1.Period + ".pdf";
                                            filename = branchCode + "_R1_" + objBO1.Period + ".pdf";
                                        }
                                        else if (objBO1.Notice_Type == "D")
                                        {
                                            pdfFile = dir + branchCode + "_D1_" + objBO1.Period + ".pdf";
                                            filename = branchCode + "_D1_" + objBO1.Period + ".pdf";
                                        }
                                        else if (objBO1.Notice_Type == "C")
                                        {
                                            pdfFile = dir + branchCode + "_C1_" + objBO1.Period + ".pdf";
                                            filename = branchCode + "_C1_" + objBO1.Period + ".pdf";
                                        }
                                        bool flag = FileExists(dir, filename);
                                        if (!flag)
                                        {
                                            PdfWriter.GetInstance(pdfDocument, new FileStream(pdfFile, FileMode.OpenOrCreate));
                                            pdfDocument.Open();
                                            pdfDocument.SetPageSize(iTextSharp.text.PageSize.A4);
                                            string BranchName = string.Empty;
                                            branchAddress = GetAddress(branchCode, ref BranchName, ref Err);
                                            DataRow[] dr = dtNotice.Select("branch = '" + br + "'");

                                            //Format of Notice Generation Start from Here.
                                            foreach (DataRow dr1 in dr)
                                            {
                                                string CountNotice = Convert.ToString(dr1["COUNT"]);
                                                pdfDocument.NewPage();
                                                string html = string.Empty;
                                                html = "<html><head><title></title></head>";
                                                html = html + "<body>";
                                                string bill = string.Empty;
                                                html += "<table>";
                                                html += "<tr align=\"left\">";
                                                html += "<td style=\"font-size:8pt\">";
                                                html += "MAHINDRA & MAHINDRA FINANCIAL SERVICES LTD.";
                                                html += "<br/>";
                                                html += "2ND FLR, SADHANA HOUSE,BEHIND MAHINDRA TOWERS,570 P B MARG,WORLI,";
                                                html += "<br/>";
                                                html += "MAHARASHTRA,MUMBAI-CITY,MUMBAI-400018.";
                                                html += "</td> </tr>";

                                                #region Line Space
                                                html += "<tr >";        //For One Line Space
                                                html += "<td align=\"left\">";
                                                html += "</td></tr>";


                                                html += "<tr >";        //For One Line Space
                                                html += "<td align=\"left\">";
                                                html += "</td></tr>";



                                                html += "<tr >";        //For One Line Space
                                                html += "<td align=\"left\">";
                                                html += "</td></tr>";
                                                #endregion

                                                html += "<tr ><td style=\"font-size:8pt\" align=\"center\"> <b>";
                                                html += Convert.ToString(objBO1.Notice_Name);
                                                html += "</b></td> </tr>";

                                                html += "<tr >";
                                                html += "<td style=\"font-size:8pt\" align=\"right\">";
                                                html += "<b>DATE - " + objBO1.NoticeDate.ToString("dd/MM/yyyy") + "</b>";                //Notice Date
                                                html += "</td> </tr>";

                                                html += "<tr >";
                                                html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                html += "To,";                //Notice To
                                                html += "<br/>";
                                                html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";

                                                #region Reminder Notice
                                                if (objBO1.Notice_Type == "R")
                                                {
                                                    #region Address1
                                                    string nam = Convert.ToString(dr1["Name"]);
                                                    string A_PLACE = Convert.ToString(dr1["PLACE"]);
                                                    string A_POSTOFFICE = Convert.ToString(dr1["POSTOFFICE"]);
                                                    string A_ROAD_NAME = Convert.ToString(dr1["ROAD_NAME"]);
                                                    string A_LANDMARK = Convert.ToString(dr1["LANDMARK"]);
                                                    string A_CITY_VILLAGE = Convert.ToString(dr1["CITY_VILLAGE"]);
                                                    string A_STATE_CODE = Convert.ToString(dr1["STATE_CODE"]);
                                                    string A_TALUK = Convert.ToString(dr1["TALUK"]);
                                                    string A_DISTRICT_CODE = Convert.ToString(dr1["DISTRICT_CODE"]);
                                                    string A_PIN_CODE = Convert.ToString(dr1["PIN_CODE"]);

                                                    string A_Address1 = string.Empty;
                                                    string A_Address2 = string.Empty;
                                                    string A_Address3 = string.Empty;
                                                    string A_Address4 = string.Empty;
                                                    string A_Address5 = string.Empty;

                                                    if (!string.IsNullOrEmpty(nam))
                                                    {
                                                        A_Address1 = "Mr/Mrs. " + nam + "";
                                                    }
                                                    A_Address2 = A_PLACE;
                                                    if (!string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_PLACE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_POSTOFFICE) && !string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_Address2 + "," + A_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_POSTOFFICE) && string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_ROAD_NAME) && (!string.IsNullOrEmpty(A_POSTOFFICE) || !string.IsNullOrEmpty(A_PLACE)))
                                                    {
                                                        A_Address2 = A_Address2 + "," + A_ROAD_NAME;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_ROAD_NAME) && string.IsNullOrEmpty(A_POSTOFFICE) && string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_ROAD_NAME;
                                                    }

                                                    A_Address3 = A_LANDMARK;

                                                    if (!string.IsNullOrEmpty(A_LANDMARK))
                                                    {
                                                        A_Address3 = A_LANDMARK;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_CITY_VILLAGE) && !string.IsNullOrEmpty(A_LANDMARK))
                                                    {
                                                        A_Address3 = A_Address3 + "," + A_CITY_VILLAGE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_CITY_VILLAGE) && (string.IsNullOrEmpty(A_LANDMARK)))
                                                    {
                                                        A_Address3 = A_CITY_VILLAGE;

                                                    }

                                                    if (!string.IsNullOrEmpty(A_STATE_CODE) && !string.IsNullOrEmpty(A_CITY_VILLAGE))
                                                    {
                                                        A_Address3 = A_Address3 + "," + A_STATE_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_STATE_CODE) && (string.IsNullOrEmpty(A_CITY_VILLAGE) || (string.IsNullOrEmpty(A_LANDMARK))))
                                                    {
                                                        A_Address3 = A_STATE_CODE;
                                                    }

                                                    A_Address4 = A_DISTRICT_CODE;
                                                    if (!string.IsNullOrEmpty(A_DISTRICT_CODE))
                                                    {
                                                        A_Address4 = A_DISTRICT_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_TALUK) && !string.IsNullOrEmpty(A_DISTRICT_CODE))
                                                    {
                                                        A_Address4 = A_Address4 + "," + A_TALUK;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_TALUK) && (string.IsNullOrEmpty(A_DISTRICT_CODE)))
                                                    {
                                                        A_Address4 = A_TALUK;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_PIN_CODE) && (!string.IsNullOrEmpty(A_DISTRICT_CODE) || !string.IsNullOrEmpty(A_TALUK)))
                                                    {
                                                        A_Address4 = A_Address4 + "-" + A_PIN_CODE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_PIN_CODE) && ((string.IsNullOrEmpty(A_DISTRICT_CODE) || (A_TALUK != "" || A_TALUK == null)))) //string.Empty(A_TALUKA)
                                                    {
                                                        A_Address4 = A_PIN_CODE;
                                                    }

                                                    html += "" + A_Address1;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address2;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address3;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address4;
                                                    html += " <br/>";
                                                    html += "</td></tr>";
                                                    #endregion

                                                    #region Old Code
                                                    //html += "Mr/Mrs. " + Convert.ToString(dr1["name"]);
                                                    //html += "<br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["PLACE"])))
                                                    //    html += Convert.ToString(dr1["PLACE"]);
                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["Postoffice"])))
                                                    //    html += Convert.ToString(dr1["POSTOFFICE"] + ",");


                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["ROAD_NAME"])))
                                                    //    html += Convert.ToString(dr1["ROAD_NAME"]);
                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["CITY_VILLAGE"])))
                                                    //    html += Convert.ToString(dr1["CITY_VILLAGE"]);

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["PIN_CODE"])))
                                                    //    html += "-" + Convert.ToString(dr1["PIN_CODE"]);
                                                    //html += "<br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["STATE_CODE"])))
                                                    //    html += Convert.ToString(dr1["STATE_CODE"]);
                                                    //html += "</td></tr>";
                                                    #endregion



                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\">";
                                                    if (Convert.ToString(dr1["age"]) == "1")
                                                        bill = Convert.ToString(dr1["bill1"]);
                                                    else
                                                        bill = Convert.ToString(dr1["outstand"]);
                                                    html += "<b>Subject:</b> Notice for default of one installment of Rs." + bill + "/- under Loan Agreement No:" + Convert.ToString(dr1["new_hpano"]);
                                                    html += "</td></tr>";
                                                    html += "<tr >";

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "Dear Sir/Madam,";
                                                    html += "</td></tr>";


                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "We would like to remind you that an amount of Rs." + bill + "/-";
                                                    html += "being the installment due for the Month of " + Convert.ToString(dr1["report_dt"]);
                                                    html += " is showing as an outstanding till date. You are hereby requested to pay the outstanding installment  amount of  Rs." + bill + "/-";
                                                    html += " along with Penal charges @36% PA as per the terms of loan agreement immediately to our branch at ";// +BranchName;
                                                    //html += "</td></tr>";

                                                    //html += "<tr >";
                                                    //html += "<td align=\"left\">";
                                                    html += branchAddress;
                                                    html += "</td></tr>";

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "Just in case you have already paid the due, you may ignore this notice.";
                                                    html += "</td></tr>";

                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";



                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "Thanking You.";
                                                    html += "</td></tr>";

                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";

                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "This is a computer generated statement hence no signature is required.";
                                                    html += "</td></tr>";
                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";



                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion
                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\">";
                                                    html += "You have been sent total " + CountNotice + " notices till date.";
                                                    html += "</td></tr>";
                                                    html += "</table>";
                                                }
                                                #endregion

                                                #region Demand Notice
                                                if (objBO1.Notice_Type == "D")
                                                {
                                                    if (Convert.ToString(dr1["age"]) == "1")
                                                        bill = Convert.ToString(dr1["bill1"]);
                                                    else
                                                        bill = Convert.ToString(dr1["outstand"]);
                                                    #region Address1
                                                    string nam = Convert.ToString(dr1["Name"]);
                                                    string A_PLACE = Convert.ToString(dr1["PLACE"]);
                                                    string A_POSTOFFICE = Convert.ToString(dr1["POSTOFFICE"]);
                                                    string A_ROAD_NAME = Convert.ToString(dr1["ROAD_NAME"]);
                                                    string A_LANDMARK = Convert.ToString(dr1["LANDMARK"]);
                                                    string A_CITY_VILLAGE = Convert.ToString(dr1["CITY_VILLAGE"]);
                                                    string A_STATE_CODE = Convert.ToString(dr1["STATE_CODE"]);
                                                    string A_TALUK = Convert.ToString(dr1["TALUK"]);
                                                    string A_DISTRICT_CODE = Convert.ToString(dr1["DISTRICT_CODE"]);
                                                    string A_PIN_CODE = Convert.ToString(dr1["PIN_CODE"]);

                                                    string A_Address1 = string.Empty;
                                                    string A_Address2 = string.Empty;
                                                    string A_Address3 = string.Empty;
                                                    string A_Address4 = string.Empty;
                                                    string A_Address5 = string.Empty;

                                                    if (!string.IsNullOrEmpty(nam))
                                                    {
                                                        A_Address1 = "Mr/Mrs. " + nam + "";
                                                    }
                                                    A_Address2 = A_PLACE;
                                                    if (!string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_PLACE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_POSTOFFICE) && !string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_Address2 + "," + A_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_POSTOFFICE) && string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_ROAD_NAME) && (!string.IsNullOrEmpty(A_POSTOFFICE) || !string.IsNullOrEmpty(A_PLACE)))
                                                    {
                                                        A_Address2 = A_Address2 + "," + A_ROAD_NAME;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_ROAD_NAME) && string.IsNullOrEmpty(A_POSTOFFICE) && string.IsNullOrEmpty(A_PLACE))
                                                    {
                                                        A_Address2 = A_ROAD_NAME;
                                                    }

                                                    A_Address3 = A_LANDMARK;

                                                    if (!string.IsNullOrEmpty(A_LANDMARK))
                                                    {
                                                        A_Address3 = A_LANDMARK;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_CITY_VILLAGE) && !string.IsNullOrEmpty(A_LANDMARK))
                                                    {
                                                        A_Address3 = A_Address3 + "," + A_CITY_VILLAGE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_CITY_VILLAGE) && (string.IsNullOrEmpty(A_LANDMARK)))
                                                    {
                                                        A_Address3 = A_CITY_VILLAGE;

                                                    }

                                                    if (!string.IsNullOrEmpty(A_STATE_CODE) && !string.IsNullOrEmpty(A_CITY_VILLAGE))
                                                    {
                                                        A_Address3 = A_Address3 + "," + A_STATE_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_STATE_CODE) && (string.IsNullOrEmpty(A_CITY_VILLAGE) || (string.IsNullOrEmpty(A_LANDMARK))))
                                                    {
                                                        A_Address3 = A_STATE_CODE;
                                                    }

                                                    A_Address4 = A_DISTRICT_CODE;
                                                    if (!string.IsNullOrEmpty(A_DISTRICT_CODE))
                                                    {
                                                        A_Address4 = A_DISTRICT_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_TALUK) && !string.IsNullOrEmpty(A_DISTRICT_CODE))
                                                    {
                                                        A_Address4 = A_Address4 + "," + A_TALUK;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_TALUK) && (string.IsNullOrEmpty(A_DISTRICT_CODE)))
                                                    {
                                                        A_Address4 = A_TALUK;
                                                    }

                                                    if (!string.IsNullOrEmpty(A_PIN_CODE) && (!string.IsNullOrEmpty(A_DISTRICT_CODE) || !string.IsNullOrEmpty(A_TALUK)))
                                                    {
                                                        A_Address4 = A_Address4 + "-" + A_PIN_CODE;
                                                    }
                                                    if (!string.IsNullOrEmpty(A_PIN_CODE) && ((string.IsNullOrEmpty(A_DISTRICT_CODE) || (A_TALUK != "" || A_TALUK == null)))) //string.Empty(A_TALUKA)
                                                    {
                                                        A_Address4 = A_PIN_CODE;
                                                    }

                                                    html += "1." + A_Address1;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address2;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address3;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + A_Address4;
                                                    html += " <br/>";


                                                    //html += "1.Mr/Mrs. " + Convert.ToString(dr1["name"]);
                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["PLACE"])))
                                                    //    html += Convert.ToString(dr1["PLACE"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["Postoffice"])))

                                                    //    html += Convert.ToString(dr1["POSTOFFICE"] + ",");

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["ROAD_NAME"])))
                                                    //    html += Convert.ToString(dr1["ROAD_NAME"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["CITY_VILLAGE"])))
                                                    //    html += Convert.ToString(dr1["CITY_VILLAGE"]);
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["PIN_CODE"])))
                                                    //    html += "-" + Convert.ToString(dr1["PIN_CODE"]);

                                                    //html += "<br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["STATE_CODE"])))
                                                    //    html += Convert.ToString(dr1["STATE_CODE"]);
                                                    html += "</td></tr>";
                                                    #endregion

                                                    #region Address2

                                                    string gu_nam = Convert.ToString(dr1["gu_Name"]);
                                                    string gu_PLACE = Convert.ToString(dr1["gu_PLACE"]);
                                                    string gu_POSTOFFICE = Convert.ToString(dr1["gu_POSTOFFICE"]);
                                                    string gu_ROAD_NAME = Convert.ToString(dr1["gu_ROAD_NAME"]);
                                                    string gu_LANDMARK = Convert.ToString(dr1["gu_LANDMARK"]);
                                                    string gu_CITY_VILLAGE = Convert.ToString(dr1["gu_CITY_VILLAGE"]);
                                                    string gu_STATE_CODE = Convert.ToString(dr1["gu_state_des"]);
                                                    string gu_TALUK = Convert.ToString(dr1["gu_TALUK"]);
                                                    string gu_DISTRICT_CODE = Convert.ToString(dr1["gu_DISTRICT_des"]);
                                                    string gu_PIN_CODE = Convert.ToString(dr1["gu_PINCODE"]);

                                                    string gu_Address1 = string.Empty;
                                                    string gu_Address2 = string.Empty;
                                                    string gu_Address3 = string.Empty;
                                                    string gu_Address4 = string.Empty;
                                                    string gu_Address5 = string.Empty;

                                                    if (!string.IsNullOrEmpty(gu_nam))
                                                    {
                                                        gu_Address1 = "Mr/Mrs. " + gu_nam + "";
                                                    }
                                                    gu_Address2 = gu_PLACE;
                                                    if (!string.IsNullOrEmpty(gu_PLACE))
                                                    {
                                                        gu_Address2 = gu_PLACE;
                                                    }
                                                    if (!string.IsNullOrEmpty(gu_POSTOFFICE) && !string.IsNullOrEmpty(gu_PLACE))
                                                    {
                                                        gu_Address2 = gu_Address2 + "," + gu_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(gu_POSTOFFICE) && string.IsNullOrEmpty(gu_PLACE))
                                                    {
                                                        gu_Address2 = gu_POSTOFFICE;
                                                    }
                                                    if (!string.IsNullOrEmpty(gu_ROAD_NAME) && (!string.IsNullOrEmpty(gu_POSTOFFICE) || !string.IsNullOrEmpty(gu_PLACE)))
                                                    {
                                                        gu_Address2 = gu_Address2 + "," + gu_ROAD_NAME;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_ROAD_NAME) && string.IsNullOrEmpty(gu_POSTOFFICE) && string.IsNullOrEmpty(gu_PLACE))
                                                    {
                                                        gu_Address2 = gu_ROAD_NAME;
                                                    }

                                                    gu_Address3 = gu_LANDMARK;

                                                    if (!string.IsNullOrEmpty(gu_LANDMARK))
                                                    {
                                                        gu_Address3 = gu_LANDMARK;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_CITY_VILLAGE) && !string.IsNullOrEmpty(gu_LANDMARK))
                                                    {
                                                        gu_Address3 = gu_Address3 + "," + gu_CITY_VILLAGE;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_CITY_VILLAGE) && (string.IsNullOrEmpty(gu_LANDMARK)))
                                                    {
                                                        gu_Address3 = gu_CITY_VILLAGE;

                                                    }

                                                    if (!string.IsNullOrEmpty(gu_STATE_CODE) && !string.IsNullOrEmpty(gu_CITY_VILLAGE))
                                                    {
                                                        gu_Address3 = gu_Address3 + "," + gu_STATE_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_STATE_CODE) && (string.IsNullOrEmpty(gu_CITY_VILLAGE) || (gu_LANDMARK != "" || gu_LANDMARK == null))) //!string.IsNullOrEmpty(gu_LANDMARK)
                                                    {
                                                        gu_Address3 = gu_STATE_CODE;
                                                    }

                                                    gu_Address4 = gu_DISTRICT_CODE;
                                                    if (!string.IsNullOrEmpty(gu_DISTRICT_CODE))
                                                    {
                                                        gu_Address4 = gu_DISTRICT_CODE;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_TALUK) && !string.IsNullOrEmpty(gu_DISTRICT_CODE))
                                                    {
                                                        gu_Address4 = gu_Address4 + "," + gu_TALUK;
                                                    }
                                                    if (!string.IsNullOrEmpty(gu_TALUK) && (string.IsNullOrEmpty(gu_DISTRICT_CODE)))
                                                    {
                                                        gu_Address4 = gu_TALUK;
                                                    }

                                                    if (!string.IsNullOrEmpty(gu_PIN_CODE) && (!string.IsNullOrEmpty(gu_DISTRICT_CODE) || !string.IsNullOrEmpty(gu_TALUK)))
                                                    {
                                                        gu_Address4 = gu_Address4 + "-" + gu_PIN_CODE;
                                                    }
                                                    if (!string.IsNullOrEmpty(gu_PIN_CODE) && ((string.IsNullOrEmpty(gu_DISTRICT_CODE) || (string.IsNullOrEmpty(gu_TALUK)))))
                                                    {
                                                        gu_Address4 = gu_PIN_CODE;
                                                    }

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2." + gu_Address1;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + gu_Address2;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + gu_Address3;
                                                    html += " <br/>";
                                                    html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + gu_Address4;
                                                    html += " <br/>";

                                                    //html += "<tr >";
                                                    //html += "<td align=\"left\">";
                                                    //html += "<br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //html += "2.Mr/Mrs. " + Convert.ToString(dr1["gu_name"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_PLACE"])))
                                                    //    html += Convert.ToString(dr1["gu_PLACE"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_Postoffice"])))

                                                    //    html += Convert.ToString(dr1["gu_POSTOFFICE"] + ",");

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_ROAD_NAME"])))
                                                    //    html += Convert.ToString(dr1["gu_ROAD_NAME"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_CITY_VILLAGE"])))
                                                    //    html += Convert.ToString(dr1["gu_CITY_VILLAGE"]);
                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_pincode"])))
                                                    //    html += "-" + Convert.ToString(dr1["gu_pincode"]);

                                                    //html += " <br/>";
                                                    //html += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";

                                                    //if (!string.IsNullOrEmpty(Convert.ToString(dr1["gu_state_des"])))
                                                    //    html += Convert.ToString(dr1["gu_state_des"]);
                                                    html += "</td></tr>";
                                                    #endregion

                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "We refer to the Loan Agreement No :" + Convert.ToString(dr1["new_hpano"]) + " dated ";
                                                    html += Convert.ToString(dr1["hpa_date1"]);
                                                    html += " executed by the first  of you as a borrower and the second of you as a guarantor for";
                                                    html += " financial assitance  provided by us to first of you for the purchase of vehicle No. ";
                                                    html += Convert.ToString(dr1["regno"]);
                                                    html += " | (" + Convert.ToString(dr1["assdes"]) + " ) bearing Engine No. " + Convert.ToString(dr1["engno"]);
                                                    html += " and chasis No. " + Convert.ToString(dr1["chsno"]);
                                                    html += "</td></tr>";

                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "As per the terms and conditions of the loan agreement the first of you have to";
                                                    html += " pay installments on Monthly basis in discharge of your loan obligation.";
                                                    html += "</td></tr>";

                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "</td></tr>";

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "We find from our records that you have not paid the outstanding dues to us for";
                                                    html += " last two months despite Reminder Notice.We hereby call upon the first of you as ";
                                                    html += " the borrower and second of you as a guarantor to pay the outstanding dues of Rs." + bill;
                                                    html += " with interest,immediately failing which we will be constrained to ";
                                                    html += " initiate appropriate legal action against you which you may please note.";
                                                    html += "</td></tr>";

                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "Thanking You.";
                                                    html += "</td></tr>";

                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";

                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion

                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" align=\"left\">";
                                                    html += "This is a computer generated statement hence no signature is required.";
                                                    html += "</td></tr>";
                                                    html += "</td></tr>";
                                                    #region Line Space
                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";


                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";



                                                    html += "<tr >";        //For One Line Space
                                                    html += "<td align=\"left\">";
                                                    html += "</td></tr>";
                                                    #endregion
                                                    html += "<tr >";
                                                    html += "<td style=\"font-size:8pt\" >";
                                                    html += "You have been sent total " + CountNotice + " notices till date.";
                                                    html += "</td></tr>";
                                                    html += "</table>";
                                                }
                                                #endregion
                                                //if (dr1 == dr[dr.Count() - 1])
                                                //{
                                                html = html + "</body>";
                                                html = html + "</html>";
                                                objBO1.NoticeDate = DateTime.ParseExact(txtnotice_date.Text, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("en-US"));
                                                objBO1.Branch = br;
                                                objBO1.New_hpano = Convert.ToString(dr1["new_hpano"]);
                                                objBO1.CreatedBy = objUserBO.EntityCode;
                                                StringReader str = new StringReader(html);
                                                HTMLWorker htmlworker = new HTMLWorker(pdfDocument);
                                                htmlworker.Parse(str);
                                            }
                                            //PDF Created Here.
                                            pdfDocument.Close();
                                            objBO1.NoticeDate = DateTime.ParseExact(txtnotice_date.Text, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("en-US"));
                                            objBO1.Branch = br;
                                            objBO1.CreatedBy = objUserBO.EntityCode;
                                            int i = objBAL.UpdateNoticeReminder(objBO1, ref Err);
                                        }
                                        else
                                        {
                                            MessageUpdate(Color.Red, "Notice Already Exists");
                                            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "Cox", "MyJSFunction();", true);
                                            this.ShowPopup.Hide();
                                            Clear();
                                        }
                                    }
                                }
                                MessageUpdate(Color.Blue, ddlnotice_name.SelectedItem.ToString() + " generated successfully.");
                            }
                            else
                            {
                                MessageUpdate(Color.Blue, "Data not found for selected period.");
                                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "Cox", "MyJSFunction();", true);
                                this.ShowPopup.Hide();
                                Clear();
                            }
                        }
                        else
                        {
                            MessageUpdate(Color.Red, Err);
                            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "Cox", "MyJSFunction();", true);
                            this.ShowPopup.Hide();
                            Clear();
                        }
                    }
                    catch (Exception ex)
                    {
                        Err = ex.Message.ToString();

                        ExceptionLog.LogException(ex, ex.Source);
                    }
                }
                else
                {
                    MessageUpdate(Color.Red, "Notice For " + objBO1.Period + " Already Exists");
                    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "Cox", "MyJSFunction();", true);
                    this.ShowPopup.Hide();
                    Clear();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }

        StringBuilder GetBranchAddress(string branch, ref string BranchName, ref string Err)
        {
            try
            {
                StringBuilder Address = new StringBuilder();
                bool Address1 = false;
                bool Address2 = false;
                string city = string.Empty;
                objBAL = new Notice_GenerationBAL();
                DataTable dt = objBAL.GetHoDetail(branch, ref Err);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        BranchName = Convert.ToString(dt.Rows[0][0]);
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][1])))
                        {
                            Address.Append(Convert.ToString(dt.Rows[0][1]));
                            Address1 = true;
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][2])))
                        {
                            if (Address1)
                                Address.Append(Convert.ToString(dt.Rows[0][2]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][2]) + ","); Address1 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][3])))
                        {
                            if (Address1)
                                Address.Append(Convert.ToString(dt.Rows[0][3]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][3]) + ","); Address1 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][4])))
                        {
                            if (Address1)
                                Address.Append(Convert.ToString(dt.Rows[0][4]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][4]) + ","); Address1 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][5])))
                        {
                            if (Address2)
                                Address.Append(Convert.ToString(dt.Rows[0][5]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][5]) + ","); Address2 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][6])))
                        {
                            city = Convert.ToString(dt.Rows[0][6]);
                            if (Address2)
                                Address.Append(Convert.ToString(dt.Rows[0][6]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][6]) + ","); Address2 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][7])))
                        {
                            if (Address2)
                                Address.Append(Convert.ToString(dt.Rows[0][7]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][7]) + ","); Address2 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][8])))
                        {
                            if (Address2)
                                Address.Append(Convert.ToString(dt.Rows[0][8]) + ",");
                            else
                            { Address.Append(Environment.NewLine); Address.Append(Convert.ToString(dt.Rows[0][8]) + ","); Address2 = true; }
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][9])))
                        {
                            if (string.IsNullOrEmpty(city))
                            {
                                if (Address2)
                                    Address.Append(city + "," + Convert.ToString(dt.Rows[0][9]) + ".");
                                else
                                { Address.Append(Environment.NewLine); Address.Append(city + "," + Convert.ToString(dt.Rows[0][9]) + "."); Address2 = true; }
                            }
                        }
                    }
                }
                else
                {
                    MessageUpdate(Color.Red, Err);
                }
                return Address;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return null;

            }
        }

        string GetAddress(string branch, ref string BranchName, ref string Err)
        {
            try
            {
                string CBRANCH_ADDRESS = string.Empty;
                string CBRANCH_ADDRESS1 = string.Empty;
                string Address = string.Empty;
                DataTable dt = objBAL.GetHoDetail(branch, ref Err);

                if (dt != null)
                {

                    if (dt.Rows.Count > 0)
                    {



                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["brndes"]).Trim()))
                            Address = Convert.ToString(dt.Rows[0]["brndes"]) + ", ";
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["LANDMARK"]).Trim()))
                            Address = Address + Convert.ToString(dt.Rows[0]["LANDMARK"]) + ",";
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["STATE_DES"]).Trim()))
                            Address = Address + Convert.ToString(dt.Rows[0]["STATE_DES"]) + ",";
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["DISTRICT_DES"]).Trim()))
                            Address = Address + Convert.ToString(dt.Rows[0]["DISTRICT_DES"]) + ",";
                        if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["CITY_TOWN"]).Trim()))
                            Address = Address + Convert.ToString(dt.Rows[0]["CITY_TOWN"]) + "-" + Convert.ToString(dt.Rows[0]["PIN_CODE"]);

                    }

                }

                return Address;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return "";

            }

        }
        string GetRegionName(string regionName)
        {
            try
            {
                regionName = regionName.Replace('/', '_');
                regionName = regionName.Replace('\\', '_');
                regionName = regionName.Replace('-', '_');
                return regionName;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                return "";

            }
        }
        void Clear()
        {
            try
            {
                ddlnotice_name.SelectedIndex = 0;
                ddlPeriod.Items.Clear();
                ddlPeriod.Items.Insert(0, "--Please Select");
                txtnotice_date.Text = string.Empty;
                rdbApplicant.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);

            }
        }
        protected void ddlPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                MessageUpdate(Color.Blue, string.Empty);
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
    }
}