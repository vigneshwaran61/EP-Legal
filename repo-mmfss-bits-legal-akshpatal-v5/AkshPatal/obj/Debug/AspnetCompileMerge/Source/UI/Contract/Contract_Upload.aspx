<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="Contract_Upload.aspx.cs" Inherits="AkshPatal.UI.Contract.Contract_Upload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Panel ID="pnlContract" GroupingText="Contract Upload" runat="server">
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
                        AppendDataBoundItems="true" runat="server">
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
                        AppendDataBoundItems="true" runat="server">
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
                <td>
                    Select BatchCode
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlBatchCode" runat="server">
                    </asp:DropDownList>
                </td>
                <td colspan="3">
                    <asp:FileUpload ID="FileUpload1" runat="server" />
                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlDetails" GroupingText="details" runat="server">
        <asp:GridView ID="gvDetails" AutoGenerateColumns="true" runat="server">
        </asp:GridView>
        <asp:Button ID="btnExport" runat="server" Text="Export" OnClick="btnExport_Click" />
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
