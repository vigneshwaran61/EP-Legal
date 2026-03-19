<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" EnableEventValidation="false"
    CodeBehind="NonContractCaseInformationEntry.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.NonContractCaseInformationEntry" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="Ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        .loading-image {
            position: absolute;
            top: 50%;
            left: 50%;
            z-index: 10;
        }

        .loader {
            display: none;
            width: 200px;
            height: 200px;
            position: fixed;
            top: 50%;
            left: 50%;
            text-align: center;
            margin-left: -50px;
            margin-top: -100px;
            z-index: 2;
            overflow: auto;
        }
    </style>
    <script type="text/javascript">
        var compilant = "";
        var responder = "";
        var compilantRef = "";
        var responderRef = "";

        $(document).ready(function () {
            function OnSuccess(response) {
                var xmlDoc = $.parseXML(response.d);
                var xml = $(xmlDoc);
                var customers = xml.find("Table");
                $.each(customers, function () {
                    var customer = $(this);
                    $("#hdncaseno").val($(this).find("f_NonContractCaseHdr_sequence").text());
                    $("#ddlCaseFiledBy option:selected").text($(this).find("FB_Name").text());
                    $("#<%=txtCourtCaseNo.ClientID%>").val($(this).find("f_CaseNo").text());
                    $("#txtCourtName").val($(this).find("f_CourtNameCode").text());
                    $("#txtCourtPlace").val($(this).find("f_CourtPlace").text());
                    $("#txtCRNNumber").val($(this).find("f_CRNNumber").text());
                    $("#ddlBranch option:selected").text($(this).find("f_BranchName").text());
                    $("#txtState").val($(this).find("f_State").text());
                    $("#<%=txtDateOfFiling.ClientID%>").val($(this).find("f_DateOfFilling").text());
                    $("#ddldNP option:selected").text($(this).find("f_NatureOfName").text());
                    $("#txtPartyName").val($(this).find("f_PartyName").text());
                    $("#txtPartAddr").val($(this).find("f_PartyAddress").text());
                    $("#ddlCompliant").val($(this).find("f_Complainant").text().toLowerCase());
                    document.getElementById("dvCaseTitle").innerText = $(this).find("f_CaseDescriptionDec").text();
                    if ($("#ddlCompliant").find("option:selected").text().toLowerCase() == 'mahindra') {
                        $('#ddlResponder > option:eq(1)').attr("disabled", "disabled");
                        $('#txtCompilant').val('');
                        $('#txtCompilant').hide();
                    }
                    else {
                        $('#ddlResponder > option:eq(1)').removeAttr("disabled");
                        $('#txtCompilant').show();
                    }
                    $("#ddlResponder").val($(this).find("f_Respondent").text().toLowerCase());

                    if ($("#ddlResponder").find("option:selected").text().toLowerCase() == 'mahindra') {
                        $('#txtResponder').val('');
                        $('#ddlCompliant > option:eq(1)').attr("disabled", "disabled");
                        $('#txtResponder').hide();
                    }
                    else {
                        $('#ddlCompliant > option:eq(1)').removeAttr("disabled");
                        $('#txtResponder').show();
                    }
                    $("#txtCompilant").val($(this).find("f_Complainant_Code").text());
                    $("#txtResponder").val($(this).find("f_Respondent_Code").text());
                });
            };

            $('#txtCompilant').hide();
            $('#txtResponder').hide();
            $('#ddlCompliant, #ddlResponder').change(function () {
                var id = $(this).attr('id');
                if (id == 'ddlCompliant') {
                    compilant = $(this).find("option:selected").text();

                    if (compilant.toLowerCase() == 'mahindra') {
                        $('#ddlResponder > option:eq(1)').attr("disabled", "disabled");
                        $('#txtCompilant').val('');
                        $('#txtCompilant').hide();
                    }
                    else {
                        $('#ddlResponder > option:eq(1)').removeAttr("disabled");
                        $('#txtCompilant').show();

                    }
                } else {
                    responder = $(this).find("option:selected").text();

                    if (responder.toLowerCase() == 'mahindra') {
                        $('#txtResponder').val('');
                        $('#ddlCompliant > option:eq(1)').attr("disabled", "disabled");
                        $('#txtResponder').hide();
                    }
                    else {
                        $('#ddlCompliant > option:eq(1)').removeAttr("disabled");
                        $('#txtResponder').show();
                    }
                }
                UpdateCaseTitle();

            });
            $('.red-text').css('color', 'red');

            var date = new Date();

            $('#txtCompilant').blur(function (e) {
                compilantRef = $(this).val();
                UpdateCaseTitle();
            });

            $('#txtResponder').blur(function (e) {
                responderRef = $('#txtResponder').val();
                UpdateCaseTitle();
            });

            ExtendedAjaxCall('NonContractCaseInformationEntry.aspx/Get_Jurisdictionbranch1'
                , null
                , 'GET'
                , function (result) {
                    MessageCenter('', '');
                    if (result != null && result.d != null) {
                        Bind_DD(result.d, "ddlBranch");

                    } else {
                        MessageCenter('Something went wrong..!', 'error');

                    }
                });


            $.ajax({
                async: false,
                type: "GET",
                url: "NonContractCaseInformationEntry.aspx/Get_NatureProceeding",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    MessageCenter('', '');
                    if (result != null && result.d != null) {

                        Bind_Nature(result.d, "ddldNP");

                    } else {
                        MessageCenter('Something went wrong..!', 'error');
                    }
                }
            });

            //$.ajax({
            //    async: false,
            //    type: "GET",
            //    url: "NonContractCaseInformationEntry.aspx/Get_CaseFiledBy",
            //    contentType: "application/json; charset=utf-8",
            //    dataType: "json",
            //    success: function (result) {
            //        MessageCenter('', '');
            //        if (result != null && result.d != null) {
            //            Bind_CaseFiledBy(result.d, "ddlCaseFiledBy");
            //        } else {
            //            MessageCenter('Something went wrong..!', 'error');

            //        }
            //    }
            //});

            ExtendedAjaxCall('NonContractCaseInformationEntry.aspx/Get_CaseFiledBy'
                , null
                , 'GET'
                , function (result) {
                    MessageCenter('', '');
                    if (result != null && result.d != null) {
                        Bind_CaseFiledBy(result.d, "ddlCaseFiledBy");
                    } else {
                        MessageCenter('Something went wrong..!', 'error');

                    }
             });


            if ($('#<%=hdnAction.ClientID%>').val() == "Edit") {
                $.ajax({
                    type: "POST",
                    url: "NonContractCaseInformationEntry.aspx/GetCustomers",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: OnSuccess,
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (response) {
                        alert(response.d);
                    }
                });
            }
        });

        function UpdateCaseTitle() {
            document.getElementById("dvCaseTitle").innerText = "";
            document.getElementById("dvCaseTitle").innerText = compilant + " " + compilantRef + "-" + responder + " " + responderRef;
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

        function Bind_Nature(result, Id) {
            var Res = JSON.parse(result);
            $('#' + Id + ' option').remove();
            $('#' + Id).append('<option value="select">Select</option>');
            if (Res.Status == "1") {
                $.each(Res.Data, function (key, item) {
                    $('#' + Id).append('<option value="' + item.Code + '">' + item.Dec + '</option>');
                });
            }
        }

        function Bind_CaseFiledBy(result, Id) {
            var Res = JSON.parse(result);
            $('#' + Id + ' option').remove();
            $('#' + Id).append('<option value="select">Select</option>');
            if (Res.Status == "1") {
                $.each(Res.Data, function (key, item) {
                    $('#' + Id).append('<option value="' + item.Code + '">' + item.Dec + '</option>');
                });
            }
        }


    </script>
    <style type="text/css">
        .auto-style1 {
            height: 16px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="margin-bottom: 6px; font-weight: 600;">
        Case Title :
                    <span id="dvCaseTitle"></span>
        <span class="red-text help-block"></span>
    </div>
    <table width="100%" class="td_Subtitle">
        <tr valign="top" class="td_Subtitle">
            <td class="td_Subtitle">
                <label>Complainant </label>
                <span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <select class="form-control" id="ddlCompliant" style="width: 161px">
                    <option value="" disabled="disabled" selected="selected">Select Complainant</option>
                    <option value="mahindra">Mahindra</option>
                    <option value="employee">Employee</option>
                    <option value="vendor">Vendor</option>
                    <option value="other">Other</option>
                </select>
                <br />
                <input type="text" id="txtCompilant" placeholder="Enter SAP Code/Vendor Code/ Any other options" class="Text" />
                <span class="red-text help-block"></span>
                <%--<input type="text" id="txtCompilant" style="width: 250px" placeholder="Enter SAP Code/Vendor Code/ Any other options" class="Text" />
                <span class="red-text help-block"></span>--%>
            </td>
            <td class="td_Subtitle">
                <label>Respondent </label>
                <span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <select class="form-control" id="ddlResponder" style="width: 161px">
                    <option value="" disabled="disabled" selected="selected">Select Respondent</option>
                    <option value="mahindra">Mahindra</option>
                    <option value="employee">Employee</option>
                    <option value="vendor">Vendor</option>
                    <option value="other">Other</option>
                </select>
                <br />
                <input type="text" id="txtResponder" placeholder="Enter SAP Code/Vendor Code/ Any other options" class="Text" />
                <span class="red-text help-block"></span>
                <%--<input type="text" id="txtResponder" style="width: 250px" placeholder="Enter SAP Code/Vendor Code/ Any other options" class="Text" />
                <span class="red-text help-block"></span>--%>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>Case Filed By </label>
                <span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <select class="form-control" id="ddlCaseFiledBy" style="width: 161px">
                    <option value="select">Select Case Filed By</option>
                </select>
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Case Number</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <asp:TextBox ID="txtCourtCaseNo" runat="server" class="Text"></asp:TextBox>
                <%--<input type="text" id="txtCourtCaseNo" class="Text" />--%>
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr>
            <td class="td_Subtitle">
                <label>Court Name</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCourtName" class="Text number_only" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Court Place</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCourtPlace" class="Text" />
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="td_Subtitle">
                <label>CRN Number</label></td>
            <td>:</td>
            <td>
                <input type="text" id="txtCRNNumber" class="Text" />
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
        <tr valign="top">
            <td class="td_Subtitle">
                <label>State</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <%--<input type="text" id="txtState" class="Text Amount_only" />--%>
                <input type="text" id="txtState" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Date of Filing/First Appearance</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <%--<input type="text" id="txtDateOfFiling" class="Text" />--%>
                <asp:TextBox ID="txtDateOfFiling" TabIndex="19" Text="MM/DD/YYYY" CssClass="Cal_Text"
                    runat="server"></asp:TextBox>
                <asp:Image ID="iDateOfFiling" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
               <ACKT:CalendarExtender ID="ceDateOfFiling" runat="server" Format="MM/dd/yyyy" TargetControlID="txtDateOfFiling"
                    PopupButtonID="iDateOfFiling">
                </ACKT:CalendarExtender>

                <span style="color: Red">*</span>
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr valign="top">
            <td class="auto-style1">
                <label>Nature of Case</label><span class="red-text">*</span></td>
            <td class="auto-style1">:</td>
            <td class="auto-style1">
                <select class="form-control" id="ddldNP" style="width: 161px">
                    <option value="select">Select Nature</option>
                </select>
                <span class="red-text help-block"></span>
            </td>
        </tr>
        <tr>
            <td class="td_Subtitle">
                <label>Party Name</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <input type="text" id="txtPartyName" class="Text number_only" maxlength="200" />
                <span class="red-text help-block"></span>
            </td>
            <td class="td_Subtitle">
                <label>Party Address</label><span class="red-text">*</span></td>
            <td>:</td>
            <td>
                <textarea id="txtPartAddr" style="width: 268px; height: 56px;"></textarea>
                <asp:HiddenField ID="hdnAction" Value='' runat="server" />
                <input type="hidden" value="" id="hdncaseno" />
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
                <button class="btn btn-red" type="button" id="btnSubmit">Submit</button>
            </td>
            <td></td>
            <td>
                <asp:Button class="btn btn-red" type="button" ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
            </td>
            <td class="td_Subtitle"></td>
            <td></td>
            <td></td>
        </tr>
    </table>
    <div class="loader">
        <center>
            <img src="../../Images/ajax_loader_large.gif" alt="Loading..." class="imge" width="50px" height="30px" />
        </center>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/inputmask/5.0.8/inputmask.min.js"></script>
    <script type="text/javascript">


        $(document).ready(function () {
            $(".Cal_Text").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true,
                yearRange: "1900:2100",
                showAnim: "fadeIn"
            });

            $(".calendar_icon").click(function () {
                $(".Cal_Text").datepicker("show");
            });
        });

        function applyDateMask(input) {
            input.addEventListener('input', function () {
                let value = input.value.replace(/\D/g, '').slice(0, 8);
                if (value.length >= 5)
                    input.value = value.slice(0, 2) + '/' + value.slice(2, 4) + '/' + value.slice(4);
                else if (value.length >= 3)
                    input.value = value.slice(0, 2) + '/' + value.slice(2);
                else
                    input.value = value;
            });

            input.addEventListener('focus', function () {
                setTimeout(() => input.setSelectionRange(0, 0), 0);
            });
        }

        window.onload = function () {
            const dateInputs = document.querySelectorAll('.Cal_Text');
            dateInputs.forEach(applyDateMask);
        };

        window.onload = function () {
            const inputs = document.querySelectorAll('.Cal_Text');
            inputs.forEach(input => {
                Inputmask({
                    mask: "99/99/9999",
                    placeholder: "dd/mm/yyyy",
                    showMaskOnHover: false,
                    showMaskOnFocus: true
                }).mask(input);
            });
        };

        $($('#btnSubmit')).click(function () {
            $('.help-block').text('');
            if ($.trim($('#ddlCompliant').val()) == "") {
                MessageCenter("Please Select Complainant", 'error');
                return false;
            }
            if ($.trim($('#ddlCompliant').val()) != "mahindra" && $('#txtCompilant').val() == "") {
                MessageCenter('Please Enter Number for Compilant', 'error');
                return false;
            }
            if ($.trim($('#ddlResponder').val()) == "") {
                MessageCenter("Please Select Respondent", 'error');
                return false;
            }
            if ($.trim($('#ddlResponder').val()) != "mahindra" && $('#txtResponder').val() == "") {
                MessageCenter('Please Enter Number for Responder', 'error');
                return false;
            }
            if ($.trim($('#ddlCaseFiledBy').val()) == "") {
                MessageCenter("Please Select Case Filed By", 'error');
                return false;
            }
            if ($('#<%=txtCourtCaseNo.ClientID%>').val() == "") {
                MessageCenter('Please Enter Case No', 'error');
                return false;
            }
            if ($('#txtCourtName').val() == "") {
                MessageCenter('Please Enter Court Name', 'error');
                return false;
            }
            if ($('#txtCourtPlace').val() == "") {
                MessageCenter('Please Enter Court Place', 'error');
                return false;
            }
            //if ($('#txtCRNNumber').val() == "") {
            //    MessageCenter('Please Enter CRN Number');
            //    return false;
            //}
            if ($('#ddlBranch').val() == "") {
                MessageCenter("Please Select Branch", 'error');
                return false;
            }
            //if ($('#ddlBranch').val() == "select") {
            //    MessageCenter("Please Select Branch", 'error');
            //    return false;
            //}
            if ($('#txtState').val() == "") {
                MessageCenter('Please Enter State');
                return false;
            }
            if (($('#<%=txtDateOfFiling.ClientID%>').val() == "") || ($('#<%=txtDateOfFiling.ClientID%>').val() == "MM/DD/YYYY")) {
                MessageCenter('Please Select Date Of Filing');
                return false;
            }
            if ($('#ddldNP').val() == "") {
                MessageCenter('Please Select Nature Of Procedding', 'error');
                return false;
            }
            //if ($('#ddldNP').val() == "select") {
            //    MessageCenter('Please Select Nature Of Procedding', 'error');
            //    return false;
            //}
            if ($('#txtPartyName').val() == "") {
                MessageCenter('Please Enter Name', 'error');
                return false;
            }
            if ($('#txtPartAddr').val() == "") {
                MessageCenter('Please Enter Address', 'error');
                return false;
            }

            var contractDetails = {};

            contractDetails.CaseTitle = $("#dvCaseTitle")[0].innerText;
            contractDetails.CaseNo = $("#<%=txtCourtCaseNo.ClientID%>").val();
            contractDetails.FBy_Code = $('#ddlCaseFiledBy').val();//3
            contractDetails.FB_Name = $('#ddlCaseFiledBy option:selected').text();
            contractDetails.CourtName = $("#txtCourtName").val();
            contractDetails.CourtPlace = $("#txtCourtPlace").val();
            contractDetails.State = $("#txtState").val();
            contractDetails.DateOfFilling = $('#<%=txtDateOfFiling.ClientID%>').val();
            contractDetails.f_PartyName = $("#txtPartyName").val();
            contractDetails.f_PartyAddress = $("#txtPartAddr").val();
            if ($("#txtCRNNumber").val() != "")
                contractDetails.CRNNumber = $("#txtCRNNumber").val();
            else
                contractDetails.CRNNumber = "";
            contractDetails.BranchCode = $('#ddlBranch').val();//3
            contractDetails.BranchName = $('#ddlBranch option:selected').text();
            contractDetails.f_NatureOfCode = $('#ddldNP').val();//3
            contractDetails.f_NatureOfName = $('#ddldNP option:selected').text();
            contractDetails.Complainant = $('#ddlCompliant option:selected').text();
            contractDetails.Complainant_Code = $('#txtCompilant').val();
            contractDetails.Respondent_Code = $('#txtResponder').val();
            contractDetails.Respondent = $('#ddlResponder option:selected').text();
            contractDetails.f_NonContractCaseHdr_sequence = $('#hdncaseno').val();
            if ($('#hdncaseno').val() != "") {
                $.ajax({
                    type: "POST",
                    url: "NonContractCaseInformationEntry.aspx/Update_NonContractCase",
                    data: '{contractDetails: ' + JSON.stringify(contractDetails) + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {
                        var res = JSON.parse(result.d);
                        if (res.Status == '1') {
                            ClearData();
                            window.location.href = '<%=ResolveClientUrl("~/Master/CommonSearchs.aspx")%>' + '?msg=' + res.Message + ' ' + res.Data;
                        }
                        else if (res.Status == '2') {
                            $("#lblErrormsg").text(res.Message).css("color", "red");
                        }
                        else {
                            $("#lblErrormsg").text("Somthing Went Wrong.").css("color", "red");
                        }
                    }
                });

            }
            else {

                $.ajax({
                    type: "POST",
                    url: "NonContractCaseInformationEntry.aspx/Insert_NonContractCase",
                    data: '{contractDetails: ' + JSON.stringify(contractDetails) + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {
                        debugger;
                        var res = JSON.parse(result.d);
                        if (res.Status == '1') {
                            ClearData();
                            window.location.href = '<%=ResolveClientUrl("~/Master/CommonSearchs.aspx")%>' + '?msg=' + res.Message + ' ' + res.Data;
                        }
                        else if (res.Status == '2') {
                            $("#lblErrormsg").text(res.Message).css("color", "red");
                            return false;
                        }
                        else {
                            $("#lblErrormsg").text("Somthing Went Wrong.").css("color", "red");
                            return false;
                        }
                    }
                });
            }
        });

        $($('#<%=btnCancel.ClientID%>')).click(function () {
            ClearData();
        });


        function ClearData() {
            $('input, select').each(function () {
                $(this).val('');
            });
            compilant = "";
            responder = "";
            compilantRef = "";
            responderRef = "";
            UpdateCaseTitle();
            $('#ddlResponder > option:eq(1)').removeAttr("disabled");
            $('#ddlCompliant > option:eq(1)').removeAttr("disabled");
            $('#ddlBranch > option:eq(1)');
            $('#txtCompilant').hide();
            $('#txtResponder').hide();
        }
    </script>
</asp:Content>
