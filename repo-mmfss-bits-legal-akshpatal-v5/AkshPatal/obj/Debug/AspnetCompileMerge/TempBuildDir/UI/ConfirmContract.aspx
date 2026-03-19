<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="ConfirmContract.aspx.cs" Inherits="AkshPatal.UI.ConfirmContract" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .overlay
        {
            position: absolute;
            background-color: Gray;
            top: 0px;
            left: 0px;
            width: 100%;
            height: 100%;
            opacity: 0.8;
            -moz-opacity: 0.8;
            filter: alpha(opacity=80);
            -ms-filter: "progid:DXImageTransform.Microsoft.Alpha(Opacity=80)";
            z-index: 10000;
        }
        .imge
        {
            margin: 250px 150px 200px 450px;
            vertical-align: middle;
            position: absolute;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function DisabledAprBtn() {
            if (confirm("Do you want to confirm selected data?")) {
                document.getElementById("<%=hdnConfirm.ClientID %>").value = "1";
                document.getElementById('ContentPlaceHolder1_btn_Upload').disabled = true;
                var myExtender = $find('ShowPopup');
                myExtender.show();
                return true;
            }
            document.getElementById("<%=hdnConfirm.ClientID %>").value = "0";
        }
        function StartProgressBar() {
            var myExtender = $find('ShowPopup');
            myExtender.show();
            return true;
        }
        function MyJSFunction() {
            var myExtender = $find('ShowPopup');
            myExtender.hide();
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pUpload" Font-Bold="true" GroupingText="Confirm Contract Detail" CssClass="Label"
        runat="server">
        <table cellpadding="5" style="font-weight: normal" width="80%" cellpadding="0" cellspacing="0"
            class="Text">
            <tr>
                <td class="Label">
                    Select Period :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymm" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlyyyymm_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="---Select an option---"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Select Reference No :
                </td>
                <td>
                    <asp:DropDownList ID="ddlRefNo" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlRefNo_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="---Select an option---"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr align="center" runat="server" id="tr_ValidInvalid">
                <td colspan="3">
                    Valid Contracts Count:
                    <asp:Label ID="lblValid" runat="server" Text="0"></asp:Label>
                    &nbsp;| InValid Contracts Count:
                    <asp:Label ID="lblInvalid" runat="server" Text="0"></asp:Label>
                    &nbsp;| Duplicate Contracts Count:
                    <asp:Label ID="lblDuplicate" runat="server" Text="0"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:Button ID="btn_Upload" runat="server" OnClientClick="javascript:DisabledAprBtn();"
                        UseSubmitBehavior="false" Text=" Confirm " OnClick="btn_Upload_Click" />
                </td>
            </tr>
            <tr>
                <td>
                    <ACKT:ModalPopupExtender ID="ShowPopup" runat="server" BackgroundCssClass="modalBackground"
                        BehaviorID="ShowPopup" PopupControlID="pnlprocess" TargetControlID="hiddenField">
                    </ACKT:ModalPopupExtender>
                    <asp:Panel ID="pnlprocess" runat="server" CssClass="overlay">
                        <img src="../Images/ajax_loader_large.gif" alt="Loading..." class="imge" width="50px"
                            height="30px" />
                        <%-- <img src="../Images/progress-indicator.gif" alt="Loading..." class="imge" />--%>
                    </asp:Panel>
                    <asp:HiddenField ID="hdnConfirm" Value="0" runat="server" />
                    <asp:HiddenField ID="hiddenField" runat="server" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:UpdatePanel ID="updateData" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
