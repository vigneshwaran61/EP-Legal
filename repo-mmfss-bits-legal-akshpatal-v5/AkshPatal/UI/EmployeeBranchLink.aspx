<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="EmployeeBranchLink.aspx.cs" Inherits="AkshPatal.UI.EmployeeBranchLink" %>

<%@ Register TagPrefix="cc1" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function ClientItemSelected1(sender, e) {
            $get("<%=hdBranch.ClientID %>").value = e.get_value();
        }
    </script>
    <style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
        .POPopup
        {
            min-width: 550px;
            min-height: 100px;
            background: white;
            color: #5A0000;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updateData" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pSearch" Font-Bold="true" GroupingText="Search Criteria" CssClass="Label"
                runat="server">
                <table class="Label" width="100%">
                    <tr>
                        <td width="10%">
                            Year
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="15%">
                            <asp:DropDownList CssClass="DropWondStyle" Enabled="false" TabIndex="1" AppendDataBoundItems="true"
                                AutoPostBack="true" DataTextField="f_Year" DataValueField="f_Year_No" runat="server"
                                ID="ddlYear">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="15%">
                            Month
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td>
                            <asp:DropDownList CssClass="DropWondStyle" Enabled="false" DataTextField="f_Month"
                                DataValueField="f_Month_No" AppendDataBoundItems="true" runat="server" ID="ddlMonth"
                                AutoPostBack="true" TabIndex="0">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            State
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlState" AppendDataBoundItems="true" CssClass="Label" Width="200px"
                                runat="server">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button runat="server" TabIndex="4" ID="btnProcess" Text="Process" OnClick="btnProcess_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pHeader" Visible="false" Font-Bold="true" GroupingText="Allocation details"
                CssClass="Label" runat="server">
                <table class="Label" cellpadding="0" cellspacing="0" width="800px">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="11" align="center">
                            <asp:Label ID="lblValidationmsg" ForeColor="Blue" Font-Size="9pt" Font-Bold="true"
                                runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr valign="top">
                        <td style="font-weight: bold" width="5%">
                            Year
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblYear" runat="server"></asp:Label>
                        </td>
                        <td style="font-weight: bold" width="5%">
                            Month
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblMonth" runat="server"></asp:Label>
                        </td>
                        <td width="5%" style="font-weight: bold">
                            State
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="22%">
                            <asp:Label ID="lblState" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Button Text="Save" ID="btnSave" runat="server" OnClick="btnSave_Click" />
                        </td>
                        <td align="left">
                            <asp:LinkButton ID="lnkSelectAnother" Text="Select Another State" runat="server"
                                OnClick="lnkSelectAnother_Click"></asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pMappingDetails" Visible="false" Font-Bold="true" CssClass="Label"
                GroupingText="Mapped Branches" runat="server">
                <table class="Label" width="100%">
                    <tr valign="top">
                        <td>
                            <asp:Button ID="btnRemove" Visible="false" Text="Remove" runat="server" OnClick="btnRemove_Click"
                                Width="66px" />
                        </td>
                    </tr>
                    <tr valign="top">
                        <td>
                            <asp:UpdatePanel ID="pLnkGrid" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <asp:GridView Width="100%" PageSize="10" Font-Bold="false" AllowPaging="false" DataKeyNames="ID"
                                        PagerStyle-VerticalAlign="Middle" runat="server" AutoGenerateColumns="False"
                                        ID="gvLnkEmp" Font-Names="verdana" Font-Size="7pt">
                                        <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:LinkButton runat="Server" ForeColor="White" Font-Bold="True" BackColor="#787878"
                                                        Text="Select" OnClick="btnALL_Click" AutoPostBack="true" ID="lnkAll"></asp:LinkButton>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EMPCODE" HeaderText="Emp Code" SortExpression="EMPCODE" />
                                            <asp:BoundField DataField="EMPNAME" HeaderText="Employee Name" SortExpression="EMPNAME" />
                                            <asp:BoundField DataField="State" HeaderText="State" SortExpression="State" />
                                            <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch" SortExpression="BRANCH_NAME" />
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pDetail" runat="server" Visible="false" Font-Bold="true" CssClass="Label"
                GroupingText="Employee Branch Mapping">
                <table class="Label" width="100%">
                    <tr valign="top">
                        <td width="50%">
                            <asp:Panel ID="pEmp" runat="server" Font-Bold="true" CssClass="Label" GroupingText="Employee Detail">
                                <asp:GridView Width="100%" PageSize="10" Font-Bold="false" EmptyDataText="No Data Found"
                                    AllowPaging="false" PagerStyle-VerticalAlign="Middle" DataKeyNames="EMPID" runat="server"
                                    AutoGenerateColumns="False" ID="gvData" OnPageIndexChanging="gvData_PageIndexChanging"
                                    Font-Names="verdana" Font-Size="7pt">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:LinkButton runat="Server" ForeColor="Blue" Font-Bold="True" BackColor="White"
                                                    Text="Clear" OnClick="btnClear_Click" AutoPostBack="true" ID="lnkClear"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="Server" AutoPostBack="true" OnCheckedChanged="chkId_CheckedChanged"
                                                    ID="chkSelect" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EMPID" HeaderText="Emp Code" SortExpression="EMPCODE" />
                                        <asp:BoundField DataField="EMPNAME" HeaderText="Employee Name" SortExpression="EMPNAME" />
                                        <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch" SortExpression="BRANCH_NAME" />
                                        <asp:BoundField DataField="BranchCount" HeaderText="Count" SortExpression="BranchCount" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Panel ID="pBrach" Visible="false" Font-Bold="true" GroupingText="Unmapped Branches"
                                runat="server">
                                <table class="Label" width="100%">
                                    <tr valign="top">
                                        <td colspan="3">
                                            <asp:CheckBox ID="cbSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="cbSelectAll_CheckedChanged"
                                                Text="All Branch" />
                                        </td>
                                    </tr>
                                    <tr valign="top">
                                        <td width="15%">
                                            <asp:Label ID="lblBranchName" Visible="false" Text="Branch" runat="server"></asp:Label>
                                        </td>
                                        <td width="30%">
                                            <asp:TextBox ID="txtSearchBranch" Visible="false" runat="server"></asp:TextBox>
                                            <asp:HiddenField ID="hdBranch" runat="server" />
                                            <cc1:autocompleteextender id="AutoCompleteExtender2" runat="server" targetcontrolid="txtSearchBranch"
                                                minimumprefixlength="3" servicemethod="SearchBranchByEmp" servicepath="~/WebService.asmx"
                                                completionlistelementid="divwidth" completionlistcssclass="CompletionList" completionlistitemcssclass="CompletionListItem"
                                                completionlisthighlighteditemcssclass="CompletionListHighlightedItem" onclientitemselected="ClientItemSelected1">
                                            </cc1:autocompleteextender>
                                        </td>
                                        <td align="left">
                                            <asp:Button ID="btnSerachBranch" Text="Search" runat="server" Visible="false" OnClick="btnSerachBranch_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <asp:GridView Width="100%" PageSize="10" AllowPaging="false" PagerStyle-VerticalAlign="Middle"
                                                EmptyDataText="No Data Found" runat="server" AutoGenerateColumns="False" ID="gvBranch"
                                                OnPageIndexChanging="gvBranch_PageIndexChanging" Font-Names="verdana" Font-Size="7pt">
                                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox runat="Server" ID="chkSelect" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="BranchCode" HeaderText="Branch Code" SortExpression="BranchCode" />
                                                    <asp:BoundField DataField="BranchName" HeaderText="Branch" SortExpression="BranchName" />
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Button ID="btnShowPopup" runat="server" Style="display: none" />
            <ACKT:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowPopup"
                PopupControlID="pnlpopup" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
            </ACKT:ModalPopupExtender>
            <asp:Panel ID="pnlpopup" runat="server" HorizontalAlign="Center" CssClass="POPopup"
                Style="display: none">
                <asp:Label Font-Size="9pt" ID="Label1" runat="server"></asp:Label>
                <table class="Label" style="background-color: White; width: 450px; height: 100%"
                    cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label Font-Size="9pt" ID="lblvalidmsg" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <input id="btnCancel" type="button" style="display: none" value="OK" />
                            <asp:Button ID="btnOk" Text="OK" runat="server" OnClick="btnOk_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
