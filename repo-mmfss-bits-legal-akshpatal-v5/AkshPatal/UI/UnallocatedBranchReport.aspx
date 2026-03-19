<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="UnallocatedBranchReport.aspx.cs" Inherits="AkshPatal.UI.UnallocatedBranchReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

      
    </script>
    <asp:Panel ID="pSearch" Font-Bold="true" GroupingText="Search Criteria" CssClass="Label"
        runat="server">
        <table style="width: 900px; font-weight: normal" cellpadding="0" cellspacing="0"
            class="Text">
            <tr>
                <td width="7%" valign="top">
                    State
                </td>
                <td width="12%" valign="top">
                    <asp:DropDownList ID="ddlState" AutoPostBack="true" AppendDataBoundItems="true" CssClass="Label"
                        Width="200px" runat="server" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                        <asp:ListItem Text="Please select" Value="-1"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="7%" valign="top">
                    <asp:Label ID="lblBranchName" Text="Branch" runat="server"></asp:Label>
                </td>
                <td width="15%" valign="top">
                    <asp:DropDownList ID="ddlBranch" AppendDataBoundItems="true" CssClass="Label" Width="200px"
                        runat="server">
                        <asp:ListItem Text="Please select" Value="-1"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr valign="top">
                <td>
                    Month :
                </td>
                <td>
                    <asp:DropDownList ID="ddlMonth" CssClass="DropWondStyle" Width="200px" Enabled="true"
                        runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    Year:
                </td>
                <td>
                    <asp:DropDownList ID="ddlYear" CssClass="DropWondStyle" Width="200px" Enabled="true"
                        runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td align="left" valign="top">
                    <asp:Button runat="server" Style="font-family: Verdana; font-size: 8pt;" TabIndex="3"
                        ID="btnProcess" Text="Search" OnClick="btnProcess_Click" />
                </td>
                <td align="left" valign="top">
                    <asp:Button runat="server" TabIndex="3" ID="btnExport" Text="Export to Excel" Style="font-family: Verdana;
                        font-size: 8pt;" OnClick="btnExport_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pDetail" Font-Bold="true" Visible="false" GroupingText="Unallocated Branch details"
        CssClass="Label" runat="server">
        <table style="width: 900px; font-weight: normal" cellpadding="0" cellspacing="0"
            class="Text">
            <tr id="trDetails" runat="server" valign="top" visible="false">
                <td colspan="6" valign="top" style="width: 100%">
                    <table border="1" cellpadding="0" style="width: 70%" cellspacing="0">
                        <tr>
                            <td valign="top">
                                <asp:DataGrid Width="100%" CellSpacing="0" CellPadding="0" Font-Names="verdana" Font-Size="8pt"
                                    AutoGenerateColumns="false" ItemStyle-VerticalAlign="Top" runat="server" ID="gvData"
                                    Style="margin-bottom: 0px">
                                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                                    <Columns>
                                        <asp:BoundColumn DataField="StateName" HeaderText="State" HeaderStyle-Width="30%"
                                            ItemStyle-Width="30%"></asp:BoundColumn>
                                        <asp:BoundColumn DataField="BranchName" HeaderText="Branch" HeaderStyle-Width="70%"
                                            ItemStyle-Width="70%"></asp:BoundColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
