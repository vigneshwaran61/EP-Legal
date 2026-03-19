<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="ContractAllocationExceptionV2.aspx.cs" Inherits="AkshPatal.UI.ContractAllocationExceptionV2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script src="../js/ScrollableGridPlugin.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=GrdVwUnAllocated.ClientID %>').Scrollable({
                ScrollHeight: 450
            });
        });
    </script>
    <style type="text/css">
        .style1
        {
            height: 25px;
        }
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pnlSearch" Width="700px" CssClass="Text" GroupingText="Search Criteria"
                runat="server">
                <table width="90%" class="Text">
                    <%-- <tr><td align="center" colspan="6">
                            <asp:Label Font-Size="9pt" ID="lblvalidmsg" runat="server"></asp:Label>
                        </td></tr>--%>
                    <tr valign="top">
                        <td>
                            Month
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:DropDownList CssClass="DropWondStyle" DataTextField="f_Month" DataValueField="f_Month_No"
                                AppendDataBoundItems="true" runat="server" ID="ddlMonth" AutoPostBack="true"
                                TabIndex="0">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            Year
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:DropDownList CssClass="DropWondStyle" TabIndex="1" AutoPostBack="true" DataTextField="f_Year"
                                DataValueField="f_Year_No" runat="server" ID="ddlYear">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td>
                            State
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:DropDownList CssClass="DropWondStyle" AppendDataBoundItems="true" DataValueField="StateCode"
                                AutoPostBack="true" DataTextField="StateName" ID="ddlState" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            Branch List
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:DropDownList CssClass="DropWondStyle" AutoPostBack="true" DataTextField="BranchName"
                                DataValueField="BranchCode" ID="ddlbranchlist" runat="server">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td class="style1">
                        </td>
                        <td class="style1">
                        </td>
                        <td class="style1">
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td style="width: 60px;" align="right">
                            <asp:Button ID="btnProcess" runat="server" CssClass="Button" Text="Process" OnClick="btnProcess_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlGrid" Visible="false" Width="700px" CssClass="Label" runat="server"
                GroupingText="UnAllocated Contract No">
                <table width="600px">
                    <tr>
                        <td align="right">
                            <asp:Button ID="btnSave" runat="server" CssClass="Button" Text="Save" OnClick="btnSave_Click" />
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="GrdVwUnAllocated" CssClass="GridStyle" runat="server" Width="600px"
                    AutoGenerateColumns="false" Font-Names="verdana" Font-Size="7pt" EnableViewState="true"
                    OnRowDataBound="GrdVwUnAllocated_RowDataBound">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="Contract No" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblContractNo" Text='<%#Eval("ContractCd") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contract Name" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblContractName" Text='<%#Eval("ContractNm") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Currently Allocated To" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="AllocatedTo" Text='<%#Eval("Name") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Name" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlEmpCode" CssClass="DropWondStyle" AppendDataBoundItems="true"
                                    runat="server">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
