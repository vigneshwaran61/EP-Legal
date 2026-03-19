<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="LinkPreviuosMonthData.aspx.cs" Inherits="AkshPatal.UI.LinkPreviuosMonthData" %>

<%@ Register TagPrefix="ACTK" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/StyleSheet.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function ClientItemSelected(sender, e) {

            $get("<%=hfStateId.ClientID %>").value = e.get_value();
        }
    </script>
    <table width="100%" class="Text">
        <tr>
            <td colspan="4" align="center">
                <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" width="10%">
                State
            </td>
            <td width="25%">
                <asp:TextBox ID="txtState" TabIndex="2" CssClass="DropWondStyle" runat="server"></asp:TextBox>
                <asp:HiddenField ID="hfStateId" runat="server" />
                <div id="divwidth">
                </div>
                <ACTK:AutoCompleteExtender ID="aceState" runat="server" CompletionListElementID="divwidth"
                    CompletionListCssClass="CompletionList" CompletionListItemCssClass="CompletionListItem"
                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItem" TargetControlID="txtState"
                    MinimumPrefixLength="1" ServiceMethod="SearchState" ServicePath="~/WebService.asmx"
                    OnClientItemSelected="ClientItemSelected">
                </ACTK:AutoCompleteExtender>
            </td>
            <td align="left" width="25%">
                <asp:Button runat="server" TabIndex="4" ID="btnProcess" Text="Process" OnClick="btnProcess_Click" />
            </td>
            <td width="25%">
            </td>
        </tr>
    </table>
</asp:Content>
