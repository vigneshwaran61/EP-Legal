<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CommonButton.ascx.cs"
    Inherits="AkshPatal.UserControl.CommonButton" %>
<table id="tbl_btn" runat="server" border="0" style="width: 35%; font-family: Verdana;
    font-size: 9pt; font-weight: bold; color: #0725ab;">
    <tr>
        <td align="left" style="width: 5%;">
            <asp:LinkButton ID="BtnAdd" OnClick="BtnAdd_Click" runat="server">Add </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnEdit" OnClick="BtnEdit_Click" runat="server">Edit </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnSave" OnClick="BtnSave_Click" runat="server">Save </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnReport" OnClick="BtnReport_Click" runat="server">Report </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnSearch" OnClick="BtnSearch_Click" runat="server">Search </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnCancel" OnClick="BtnCancel_Click" runat="server">Cancel </asp:LinkButton>
        </td>
        <td align="center" style="width: 10%; color: #0725ab;">
            |
        </td>
        <td style="width: 5%;">
            <asp:LinkButton ID="BtnHelp" OnClick="BtnHelp_Click" runat="server">Help </asp:LinkButton>
        </td>
    </tr>
</table>
