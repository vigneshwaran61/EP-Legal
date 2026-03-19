<%@ Page Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true" CodeBehind="TransferCourtName.aspx.cs" EnableEventValidation="false" Inherits="AkshPatal.Transfer.TransferCourtName" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .hide {
            display: none;
        }

        #gridcmn {
            width: 900px;
            overflow-x: scroll;
        }

        .td1 {
            border: 1px solid #ddd;
            text-align: left;
            font-size: 12px;
            padding: 15px;
            color: black;
        }

        .table1 {
            border-collapse: collapse;
            width: 500px;
            height: 300px;
            align: center;
        }



        .th1 {
            border: 1px solid #ddd;
            padding: 15px;
            font-family: Verdana;
            font-size: 12pt;
            font-weight: 700;
            color: #ddd;
            text-align: center;
            background-color: gray;
        }

        .ModalPopupBG {
            background-color: rgb(128, 128, 128);
            transition: opacity 0.15s linear;
            opacity: 0;
            -webkit-transition: opacity .15s linear;
            -o-transition: opacity .15s linear;
            opacity: 0.7;
        }

        .ddl {
            height: 25px;
            width: 120px;
            font-family: Verdana;
            font-size: 11px;
        }

        .wc {
            height: 25px;
            width: 120px;
            font-family: Verdana;
            font-size: 11px;
        }

        .nwc {
            height: 25px;
            width: 120px;
            font-family: Verdana;
            font-size: 11px;
        }

        .HeaderFreez {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }

        .auto-style1 {
            border: 1px solid #ddd;
            padding: 15px;
            font-family: Verdana;
            font-size: 12pt;
            font-weight: 700;
            color: #ddd;
            text-align: center;
            background-color: gray;
            height: 48px;
        }
    </style>
    <script type="text/javascript" src='<%=ResolveClientUrl("~/j/jquery.min.js")%>'></script>
    <script src='<%=ResolveClientUrl("~/j/jquery-ui.min.js") %>' type="text/javascript"></script>
    <link href='<%=ResolveClientUrl("~/j/jquery-ui.css")%>' rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $('#dvModelPopup').dialog({
                autoOpen: false,
                modal: true,
                width: 920,
                height: 500,
                center: true,
                top: 160,
                left: 380,
                resizable: false
            });
        });

    </script>
    <script type="text/javascript">
        $(document).ready(function () {
        });
       function UploadFile(docUpload) {
            if (docUpload.value != '') {
                document.getElementById("<%=btnUpload.ClientID %>").click();
            }
        }
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=grdEmp] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });

        $(function () {
            $('.search_textbox1').each(function (i) {
                $(this).quicksearch("[id*=gvDataContract] tr:not(:has(th))", {
                    'testQuery': function (query, txt, row) {
                        return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                    }
                });
            });
        });
       
        function StartProgressBar() {
            var myExtender = $find('ShowPopup');
            myExtender.show();
            return true;
        }

        function ClearMsg() {
            var txtCont = document.getElementById('<%= Page.Master.FindControl("form1").FindControl("lblErrormsg").ClientID %>');
            txtCont.innerText = "";

        }

        function DisabledDownloadBtn() {
            document.getElementById('ContentPlaceHolder2_btnDownload').disabled = true;
        }

        var functionname = "";
        function GetarbitratorDtl() {
            functionname = "GetarbitratorDtl";
            $('#frm').attr('src', '../UI/Lookup.aspx?Lkpid=32');
            $('#dvModelPopup').dialog('open');
            return false;
        }

        function GetarbitratorDtl_Pre() {
            functionname = "GetarbitratorDtl_Pre";
            $('#frm').attr('src', '../UI/Lookup.aspx?Lkpid=31');
            $('#dvModelPopup').dialog('open');
            return false;
        }

        function fnClosePopup() {
            if (functionname == "GetarbitratorDtl") {
                document.getElementById('ContentPlaceHolder2_txtarbitratorcode').value = document.getElementById('hdnDesc').value;
                document.getElementById('ContentPlaceHolder2_hdnArbitratorCode').value = document.getElementById('hdnCode').value;
                $('#ContentPlaceHolder2_txtarbitratorcode').trigger("change");
            }
            else if (functionname == "GetarbitratorDtl_Pre") {
                document.getElementById('ContentPlaceHolder2_txtPreArbi').value = document.getElementById('hdnDesc').value;
                document.getElementById('ContentPlaceHolder2_hdnPreAdvo').value = document.getElementById('hdnCode').value;
                $('#ContentPlaceHolder2_txtPreArbi').trigger("change");
            }
            $('#dvModelPopup').dialog('close');
        }

        function ResourcePopupFrom(obj) {
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            var myArgs = window.open("../Master/CommonSearch/Lkp_Employee1.aspx", "", "width=700,height=500,top=200,left=300");
        }

        function ResourcePopupTo(obj) {
            var myArgs = new Array();
            var winSettings = "center:yes;resizable:no;dialogHeight:500px;dialogWidth:700px;";
            var myArgs = window.open("../Master/CommonSearch/Lkp_Employee2.aspx", "", "width=700,height=500,top=200,left=300");

        }
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Panel ID="pnl_LotUpload" runat="server" Visible="true" Width="100%" align="left">
        <fieldset id="fld_LotUpload" runat="server" class="Fieldset_Upload" style="width: 80%;">
            <legend>
                <asp:Label ID="Label18" runat="server" CssClass="Labelh" Text="Upload Transfer CourtName"></asp:Label>
            </legend>
            <table align="left" width="100%">
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblNatureProceeding" runat="server" Text="Nature Procceding"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server" OnSelectedIndexChanged="ddlNatureProceeding_SelectedIndexChanged"
                            AppendDataBoundItems="true" TabIndex="3" AutoPostBack="true">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblCaseDescription" runat="server" Text="Case Description"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCaseDescription" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="4" OnSelectedIndexChanged="ddlCaseDescription_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblJurisdictionBranch" runat="server" Text="Jurisdiction Branch"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJurisdictionBranch" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="5" OnSelectedIndexChanged="ddlJurisdictionBranch_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblCourtType" runat="server" Text="Court Type"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCourtType" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="6" OnSelectedIndexChanged="ddlCourtType_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblCourtName" runat="server" Text="Court Name"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCourtName" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="7" >
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                </tr>

                <tr>
                    <td valign="top" class="td_Subtitle">
                        <asp:Button ID="btnSearchCase" runat="server" Text="Search Cases" CssClass="button" Width="100px" OnClick="btnSearchCase_Click" />
                    </td>
                </tr>
            </table>

          <div id="gridcmn" runat="server" visible="false">
                <asp:GridView ID="grdEmp" runat="server" AllowSorting="True" EmptyDataText="No records found"
                    ShowHeader="true"
                    AutoGenerateColumns="false"
                    AllowPaging="true"
                    PageSize="5"
                    DataKeyNames="CaseTransactionID" OnDataBound="grdEmp_DataBound"
                    OnPageIndexChanging="grdEmp_PageIndexChanging"
                    Width="100%" CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                    Font-Size="8pt">

                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />

                    <Columns>
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:CheckBox ID="Checkbox1" AutoPostBack="true" OnCheckedChanged="Checkbox1_CheckedChanged"
                                    CssClass="gridCB" runat="server" Text=""></asp:CheckBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Case Transaction ID" DataField="CaseTransactionID" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Company Name" DataField="CompanyName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Date Filing" DataField="DateFiling" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Preceeding Seq" Visible="false" DataField="PreceedingSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Proceeding Name" DataField="ProceedingName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Case Description Seq" Visible="false" DataField="CaseDescriptionSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CaseDescript Name" DataField="CaseDescriptName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Jurisdiction Code" Visible="false" DataField="JurisdictionCode" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Jurisdiction Name" DataField="JurisdictionName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtType Seq" Visible="false" DataField="CourtTypeSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtType Name" DataField="CourtTypeName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtName Seq" Visible="false" DataField="CourtName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Court Name" DataField="CourtName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Contract No" DataField="ContractNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtCase No" DataField="CourtCaseNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="SysCase No" DataField="SysCaseNo" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                    <%--<EditRowStyle />--%>
                    <FooterStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" />
                    <PagerStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" HorizontalAlign="Center" />
                    <RowStyle CssClass="rowHover"></RowStyle>
                    <SelectedRowStyle Font-Bold="True" />
                    <SortedAscendingCellStyle />
                    <SortedAscendingHeaderStyle ForeColor="#fff" />
                    <SortedDescendingCellStyle />
                    <SortedDescendingHeaderStyle />
                    <EmptyDataRowStyle Width="550px" Font-Bold="true"
                        HorizontalAlign="Center" />
                </asp:GridView>
            </div>

            <div id="expToEx" visible="false" runat="server">
                <asp:Button ID="btnExp" runat="server" Text="Export to Excel" OnClick="btnExp_Click" />
            </div>


          <table align="left" width="75%" style='margin-top: 40px;' visible="false" runat="server" id="otherpart">
                <tr id="trAdv2" valign="top" class="td_Subtitle" visible="false" runat="server">
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Transfer to Court Name"></asp:Label>
                        &nbsp;<asp:Label ID="Label2" runat="server" CssClass="LABLE" ForeColor="Red" Text="*"></asp:Label>
                    </td>
                    <td>:
                    </td>
                    <td>
                          <asp:DropDownList ID="ddlTrnsfrCourtNm" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="7" >
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr id="transferdate" runat="server" valign="top" class="td_Subtitle" visible="false">
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="Transfer Date"></asp:Label>
                        &nbsp;<asp:Label ID="Label6" runat="server" CssClass="LABLE" ForeColor="Red" Text="*"></asp:Label>
                    </td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="txtTrnsfrdate" TabIndex="23" CssClass="Cal_Text" Text="DD/MM/YYYY" runat="server"></asp:TextBox>
                        <asp:Image ID="Image3" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                        <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtTrnsfrdate" PopupButtonID="Image3" Format="dd/MM/yyyy">
                        </ACKT:CalendarExtender>
                        <span style="color: Red">*</span>
                    </td>
                </tr>

                <tr id="mode" runat="server" visible="false">
                    <td valign="top" class="td_Subtitle">
                        <asp:RadioButtonList ID="rdbDateSelection" runat="server" Font-Bold="False" Font-Italic="False"
                            AutoPostBack="true" OnSelectedIndexChanged="rdbDateSelection_SelectedIndexChanged"
                            RepeatDirection="Horizontal">
                            <asp:ListItem Value="1">Bulk Upload</asp:ListItem>
                            <asp:ListItem Value="2">Manual selection</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
            </table>

            <div id="trCaseStage" runat="server" visible="false">
                <div>
                    <asp:FileUpload ID="uploadContractTR" runat="server" />
                    <asp:Button ID="btnUpload" runat="server" Text="upload" OnClick="btnUpload_Click" Width="82px"  />
                    <asp:RegularExpressionValidator ForeColor="Red" Font-Size="Small"
                        ID="FileUpLoadValidator" runat="server"
                        ErrorMessage="Upload Excel file only."
                        ValidationExpression="^(([a-zA-Z]:)|(\\{2}\w+)\$?)(\\(\w[\w].*))(.xls|.XLS|.xlsx|.XLSX)$"
                        ControlToValidate="uploadContractTR">  
                    </asp:RegularExpressionValidator>
                    <asp:Button ID="btn_download_sample" runat="server" CssClass="LinkButton" Text="Download sample file" OnClick="btn_download_sample_Click"></asp:Button>
                    &nbsp;&nbsp;&nbsp;
                </div>
            </div>
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="FileGridView" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false"
                            CssClass="GridStyle" runat="server" Visible="false" OnRowCommand="FileGridView_RowCommand"
                            ShowHeader="true"
                            CellPadding="4"
                            Width="100%" Font-Names="Verdana"
                            Font-Size="8pt">
                            <HeaderStyle
                                ForeColor="White"
                                Font-Bold="True"
                                BackColor="#787878"
                                Height="30px"
                                CssClass="HeaderFreez"></HeaderStyle>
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
                                            CssClass="LinkButton" CommandName="View">View</asp:LinkButton>
                                        <asp:HiddenField ID="DocFilePath" Value='<%#Eval("f_Doc_Filepath") %>' runat="server" />
                                        <asp:HiddenField ID="DocDMSID" Value='<%#Eval("f_Doc_DMS_Id") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>

            <asp:Label Visible="false" runat="server" ID="hdn_filename"></asp:Label>

            <div id="Div2" runat="server" visible="false">
                <asp:GridView ID="HdnGrid" runat="server" AllowSorting="True" EmptyDataText="No Records Selected"
                    ShowHeader="true"
                    DataKeyNames="CaseTransactionID"
                    AutoGenerateColumns="False"
                    CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                    Font-Size="8pt"
                    Width="100%" OnPageIndexChanging="HdnGrid_PageIndexChanging">
                    <RowStyle Wrap="true" />

                    <HeaderStyle
                        ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878"
                        Height="30px"
                        CssClass="HeaderFreez"></HeaderStyle>
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField HeaderText="CaseTransactionID" DataField="CaseTransactionID" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CompanyName" DataField="CompanyName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="DateFiling" DataField="DateFiling" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="PreceedingSeq" Visible="false" DataField="PreceedingSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="ProceedingName" DataField="ProceedingName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CaseDescriptionSeq" Visible="false" DataField="CaseDescriptionSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CaseDescriptName" DataField="CaseDescriptName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="JurisdictionCode" Visible="false" DataField="JurisdictionCode" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="JurisdictionName" DataField="JurisdictionName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtTypeSeq" Visible="false" DataField="CourtTypeSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtTypeName" DataField="CourtTypeName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtNameSeq" Visible="false" DataField="CourtName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtName" DataField="CourtName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="ContractNo" DataField="ContractNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtCaseNo" DataField="CourtCaseNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="SysCaseNo" DataField="SysCaseNo" ItemStyle-HorizontalAlign="Center" />
                    </Columns>

                    <EditRowStyle />
                    <FooterStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" />
                    <PagerStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" HorizontalAlign="Center" />
                    <RowStyle CssClass="rowHover"></RowStyle>
                    <SelectedRowStyle Font-Bold="True" />
                    <SortedAscendingCellStyle />
                    <SortedAscendingHeaderStyle ForeColor="#fff" />
                    <SortedDescendingCellStyle />
                    <SortedDescendingHeaderStyle />
                    <EmptyDataTemplate>
                        <asp:Label ID="lblEmptyTxt" runat="server" Text="No Row Selected"></asp:Label>
                    </EmptyDataTemplate>
                    <EmptyDataRowStyle Width="550px" Font-Bold="true"
                        HorizontalAlign="Center" />
                </asp:GridView>
            </div>

            <div>
                <asp:GridView ID="expReport"
                    ShowHeader="true"
                    AllowPaging="True"
                    PageSize="10"
                    AutoGenerateColumns="False"
                    CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                    Font-Size="8pt"
                    Width="100%" runat="server" Visible="false" OnPageIndexChanging="expReport_PageIndexChanging">
                    <HeaderStyle
                        ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878"
                        Height="30px"
                        CssClass="HeaderFreez"></HeaderStyle>

                    <RowStyle Wrap="true" />
                    <Columns>
                        <asp:BoundField HeaderText="ContractNo" DataField="ContractNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="SysCaseNo" DataField="SysCaseNo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="ProceedingName" DataField="ProceedingName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="AdvocateFrom" DataField="AdvocateFrom" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="AdvocateTo" DataField="AdvocateTo" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Remark" DataField="Remark" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                    <FooterStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" />
                    <PagerStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" HorizontalAlign="Center" />
                    <RowStyle CssClass="rowHover"></RowStyle>
                    <SelectedRowStyle Font-Bold="True" />
                </asp:GridView>
            </div>
            <asp:Button ID="btnShowPopup" runat="server" Style="display: none" />
            <ACKT:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowPopup" PopupControlID="pnlpopup"
                BackgroundCssClass="modalBackground">
            </ACKT:ModalPopupExtender>
            <asp:Panel ID="pnlpopup" runat="server" BackColor="White" Height="200px" Width="600px" Style="display: none">
                <table width="100%" style="border: Solid 2px #D46900; width: 100%; height: 100%" cellpadding="0" cellspacing="0">
                    <tr style="background-image: url(Images/header.gif)">
                        <td style="height: 10%; color: White; font-weight: bold; padding: 3px; font-size: larger; font-family: Calibri" align="Left">Confirm Box</td>
                        <td style="color: White; font-weight: bold; padding: 3px; font-size: larger; padding-right: 7px;" align="right">
                            <asp:Button runat="server" OnClick="btnNo_Click1" Style="background-image: url('../Images/close.png'); background-repeat: no-repeat; width: 20px;" />
                        </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left" style="padding: 5px; font-family: Calibri">
                                <asp:Label ID="lblUser" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td align="right" style="padding-right: 15px">
                                <asp:Button ID="btnYes" runat="server" Text="Yes" OnClick="btnYes_Click1" Style="height: 25px; width: 60px; background-color: white; color: black;" />
                                <asp:Button ID="btnNo" runat="server" Text="No" OnClick="btnNo_Click1" Style="height: 25px; width: 60px; background-color: white; color: black;" />
                            </td>
                        </tr>
                </table>
            </asp:Panel>
        </fieldset>
    </asp:Panel>
<asp:Panel ID="Panel1" runat="server" Visible="true" Width="100%" align="left">
        <fieldset id="Fieldset1" runat="server" class="Fieldset_Upload" style="width: 80%;">
            <legend>
                <asp:Label runat="server" CssClass="Labelh" Text="Transfer Court Name Details"></asp:Label>
            </legend>
            <table align="left" width="100%">
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label runat="server" Text="From CourtName"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="fromCrnNmtxt" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField ID="fromCrtNmtxtCode" runat="server"></asp:HiddenField>
                    </td>
                </tr>

                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label runat="server" Text="To CourtName"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="toCrtNmtxt" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField ID="toCrtNmtxtCode" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="natureproctxt" runat="server"></asp:HiddenField>
                    </td>
                </tr>

                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label runat="server" Text="Transfer Date"></asp:Label>&nbsp;<span style="color: Red">*</span>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="transDate" runat="server" ReadOnly="true"></asp:TextBox>
                    </td>
                </tr>
            </table>

            <br />
            <br />
            <div id="Div1" runat="server" style="width: 1000px; overflow-x: auto;">
                <asp:GridView ID="gvDataContract"
                    ShowHeader="true"
                    AllowPaging="True"
                    PageSize="5"
                    AutoGenerateColumns="False"
                    CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                    Font-Size="8pt"  
                    DataKeyNames="f_Con_Trans_dtl_seq_id"
                    Width="100%" runat="server" OnDataBound="dtl_OnDataBound" OnPageIndexChanging="gvDataContract_PageIndexChanging">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>

                    <RowStyle Wrap="true" />
                    <Columns>
                        <asp:BoundField HeaderText="Transfer Contract ID" DataField="f_Con_Trans_dtl_seq_id" ItemStyle-HorizontalAlign="Center" />
                       <%-- <asp:BoundField HeaderText="From CourtName" DataField="f_transformfrom" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="To CourtName" DataField="f_transformto" ItemStyle-HorizontalAlign="Center" />--%>
                        <asp:BoundField HeaderText="Header ID" DataField="f_Con_Trans_dtl_hdr_seq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Contract No" DataField="f_contractno" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="SysCase No" DataField="f_syscaseno" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Court CaseNo" DataField="f_courtcaseno" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="ProceedingName" DataField="f_proceedingname" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="DateFiling" DataField="f_datefiling" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="CourtTypeName" DataField="f_CourtTypeName" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Jurisdiction Name" DataField="f_JuridictionSeq" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="State" DataField="f_Con_Trans_state" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderText="Status" DataField="f_Con_Trans_status" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                    <FooterStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" />
                    <PagerStyle ForeColor="White"
                        Font-Bold="True"
                        BackColor="#787878" HorizontalAlign="Center" />
                    <RowStyle CssClass="rowHover"></RowStyle>
                    <SelectedRowStyle Font-Bold="True" />
                </asp:GridView>
            </div>

            <asp:GridView ID="appr_grid"
                ShowHeader="true"
                AutoGenerateColumns="False"
                CellPadding="4" CssClass="GridStyle" Font-Names="Verdana"
                Font-Size="8pt"
                Width="100%" runat="server">
                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878" Height="30px" CssClass="HeaderFreez"></HeaderStyle>

                <RowStyle Wrap="true" />
                <Columns>
                    <asp:BoundField HeaderText="Approval Name" DataField="f_ApprovalName" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText="Status" DataField="f_Approval_Status" ItemStyle-HorizontalAlign="Center" />
                </Columns>
                <FooterStyle ForeColor="White"
                    Font-Bold="True"
                    BackColor="#787878" />
                <PagerStyle ForeColor="White"
                    Font-Bold="True"
                    BackColor="#787878" HorizontalAlign="Center" />
                <RowStyle CssClass="rowHover"></RowStyle>
                <SelectedRowStyle Font-Bold="True" />
            </asp:GridView>



            <div id="Head" visible="false" runat="server">
                <table align="left" width="100%">
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>&nbsp;<span style="color: Red">*</span>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlStatus" CssClass="DropWondStyleMast" runat="server"
                                AppendDataBoundItems="true" TabIndex="3" AutoPostBack="true">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Approve"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Reject"></asp:ListItem>
                            </asp:DropDownList>

                        </td>
                    </tr>
                    <tr>
                        <td valign="top" class="td_Subtitle">
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                            &nbsp;<span style="color: Red">*</span>
                        </td>
                        <td>:
                        </td>
                        <td class="td_Subtitle">
                            <asp:TextBox ID="txtRemark" runat="server" AutoComplete="on" AutoPostBack="false" Enabled="true" type="text" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" class="td_Subtitle">
                            <asp:Button ID="Actionbtn" runat="server" Text="Save Status" CssClass="button" Width="100px" OnClick="Actionbtn_Click" />
                        </td>
                    </tr>
                </table>
            </div>
        </fieldset>
    </asp:Panel>
</asp:Content>
