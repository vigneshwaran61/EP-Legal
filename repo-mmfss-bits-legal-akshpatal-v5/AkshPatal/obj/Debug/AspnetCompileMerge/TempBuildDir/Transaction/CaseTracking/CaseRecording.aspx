<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CaseRecording.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.CaseRecording" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="Ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <style type="text/css">
        .custmMultiSelect1 {
            background-image: url('<%=ResolveClientUrl("~/Images/down-arrow.png")%>');
            background-position: 98% center;
            background-repeat: no-repeat;
            background-size: 8px 8px;
        }

        .GridStyle {
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            SearchText();
        });
        var Isduplicate = true;

        function SearchText() {
            $('#<%=txtEntityID.ClientID %>').autocomplete({
                minLength: 3,
                source: function (request, response) {
                    var objreq = {};
                    objreq.LookupId = '2';
                    objreq.LookupCode = null;
                    objreq.LookupDesc = $('#<%=txtEntityID.ClientID %>').val();
                    var qurl = "CaseRecording.aspx/GetEmployeeName";
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "CaseRecording.aspx/GetEmployeeName",
                        data: "{'perfixText':'" + $('#<%=txtEntityID.ClientID %>').val() + "'}",
                        dataType: "json",
                        success: function (result) {
                            var data = result;
                            console.log(data);

                            if (data.d != undefined && data.d != null && data.d.length > 0) {
                                response($.map(data.d, function (item) {

                                    return {
                                        label: item,
                                        value: item,
                                        id: item,
                                        code: item,
                                    }

                                }));
                            } else {

                                response([{ label: 'No Record Found !!', value: '' }]);
                            }
                        },
                        error: function (XMLHttpRequest, textStatus, errorThrown) {
                        }
                    });
                },
                select: function (event, ui) {
                    if (ui.item.value == '' || ui.item.value == 'No Record Found !!') {
                        $(this).val("");
                        return false;
                    } else {
                        $('#<%=txtEntityID.ClientID %>').val(ui.item.label);
                    }
                },
                focus: function (event, ui) {
                    $('#<%=txtEntityID.ClientID %>').val(ui.item.label);
                }
            });
        }

        var output = null;

        function ResourcePopup(obj) {
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            var myArgs = window.open("../../Master/CommonSearch/Lkp_Employee.aspx", "", "width=700,height=500,top=200,left=300");
            // alert(window.showModalDialog == undefined +" OR " +window.showModalDialog == 'undefined');
            //  if (window.showModalDialog == 'undefined' || window.showModalDialog == undefined) {
            //        var myArgs = window.open("../../Master/CommonSearch/Lkp_Employee.aspx", "", "width=700,height=500,top=200,left=300");
            //}
            //else {
            //  var myArgs = window.showModalDialog("../../Master/CommonSearch/Lkp_Employee.aspx", myArgs, winSettings);
            //}

            if (myArgs == null) {

            }
            else {

                document.getElementById('ContentPlaceHolder1_txtEntityID').value = myArgs[1] + "(" + myArgs[0] + ")";
                document.getElementById('ContentPlaceHolder1_hdn_Code').value = myArgs[0];
                document.getElementById('ContentPlaceHolder1_hdn_Type').value = myArgs[2];
                document.getElementById("<%=txtEntityID.ClientID %>").disabled = false;
            }
        }

    </script>
    <script type="text/javascript">
        function UploadFile(docUpload) {
            if (docUpload.value != '') {
                document.getElementById("<%=button1.ClientID %>").click();
            }
        }
        function Confirm() {
            Isduplicate = true;
            if ($("#<%=hdnAction.ClientID%>")[0].value == "Add") { 
            if ($("#<%=ddldNP.ClientID%>")[0].value == "NTP7" || $("#<%=ddldNP.ClientID%>")[0].value == "NTP80" || $("#<%=ddldNP.ClientID%>")[0].value == "NTP81") {
                $.ajax({
                    type: "POST",
                    url: "CaseRecording.aspx/CheckRecordAlreadyExists",
                    data: '{strCourtCaseNumber: "' + $("#<%=txtdCourtCaseNo.ClientID%>")[0].value + '",strContractNo: "' + $("#<%=txtContractNo.ClientID%>")[0].value + '" }',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        if (response.d) {
                            if (confirm('Record Already Exists for Court Case Case No,Contract No. do you want to continue?')) {
                                Isduplicate = true;
                            } else {
                                Isduplicate = false;
                            }
                        }
                    },
                    failure: function (response) {
                        alert(response.d);
                    }
                });
            }
        }
            return Isduplicate;
        }
    </script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/inputmask/5.0.8/inputmask.min.js"></script>
    <script>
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
    </script>
    <%--    <script type="text/javascript">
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
</script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnAction"  runat="server"/>
    <table width="800px">
        <tr>
            <td>
                <fieldset class="Pannel">
                    <legend>Case Transaction Details</legend>
                    <table class="td_Subtitle">
                        <tr valign="top">
                            <td>
                                <asp:Label ID="lblCRCaseFiledBy" runat="server" Text="Case Filed By"></asp:Label>
                            </td>
                            <td>:
                            </td>
                            <td class="td_Subtitle">
                                <asp:DropDownList ID="ddlCaseFiledBy" TabIndex="2" runat="server" Width="155px" CssClass="DropWondStyle"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                </asp:DropDownList>
                                <span style="color: Red">*</span>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td class="td_Subtitle">
                                <asp:Label ID="lblForCompany" runat="server" Text="For Company"></asp:Label>
                            </td>
                            <td>:
                            </td>
                            <td class="td_Subtitle">
                                <asp:DropDownList ID="ddlForCompany" AutoPostBack="true" TabIndex="3" runat="server"
                                    Width="130px" CssClass="DropWondStyle" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlForCompany_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                </asp:DropDownList>
                                <span style="color: Red">*</span>
                            </td>
                            <td class="td_Subtitle">
                                <asp:Label ID="lblContractNo" runat="server" Text="Contract No."></asp:Label>
                            </td>
                            <td>:
                            </td>
                            <td class="td_Subtitle">
                                <asp:TextBox ID="txtContractNo" Enabled="false" TabIndex="4" Width="150px" CssClass="Text"
                                    runat="server" AutoPostBack="false"></asp:TextBox>
                                <%--OnTextChanged="txtContractNo_TextChanged"--%>
                                <span style="color: Red">*</span>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click"
                                    Width="80px" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="upCustomerdtl">

                    <ContentTemplate>
                        <asp:Panel ID="pCustomerdtl" CssClass="Pannel" runat="server" Visible="false" GroupingText="Customer Details">
                            <table width="100%" class="td_Subtitle">
                                <tr valign="top" class="td_Subtitle">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerName" runat="server" Text="Customer Name"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustomerName" TabIndex="5" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblLoanAmount" runat="server" Text="Loan Amount"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtLoanAmount" TabIndex="6" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label3" runat="server" Text="Contract Branch"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtContractBranch" TabIndex="7" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblContractDate" runat="server" Text="Contract Date"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtContractDate" TabIndex="8" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblOutstanding" runat="server" Text="Outstanding"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOutstanding" TabIndex="9" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblMarketingExecutive" runat="server" Text="Marketing Executive"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMarketingExecutive" TabIndex="10" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblAssetDescription" runat="server" Text="Asset Description"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAssetDescription" TabIndex="11" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblNPAIndicator" runat="server" Text="NP Indicator"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNPIndicator" TabIndex="12" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerCellNo" runat="server" Text="Customer Cell No."></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustomerCellNo" TabIndex="13" CssClass="Text" Enabled="false"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblCustomerLandLine" runat="server" Text="Customer LandLine"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustLandLine" TabIndex="14" CssClass="Text" Enabled="false" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                    <ContentTemplate>
                        <asp:Panel ID="Panel1" Visible="false" CssClass="Pannel" runat="server" GroupingText="Description">
                            <table class="td_Subtitle" width="100%">
                                <tr valign="middle">
                                    <td class="td_Subtitle" valign="middle">
                                        <asp:Label ID="Label1" runat="server" Text="Case Type"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblcasetype" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label2" runat="server" Text="Court Case No."></asp:Label>

                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblccaseno" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label4" runat="server" Text="Outstanding"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblout" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label5" runat="server" Text="Jurisdiction Branch"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lbljuribranch" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label6" runat="server" Text="Claim Amount"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcamt" runat="server"></asp:Label>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="Label7" runat="server" Text="Assign Advocate"></asp:Label>
                                        </td>
                                        <td>:
                                        </td>
                                        <td>
                                            <asp:Label ID="lbladvocate" runat="server"></asp:Label>
                                        </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label8" runat="server" Text="Date Of Filing"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:Label ID="lbldatefiling" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label9" runat="server" Text="Nature of Proceeding"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblnproceeding" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label10" runat="server" Text="Court Type"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblctype" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label11" runat="server" Text="Case Description"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="casedesc" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label12" runat="server" Text="Court Name"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCname" runat="server"></asp:Label>
                                    </td>
                                </tr>

                                <tr>
                                    <%--<td class="td_Subtitle">
                                        <asp:Label ID="Label13" runat="server" Text="Case Stage"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcstage" runat="server"></asp:Label>
                                    </td>--%>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label15" runat="server" Text="Address"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lbladdress" runat="server"></asp:Label>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="Label14" runat="server" Text="Case Owner"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCaseOwner" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr valign="top" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblAll" runat="server" Text="Allegation"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <%--<div style="height: 100px; overflow-x: hidden; overflow: auto; width: 150px; border-style: solid;
                                            border-color: #7f9db9; border-width: 1px">
                                            <asp:CheckBoxList ID="cbAll" Enabled="false" runat="server" AppendDataBoundItems="true"
                                                Font-Names="Verdana" Font-Size="9pt" Width="150px">
                                            </asp:CheckBoxList>
                                        </div>--%>
                                        <asp:DropDownList ID="ddlAllegationEdit" Width="155px" CssClass="DropWondStyle" AutoPostBack="true"
                                            runat="server" OnSelectedIndexChanged="ddlAllegation_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                <tr valign="top" runat="server" visible="false">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblSubAllEdit" runat="server" Text=" Sub Allegation"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlSubAllegationEdit" Width="155px" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                        <asp:Button ID="btnAddEdit" runat="server" Text="Add Allegation" CssClass="button"
                                            Width="100px" OnClick="btnAdd_Click" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="PnlAllegationDetails" Visible="false" CssClass="Pannel" runat="server"
                    GroupingText="Allegations">
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvEdit" runat="server" Font-Bold="false" AutoGenerateColumns="false"
                                            Font-Size="9pt" Font-Names="Verdana" Width="90%">
                                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            &nbsp;
                                                                        </td>--%>
                                                                <td align="left" width="5%"></td>
                                                                <td align="left" width="10%">SrNo
                                                                </td>
                                                                <td align="left" width="30%">Allegation
                                                                </td>
                                                                <td align="left" width="30%">Sub Allegation
                                                                </td>
                                                                <td align="left" width="15%"></td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            <asp:LinkButton ID="lnkAppend" runat="server" CommandName="Show" CssClass="LinkButon"
                                                                                ForeColor="Blue" OnClick="lnkAppend_Click" Text='<%#Eval("SelectType") %>'></asp:LinkButton>
                                                                        </td>--%>
                                                                <td align="left" width="5%"></td>
                                                                <td align="left" width="10%">
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblAllegation" runat="server" Text='<%#Eval("Allegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnAllegationSeq" Visible="false" runat="server" Value='<%#Eval("AllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblSubAllegation" runat="server" Text='<%#Eval("SubAllegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnSubAllegationSeq" Visible="false" runat="server" Value='<%#Eval("SubAllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="15%">
                                                                    <asp:LinkButton ID="lnkRemove" Visible="false" runat="server" OnClick="lnkRemove_Click">Cancel</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel runat="server" ID="upDetails">
                    <ContentTemplate>
                        <asp:Panel ID="pDetails" Visible="false" CssClass="Pannel" runat="server" GroupingText="Description">
                            <table width="100%" class="td_Subtitle">
                                <tr class="td_Subtitle" valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldCaseType" runat="server" Text="Case Type"></asp:Label>
                                    </td>
                                    <td>: </td>
                                    <td class="td_Subtitle">
                                        <asp:RadioButtonList ID="rbldCaseType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rbldCaseType_SelectedIndexChanged" RepeatDirection="Horizontal" TabIndex="15">
                                            <asp:ListItem Text="New Record" Value="1"></asp:ListItem>
                                            <asp:ListItem Selected="True" Text="Old Record" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblLegalVrtcl" runat="server" Text="Legal (Verticle)"></asp:Label>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlLegalVrtcl" Width="155px" TabIndex="17" CssClass="DropWondStyle"
                                            runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblProduct" runat="server" Text="Product (Verticle)"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlProductVrtcl" Width="155px" TabIndex="17" CssClass="DropWondStyle"
                                            runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblNatureofContract" runat="server" Text="Nature of Contract"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlNatureofContract" Width="155px" TabIndex="17" CssClass="DropWondStyle"
                                            runat="server" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldNP" runat="server" Text="Nature of Proceeding"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldNP" Width="155px" TabIndex="26" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldNP_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>

                                    </td>
                                </tr>
                                <tr class="td_Subtitle" valign="top">
                                    <asp:Panel ID="pnlAwardStatus" runat="server" BorderStyle="None" CssClass="Pannel" GroupingText="" Visible="false">
                                        <td>
                                            <asp:Label ID="Label17" runat="server" Text="Award Date" ></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtAwardDate" runat="server" CssClass="Text"  TabIndex="32" Width="150px" Enabled="false"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label18" runat="server" Text="Award Status"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtAwardStatus" runat="server" CssClass="Text" TabIndex="32" Width="150px" Enabled="false"></asp:TextBox>
                                        </td>
                                    </asp:Panel>
                                </tr>
                                <tr valign="top" class="td_Subtitle">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldDateOfFiling" runat="server" Text="Date Of Filing"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtdDateOfFiling" TabIndex="25" Text="DD/MM/YYYY" CssClass="Cal_Text" runat="server" OnTextChanged="txtdDateOfFiling_TextChanged" ViewStateMode="Disabled"></asp:TextBox>
                                        <asp:Image ID="iDateOfFiling" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="ceDateOfFiling" runat="server" Format="dd/MM/yyyy" TargetControlID="txtdDateOfFiling"
                                            PopupButtonID="iDateOfFiling">
                                        </ACKT:CalendarExtender>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lblLDtHring" runat="server" Text="Last Date Of Hearing"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td valign="top" class="td_Subtitle">
                                        <asp:TextBox ID="txtLDtHring" TabIndex="37" Text="DD/MM/YYYY" CssClass="Cal_Text" runat="server"></asp:TextBox>
                                        <asp:Image ID="iLDtHring" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                        <ACKT:CalendarExtender ID="CalendarExtender_txtLDtHring" runat="server" Format="dd/MM/yyyy" TargetControlID="txtLDtHring"
                                            PopupButtonID="iLDtHring">
                                        </ACKT:CalendarExtender>
                                    </td>
                                </tr>
                                <tr valign="top" class="td_Subtitle">
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldCD" runat="server" Text="Case Description"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldCD" Width="155px" TabIndex="27" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldCD_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                </tr>
                                </tr>


                                <tr>
                                    <td class="td_Subtitle">
                                        <asp:Label ID="lbldJurisdictionBranch" runat="server" Text="Jurisdiction Branch"></asp:Label>
                                    </td>
                                    <td>:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddldJurisdictionBranch" Width="155px" CssClass="DropWondStyle"
                                            AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldJurisdictionBranch_SelectedIndexChanged">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                        <span style="color: Red">*</span>
                                    </td>
                                    <tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lbldCourtType" runat="server" Text="Court Type"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddldCourtType" runat="server" AppendDataBoundItems="true" AutoPostBack="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddldCourtType_SelectedIndexChanged" Width="155px">
                                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <span style="color: Red">*</span> </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCourtName" runat="server" Text="Court Name"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddlCourtName" runat="server" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlCourtName_SelectedIndexChanged" Style="width: 155px;" TabIndex="38">
                                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <span style="color: Red">*</span> </td>
                                    </tr>


                                    <!-- added fields -->
                                    <%--<tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCourtTypeV1" runat="server" Text="Court Type Level"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddlCourtTypeV1" runat="server" AppendDataBoundItems="true" AutoPostBack="true" CssClass="DropWondStyle" Width="155px">
                                            </asp:DropDownList>
                                        </td>


                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCityTypeV1" runat="server" Text="Court City Type"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddlCityTypeV1" runat="server" AppendDataBoundItems="true" AutoPostBack="true" Style="width: 155px;" TabIndex="38">
                                            </asp:DropDownList>
                                    </tr>--%>
                                    <!--closed-->


                                    <tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="Label16" runat="server" Text="Address"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtdAddress" runat="server" cols="20" CssClass="Text" Enabled="false" Rows="2" TabIndex="39" TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCourtCaseNo" runat="server" Text="Court Case No."></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtdCourtCaseNo" runat="server" CssClass="Text" TabIndex="29" Width="150px"></asp:TextBox>
                                            <Ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtdCourtCaseNo" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txtdCourtCaseNo" ValidChars="/">
                                            </Ajax:FilteredTextBoxExtender>
                                            <span style="color: Red">*</span> </td>
                                    </tr>
                                    <tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCNRNo" runat="server" Text="CNR Number"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtCNRNo" runat="server" CssClass="Text" TabIndex="35" Width="150px"></asp:TextBox>
                                        </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblAssignAdvocate" runat="server" Text="Assign Advocate"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddldAssignAdvocate" runat="server" AppendDataBoundItems="true" AutoPostBack="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddldAssignAdvocate_SelectedIndexChanged" TabIndex="25" Width="155px">
                                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <span style="color: Red">*</span> </td>
                                    </tr>
                                    <tr class="td_Subtitle" valign="top">
                                        <td>
                                            <asp:Label ID="lblAdvMobNo" runat="server" Text="Advocate Contact No."></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtAdvMobNo" runat="server" CssClass="Text" MaxLength="10" TabIndex="32" Width="150px"></asp:TextBox>
                                            <Ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtAdvMobNo" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtAdvMobNo">
                                            </Ajax:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAdvEmail" runat="server" Text="Advocate EmailId"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtAdvEmail" runat="server" CssClass="Text" onfocus="this.type='email'" TabIndex="29" type="email" Width="150px"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtAdvEmail" Display="Static" EnableClientScript="true" ErrorMessage="Invalid Email" ForeColor="Red" ValidationExpression="^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$" ValidationGroup="UAD" />
                                            <%-- <ACKT:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtAdvEmail" runat="server"
                                    Enabled="True" FilterMode="ValidChars" ValidChars=".,@" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                                    TargetControlID="txtAdvEmail">
                                </ACKT:FilteredTextBoxExtender>--%></td>
                                    </tr>
                                    <tr valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lbldOutstanding" runat="server" Text="Outstanding"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtdOutstanding" runat="server" CssClass="Text" TabIndex="23" Width="150px"></asp:TextBox>
                                            <Ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtdOutstanding" ValidChars=".">
                                            </Ajax:FilteredTextBoxExtender>
                                        </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lbldClaimAmount" runat="server" Text="Claim Amount"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtdClaimAmount" runat="server" CssClass="Text" TabIndex="24" Text="00.00" Width="150px"></asp:TextBox>
                                            <Ajax:FilteredTextBoxExtender ID="txtdClaimAmount_FilteredTextBoxExtender" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtdClaimAmount" ValidChars=".">
                                            </Ajax:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCaseTitle" runat="server" Text="Case Title"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtCaseTitle" runat="server" CssClass="Text" TabIndex="16" Width="150px"></asp:TextBox>
                                            <Ajax:FilteredTextBoxExtender ID="ftbe_txtCaseTitle" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txtCaseTitle" ValidChars=" ">
                                            </Ajax:FilteredTextBoxExtender>
                                        </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblPlceOfFiling" runat="server" Text="Place Of Filing"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtPlceOfFiling" runat="server" CssClass="Text" TabIndex="21" Text="" Width="150px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr class="td_Subtitle" valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lblCasedesc" runat="server" Text="Case Description/Synopsis"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:TextBox ID="txtCaseDesc" runat="server" AutoPostBack="true" cols="20" CssClass="Text" placeholder="Case Story Description" Rows="2" TabIndex="19" TextMode="MultiLine"></asp:TextBox>
                                            <span style="color: Red">*</span> </td>
                                        <td class="td_Subtitle">Case Owner <span style="color: Red; font-family: Verdana; font-size: 9pt">*</span> </td>
                                        <td class="td_Subtitle">: </td>
                                        <td class="td_Subtitle">
                                            <asp:TextBox ID="txtEntityID" runat="server" AutoComplete="on" AutoPostBack="false" CssClass="Text Amount_only" Enabled="true" type="text"></asp:TextBox>
                                            <asp:LinkButton ID="lnkSelect" runat="server" OnClientClick="ResourcePopup(this); return false;" Text="Select" />
                                            <asp:HiddenField ID="hdn_Code" runat="server" />
                                            <asp:HiddenField ID="hdn_Type" runat="server" />
                                        </td>
                                    </tr>
                                    <asp:Panel ID="pnlDefenceDtl" runat="server" BorderStyle="None" CssClass="Pannel" GroupingText="" Visible="false">
                                        <tr class="td_Subtitle" valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblNtceRcptDt" runat="server" Text="Notice Reciept Date"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td class="td_Subtitle" valign="top">
                                                <asp:TextBox ID="txtNtceRcptDt" runat="server" CssClass="Cal_Text" TabIndex="37" Text="DD/MM/YYYY" ></asp:TextBox>
                                                <asp:Image ID="iNtceRcptDt" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/cal.gif" />
                                                <Ajax:CalendarExtender ID="csNtceRcptDt" runat="server" Format="dd/MM/yyyy" PopupButtonID="iNtceRcptDt" TargetControlID="txtNtceRcptDt">
                                                </Ajax:CalendarExtender>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblCaseSbType" runat="server" Text="Case SubType"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtCaseSubType" runat="server" CssClass="Text custmMultiSelect1" placeholder=" Please select" ReadOnly="true" Style="border: 1px solid #333; height: 18px; overflow: auto; border-style: solid;" TabIndex="30" Text="" Width="155px"></asp:TextBox>
                                                <Ajax:PopupControlExtender ID="PopupControlExtender_txtCaseSubType" runat="server" Enabled="true" OffsetY="20" PopupControlID="PanelSubType" TargetControlID="txtCaseSubType">
                                                </Ajax:PopupControlExtender>
                                                <asp:Panel ID="PanelSubType" runat="server" BorderStyle="Solid" BorderWidth="1px" CssClass="multiselect" Direction="LeftToRight" Height="80px" ScrollBars="Auto" Style="display: none; margin-top: 10px; background-color: white;" Width="155px">
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelectAll_CheckedChanged" TabIndex="22" Text="Select All" />
                                                    <br />
                                                    <asp:CheckBoxList ID="ckbCaseSubType" runat="server" AutoPostBack="true" CssClass="custom-checkbox checkbox" OnSelectedIndexChanged="ChkLstSelectCaseSubType">
                                                    </asp:CheckBoxList>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                        <tr class="td_Subtitle" valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lbtCaseParties" runat="server" Text="Case Parties"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtCaseParties" runat="server" CssClass="Text custmMultiSelect1" placeholder=" Please select" ReadOnly="true" Style="border: 1px solid #000000; height: 18px; overflow: auto; border-style: solid;" TabIndex="33" Text="" Width="155px"></asp:TextBox>
                                                <Ajax:PopupControlExtender ID="PopupControlExtender_txtCaseParties" runat="server" Enabled="true" OffsetY="20" PopupControlID="PanelCaseParties" TargetControlID="txtCaseParties">
                                                </Ajax:PopupControlExtender>
                                                <asp:Panel ID="PanelCaseParties" runat="server" BorderStyle="Solid" BorderWidth="1px" CssClass="multiselect" Direction="LeftToRight" Height="80px" ScrollBars="Auto" Style="display: none; margin-top: 10px; background-color: white;" Width="155px">
                                                    <asp:CheckBox ID="chkbCasePartiesAll" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelectAllParties_CheckedChanged" TabIndex="22" Text="Select All" />
                                                    <br />
                                                    <asp:CheckBoxList ID="chkCaseParies" runat="server" AutoPostBack="true" CssClass="custom-checkbox checkbox" OnSelectedIndexChanged="ChkLstSelectCaseParties">
                                                    </asp:CheckBoxList>
                                                </asp:Panel>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblCaseClassification" runat="server" Text="Classification"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCaseClassification" runat="server" AppendDataBoundItems="true" CssClass="DropWondStyle" TabIndex="17" Width="155px">
                                                    <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblBenftType" runat="server" Text="Benefit Type"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:DropDownList ID="ddlBenftType" runat="server" AppendDataBoundItems="true" CssClass="DropWondStyle" TabIndex="17" Width="155px">
                                                    <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblBenftRemarks" runat="server" Text="Benefit  Remarks"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtBenftRemarks" runat="server" cols="20" CssClass="Text" placeholder="Benefit Remarks" Rows="2" TabIndex="31" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblImpctAnlys" runat="server" Text="Impact Analysis"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtImpctAnlys" runat="server" cols="20" CssClass="Text" placeholder="Impact Analysis" Rows="2" TabIndex="18" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblImpctVal" runat="server" Text="Impact Value"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtImpctVal" runat="server" CssClass="Text" TabIndex="32" Text="00.00" Width="150px"></asp:TextBox>
                                                <Ajax:FilteredTextBoxExtender ID="ftbe_txtImpctVal" runat="server" Enabled="True" FilterType="Custom,Numbers" TargetControlID="txtImpctVal" ValidChars=".">
                                                </Ajax:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                        <tr valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblRisk" runat="server" Text="Risk"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:DropDownList ID="ddlRisk" runat="server" AppendDataBoundItems="true" CssClass="DropWondStyle" TabIndex="22" Width="155px">
                                                    <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblWinningProb" runat="server" Text="Winning Probability"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtWinningProb" runat="server" AutoPostBack="true" CssClass="Text" MaxLength="3" OnTextChanged="txtWinningProb_TextChanged" TabIndex="36" Width="150px"></asp:TextBox>
                                                <Ajax:FilteredTextBoxExtender ID="ftbe_txtWinningProb" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtWinningProb" ValidChars=".">
                                                </Ajax:FilteredTextBoxExtender>
                                                <span style="color: black">%</span> </td>
                                        </tr>
                                        <tr valign="top">
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblPrvsnAmount" runat="server" Text="Provisioning Amount"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtPrvsnAmount" runat="server" CssClass="Text" TabIndex="20" Text="00.00" Width="150px"></asp:TextBox>
                                                <Ajax:FilteredTextBoxExtender ID="ftbe_PrvsnAmount" runat="server" Enabled="True" FilterType="Custom,Numbers" TargetControlID="txtPrvsnAmount" ValidChars=".">
                                                </Ajax:FilteredTextBoxExtender>
                                            </td>
                                            <td class="td_Subtitle">
                                                <asp:Label ID="lblPrvsnReasn" runat="server" Text="Provisioning Reasoning"></asp:Label>
                                            </td>
                                            <td>: </td>
                                            <td>
                                                <asp:TextBox ID="txtPrvsnReasn" runat="server" cols="20" CssClass="Text" placeholder="Provisioning Reasoning" Rows="2" TabIndex="34" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </asp:Panel>
                                    <tr>
                                        <td>
                                            <asp:Panel ID="PanelCriminal" runat="server" BorderStyle="None" CssClass="Pannel" GroupingText="" Visible="false">
                                                <tr id="CR" valign="top">
                                                    <td class="td_Subtitle">
                                                        <asp:Label ID="lblFIRNo" runat="server" Text="Police Complaint/FIR No."></asp:Label>
                                                    </td>
                                                    <td>: </td>
                                                    <td>
                                                        <asp:TextBox ID="txt_FIRNo" runat="server" CssClass="Text" TabIndex="29" Width="150px"></asp:TextBox>
                                                        <Ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txt_FIRNo" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txt_FIRNo" ValidChars="/">
                                                        </Ajax:FilteredTextBoxExtender>
                                                    </td>
                                                    <td class="td_Subtitle">
                                                        <asp:Label ID="lblPSName" runat="server" Text="Police Station Name"></asp:Label>
                                                    </td>
                                                    <td>: </td>
                                                    <td>
                                                        <asp:TextBox ID="txt_PSName" runat="server" CssClass="Text" TabIndex="29" Width="150px"></asp:TextBox>
                                                        <Ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txt_PSName" runat="server" Enabled="True" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txt_PSName" ValidChars="/">
                                                        </Ajax:FilteredTextBoxExtender>
                                                    </td>
                                                </tr>
                                                <tr id="CR1" valign="top">
                                                    <td class="td_Subtitle">
                                                        <asp:Label ID="lblDtOfCmplnt" runat="server" Text="Date Of Complaint/FIR"></asp:Label>
                                                    </td>
                                                    <td>: </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDtOfCmplnt" runat="server" CssClass="Cal_Text" TabIndex="25" Text="DD/MM/YYYY"></asp:TextBox>
                                                        <asp:Image ID="iDtOfCmplnt" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/cal.gif" />
                                                        <Ajax:CalendarExtender ID="CalendarExtender1_DtOfCmplnt" runat="server" Format="dd/MM/yyyy" PopupButtonID="iDtOfCmplnt" TargetControlID="txtDtOfCmplnt">
                                                        </Ajax:CalendarExtender>
                                                    </td>
                                                    <td class="td_Subtitle">
                                                        <asp:Label ID="lblAgainst" runat="server" Text="Against"></asp:Label>
                                                    </td>
                                                    <td>: </td>
                                                    <td>
                                                        <asp:TextBox ID="txtAgainst" runat="server" CssClass="Text custmMultiSelect1" placeholder=" Please select" ReadOnly="true" Style="border: 1px solid #000000; height: 18px; overflow: auto; border-style: solid;" TabIndex="33" Text="" Width="155px"></asp:TextBox>
                                                        <Ajax:PopupControlExtender ID="PopupControlExtender1" runat="server" Enabled="true" OffsetY="20" PopupControlID="PanelAgainst" TargetControlID="txtAgainst">
                                                        </Ajax:PopupControlExtender>
                                                        <asp:Panel ID="PanelAgainst" runat="server" BorderStyle="Solid" BorderWidth="1px" CssClass="multiselect" Direction="LeftToRight" Height="80px" ScrollBars="Auto" Style="display: none; margin-top: 10px; background-color: white;" Width="155px">
                                                            <asp:CheckBox ID="ChkbxAgainst" runat="server" AutoPostBack="True" OnCheckedChanged="chkSelectAllAgainst_CheckedChanged" TabIndex="22" Text="Select All" />
                                                            <br />
                                                            <asp:CheckBoxList ID="ChkLstAgainst" runat="server" AutoPostBack="true" CssClass="custom-checkbox checkbox" OnSelectedIndexChanged="ChkLstSelectCaseAgainst">
                                                            </asp:CheckBoxList>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr id="CR2" valign="top">
                                                    <td class="td_Subtitle">
                                                        <asp:Label ID="lblProvisionOfAct" runat="server" Text="Provision Of Act Applicable"></asp:Label>
                                                    </td>
                                                    <td>: </td>
                                                    <td>
                                                        <asp:TextBox ID="txtProvisionOfAct" runat="server" CssClass="Text" Enabled="true" TabIndex="39" TextMode="MultiLine"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </asp:Panel>
                                        </td>
                                    </tr>

                                    <%-- Criminal Case Fields--%><%--Non Criminal Case Fields--%>
                                    <tr valign="top">
                                        <td class="td_Subtitle">
                                            <asp:Label ID="lbldAllegation" runat="server" Text="Allegation"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td><%--<div style="height: 100px; overflow-x: hidden; overflow: auto; width: 150px; border-style: solid;
                                            border-color: #7f9db9; border-width: 1px">
                                            <asp:CheckBoxList ID="cbldAllegation" TabIndex="23" runat="server" AppendDataBoundItems="true"
                                                Font-Names="Verdana" Font-Size="9pt" Width="150px">
                                            </asp:CheckBoxList>
                                        </div>--%>
                                            <asp:DropDownList ID="ddlAllegation" runat="server" AppendDataBoundItems="true" AutoPostBack="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlAllegation_SelectedIndexChanged" Width="155px">
                                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <span style="color: Red">*</span> </td>
                                        <td class="td_Subtitle">
                                            <asp:Label ID="Label13" runat="server" Text=" Sub Allegation"></asp:Label>
                                        </td>
                                        <td>: </td>
                                        <td>
                                            <asp:DropDownList ID="ddlSubAllegation" runat="server" AppendDataBoundItems="true" CssClass="DropWondStyle" Width="155px">
                                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <%--<span id="mandateSubAllegation" runat="server" visible="false" style="color: Red">*</span>--%></td>
                                    </tr>
                                </tr>

                            </table>
                            <table>
                                <tr>
                                    <td class="td_Subtitle">
                                        <asp:Button ID="btnAdd" runat="server" Text="Add Allegation" CssClass="button" Width="100px"
                                            OnClick="btnAdd_Click" />
                                    </td>
                                    <td class="td_Subtitle"></td>
                                    <td class="td_Subtitle"></td>
                                </tr>
                                <tr valign="top">
                                    <td class="td_Subtitle" colspan="3"></td>
                                </tr>
                                <tr>
                                    <td class="td_Subtitle" colspan="7">
                                        <asp:Label ID="lblAllegationExists" runat="server" Visible="false" ForeColor="Blue"></asp:Label>
                                    </td>
                                </tr>
                            </table>

                            <table width="100%">

                                <tr>
                                    <td>
                                        <%--<asp:UpdatePanel ID="UpnlAdd" runat="server">
                                            <ContentTemplate>--%>
                                        <asp:GridView ID="gvAdd" runat="server" Font-Bold="false" AutoGenerateColumns="false"
                                            Font-Size="9pt" Font-Names="Verdana" Width="90%">
                                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            &nbsp;
                                                                        </td>--%>
                                                                <td align="left" width="5%"></td>
                                                                <td align="left" width="10%">SrNo
                                                                </td>
                                                                <td align="left" width="30%">Allegation
                                                                </td>
                                                                <td align="left" width="30%">Sub Allegation
                                                                </td>
                                                                <td align="left" width="15%"></td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table width="90%">
                                                            <tr>
                                                                <%--<td align="left" width="5%">
                                                                            <asp:LinkButton ID="lnkAppend" runat="server" CommandName="Show" CssClass="LinkButon"
                                                                                ForeColor="Blue" OnClick="lnkAppend_Click" Text='<%#Eval("SelectType") %>'></asp:LinkButton>
                                                                        </td>--%>
                                                                <td align="left" width="5%"></td>
                                                                <td align="left" width="10%">
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblAllegation" runat="server" Text='<%#Eval("Allegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnAllegationSeq" Visible="false" runat="server" Value='<%#Eval("AllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="30%">
                                                                    <asp:Label ID="lblSubAllegation" runat="server" Text='<%#Eval("SubAllegation") %>'></asp:Label>
                                                                    <%--<asp:HiddenField ID="hdnSubAllegationSeq" Visible="false" runat="server" Value='<%#Eval("SubAllegationSeq") %>' />--%>
                                                                </td>
                                                                <td align="left" width="15%">
                                                                    <asp:LinkButton ID="lnkRemove" runat="server" OnClick="lnkRemove_Click">Remove</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>

                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:Panel ID="pnlUpload" runat="server" CssClass="Pannel" GroupingText="Uploaded Files" Visible="false">
                    <table width="100%">
                        <tr valign="top">
                            <td valign="top" align="left" class="td_Subtitle">Document Type
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:DropDownList ID="ddlDocType" Width="155px" runat="server"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle">
                                    <asp:ListItem Text="Please select" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:FileUpload ID="docUpload" runat="server" multiple="multiple" />
                                <asp:Button ID="button1" runat="server" Text="upload" OnClick="button1_Click" Width="82px" Style="display: none" />
                            </td>
                            <td>:  
                            </td>

                        </tr>
                    </table>
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:GridView ID="FileGridView" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" Font-Size="9pt"
                                    CssClass="GridStyle" runat="server" Width="76%" Visible="false" OnRowCommand="FileGridView_RowCommand">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="f_Pk_Document_ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("f_Pk_Document_ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sr.No">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doc Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("DocTypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FileName" HeaderText="File Name" />
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" OnClick="DeleteFile"
                                                    CommandArgument='<%# Eval("FileName") %>'>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="View">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtnaction" runat="server" CommandArgument='<%# Eval("f_Doc_Filepath") %>' Enabled='<%# Eval("f_Doc_Filepath").ToString() == "" ? false : true %>'
                                                    CssClass="LinkButton" CommandName="View" >View</asp:LinkButton>
                                                 <asp:HiddenField ID="DocFilePath" Value='<%#Eval("f_Doc_Filepath") %>' runat="server" />
                                                <%-- <asp:HiddenField ID="DocDMSID" Value='<%#Eval("f_Doc_DMS_Id") %>' runat="server" />--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>

                </asp:Panel>
            </td>
        </tr>
    </table>


</asp:Content>

