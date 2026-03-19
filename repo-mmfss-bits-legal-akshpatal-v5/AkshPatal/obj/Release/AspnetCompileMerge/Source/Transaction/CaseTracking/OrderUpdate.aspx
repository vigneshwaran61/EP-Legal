<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="OrderUpdate.aspx.cs" Inherits="AkshPatal.Transaction.CaseTracking.OrderUpdate" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <link href="../../CSS/Styles.css" rel="stylesheet" />
    <script type="text/javascript">
        function preventBackspace(e) {
            var evt = e || window.event;
            if (evt) {
                var keyCode = evt.charCode || evt.keyCode;
                if (keyCode === 8) {
                    if (evt.preventDefault) {
                        evt.preventDefault();
                    } else {
                        evt.returnValue = false;
                    }
                }
            }
        }
    </script>
    <script type="text/javascript">
        function UploadFile(fileUpload) {
            if (fileUpload.value != '') {
                document.getElementById("<%=button1.ClientID %>").click();
            }
        }
    </script>
    <script type="text/javascript">

        function start() {
            var t = document.getElementById("<%=gvouCaseData.ClientID%>");
            if (t != null) {
                var t2 = t.cloneNode(true)

                for (i = t2.rows.length - 1; i > 0; i--)
                    t2.deleteRow(i)
                t.deleteRow(0)
                a.appendChild(t2)
            }
        }
        window.onload = start

    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%">
        <tr>
            <td>
                <asp:Panel ID="pHeader" runat="server" CssClass="Pannel" GroupingText="Case Details">
                    <table width="80%">
                        <tr runat="server" id="tr_JruBranch">
                            <td width="5px"></td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Jurisdiction Branch
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlouJuriBranch" TabIndex="1" runat="server" Width="130px"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle">
                                    <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%"></td>
                            <td valign="top" align="left" width="5px"></td>
                            <td valign="top"></td>
                        </tr>
                        <tr valign="top">
                            <td>
                                <%--       <asp:CheckBox ID="chkSearch" runat="server"  AutoPostBack="true"
                                    oncheckedchanged="chkSearch_CheckedChanged" />--%>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Search By
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlSearchBY" TabIndex="1" runat="server" Width="130px" AutoPostBack="true"
                                    AppendDataBoundItems="true" CssClass="DropWondStyle" OnSelectedIndexChanged="ddlSearchBY_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Contract Number"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Court Case Number"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="System Case Number"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle" width="20%">Search Text
                            </td>
                            <td valign="top" align="left" width="5px">:
                            </td>
                            <td valign="top">
                                <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlSearchBY" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSearch" Enabled="false" runat="server" CssClass="Text" AutoComplete="Off"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%--  <asp:CheckBox ID="chkDate" runat="server" AutoPostBack="true"
                                    oncheckedchanged="chkDate_CheckedChanged" />--%>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">From Date
                            </td>
                            <td valign="top" align="left">:
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:TextBox ID="txtouFromDate" runat="server" Text="DD/MM/YYYY" TabIndex="5" Width="100px"
                                    CssClass="Cal_Text"></asp:TextBox>
                                <asp:Image ID="Image1" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                <ACKT:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtouFromDate"
                                    PopupButtonID="Image1" Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="td_Subtitle">To Date
                            </td>
                            <td valign="top" align="left">:
                            </td>
                            <td valign="top" class="td_Subtitle">
                                <asp:TextBox ID="txtouToDate" runat="server" Width="100px" Text="DD/MM/YYYY" TabIndex="6"
                                    CssClass="Cal_Text"></asp:TextBox>
                                <asp:Image ID="Image2" Width="15px" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" />
                                <ACKT:CalendarExtender ID="CalendarExtender5" runat="server" PopupButtonID="Image2"
                                    TargetControlID="txtouToDate" Format="dd/MM/yyyy">
                                </ACKT:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8" align="right">
                                <asp:Button ID="btnousearch" runat="server" Text="Search" CssClass="button" OnClick="btnouSearch_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <%--<asp:Panel runat="server" CssClass="Pannel" Visible="false" ID="pGrid" GroupingText="Contract Information">
                    <table width="100%">
                        <tr>
                            <td>
                                <div id="a" style="width: 100%">
                                </div>
                                <div style="width: 100%; height: 100px; overflow: auto;">
                                    <asp:GridView Style="overflow: scroll" ID="gvouCaseData" EmptyDataRowStyle-CssClass="EmptyGridStyle"
                                        Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" CssClass="GridStyle"
                                        runat="server" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="CaseNo">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="gvbtnSelect" OnClick="gvbtnSelect_click" CssClass="txthypperBlue">
                                                        <asp:Label ID="lblSysCaseNo" runat="server" Text='<%# Bind("SysCaseNo") %>'></asp:Label>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="SysCaseNo" HeaderText="CaseNo" ReadOnly="true" Visible="false" />
                                            <asp:BoundField DataField="CustName" HeaderText="CustomerName" ReadOnly="true" />
                                            <asp:BoundField DataField="ContractNo" HeaderText="ContractNo" ReadOnly="true" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>--%>
            </td>
        </tr>
    </table>
    <%--<asp:Panel ID="divsesarch" runat="server" CssClass="Pannel" GroupingText="Case Details">
        <table>
            <tr valign="top" align="left" class="td_Subtitle">
                <td width="75%">
                    <table style="width: 100%">
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Jurisdiction Branch
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlouJuriBranch" TabIndex="1" CssClass="DropWondStyle" runat="server">
                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" class="style2">
                                Court Case No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td class="style1">
                                <asp:TextBox ID="txtouCourtCaseNo" TabIndex="2" CssClass="Text" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" class="td_Subtitle">
                                Contract No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtouContractNo" TabIndex="3" CssClass="Text" runat="server"></asp:TextBox>
                            </td>
                            <td valign="top" align="left" class="style2">
                                System Case No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top" class="style1">
                                <asp:TextBox ID="txtouSystemCaseNo" TabIndex="4" CssClass="Text" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr valign="top" align="left" class="td_Subtitle">
                            <td valign="top" align="left" class="td_Subtitle">
                                From Date
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtouFromDate" TabIndex="5" CssClass="Cal_Text" onKeyDown="preventBackspace();"
                                    Text="DD/MM/YYYY" runat="server"></asp:TextBox>
                                <asp:Image ID="IStartDate" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/cal.gif" /><span
                                    style="color: Red">*</span>
                                <ACKT:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtouFromDate"
                                    Format="dd/MM/yyyy" PopupButtonID="IStartDate">
                                </ACKT:CalendarExtender>
                            </td>
                            <td valign="top" align="left" class="style2">
                                To Date
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top" class="style1">
                                <asp:TextBox ID="txtouToDate" CssClass="Cal_Text" TabIndex="6" onKeyDown="preventBackspace();"
                                    Text="DD/MM/YYYY" runat="server"></asp:TextBox>
                                <asp:Image ID="IEndDate" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/cal.gif" /><span
                                    style="color: Red">*</span>
                                <ACKT:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtouToDate"
                                    Format="dd/MM/yyyy" PopupButtonID="IEndDate">
                                </ACKT:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5" align="right">
                            </td>
                            <td align="right">
                                <asp:Button ID="btnouSearch" CssClass="button" runat="server" Text="Search" OnClick="btnouSearch_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                         <div id="a" style="width: 100%">
                                </div>
                    <div style="width: 100%; height: 100px; overflow: auto;">
                        
                    </div>
                </td>
            </tr>
        </table>
    </asp:Panel>--%>
    <asp:Panel ID="SearchData" runat="server" GroupingText="Contract details">
        <div id="a" style="width: 100%">
        </div>
        <div style="width: 100%; height: 100px; overflow: auto;">
            <asp:GridView ID="gvouCaseData" Style="overflow: scroll" EmptyDataRowStyle-CssClass="EmptyGridStyle"
                EmptyDataText="No Data Found" CssClass="GridStyle" runat="server" Width="100%"
                AutoGenerateColumns="False">
                <Columns>
                    <asp:TemplateField HeaderText="Case Sequence No.">
                        <ItemTemplate>
                            <asp:LinkButton ID="gvhyperbtnSelect" OnClick="gvhyperbtnSelect_Click" runat="server">
                                <asp:Label ID="lblouCaseNO" runat="server" Text='<%# Bind("f_casetransaction_seq") %>'></asp:Label>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="SysCaseNo" HeaderText="Case No" Visible="true" />
                    <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                    <asp:BoundField DataField="ContractNo" HeaderText="Contract No" />
                    <asp:TemplateField HeaderText="Case Transaction ID" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblCaseTransactionID" runat="server" Text='<%# Bind("CaseTransactionID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataRowStyle CssClass="EmptyGridStyle"></EmptyDataRowStyle>
            </asp:GridView>
        </div>
    </asp:Panel>
    <asp:Panel ID="divHearingDetail" Visible="false" CssClass="Pannel" runat="server"
        GroupingText="Customer Details">
        <table id="tblrec" runat="server" width="100%">
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Case Filed By
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouCaseFiledBy" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Customer Name
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouCustomerName" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Loan Amount
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouLoanAmt" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">For Company
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouForComp" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Contract Branch
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouContractBranch" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Contract Date
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouContractDate" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Contract No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouContraNo" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Outstanding
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouOutstanding" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Marketing Executive
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouMarketingExc" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Asset Description
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouAssetDesc" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">NPA Indicator
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouNPAIndicator" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Customer Cell No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouCustCellNo" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Customer LandLine
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouCustLandLine" Enabled="false" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="Panel1" Visible="false" CssClass="Pannel" runat="server" GroupingText="Order Details">
        <table id="Table1" runat="server" width="100%">
            <tr valign="top" align="left" class="td_Subtitle" width="100%">
                <td valign="top" align="left" class="td_Subtitle">Order Reference No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:Label ID="lblref" CssClass="Text" runat="server"></asp:Label>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Order Date
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    <asp:Label ID="lblOrder" runat="server" CssClass="Text"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Hearing No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:Label ID="lblHearing" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Proceeding Remark
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:Label ID="lblProRema" runat="server" CssClass="td_Subtitle"></asp:Label>
                    <br />
                    <asp:Label ID="Label2" Visible="false" CssClass="Text" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" valign="top" class="td_Subtitle">Judgement Category
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:Label ID="lbljudge" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
                <td align="left" valign="top" class="td_Subtitle">Case stage
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:Label ID="lblcasestage" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Order Favoured To
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:Label ID="lblFav" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Decreede Amount
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:Label ID="lblDecr" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Description
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top" colspan="4">
                    <asp:Label ID="lbldescription" runat="server" CssClass="td_Subtitle"></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="divOrderDetail" Visible="false" CssClass="Pannel" runat="server" GroupingText="Order Details">
        <table id="tblorder" runat="server" width="100%">
            <tr valign="top" align="left" class="td_Subtitle" width="100%">
                <td valign="top" align="left" class="td_Subtitle">Order Reference No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:Label ID="lblouOrderRefNo" CssClass="Text" runat="server"></asp:Label>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Order Date
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left" class="td_Subtitle">
                    <asp:TextBox ID="txtouOrderDate" TabIndex="7" CssClass="Cal_Text" Text="DD/MM/YYYY"
                        runat="server"></asp:TextBox>
                    <asp:Image ID="IOrderDate" ImageAlign="AbsMiddle" runat="server" ImageUrl="~/Images/cal.gif" /><span
                        style="color: Red">*</span>
                    <ACKT:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtouOrderDate"
                        Format="dd/MM/yyyy" PopupButtonID="IOrderDate">
                    </ACKT:CalendarExtender>
                    <asp:LinkButton ID="lnkouProcess" runat="server" OnClick="lnkouProcess_Click">Process</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Hearing No
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouHearingNo" TabIndex="8" CssClass="Text" runat="server"></asp:TextBox>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Proceeding Remark
                </td>
                <td valign="top" align="left">:
                </td>
                <td valign="top" align="left">
                    <asp:TextBox ID="txtouProceedingRemark" TabIndex="9" CssClass="txtwidth" TextMode="MultiLine"
                        runat="server"></asp:TextBox><br />
                    <asp:Label ID="lblouHearingId" Visible="false" CssClass="Text" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" valign="top" class="td_Subtitle">Judgement Category
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:DropDownList ID="ddlouJudgCatagory" TabIndex="10" CssClass="DropWondStyle" runat="server"
                        OnSelectedIndexChanged="ddlouJudgCatagory_SelectedIndexChanged" AutoPostBack="True">
                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                    <asp:UpdateProgress ID="pCS" runat="server" DynamicLayout="true" DisplayAfter="0"
                        AssociatedUpdatePanelID="upCS">
                        <ProgressTemplate>
                            <img src="../../Images/33-1.gif" alt="Processing" width="25px" height="20px" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    <asp:UpdatePanel runat="server" ID="upCS">
                    </asp:UpdatePanel>
                </td>
                <%--<td align="left" valign="top" class="td_Subtitle">
                    Case stage
                </td>
                <td align="left" valign="top">
                    :
                </td>
                <td align="left" valign="top">
                    <asp:UpdatePanel runat="server" ID="upCS">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlouJudgCatagory" EventName="SelectedIndexChanged" />
                        </Triggers>
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlouCaseStage" TabIndex="12" CssClass="DropWondStyle" runat="server">
                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <span style="color: Red">*</span>
                </td>--%>
            </tr>
            <tr>
                <td class="td_Subtitle" valign="top">
                    <asp:Label ID="lbldNP" runat="server" Text="Nature of Proceeding"></asp:Label>
                </td>
                <td valign="top">:
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddldNP" Width="155px" TabIndex="11" CssClass="DropWondStyle"
                        AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldNP_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>
                <td class="td_Subtitle">
                    <asp:Label ID="lbldCD" runat="server" Text="Case Description"></asp:Label>
                </td>
                <td>:
                </td>
                <td>
                    <asp:DropDownList ID="ddldCD" Width="155px" TabIndex="21" CssClass="DropWondStyle"
                        AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldCD_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>
            </tr>
            <tr valign="top">
                <td class="td_Subtitle">
                    <asp:Label ID="lbldCourtType" runat="server" Text="Court Type"></asp:Label>
                </td>
                <td>:
                </td>
                <td>
                    <asp:DropDownList ID="ddldCourtType" Width="155px" TabIndex="12" CssClass="DropWondStyle"
                        AutoPostBack="true" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddldCourtType_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>
                <td class="td_Subtitle">
                    <asp:Label ID="lblCourtName" runat="server" Text="Court Name"></asp:Label>
                </td>
                <td>:
                </td>
                <td>
                    <asp:DropDownList ID="ddlCourtName" Width="155px" TabIndex="13" AutoPostBack="true"
                        runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlCourtName_SelectedIndexChanged"
                        Font-Names="Verdana" Font-Size="9pt" Height="18px">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                    <span style="color: Red">*</span>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Order Favoured To
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:DropDownList ID="ddlouOrderFavor" TabIndex="13" CssClass="DropWondStyle" runat="server">
                        <asp:ListItem Value="M" Text="Mahindra"></asp:ListItem>
                        <asp:ListItem Value="C" Text="Opposite Party"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" class="td_Subtitle">Decretal Amount
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top">
                    <asp:TextBox ID="txtouDecreedAmt" TabIndex="14" CssClass="Text" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="td_Subtitle" valign="top">
                    <asp:Label ID="lblcs" runat="server" Text="Case Status"></asp:Label>
                </td>
                <td valign="top">:
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlCaseStatus" Width="155px" TabIndex="11" CssClass="DropWondStyle"
                        runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlCaseStatus_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Order Description
                </td>
                <td align="left" valign="top">:
                </td>
                <td align="left" valign="top" colspan="4">
                    <asp:TextBox ID="txtouDescription" TabIndex="15" CssClass="txtwidth" Width="510px"
                        TextMode="MultiLine" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" id="Tr1">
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
                <td align="left" width="5px" valign="top"></td>
            </tr>
            <tr>
                <td valign="top" align="left" class="td_Subtitle">Upload File
                </td>
                <td valign="top" align="left" width="5px">:
                </td>
                <td valign="top" class="td_Subtitle">

                    <asp:FileUpload ID="fileupload" runat="server" multiple="multiple" />
                    <asp:Button ID="button1" runat="server" Text="upload" OnClick="button1_Click" Width="82px" Style="display: none" />

                </td>
                <td align="left" width="5px" valign="top"></td>
            </tr>

        </table>
                <asp:Panel ID="PanelFile" runat="server" CssClass="Pannel" GroupingText="Uploaded Files" Visible="false">
                    <asp:GridView ID="GridView" Font-Bold="false" EmptyDataText="No Data Found" AutoGenerateColumns="false" Font-Size="9pt"
                        CssClass="GridStyle" runat="server" Width="50%" OnRowCommand="GridView_RowCommand">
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
                            <asp:TemplateField HeaderText="File Name">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FileName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" OnClick="DeleteFile"
                                        CommandArgument='<%# Eval("FileName") %>'></asp:LinkButton>
                                </ItemTemplate>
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
                </asp:Panel>

    </asp:Panel>

    <ACKT:CollapsiblePanelExtender ID="colPrevHearing" TargetControlID="pPrevHearing"
        CollapseControlID="pPrevHeader" ExpandControlID="pPrevHeader" CollapsedText="Hide Previous Order Details"
        ExpandedText="Show Previous Order Details" runat="server">
    </ACKT:CollapsiblePanelExtender>
    <asp:Panel runat="server" Visible="false" GroupingText="Previous Order Details"
        CssClass="Pannel" ID="pPrevHearing">
        <table width="100%">
            <tr>
                <td>
                    <asp:GridView runat="server" Font-Bold="false" EmptyDataText="No Data Found" EmptyDataRowStyle-Font-Size="9pt"
                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                        Width="100%" ID="gvData" AutoGenerateColumns="false" CssClass="GridStyle">
                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="SrNo">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Case Number">
                                <ItemTemplate>
                                    <asp:Label ID="lblPrevHearingDate" runat="server" Text='<%#Eval("f_CaseTransaction_Seq") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Court Case No">
                                <ItemTemplate>
                                    <asp:Label ID="lblCasestage" runat="server" Text='<%#Eval("CoutCaseNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Judgement Category">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubCaseStage" runat="server" Text='<%#Eval("JudgementName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">

                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" OnClick="EditFile"
                                        CommandArgument='<%# Eval("OrderRefNo") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:HiddenField ID="hdfOrderID" runat="server" />
    <asp:HiddenField ID="hdouCaseno" runat="server" />
    <asp:HiddenField ID="hdouJurisdictionCode" runat="server" />
</asp:Content>
