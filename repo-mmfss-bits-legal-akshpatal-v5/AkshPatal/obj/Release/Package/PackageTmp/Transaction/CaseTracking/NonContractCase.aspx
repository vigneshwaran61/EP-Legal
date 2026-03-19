<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" CodeBehind="NonContractCase.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.NonContractCase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <link href="../../CSS/jquery-ui.min.css" rel="stylesheet" />
    <script type="text/javascript" src="../../j/jquery.min.js"></script>
    <script type="text/javascript" src="../../j/jquery-ui.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $.ajax({
                url: 'NonContractCase.aspx/Get_Jurisdictionbranch',
                dataType: "json",
                type: "GET",
                async: true,
                beforeSend: null,
                contentType: "application/json; charset=utf-8",
                success: function (result) {
                    
                    Bind_DD(result.d, "ddlBranch")
                },
                error: null,
                complete: null
            });
            $('#txtContractDate').datepicker({
                dateFormat: 'dd-mm-yy',
                showButtonPanel: true,
                changeMonth: true,
                changeYear: true,
                yearRange: '2000:2050',
                //maxDate: new Date(date.getFullYear(), date.getMonth() + 2, date.getDate()),
                //minDate: new Date(date.getFullYear(), date.getMonth(), date.getDate()),
                inline: true
            });
            $('.red-text').css('color', 'red');
            $('.Amount_only').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 46 || e.which > 57 || e.which == 47)) {
                    e.preventDefault();
                    return false;
                }
            });
            $('.number_only,.jq-dte-day,.jq-dte-month,.jq-dte-year').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    e.preventDefault();
                    return false;
                }
            });
        });


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%" class="td_Subtitle">
        <tr valign="top" class="td_Subtitle">
            <td class="td_Subtitle">
                <label>Customer Name</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCustomerName" class="Text" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Product CTY</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtPRDCTY" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Guarantor Name</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtGuarantorName" class="Text" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Branch</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <select class="form-control" id="ddlBranch" style="width: 161px">
                    <option value="select">Select Branch</option>
                </select>
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr>
            <td class="td_Subtitle">
                <label>Age</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtAge" maxlength="3" class="Text number_only" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>NP Indicator</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtNP_Indicator" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Loan Amount</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtLoanAmount" class="Text Amount_only" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Contract Date</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtContractDate" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Outstand</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtOutstand" class="Text Amount_only" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Marketing Exe</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtMarketingExe" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Asset Description</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtAssetDescription" class="Text" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Customer Cell No</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCustomerCellNo" class="Text number_only" maxlength="10"/>
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Customer Lanline No</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCustomerLanlineNo" class="Text number_only" maxlength="10"/>
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Dealer</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtDealer" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle"></td>
            <td></td>
            <td></td>
            <td class="td_Subtitle"></td>
            <td></td>
            <td></td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <button class="btn btn-red" type="button" id="btnSublit">Submit</button>
            </td>
            <td></td>
            <td>
                <button class="btn btn-red" type="button" id="btnCancel">Cancel</button>
            </td>
            <td class="td_Subtitle"></td>
            <td></td>
            <td></td>
        </tr>
    </table>
    <script type="text/javascript">

        $('#btnSublit').click(function () {

            $('.help-block').text('');
            var Isvalid = 1;
            $('[type="text"]').each(function () {
                if ($(this).val() == '') {
                    $(this).siblings('.help-block').text('This field is Required');
                    Isvalid = 0;
                }
            });
            if ($('#ddlBranch').val() == 'select') {
                $('#ddlBranch').siblings('.help-block').text('This field is Required');
                Isvalid = 0;
            }
            if (Isvalid == 0) {
                return false;
            }

            var Data = [];
            Data.push($('#txtCustomerName').val());//0
            Data.push($('#txtPRDCTY').val());//1
            Data.push($('#txtGuarantorName').val());//2
            Data.push($('#ddlBranch').val());//3
            Data.push($('#ddlBranch option[value="' + $('#ddlBranch').val() + '"]').text());//4
            Data.push($('#txtAge').val());//5
            Data.push($('#txtNP_Indicator').val());//6
            Data.push($('#txtLoanAmount').val());//7
            Data.push($('#txtContractDate').val());//8
            Data.push($('#txtOutstand').val());//9
            Data.push($('#txtMarketingExe').val());//10
            Data.push($('#txtAssetDescription').val());//11
            Data.push($('#txtCustomerCellNo').val());//12
            Data.push($('#txtCustomerLanlineNo').val());//13
            Data.push($('#txtDealer').val());//14

            $.ajax({
                url: 'NonContractCase.aspx/Insert_NonContractCase',
                dataType: "json",
                async: true,
                type: 'POST',
                data: JSON.stringify({ _steparMain: Data }),
                beforeSend: null,
                contentType: "application/json; charset=utf-8",
                success: function (result) {
                    
                    if (result != null && result.d != null) {
                        var res = JSON.parse(result.d);
                        ClearData();
                        $("#lblErrormsg").text(res.Message + res.Data)
                       
                    }
                },
                error: null,
                complete: null
            });
        });

        $('#btnCancel').click(function () {
            ClearData();
        });


      
        function ClearData() {
            $('[type="text"]').val('');
            $('#ddlBranch').val('select');
            $('.help-block').text('');
        }

        function Bind_DD(result, Id) {
            var Res = JSON.parse(result);
            $('#' + Id + ' option').remove();
            $('#' + Id).append('<option value="select">Select</option>');
            if (Res.Status == "1") {
                $.each(Res.Data, function (key, item) {
                    $('#' + Id).append('<option value="' + item.Code + '">' + item.Dec + '</option>');
                });
            }
        }

        function ExtendedAjaxCall(sUrLWcfMethod, sParam, type, successCallBack, errorCallBack, beforeSendCall, completeCall, IsAsync) {
            if (IsAsync == null) {
                IsAsync = true;
            }

            if (sParam != null && $.trim(sParam) != '') {
                $.ajax({
                    url: sUrLWcfMethod,
                    dataType: "json",
                    async: IsAsync,
                    type: type,
                    data: JSON.stringify(sParam),
                    beforeSend: function () { },//beforeSendCall,
                    contentType: "application/json; charset=utf-8",
                    success: function () { },//successCallBack,
                    error: function () {
                        
                    },//errorCallBack,
                    complete: function () { },//completeCall
                });
            } else {
                $.ajax({
                    url: sUrLWcfMethod,
                    dataType: "json",
                    type: type,
                    async: IsAsync,
                    beforeSend: function () { },//beforeSendCall,
                    contentType: "application/json; charset=utf-8",
                    success: function () { },//successCallBack,
                    error: function () { },//errorCallBack,
                    complete: function () { },//completeCall
                });
            }
        }
    </script>
</asp:Content>
