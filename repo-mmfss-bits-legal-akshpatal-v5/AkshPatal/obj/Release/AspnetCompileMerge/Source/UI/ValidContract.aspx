<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="ValidContract.aspx.cs" Inherits="AkshPatal.UI.ValidContract" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript">
        function DisabledAprBtn() {
            document.getElementById('ContentPlaceHolder1_btn_Upload').disabled = true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:Panel ID="pUpload" CssClass="Common" Font-Bold="true" GroupingText="Download Valid Contract Numbers"
        runat="server">
        <table width="60%">
            <tr>
                <td class="Label" align="right">
                    Select YYYYMM :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymm" CssClass="DropWondStyle" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btn_Upload" runat="server" Text=" Upload " OnClick="btn_Upload_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
