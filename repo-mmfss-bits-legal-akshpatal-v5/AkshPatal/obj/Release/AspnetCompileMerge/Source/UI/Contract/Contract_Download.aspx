<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="Contract_Download.aspx.cs" Inherits="AkshPatal.UI.Contract.Contract_Download" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Panel ID="pnlContract" GroupingText="Contract DownLoad" runat="server">
        <table width="100%">
            <tr>
                <td>
                    Select Year
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlYear" DataTextField="f_Year" DataValueField="f_Year_No"
                        AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td>
                    Select Month
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlMonth" DataTextField="f_Month" DataValueField="f_Month_No"
                        AppendDataBoundItems="true" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td>
                    Select State
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlState" AppendDataBoundItems="true" DataValueField="StateCode"
                        DataTextField="StateName" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    Select Branch
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlBranch" runat="server">
                    </asp:DropDownList>
                </td>
                <td colspan="6">
                    <asp:Button ID="btnShow" runat="server" Text="ShowData" OnClick="btnShow_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlDetails" ScrollBars="Both" GroupingText="Details Of Download" Visible="false"
        runat="server">
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" />
        <br />
        <asp:GridView ID="gvData" AutoGenerateColumns="true" runat="server">
        </asp:GridView>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
