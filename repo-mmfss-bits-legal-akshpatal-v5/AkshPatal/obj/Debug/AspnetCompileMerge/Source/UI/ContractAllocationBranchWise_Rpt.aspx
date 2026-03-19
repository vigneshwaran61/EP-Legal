<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="ContractAllocationBranchWise_Rpt.aspx.cs"
    Inherits="AkshPatal.UI.ContractAllocationBranchWise_Rpt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
        }
        .style2
        {
            width: 126px;
        }
        .style3
        {
        }
        .style4
        {
            width: 184px;
        }
        .style5
        {
            width: 71px;
        }
        .style6
        {
            width: 84px;
        }
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.3.2/jquery.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.7.2/jquery-ui.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <table style="width: 100%;">
        <tr>
            <td class="style3" style="font-family: verdana; font-size: 8pt">
                Select Month
            </td>
            <td>
                :
            </td>
            <td class="style4">
                <asp:DropDownList runat="server" ID="ddlMonth" Font-Names="Verdana" Font-Size="8pt">
                </asp:DropDownList>
            </td>
            <td>
            </td>
            <td class="style2" style="font-family: verdana; font-size: 8pt">
                Select Year
            </td>
            <td>
                :
            </td>
            <td>
                <asp:DropDownList runat="server" ID="ddlYear" Font-Names="Verdana" Font-Size="8pt">
                </asp:DropDownList>
            </td>
            <td>
            </td>
            <td>
                <asp:Button runat="server" ID="btnShow" Text="Show" OnClick="btnShow_Click" Font-Names="Verdana"
                    Font-Size="8pt" />
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                <asp:Button ID="btnExport" runat="server" Font-Names="Verdana" Font-Size="8pt" OnClick="btnExport_Click"
                    Text="Export To Excel" Visible="False" />
            </td>
        </tr>
        <tr id="Tr1" runat="server" visible="false">
            <td class="style3" style="font-family: verdana; font-size: 8pt">
                Employee Code/Name
            </td>
            <td>
                :
            </td>
            <td class="style4">
                <asp:TextBox ID="txtEmployee" runat="server" Font-Names="Verdana" Font-Size="8pt"></asp:TextBox>
            </td>
            <td>
                &nbsp;
            </td>
            <td class="style2" style="font-family: verdana; font-size: 8pt">
                Contract Code/Name
            </td>
            <td>
                :
            </td>
            <td>
                <asp:TextBox ID="txtContract" runat="server" Font-Names="Verdana" Font-Size="8pt"></asp:TextBox>
            </td>
            <td>
                &nbsp;
            </td>
            <td id="Td1" style="font-family: verdana; font-size: 8pt;" runat="server" visible="false">
                Branch
            </td>
            <td id="Td2" runat="server" visible="false">
                :
            </td>
            <td id="Td3" runat="server" visible="false">
                <asp:DropDownList ID="ddlbranch" runat="server" Font-Names="Verdana" Font-Size="8pt">
                </asp:DropDownList>
            </td>
        </tr>
        <tr runat="server" visible="false" id="trCount">
            <td class="style3" style="font-family: verdana; font-size: 8pt" colspan="11">
                <%-- <asp:Panel ID="panCount" runat="server" GroupingText="Count" 
                    Font-Names="Verdana" Font-Size="8pt">--%>
                <table>
                    <tr>
                        <td style="font-family: verdana; font-size: 8pt">
                            Total contracts
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            :
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblCount" Text="0" Font-Names="Verdana" Font-Size="8pt"></asp:Label>
                        </td>
                        <td class="style5">
                            &nbsp;
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            Total contracts (BD)
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            :
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblBDCount" Text="0" Font-Names="Verdana" Font-Size="8pt"></asp:Label>
                        </td>
                        <td class="style6">
                            &nbsp;
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            Total contracts (DL)
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            :
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblDLCount" Text="0" Font-Size="8pt"></asp:Label>
                        </td>
                        <td class="style6">
                            &nbsp;
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            Total contracts (Age)
                        </td>
                        <td style="font-family: verdana; font-size: 8pt">
                            :
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAgeCount" Text="0" Font-Size="8pt"></asp:Label>
                        </td>
                    </tr>
                </table>
                <%-- </asp:Panel>--%>
            </td>
        </tr>
        <tr>
            <td class="style1" colspan="11">
                <asp:GridView ID="grvData" runat="server" Font-Names="Verdana" Font-Size="7pt" EmptyDataText="No Data Found"
                    Width="100%" AllowPaging="True" OnPageIndexChanging="grvData_PageIndexChanging"
                    PageSize="1000">
                    <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                    <PagerSettings Position="TopAndBottom" />
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
