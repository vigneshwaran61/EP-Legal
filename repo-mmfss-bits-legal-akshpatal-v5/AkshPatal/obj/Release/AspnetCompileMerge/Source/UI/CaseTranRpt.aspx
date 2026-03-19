<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="CaseTranRpt.aspx.cs" Inherits="AkshPatal.UI.CaseTranRpt" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="Ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/GridviewCSS.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Button ID="btnExportToExcel" Text="Export To Excel" runat="server" OnClick="btnExportToExcel_Click" />
    <asp:UpdatePanel ID="updMain" runat="server">
        <ContentTemplate>
            <%-- <asp:GridView ID="GridView1" runat="server" CssClass="TableSmall" GridLines="Vertical"
        ShowHeader="true">
        <AlternatingRowStyle CssClass="MasterAction Even Last" />
    </asp:GridView>--%>
            <table width="100%">
                <tr>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" Font-Names="verdana"
                            Font-Size="7pt" ShowHeader="true" Height="100%" Width="100%" OnPageIndexChanging="GridView1_PageIndexChanging"
                            PageSize="1000" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand"
                            DataKeyNames="Contract_No">
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="Heasing">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkHeasing" runat="server" Text="Hearing" CommandName="Heasing"
                                            CommandArgument='<%# Eval("Contract_No") %>'>                                        
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cases Stages">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkcases" runat="server" Text="Cases Stages" CommandName="cases" CommandArgument='<%# Eval("Contract_No") %>'>                                             
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            <Ajax:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowUpdatePopup"
                PopupControlID="pnlUpdatePopUp" BackgroundCssClass="modalBackground">
            </Ajax:ModalPopupExtender>
            <asp:Button ID="btnShowUpdatePopup" runat="server" Style="display: none" />
            <asp:Panel ID="pnlUpdatePopUp" runat="server" BackColor="White" Height="300px" Width="400px">
                <table id="Table1" width="100%" style="border: Solid 3px black; width: 100%; height: 100%;
                    padding: 10px;" cellpadding="0" cellspacing="0">
                    <tr style="background-color: #D6D3D6">
                        <td colspan="3" style="height: 10%; color: black; font-weight: bold; font-size: medium;
                            font-family: Verdana" align="center">
                            Info
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <br />
                            <asp:Label ID="lblhearing" runat="server" Visible="false" Font-Size="9pt" CssClass="Label"
                                ForeColor="Blue"></asp:Label>
                            <asp:GridView ID="Gridpopup" runat="server"  Font-Names="verdana"
                                Height="95%" Width="95%" Font-Size="7pt" ShowHeader="true" >
                                <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <br />
                            <br />
                            <asp:Button ID="btnCancel" runat="server" Text="Close" OnClick="btnCancel_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
