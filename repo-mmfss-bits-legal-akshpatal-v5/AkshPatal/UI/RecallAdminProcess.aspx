<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    Inherits="RecallAdmin_RecallAdminProcess" CodeBehind="RecallAdminProcess.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlSearch" runat="server" GroupingText="Search Criteria" CssClass="Label"
        Font-Bold="true">
        <br />
        <table cellpadding="5" style="font-weight: normal" cellpadding="1" cellspacing="1"
            class="Text" width="100%">
            <tr>
                <td>
                    Select Reference No :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRefNo" runat="server" AutoPostBack="true" CssClass="Label"
                        Width="200px" OnSelectedIndexChanged="ddlRefNo_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td valign="top" style="width: 280px;">
                    <asp:Label ID="lblCount" runat="server" Font-Size="Small" ForeColor="Blue" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnprocess4" runat="server" Text="Process Step 4 & 5" OnClick="btnprocess4_Click" />
                </td>
                <td>
                   &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    &nbsp;
                </td>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnprocess6" runat="server" OnClick="btnprocess6_Click" 
                            Text="Process Step 6" />
                    </td>
                    <td>
                    </td>
                </tr>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
