<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="MonthWiseBranchAlloc.aspx.cs" Inherits="AkshPatal.UI.MonthWiseBranchAlloc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1
        {
            width: 110px;
        }
        .style2
        {
            width: 404px;
        }
    </style>
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <table width="100%">
        <tr>
            <td colspan="2">
                <table style="width: 639px; height: 38px;">
                    <tr>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Select Month :" Font-Bold="False" Font-Italic="False"
                                Font-Names="Verdana" Font-Size="8pt"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlMonth" runat="server" Height="20px" Width="151px" Font-Names="Verdana"
                                Font-Size="8pt">
                                <asp:ListItem Value="1">January</asp:ListItem>
                                <asp:ListItem Value="2">February</asp:ListItem>
                                <asp:ListItem Value="3">March</asp:ListItem>
                                <asp:ListItem Value="4">April</asp:ListItem>
                                <asp:ListItem Value="5">May</asp:ListItem>
                                <asp:ListItem Value="6">June</asp:ListItem>
                                <asp:ListItem Value="7">July</asp:ListItem>
                                <asp:ListItem Value="8">August</asp:ListItem>
                                <asp:ListItem Value="9">September</asp:ListItem>
                                <asp:ListItem Value="10">October</asp:ListItem>
                                <asp:ListItem Value="11">November</asp:ListItem>
                                <asp:ListItem Value="12">December</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                        </td>
                        <td class="style1">
                            <asp:Label ID="Label3" runat="server" Text="Select Year :" Font-Names="Verdana" Font-Size="8pt"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlYear" runat="server" Height="22px" Width="131px" Font-Names="Verdana"
                                Font-Size="8pt">
                                <asp:ListItem Value="2011">2011</asp:ListItem>
                                <asp:ListItem Value="2012">2012</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button ID="btnShow" runat="server" Font-Names="Verdana" Font-Size="8pt" Height="24px"
                                OnClick="btnShow_Click" Text="Show" Width="72px" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <%--<asp:Label ID="Label4" runat="server" 
        Text="All Branches Having More than 1 Executives: " CssClass="Text"></asp:Label>--%>
            </td>
            <td>
                <%--<asp:Label ID="Label5" runat="server" 
        Text="Details of Employees of Branches having more than 1 Executives:" 
        CssClass="Text"></asp:Label>--%>
            </td>
        </tr>
        <tr>
            <td align="center" valign="top" class="style2">
                <asp:Panel ID="panBranch" runat="server" Font-Bold="False" Font-Names="Verdana" Font-Size="7pt"
                    GroupingText="All Branches Having More than 1 Executives: " ScrollBars="Auto"
                    HorizontalAlign="Center" Height="520px" Width="389px" Visible="False">
                    <center>
                        <asp:GridView ID="grvBranches" runat="server" AutoGenerateColumns="false" EmptyDataText="No Data Found"
                            BackColor="White" Width="298px">
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                            <Columns>
                                <asp:BoundField DataField="f_BrnNm" HeaderText="Branch Name" />
                                <asp:BoundField DataField="COUNT" HeaderText="No. Of Executives" />
                            </Columns>
                        </asp:GridView>
                    </center>
                </asp:Panel>
            </td>
            <td align="center" valign="top">
                <asp:Panel ID="panEmployee" runat="server" Font-Bold="False" Font-Names="Verdana"
                    Font-Size="7pt" GroupingText="Details of Employees of Branches having more than 1 Executives"
                    ScrollBars="Auto" HorizontalAlign="Center" Height="520px" Visible="False">
                    <center>
                        <asp:GridView ID="grvEmployees" runat="server" AutoGenerateColumns="false" EmptyDataText="No Data Found"
                            BackColor="White" Width="427px">
                            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
                            <Columns>
                                <asp:BoundField DataField="SAPCODE" HeaderText="Sap Code" />
                                <asp:BoundField DataField="EMPNAME" HeaderText="Employee Name" />
                                <asp:BoundField DataField="BRANCH NAME" HeaderText="Branch" />
                                <asp:BoundField DataField="STATE" HeaderText="State" />
                            </Columns>
                        </asp:GridView>
                    </center>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
