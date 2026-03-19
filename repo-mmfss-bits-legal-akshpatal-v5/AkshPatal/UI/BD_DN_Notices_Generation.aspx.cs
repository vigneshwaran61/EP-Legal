using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
//using ErrorLogwithPage;
using System.Configuration;
using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.fonts;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Net;
using AkshPatal.Transfer;

namespace AkshPatal.UI
{
    public partial class BD_DN_Notices_Generation : System.Web.UI.Page
    {
        #region Variables
        string strhtml;
        
        string FileNamePathState;
        string FileNamePathBranch;
        //string FileNamePathBorrower;
        string FileNamePathGuarantor;
        string FileNamePathCoBorrower;

        string FileNamePathBorrowerGuarantorCoBorrower;
        string FileNamePathBorrowerGuarantor;
        string FileNamePathBorrowerCoBorrower;
        string FileNamePathBorrower;

        string states;

        string ContractNo;
        string Date;
        string AssetDes;
        string EMI;
        string LossBooked;
        string Borrower;
        string Address;
        string Guarantor;
        string GuAddress;
        string CoBorrower;
        string CoAddress;                
        string Branch;
        string State;

        string PLACE;
        string postoffice;
        string ROAD_NAME;
        string LANDMARK;
        string CITY_VILLAGE;
        string STATE_CODE;
        string DISTRICT_CODE;
        string TALUK;
        string PIN_CODE;
        string CO_PLACE;
        string CO_postoffice;
        string CO_ROAD_NAME;
        string CO_ANDMARK;
        string CO_CITY_VILLAGE;
        string CO_STATE_CODE;
        string CO_DISTRICT_CODE;
        string CO_TALUK;
        string CO_PIN_CODE;
        string gu_PLACE;
        string gu_postoffice;
        string gu_ROAD_NAME;
        string gu_LANDMARK;
        string gu_CITY_VILLAGE;
        string gu_STATE_CODE;
        string gu_DISTRICT_CODE;
        string gu_TALUK;
        string gu_pincode;
        string proc_date;

        #endregion 

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindDLNoticeGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
            }
        }
        protected void btn_process_Click(object sender, EventArgs e)
        {         
            BusinessAnalysis.DLNoticeBAL objdlnBAl = new BusinessAnalysis.DLNoticeBAL();
        
            try
            {
                string NASUSERNAME = Convert.ToString(ConfigurationManager.AppSettings["NASUserID"]);
                string NASPASSWORD = Convert.ToString(ConfigurationManager.AppSettings["NASPassword"]);
                string NASDOMAIN = Convert.ToString(ConfigurationManager.AppSettings["IDM_DOMAIN"]);
                foreach (GridViewRow grow in gv_DLNotice.Rows)
                {
                    //Searching CheckBox("chkDel") in an individual row of Grid  
                    CheckBox chkGenl = (CheckBox)grow.FindControl("gvchkbx_Generated");
                    //If CheckBox is checked than delete the record with particular empid  
                    if (chkGenl.Checked)
                    {
                
                        #region gridview row data
                        ContractNo = grow.Cells[2].Text;
                        Date = grow.Cells[3].Text.Substring(0, 10);
                        AssetDes = grow.Cells[4].Text;
                        EMI = grow.Cells[5].Text;
                        LossBooked = grow.Cells[6].Text;
                        Borrower = grow.Cells[7].Text;
                        Guarantor = grow.Cells[8].Text;
                        CoBorrower = grow.Cells[9].Text;
                        Branch = grow.Cells[10].Text;
                        State = grow.Cells[11].Text;
                        PLACE = grow.Cells[12].Text;
                        postoffice = grow.Cells[13].Text;
                        ROAD_NAME = grow.Cells[14].Text;
                        LANDMARK = grow.Cells[15].Text;
                        CITY_VILLAGE = grow.Cells[16].Text;
                        STATE_CODE = grow.Cells[17].Text;
                        DISTRICT_CODE = grow.Cells[18].Text;
                        TALUK = grow.Cells[19].Text;
                        PIN_CODE = grow.Cells[20].Text;
                        CO_PLACE = grow.Cells[21].Text;
                        CO_postoffice = grow.Cells[22].Text;
                        CO_ROAD_NAME = grow.Cells[23].Text;
                        CO_ANDMARK = grow.Cells[24].Text;
                        CO_CITY_VILLAGE = grow.Cells[25].Text;
                        CO_STATE_CODE = grow.Cells[26].Text;
                        CO_DISTRICT_CODE = grow.Cells[27].Text;
                        CO_TALUK = grow.Cells[28].Text;
                        CO_PIN_CODE = grow.Cells[29].Text;
                        gu_PLACE = grow.Cells[30].Text;
                        gu_postoffice = grow.Cells[31].Text;
                        gu_ROAD_NAME = grow.Cells[32].Text;
                        gu_LANDMARK = grow.Cells[33].Text;
                        gu_CITY_VILLAGE = grow.Cells[34].Text;
                        gu_STATE_CODE = grow.Cells[35].Text;
                        gu_DISTRICT_CODE = grow.Cells[36].Text;
                        gu_TALUK = grow.Cells[37].Text;
                        gu_pincode = grow.Cells[38].Text;
                        proc_date = grow.Cells[39].Text;
                        #endregion

                        if (State.Contains("&amp;"))
                        {
                            states = State.Replace("&amp;", "-");

                            FileNamePathState = @"H:\100000744\28092015\" + states.ToString();  // Give the specific path
                        }
                        else {

                            FileNamePathState = @"H:\100000744\28092015\" + State.ToString();  // Give the specific path
                        
                        }


                        if (!(Directory.Exists(FileNamePathState)))
                        {
                            Directory.CreateDirectory(FileNamePathState);


                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) != null && Guarantor != string.Empty && Guarantor != "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) != null && CoBorrower != string.Empty && CoBorrower != "&nbsp;"))
                            {
                                FileNamePathBorrowerGuarantorCoBorrower = FileNamePathState + "\\Borrower_Guarantor_CoBorrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantorCoBorrower);

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerGuarantorCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +   
                                //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                               

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                  "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +                                
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerGuarantorCoBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) != null && Guarantor != string.Empty && Guarantor != "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;"))
                            {
                                FileNamePathBorrowerGuarantor = FileNamePathState + "\\Borrower_Guarantor\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantor);
                                
                                Directory.CreateDirectory(FileNamePathBorrowerGuarantor + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerGuarantor + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerGuarantor + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion 

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) != null && CoBorrower != string.Empty && CoBorrower != "&nbsp;"))
                            {
                                FileNamePathBorrowerCoBorrower = FileNamePathState + "\\Borrower_CoBorrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerCoBorrower);

                                Directory.CreateDirectory(FileNamePathBorrowerCoBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                   "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerCoBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;"))
                            {
                                FileNamePathBorrower = FileNamePathState + "\\Borrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrower);

                                Directory.CreateDirectory(FileNamePathBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                               

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                   "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                
                                
                                //Response.End();


                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion

                        }
                        else
                        {
                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) != null && Guarantor != string.Empty && Guarantor != "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) != null && CoBorrower != string.Empty && CoBorrower != "&nbsp;"))
                            {
                                FileNamePathBorrowerGuarantorCoBorrower = FileNamePathState + "\\Borrower_Guarantor_CoBorrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantorCoBorrower);

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();
                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantorCoBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerGuarantorCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");
                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;'>Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                              

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                   "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                string strHtml = string.Empty;
                                string pdfFileName = FileNamePathBorrowerGuarantorCoBorrower;
                                string htmlfilenm = FileNamePathBorrowerGuarantorCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html";
                                //ADDED BY AJESH ON 02072015
                                //HtmlTextWriter hw = new HtmlTextWriter(sw);
                                //this.RenderControl(hw);
                                StreamReader sr = new StreamReader(htmlfilenm);
                                //strHtml = sr.ReadToEnd();
                                //sr.Close();

                                String line = sr.ReadToEnd();

                                Text2PDF(line);

                                //CreatePDFFromHTMLFile(strHtml, pdfFileName);

                                //Response.ContentType = "application/x-download";
                                //Response.AddHeader("Content-Disposition", string.Format("attachment; filename=\"{0}\"", "GenerateHTMLTOPDF.pdf"));
                                //Response.WriteFile(pdfFileName);
                                //Response.Flush();
                                //Response.End();


                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerGuarantorCoBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) != null && Guarantor != string.Empty && Guarantor != "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;"))
                            {
                                FileNamePathBorrowerGuarantor = FileNamePathState + "\\Borrower_Guarantor\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantor);

                                Directory.CreateDirectory(FileNamePathBorrowerGuarantor + "\\Image\\");

                                string filename;
                               
                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerGuarantor + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerGuarantor + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                             

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                    "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commentedd Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerGuarantor + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) != null && CoBorrower != string.Empty && CoBorrower != "&nbsp;"))
                            {
                                FileNamePathBorrowerCoBorrower = FileNamePathState + "\\Borrower_CoBorrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrowerCoBorrower);

                                Directory.CreateDirectory(FileNamePathBorrowerCoBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                    }
                                   // FileUploadControl_For_Image.SaveAs(FileNamePathBorrowerCoBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrowerCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                              

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                   "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrowerCoBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion 

                            if ((string.IsNullOrEmpty(Borrower) != null && Borrower != string.Empty && Borrower != "&nbsp;") &&
                                (string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") &&
                                (string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;"))
                            {
                                FileNamePathBorrower = FileNamePathState + "\\Borrower\\";  // Give the specific path

                                Directory.CreateDirectory(FileNamePathBorrower);

                                Directory.CreateDirectory(FileNamePathBorrower + "\\Image\\");

                                string filename;

                                if (FileUploadControl_For_Image.FileName != null && FileUploadControl_For_Image.FileName != "")
                                {
                                    Session["image"] = FileUploadControl_For_Image.FileName;
                                }
                                if (FileUploadControl_For_Image.HasFile)
                                {
                                    try
                                    {
                                        Session["image"] = FileUploadControl_For_Image.FileName;
                                        filename = Path.GetFileName(FileUploadControl_For_Image.FileName);

                                        using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                        {
                                            FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                        }
                                        //FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);

                                    }
                                    catch (Exception ex)
                                    {
                                        ex.Message.ToString();

                                        ExceptionLog.LogException(ex, ex.Source);
                                    }
                                }
                                else
                                {
                                    filename = Path.GetFileName(Session["image"].ToString());

                                    using (new Impersonator(NASUSERNAME, NASDOMAIN, NASPASSWORD))
                                    {
                                        FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                    }
                                    //FileUploadControl_For_Image.SaveAs(FileNamePathBorrower + "\\Image\\" + filename);
                                }

                                StreamWriter sWriter =
                                File.CreateText(FileNamePathBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                                StringWriter sw = new StringWriter();

                                #region html code
                                sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:50%; margin-left:250px;'>" +
                                    //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +                               
                                "<tr>" +
                                    //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                "<td></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                                "</tr>" +
                                "<tr> <td style='padding-left: 470px;' >Mahindra & Mahindra <br />" +
                                "Financial Services Ltd.<br />" +
                                "2nd Flr, Sadhana House, Behind <br />" +
                                "Mahindra Towers, 570, P.B.<br />" +
                                "Marg, Worli, Maharashtra, Mumbai &ndash; <br />" +
                                "city, Mumbai &ndash;400 018 <br />" +
                                "ph: 66526000</td></tr>" +
                                "<tr><td></td></tr>" +
                                "<tr><td style='padding-left: 470px;'>  Date:" + proc_date + "</td></tr>" +
                                "<tr><td align='left'>REF No. : " + ContractNo + "</td></tr>" +
                                "<tr><td >To,</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Borrower) == null || Borrower == string.Empty || Borrower == "&nbsp;") ? "" : "1.Borrower : " + Borrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                                + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                                + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                                + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                                + PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(Guarantor) == null || Guarantor == string.Empty || Guarantor == "&nbsp;") ? "" : "2.Guarantor : " + Guarantor) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                                + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                                + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                                + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                                + gu_pincode +
                                "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >" + ((string.IsNullOrEmpty(CoBorrower) == null || CoBorrower == string.Empty || CoBorrower == "&nbsp;") ? "" : "3. Co-Borrower : " + CoBorrower) + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                                + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                                + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                                + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                                + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                                + "</td></tr>" +
                                "<tr><td >"
                                + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                                + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                                + CO_PIN_CODE
                                + "</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +

                                "<tr><td >Sir/Madam, </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                               

                                "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No. " + ContractNo + " dated " + Date + "</u></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We invite your attention to the loan agreement executed between us and the obligations casted on you as per the contractual terms of the loan agreement." +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >We find that your account has been irregular, you have chosen to ignore our reminders and demand to regularise the account.   You have failed to honour your commitment to pay the dues, on dues dates despite reminders and demands. The conduct of the account has become unreliable, we construe this as breach of the contract and therefore, invoke our rights enshrined in the loan agreement and hereby, terminate the loan agreement entered between us. By virtue of this termination notice, you have become liable to pay the entire loan amount remaining unpaid, overdue instalments alongwith penal charges for the delayed period, pre closure interest and other charges as well.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td >Thanking You</td></tr> " +
                                   "<td></div><img src='Image/SIGNATURE_CH.BMP' alt='Signature'/></td>" +
                                "<tr><td >Your Sincerely<br />" +
                                "For Mahindra and Mahindra<br /> " +
                                "Financial Service Ltd. " +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'> (This is a computer generated statement hence no signature is required.) </td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td ></td></tr>" +
                                "<tr><td align='center'>Registered Office: Gateway Building, Apollo Bunder, Mumbai 400 001.</td></tr>" +
                                "<tr><td align='center'>Tel.: (022) 202 1031, Fax: (022) 287 5845.</td></tr>" +
                                "</table>");
                                #endregion html code End

                                HtmlTextWriter htw = new HtmlTextWriter(sw);
                                //this.RenderControl(htw);
                                sWriter.WriteLine(sw.ToString());
                                sWriter.Close();

                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                            }

                            #region Commented Else Part
                            //else
                            //{
                            //    StreamWriter sWriter =
                            //    File.CreateText(FileNamePathBorrower + "\\" + states + "_" + Branch + "_" + ContractNo + "_201504" + ".html");

                            //    StringWriter sw = new StringWriter();

                            //    #region html code
                            //    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                            //    "<tr>" +
                            //        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                            //    "<td align='center'></div><img src='Image/MahindraLogo.png' alt='Mahindra Finance'/></td>" +
                            //    "</tr>" +
                            //    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                            //    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                            //    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                            //    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                            //    "<tr><td style='padding-left: 580px;'>  Date:" + proc_date + "</td></tr>" +
                            //    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                            //    "<tr><td >To,</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Borrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(PLACE) == null || PLACE == string.Empty || PLACE == "&nbsp;") ? "" : PLACE + ",")
                            //    + ((string.IsNullOrEmpty(postoffice) == null || postoffice == string.Empty || postoffice == "&nbsp;") ? "" : postoffice + ",")
                            //    + ((string.IsNullOrEmpty(ROAD_NAME) == null || ROAD_NAME == string.Empty || ROAD_NAME == "&nbsp;") ? "" : ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(LANDMARK) == null || LANDMARK == string.Empty || LANDMARK == "&nbsp;") ? "" : LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CITY_VILLAGE) == null || CITY_VILLAGE == string.Empty || CITY_VILLAGE == "&nbsp;") ? "" : CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(STATE_CODE) == null || STATE_CODE == string.Empty || STATE_CODE == "&nbsp;") ? "" : STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(DISTRICT_CODE) == null || DISTRICT_CODE == string.Empty || DISTRICT_CODE == "&nbsp;") ? "" : DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(TALUK) == null || TALUK == string.Empty || TALUK == "&nbsp;") ? "" : TALUK + "-")
                            //    + PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + Guarantor + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_PLACE) == null || gu_PLACE == string.Empty || gu_PLACE == "&nbsp;") ? "" : gu_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(gu_postoffice) == null || gu_postoffice == string.Empty || gu_postoffice == "&nbsp;") ? "" : gu_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(gu_ROAD_NAME) == null || gu_ROAD_NAME == string.Empty || gu_ROAD_NAME == "&nbsp;") ? "" : gu_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_LANDMARK) == null || gu_LANDMARK == string.Empty || gu_LANDMARK == "&nbsp;") ? "" : gu_LANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(gu_CITY_VILLAGE) == null || gu_CITY_VILLAGE == string.Empty || gu_CITY_VILLAGE == "&nbsp;") ? "" : gu_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(gu_STATE_CODE) == null || gu_STATE_CODE == string.Empty || gu_STATE_CODE == "&nbsp;") ? "" : gu_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(gu_DISTRICT_CODE) == null || gu_DISTRICT_CODE == string.Empty || gu_DISTRICT_CODE == "&nbsp;") ? "" : gu_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(gu_TALUK) == null || gu_TALUK == string.Empty || gu_TALUK == "&nbsp;") ? "" : gu_TALUK + "-")
                            //    + gu_pincode +
                            //    "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >" + CoBorrower + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_PLACE) == null || CO_PLACE == string.Empty || CO_PLACE == "&nbsp;") ? "" : CO_PLACE + ",")
                            //    + ((string.IsNullOrEmpty(CO_postoffice) == null || CO_postoffice == string.Empty || CO_postoffice == "&nbsp;") ? "" : CO_postoffice + ",")
                            //    + ((string.IsNullOrEmpty(CO_ROAD_NAME) == null || CO_ROAD_NAME == string.Empty || CO_ROAD_NAME == "&nbsp;") ? "" : CO_ROAD_NAME + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_ANDMARK) == null || CO_ANDMARK == string.Empty || CO_ANDMARK == "&nbsp;") ? "" : CO_ANDMARK + ",")
                            //    + ((string.IsNullOrEmpty(CO_CITY_VILLAGE) == null || CO_CITY_VILLAGE == string.Empty || CO_CITY_VILLAGE == "&nbsp;") ? "" : CO_CITY_VILLAGE + ",")
                            //    + ((string.IsNullOrEmpty(CO_STATE_CODE) == null || CO_STATE_CODE == string.Empty || CO_STATE_CODE == "&nbsp;") ? "" : CO_STATE_CODE + ",")
                            //    + "</td></tr>" +
                            //    "<tr><td >"
                            //    + ((string.IsNullOrEmpty(CO_DISTRICT_CODE) == null || CO_DISTRICT_CODE == string.Empty || CO_DISTRICT_CODE == "&nbsp;") ? "" : CO_DISTRICT_CODE + ",")
                            //    + ((string.IsNullOrEmpty(CO_TALUK) == null || CO_TALUK == string.Empty || CO_TALUK == "&nbsp;") ? "" : CO_TALUK + "-")
                            //    + CO_PIN_CODE
                            //    + "</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand of Loan Agreement No.«agno»</u></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a Guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you has to a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a Guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Thanking You</td></tr> " +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td ></td></tr>" +
                            //    "<tr><td >Your Sincerely<br />" +
                            //    "Authorized Signatory" +
                            //    "</td></tr>   " +
                            //    "</table>");
                            //    #endregion html code End

                            //    HtmlTextWriter htw = new HtmlTextWriter(sw);
                            //    //this.RenderControl(htw);
                            //    sWriter.WriteLine(sw.ToString());
                            //    sWriter.Close();

                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                            //    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                            //}
                            #endregion
                        }
                        BindDLNoticeGrid();
                    }
                  
                }
            }
            catch (Exception ex)
            {
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                ExceptionLog.LogException(ex, ex.Source);
            }

        }


        public void CreatePDFFromHTMLFile(string HtmlStream, string FileName)
        {
            try
            {
           Document document = new Document();
 
            PdfWriter.GetInstance(document, new FileStream(Request.PhysicalApplicationPath + "\\Chap0101.pdf", FileMode.Create));
            document.Open();
 
            iTextSharp.text.html.simpleparser.StyleSheet styles = new iTextSharp.text.html.simpleparser.StyleSheet();
            iTextSharp.text.html.simpleparser.HTMLWorker hw = new iTextSharp.text.html.simpleparser.HTMLWorker(document);
            hw.Parse(new StringReader(HtmlStream));
            document.Close();

            }
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
              //  throw ex;
            }
        }


        protected void Text2PDF(string PDFText)
        {

            //string myfont = @"C:\Windows\winsxs\amd64_microsoft-windows-font-truetype-verdana_31bf3856ad364e35_6.1.7600.16385_none_1a6e14c718deeae7\verdana.ttf";
            //string myfont=Server.MapPath("~/CSS/verdana.ttf");
            //BaseFont bfR = iTextSharp.text.pdf.BaseFont.CreateFont(myfont, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

            ////BaseFont bfR = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.EMBEDDED);


            //iTextSharp.text.BaseColor clrBlack = new iTextSharp.text.BaseColor(0, 0, 0);
            //iTextSharp.text.Font fntHead = new iTextSharp.text.Font(bfR,9);


            //HttpContext context = HttpContext.Current;
            StringReader reader = new StringReader(PDFText);
            //Create PDF document 
            Document document = new Document(PageSize.A4);
            //Document document = new Document();
            HTMLWorker parser = new HTMLWorker(document);
            string PDF_FileName = FileNamePathBorrowerGuarantorCoBorrower + "\\" + State + "_" + Branch + "_" + ContractNo + "_201504" + ".pdf";
            
            //iTextSharp.text.Paragraph pgr = new iTextSharp.text.Paragraph(PDF_FileName, fntHead);
            PdfWriter.GetInstance(document, new FileStream(PDF_FileName, FileMode.Create));
            document.Open();
            
            try
            {
                parser.Parse(reader);
            }
            catch (Exception ex)
            {
                //Display parser errors in PDF. 
                Paragraph paragraph = new Paragraph("Error!" + ex.Message);
                Chunk text = paragraph.Chunks[0] as Chunk;
                if (text != null)
                {
                    text.Font.Color = BaseColor.RED;
                }
                document.Add(paragraph);

                ExceptionLog.LogException(ex, ex.Source);
            }
            finally
            {

                //iTextSharp.text.Paragraph pgr = new iTextSharp.text.Paragraph(PDFText, fntHead);
                //document.Add(pgr);
                document.Close();
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(PDF_FileName);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);
            }
        }


        protected void gvchkbx_AllGenerated_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox ChkBoxHeader = (CheckBox)gv_DLNotice.HeaderRow.FindControl("gvchkbx_AllGenerated");
            foreach (GridViewRow row in gv_DLNotice.Rows)
            {
                CheckBox ChkBoxRows = (CheckBox)row.FindControl("gvchkbx_Generated");
                if (ChkBoxHeader.Checked == true)
                {
                    ChkBoxRows.Checked = true;
                }
                else
                {
                    ChkBoxRows.Checked = false;
                }
            }
        }

        #endregion

        #region Methods

        protected void BindDLNoticeGrid()
        {
            BusinessAnalysis.DLNoticeBAL objdlnBAl = new BusinessAnalysis.DLNoticeBAL();

            try
            {
                DataSet ds = objdlnBAl.GetDLNotice();
                gv_DLNotice.DataSource = ds;
                gv_DLNotice.DataBind();
            }
            catch (Exception ex)
            {
                ((Label)this.Master.FindControl("lblErrormsg")).ForeColor = Color.Blue;
                ((Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;

                ExceptionLog.LogException(ex, ex.Source);
            }
        }

        #endregion

      
    }
}