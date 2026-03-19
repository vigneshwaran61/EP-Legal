<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="LinkToNoticeProcess.aspx.cs" Inherits="AkshPatal.ExcelExport.LinkToNoticeProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%">
        <tr>
            <td align="center">
                <asp:LinkButton ID="lnkNR" runat="server" OnClick="LinkButton1_Click">Notice Request</asp:LinkButton>
                <br />
                <asp:LinkButton ID="lnkCNR" runat="server" OnClick="LinkButton2_Click">Confirm  Notice Request</asp:LinkButton>
                <br />
                <asp:LinkButton ID="lnkCUC" runat="server" OnClick="LinkButton3_Click">Confirm  UploadContract</asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>
