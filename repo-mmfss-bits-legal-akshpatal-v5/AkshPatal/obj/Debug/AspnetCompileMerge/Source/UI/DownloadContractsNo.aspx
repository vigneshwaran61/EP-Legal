<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="DownloadContractsNo.aspx.cs" Inherits="AkshPatal.UI.DownloadContractsNos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <br />
    <asp:Panel ID="pnlSearch" runat="server" GroupingText="Search Criteria" CssClass="Label"
        Font-Bold="true">
        <br />
        <table cellpadding="5" style="font-weight: normal" cellpadding="1" cellspacing="1"
            class="Text" width="90%">
            <tr>
                <td>
                    Select Period :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymm" CssClass="Label" Width="200px" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlyyyymm_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td rowspan="2" style="width: 280px;">
                    <asp:Panel ID="pnlAll" runat="server" GroupingText="Download All Contract" Width="100%">
                        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" CssClass="Label" Font-Bold="true" ForeColor="Blue"
                                        Text="Download All Contracts"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="imgbtnAll" runat="server" ImageUrl="~/Images/icon_download.png"
                                        ToolTip="Click to download" OnClick="imgbtnAll_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    Select Reference No :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRefNo" CssClass="Label" Width="200px" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlRefNo_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr align="center" runat="server" id="tr_ValidInvalid">
                <td colspan="3">
                    Valid Contracts Count:
                    <asp:Label ID="lblValid" runat="server" Text="0"></asp:Label>
                    &nbsp;| InValid Contracts Count:
                    <asp:Label ID="lblInvalid" runat="server" Text="0"></asp:Label>
                    &nbsp;| Duplicate Contracts Count:
                    <asp:Label ID="lblDuplicate" runat="server" Text="0"></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnldownloadContract" runat="server" GroupingText="Download" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="90%">
            <tr>
                <td>
                    <asp:Panel ID="validcontract" runat="server" GroupingText="Download Valid Contract"
                        Width="100%">
                        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" CssClass="Label" Font-Bold="true" ForeColor="Blue"
                                        Text="Download Valid Contracts"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="imgbtnValid" runat="server" ImageUrl="~/Images/icon_download.png"
                                        OnClick="imgbtnValid_Click" ToolTip="Click to download" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
                <td>
                    <asp:Panel ID="pnlInvalid" runat="server" GroupingText="Download InValid Contract"
                        Width="100%">
                        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" CssClass="Label" Font-Bold="true" ForeColor="Blue"
                                        Text="Download InValid Contracts"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/icon_download.png"
                                        OnClick="ImageButton1_Click" ToolTip="Click to download" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
                <td>
                    <asp:Panel ID="pnlDuplicate" runat="server" GroupingText="Download Duplicate Contract"
                        Width="100%">
                        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label2" runat="server" CssClass="Label" Font-Bold="true" ForeColor="Blue"
                                        Text="Download Duplicate Contracts"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Images/icon_download.png"
                                        ToolTip="Click to download" OnClick="ImageButton2_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
