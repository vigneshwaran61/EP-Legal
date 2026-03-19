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

namespace AkshPatal.UI
{
    public partial class BKUP_DL_Notices_Generation : System.Web.UI.Page
    {
        #region Variables
        string strhtml;

        string FileNamePathState;
        string FileNamePathBranch;
        string FileNamePathBorrower;
        string FileNamePathGuaranter;
        string FileNamePathCoBorrower;

        string ContractNo;
        string Date;
        string AssetDes;
        string EMI;
        string LossBooked;
        string Borrower;
        string Address;
        string Guaranter;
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
            #region html code
            //strhtml += "<!DOCTYPE html>";
            //strhtml += "<html>";
            //strhtml += "<body>";
            //strhtml += "<table style='font-family:Verdana; font-size:9pt; width:100%;'>";
            //strhtml += "<tr>";
            //strhtml += "<td align='center' colspan='2'><h1>Mahindra Finance</h1></td>";
            //strhtml += "</tr>";
            //strhtml += "<tr> <td align='center' colspan='2'>Mahindra & Mahindra Financial Services Ltd.<br />";
            //strhtml += "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai - 400 018, Maharashtra.</td></tr>";
            //strhtml += "<tr><td align='center' class='style1'> BY R.P.A.D.</td><td>Date:</td></tr>";
            //strhtml += "<tr><td align='center' class='style1'>REF No. : " + ContractNo + "</td><td></td></tr>";
            //strhtml += "<tr><td colspan='2'>To,</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>1. (Borrower)</td></tr>";
            //strhtml += "<tr><td colspan='2'>2. (Guarantor)</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr> <td colspan='2' align='center' style='font-weight:bold;'>Subject:- Demand Notice of Loan Agreement No:</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>We refer to the loan agreement No: _____dated ______ executed by the first of you as a borrower and the second of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make _______________________________________________. As per the terms and conditions of the loan agreement the first of you had a pay a sum of ___________as monthly installment in discharge of your loan obligation.</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>The first of you has been very irregular in the payment and committed default time and again despite repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. _______ which is due and payable along with further interest and other charges.</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. _______immediately failing which we will be constrained to initiate appropriate legal action against you which please note.</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>Thanking You</td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'></td></tr>";
            //strhtml += "<tr><td colspan='2'>Your Sincerely<br />";
            //strhtml += " Authorized Signatory";
            //strhtml += "</td></tr>";
            //strhtml += "</table>";
            //strhtml += "</body>";
            //strhtml += "</html>";

            //divContent.InnerHtml = strhtml;
            #endregion

            BusinessAnalysis.DLNoticeBAL objdlnBAl = new BusinessAnalysis.DLNoticeBAL();

            try
            {
                foreach (GridViewRow grow in gv_DLNotice.Rows)
                {
                    //Searching CheckBox("chkDel") in an individual row of Grid  
                    CheckBox chkGenl = (CheckBox)grow.FindControl("gvchkbx_Generated");
                    //If CheckBox is checked than delete the record with particular empid  
                    if (chkGenl.Checked)
                    {
                        #region Gridviewrow cell index code
                        //ContractNo = grow.Cells[2].Text;
                        //Date = grow.Cells[3].Text.Substring(0, 10);
                        //AssetDes = grow.Cells[4].Text;
                        //EMI = grow.Cells[5].Text;
                        //LossBooked = grow.Cells[6].Text;
                        //Borrower = grow.Cells[7].Text;
                        //Address = grow.Cells[8].Text;
                        //Guaranter = grow.Cells[9].Text;
                        //GuAddress = grow.Cells[10].Text;
                        //CoBorrower = grow.Cells[11].Text;
                        //CoAddress = grow.Cells[12].Text;
                        //Branch = grow.Cells[13].Text;
                        //State = grow.Cells[14].Text;

                        //PLACE = grow.Cells[15].Text;
                        //postoffice = grow.Cells[16].Text;
                        //ROAD_NAME = grow.Cells[17].Text;
                        //LANDMARK = grow.Cells[18].Text;
                        //CITY_VILLAGE = grow.Cells[19].Text;
                        //STATE_CODE = grow.Cells[20].Text;
                        //DISTRICT_CODE = grow.Cells[21].Text;
                        //TALUK = grow.Cells[22].Text;
                        //PIN_CODE = grow.Cells[23].Text;
                        //CO_PLACE = grow.Cells[24].Text;
                        //CO_postoffice = grow.Cells[25].Text;
                        //CO_ROAD_NAME = grow.Cells[26].Text;
                        //CO_ANDMARK = grow.Cells[27].Text;
                        //CO_CITY_VILLAGE = grow.Cells[28].Text;
                        //CO_STATE_CODE = grow.Cells[29].Text;
                        //CO_DISTRICT_CODE = grow.Cells[30].Text;
                        //CO_TALUK = grow.Cells[31].Text;
                        //CO_PIN_CODE = grow.Cells[32].Text;
                        //gu_PLACE = grow.Cells[33].Text;
                        //gu_postoffice = grow.Cells[34].Text;
                        //gu_ROAD_NAME = grow.Cells[35].Text;
                        //gu_LANDMARK = grow.Cells[36].Text;
                        //gu_CITY_VILLAGE = grow.Cells[37].Text;
                        //gu_STATE_CODE = grow.Cells[38].Text;
                        //gu_DISTRICT_CODE = grow.Cells[39].Text;
                        //gu_TALUK = grow.Cells[40].Text;
                        //gu_pincode = grow.Cells[41].Text;

                        //NEW_HPANO	HPA_DATE	ASSDES	EMI	LOSS_BOOKED	NAME	GU_NAME	CO_NAME	BRANCH	STATE_DES	PLACE	postoffice	ROAD_NAME	LANDMARK	CITY_VILLAGE	STATE_CODE	DISTRICT_CODE	TALUK	PIN_CODE	CO_PLACE	CO_postoffice	CO_ROAD_NAME	CO_ANDMARK	CO_CITY_VILLAGE	CO_STATE_CODE	CO_DISTRICT_CODE	CO_TALUK	CO_PIN_CODE	gu_PLACE	gu_postoffice	gu_ROAD_NAME	gu_LANDMARK	gu_CITY_VILLAGE	gu_STATE_CODE	gu_DISTRICT_CODE	gu_TALUK	gu_pincode
                        #endregion
                       
                        //CoAddress = grow.Cells[12].Text;
                        //Address = grow.Cells[8].Text;
                        //GuAddress = grow.Cells[10].Text;

                        ContractNo = grow.Cells[2].Text;
                        Date = grow.Cells[3].Text.Substring(0, 10);
                        AssetDes = grow.Cells[4].Text;
                        EMI = grow.Cells[5].Text;
                        LossBooked = grow.Cells[6].Text;
                        Borrower = grow.Cells[7].Text;                        
                        Guaranter = grow.Cells[8].Text;                        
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

                        FileNamePathState = @"H:\100000744\201504\" + State.ToString();  // Give the specific path

                        if (!(Directory.Exists(FileNamePathState)))
                        {
                            Directory.CreateDirectory(FileNamePathState);

                            FileNamePathBranch = FileNamePathState + "\\" + Branch.ToString();  // Give the specific path

                            if (!(Directory.Exists(FileNamePathBranch)))
                            {
                                Directory.CreateDirectory(FileNamePathBranch);

                                FileNamePathBorrower = FileNamePathBranch + "\\" + "Borrower\\";                                 

                                //string imgfld = FileNamePathBorrower + "\\" + "Image\\";

                                //if (!(Directory.Exists(FileNamePathBranch)))
                                //{
                                //    Directory.CreateDirectory(imgfld);
                                //}

                                if (!(Directory.Exists(FileNamePathBorrower)))
                                {                                   
                                    Directory.CreateDirectory(FileNamePathBorrower);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathBorrower + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();
                                    
                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        "<td align='center'></div><img src='1337219/MahindraLogo.png' alt='Mahindra Finance'/></td>" + 
                                        //"<td align='center'><div style='background-size: 80px 60px;'></div><img src='http://www.mahindrafinanceusedequipment.com/siteart/logo.png' alt='Mahindra Finance'/></td>" + 
                                        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +                                                                                                                                                                                                                                                                                 
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +                     
                                        "<tr><td >1." + Borrower + "</td></tr>" +                                        
                                        "<tr><td >"                                        
                                        +  PLACE + "," 
                                        + postoffice +"," 
                                        + ROAD_NAME +","+ 
                                        "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE +"," + STATE_CODE +","+ "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK +"-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +                                                             
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice +"," + gu_ROAD_NAME +","+ "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE +"," + gu_STATE_CODE +","+ "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK +"-" + gu_pincode + "</td></tr>" +                             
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                }
                                else { }

                                FileNamePathGuaranter = FileNamePathBranch + "\\" + "Guaranter\\";

                                if (!(Directory.Exists(FileNamePathGuaranter)))
                                {
                                    Directory.CreateDirectory(FileNamePathGuaranter);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathGuaranter + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "<td align='center'></div><img src='1337219/MahindraLogo.png' alt='Mahindra Finance'/></td>" + 
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                }
                                else { }

                                if (CoBorrower.ToString() != "" && CoBorrower.ToString() != null && CoBorrower.ToString() != "&nbsp;")
                                {

                                    FileNamePathCoBorrower = FileNamePathBranch + "\\" + "CoBorrower\\";

                                    if (!(Directory.Exists(FileNamePathCoBorrower)))
                                    {
                                        Directory.CreateDirectory(FileNamePathCoBorrower);

                                        StreamWriter sWriter =
                                        File.CreateText(FileNamePathCoBorrower + "\\" + ContractNo + ".html");

                                        StringWriter sw = new StringWriter();

                                        #region html code
                                        sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        //"<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "<td align='center'></div><img src='1337219/MahindraLogo.png' alt='Mahindra Finance'/></td>" + 
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >3." + CoBorrower + "</td></tr>" +
                                        "<tr><td >" + CO_PLACE + "," + CO_postoffice + "," + CO_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + CO_ANDMARK + "," + CO_CITY_VILLAGE + "," + CO_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + CO_DISTRICT_CODE + "," + CO_TALUK + "-" + CO_PIN_CODE + "</td></tr>" +          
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                        #endregion html code End

                                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                                        //this.RenderControl(htw);
                                        sWriter.WriteLine(sw.ToString());
                                        sWriter.Close();

                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    }
                                    else { }
                                }
                                else { }
                            }
                            else { }
                        }
                        else
                        {

                            FileNamePathBranch = FileNamePathState + "\\" + Branch.ToString();  // Give the specific path

                            if (!(Directory.Exists(FileNamePathBranch)))
                            {
                                Directory.CreateDirectory(FileNamePathBranch);

                                FileNamePathBorrower = FileNamePathBranch + "\\" + "Borrower\\";

                                if (!(Directory.Exists(FileNamePathBorrower)))
                                {
                                    Directory.CreateDirectory(FileNamePathBorrower);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathBorrower + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }
                                else
                                {

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathBorrower + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }

                                FileNamePathGuaranter = FileNamePathBranch + "\\" + "Guaranter\\";

                                if (!(Directory.Exists(FileNamePathGuaranter)))
                                {
                                    Directory.CreateDirectory(FileNamePathGuaranter);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathGuaranter + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" + "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                }
                                else
                                {

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathGuaranter + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }

                                if (CoBorrower.ToString() != "" && CoBorrower.ToString() != null && CoBorrower.ToString() != "&nbsp;")
                                {

                                    FileNamePathCoBorrower = FileNamePathBranch + "\\" + "CoBorrower\\";

                                    if (!(Directory.Exists(FileNamePathCoBorrower)))
                                    {
                                        Directory.CreateDirectory(FileNamePathCoBorrower);

                                        StreamWriter sWriter =
                                        File.CreateText(FileNamePathCoBorrower + "\\" + ContractNo + ".html");

                                        StringWriter sw = new StringWriter();

                                        #region html code
                                        sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >3." + CoBorrower + "</td></tr>" +
                                        "<tr><td >" + CO_PLACE + "," + CO_postoffice + "," + CO_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + CO_ANDMARK + "," + CO_CITY_VILLAGE + "," + CO_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + CO_DISTRICT_CODE + "," + CO_TALUK + "-" + CO_PIN_CODE + "</td></tr>" +          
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                        #endregion html code End

                                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                                        //this.RenderControl(htw);
                                        sWriter.WriteLine(sw.ToString());
                                        sWriter.Close();

                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    }
                                    else
                                    {

                                        StreamWriter sWriter =
                                        File.CreateText(FileNamePathCoBorrower + "\\" + ContractNo + ".html");

                                        StringWriter sw = new StringWriter();

                                        #region html code
                                        sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >3." + CoBorrower + "</td></tr>" +
                                        "<tr><td >" + CO_PLACE + "," + CO_postoffice + "," + CO_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + CO_ANDMARK + "," + CO_CITY_VILLAGE + "," + CO_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + CO_DISTRICT_CODE + "," + CO_TALUK + "-" + CO_PIN_CODE + "</td></tr>" +          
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                        #endregion html code End

                                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                                        //this.RenderControl(htw);
                                        sWriter.WriteLine(sw.ToString());
                                        sWriter.Close();

                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                    }
                                }
                                else { }
                            }
                            else
                            {

                                FileNamePathBorrower = FileNamePathBranch + "\\" + "Borrower\\";

                                if (!(Directory.Exists(FileNamePathBorrower)))
                                {
                                    Directory.CreateDirectory(FileNamePathBorrower);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathBorrower + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }
                                else
                                {

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathBorrower + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }


                                FileNamePathGuaranter = FileNamePathBranch + "\\" + "Guaranter\\";

                                if (!(Directory.Exists(FileNamePathGuaranter)))
                                {
                                    Directory.CreateDirectory(FileNamePathGuaranter);

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathGuaranter + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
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
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                }
                                else
                                {

                                    StreamWriter sWriter =
                                    File.CreateText(FileNamePathGuaranter + "\\" + ContractNo + ".html");

                                    StringWriter sw = new StringWriter();

                                    #region html code
                                    sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                    "<tr>" +
                                    "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                    "</tr>" +
                                    "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                    "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                    "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                    "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                    "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                    "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                    "<tr><td >To,</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >1." + Borrower + "</td></tr>" +
                                    "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >2." + Guaranter + "</td></tr>" +
                                    "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                    "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                    "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                    "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Thanking You</td></tr> " +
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
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td ></td></tr>" +
                                    "<tr><td >Your Sincerely<br />" +
                                    "Authorized Signatory" +
                                    "</td></tr>   " +
                                    "</table>");
                                    #endregion html code End

                                    HtmlTextWriter htw = new HtmlTextWriter(sw);
                                    //this.RenderControl(htw);
                                    sWriter.WriteLine(sw.ToString());
                                    sWriter.Close();

                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                    ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                }

                                if (CoBorrower.ToString() != "" && CoBorrower.ToString() != null && CoBorrower.ToString() != "&nbsp;")
                                {

                                    FileNamePathCoBorrower = FileNamePathBranch + "\\" + "CoBorrower\\";

                                    if (!(Directory.Exists(FileNamePathCoBorrower)))
                                    {
                                        Directory.CreateDirectory(FileNamePathCoBorrower);

                                        StreamWriter sWriter =
                                        File.CreateText(FileNamePathCoBorrower + "\\" + ContractNo + ".html");

                                        StringWriter sw = new StringWriter();

                                        #region html code
                                        sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >3." + CoBorrower + "</td></tr>" +
                                        "<tr><td >" + CO_PLACE + "," + CO_postoffice + "," + CO_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + CO_ANDMARK + "," + CO_CITY_VILLAGE + "," + CO_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + CO_DISTRICT_CODE + "," + CO_TALUK + "-" + CO_PIN_CODE + "</td></tr>" +          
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
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                        #endregion html code End

                                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                                        //this.RenderControl(htw);
                                        sWriter.WriteLine(sw.ToString());
                                        sWriter.Close();

                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;
                                    }
                                    else
                                    {

                                        StreamWriter sWriter =
                                        File.CreateText(FileNamePathCoBorrower + "\\" + ContractNo + ".html");

                                        StringWriter sw = new StringWriter();

                                        #region html code
                                        sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
                                        "<tr>" +
                                        "<td align='center' ><h1>Mahindra Finance</h1></td>" +
                                        "</tr>" +
                                        "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
                                        "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
                                        "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
                                        "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
                                        "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
                                        "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
                                        "<tr><td >To,</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >1." + Borrower + "</td></tr>" +
                                        "<tr><td >" + PLACE + "," + postoffice + "," + ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + LANDMARK + "," + CITY_VILLAGE + "," + STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + DISTRICT_CODE + "," + TALUK + "-" + PIN_CODE + "</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >2." + Guaranter + "</td></tr>" +
                                        "<tr><td >" + gu_PLACE + "," + gu_postoffice + "," + gu_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + gu_LANDMARK + "," + gu_CITY_VILLAGE + "," + gu_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + gu_DISTRICT_CODE + "," + gu_TALUK + "-" + gu_pincode + "</td></tr>" +                             
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >3." + CoBorrower + "</td></tr>" +
                                        "<tr><td >" + CO_PLACE + "," + CO_postoffice + "," + CO_ROAD_NAME + "," + "</td></tr>" +
                                        "<tr><td >" + CO_ANDMARK + "," + CO_CITY_VILLAGE + "," + CO_STATE_CODE + "," + "</td></tr>" +
                                        "<tr><td >" + CO_DISTRICT_CODE + "," + CO_TALUK + "-" + CO_PIN_CODE + "</td></tr>" +          
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: " + ContractNo + "</u></td></tr>" +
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
                                        "<tr><td >We refer to the loan agreement No: " + ContractNo + " dated " + Date + " executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> " + AssetDes + ". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of " + EMI + " as monthly installment in discharge of your loan obligation.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> " + LossBooked + " which is due and payable along with further interest and other charges.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> " + LossBooked + " immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Thanking You</td></tr> " +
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
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td ></td></tr>" +
                                        "<tr><td >Your Sincerely<br />" +
                                        "Authorized Signatory" +
                                        "</td></tr>   " +
                                        "</table>");
                                        #endregion html code End

                                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                                        //this.RenderControl(htw);
                                        sWriter.WriteLine(sw.ToString());
                                        sWriter.Close();

                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                                    }
                                }
                            }
                        }
                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "DL Notice Generated successfully";
                        //((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = "Already Directory Exits With Same Name";
                        ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                        //Label lbl_conno = (Label)grow.FindControl("gvlbl_conno");
                        //objdlnBAl.GenerateDLNotice();

                    }
                }
                //Displaying the Data in GridView  
                BindDLNoticeGrid();
            }
            catch (Exception ex)
            {
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).Text = ex.Message;
                ((System.Web.UI.WebControls.Label)this.Master.FindControl("lblErrormsg")).ForeColor = System.Drawing.Color.Blue;

                ExceptionLog.LogException(ex, ex.Source);
            }

            #region HTML Text
            //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
            //            "<tr>" +
            //            "<td align='center' ><h1>Mahindra Finance</h1></td>" +
            //            "</tr>" +
            //            "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
            //            "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
            //            "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
            //            "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
            //            "<tr><td style='padding-left: 580px;'>  Date:</td></tr>" +
            //            "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
            //            "<tr><td >To,</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >1. (Borrower)</td></tr>" +
            //            "<tr><td >2. (Guarantor)</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No:</u></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >We refer to the loan agreement No: _____dated ______ executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> _______________________________________________. As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of ___________as monthly installment in discharge of your loan obligation.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> _______ which is due and payable along with further interest and other charges.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> _______immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >Thanking You</td></tr> " +
            //           "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >Your Sincerely<br />" +
            //            "Authorized Signatory" +
            //            "</td></tr>   " +
            //            "</table>");
            #endregion

            #region Html Code Working for single Contract Generate
            //string FileNamePath = @"H:\100000744\HTML_Notice_Generation\934922.html";
            //StreamWriter sWriter =
            //File.CreateText(FileNamePath);

            //StringWriter sw = new StringWriter();

            //sw.WriteLine("<table style='font-family:Verdana; font-size:9pt; width:100%; padding-left:250px; padding-right:250px;'>" +
            //            "<tr>" +
            //            "<td align='center' ><h1>Mahindra Finance</h1></td>" +
            //            "</tr>" +
            //            "<tr> <td align='center' >Mahindra & Mahindra Financial Services Ltd.<br />" +
            //            "2nd Flr, Sadhana House, Behind Mahindra Towers, 570, P.B. Marg, Worli, Mumbai &ndash; 400 018, Maharashtra.</td></tr>" +
            //            "<tr><td>-------------------------------------------------------------------------------------------------------------------------------------------------</td></tr>" +
            //            "<tr><td align='center'> BY R.P.A.D.</td></tr>" +
            //            "<tr><td style='padding-left: 580px;'>  Date:" + DateTime.Today.ToShortDateString() + "</td></tr>" +
            //            "<tr><td align='center'>REF No. : " + ContractNo + "</td></tr>" +
            //            "<tr><td >To,</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            //"<tr><td >1. Borrower : "+ Borrower +"</td></tr>" +
            //            //"<tr><td >1. Guarantor : "+ Guaranter +"   </td></tr>" +
            //            "<tr><td >1.3."+CoBorrower+"  </td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr> <td  align='center' style='font-weight:bold;'><u>Subject:- Demand Notice of Loan Agreement No: "+ ContractNo +"</u></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >We refer to the loan agreement No: "+ ContractNo +" dated "+ Date +" executed by the first of you as a borrower and the second <br /> of you as a guarantor for the financial assistance provided by us to the first of you for the purchase of Vehicle make <br /> "+ AssetDes +". As per the terms and conditions of the loan agreement <br /> the first of you had a pay a sum of "+ EMI +" as monthly installment in discharge of your loan obligation.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >The first of you has been very irregular in the payment and committed default time and again despite <br /> repeated follow up you choose to ignore the same and continued to default. Thereafter the contract was terminated <br /> and the hypothecated vehicle was sold and portion of loan was adjusted and there is still a balance amount of Rs. <br /> "+ LossBooked +" which is due and payable along with further interest and other charges.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >In the premises aforesaid, the first of you as the borrower and second of you as a guarantor are jointly and <br /> severally liable to pay the dues mentioned above to us and are hereby called upon to pay a sum of Rs. <br /> "+ LossBooked +" immediately failing which we will be constrained to initiate appropriate legal action against you which <br /> please note.</td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >Thanking You</td></tr> " +
            //           "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td ></td></tr>" +
            //            "<tr><td >Your Sincerely<br />" +
            //            "Authorized Signatory" +
            //            "</td></tr>   " +
            //            "</table>");

            //HtmlTextWriter htw = new HtmlTextWriter(sw);
            ////this.RenderControl(htw);
            //sWriter.WriteLine(sw.ToString());
            //sWriter.Close();


            //NEW_HPANO	    HPA_DATE	ASSDES	                    EMI	loss_       booked	NAME	gu_Name
            //1337219	    19-10-2010	MARUTI EECO 5 SEATER WITH	0	66524	    VENKAT LAXMI    MURTHY    
            //2351706	    08-12-2012	MARUTI EECO 5 SEATER	    0	38107	    SURESH    	    SUSHMA KUMARI    
            //934922	    24-03-2009	MARUTI A-STAR ZXI	        0	62483	    GOPAL    	    TAMIL SELVAM    
            #endregion

        }

        protected void gvchkbx_AllGenerated_CheckedChanged(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                ExceptionLog.LogException(ex, ex.Source);
                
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