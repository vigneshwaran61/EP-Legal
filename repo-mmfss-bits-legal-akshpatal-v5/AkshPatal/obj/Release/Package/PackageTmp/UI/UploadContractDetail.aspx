<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="UploadContractDetail.aspx.cs" Inherits="AkshPatal.UI.UploadContractDetail" %>

<%@ Register TagPrefix="cc1" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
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
            document.getElementById('ContentPlaceHolder1_btn_Upload').disabled = true;
            var myExtender = $find('ShowPopup');
            myExtender.show();
            return true;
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
    <asp:Panel ID="pUpload" Font-Bold="true" GroupingText="Bulk Upload Contract Detail"
        CssClass="Label" runat="server">
        <table style="font-weight: normal" cellpadding="0" cellspacing="0" class="Text">
            <tr>
                <td class="Label">
                    Select Period :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymm" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Browse File :
                </td>
                <td>
                    <asp:FileUpload ID="BulkFileUpload" runat="server" />
                </td>
                <td>
                    <table>
                        <tr>
                            <td align="right" valign="middle">
                                <asp:Label ID="Label3" CssClass="Label" Width="130px" Font-Bold="true" ForeColor="Blue"
                                    runat="server" Text="Download Template"></asp:Label>&nbsp;
                            </td>
                            <td>
                                <asp:ImageButton ID="ImgbtnDownload" ImageUrl="~/Images/icon_download.png" runat="server"
                                    OnClick="ImgbtnDownload_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label">
                    Select Type :
                </td>
                <td>
                    <asp:DropDownList ID="ddlType" CssClass="Label" Width="200px" runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:Button ID="btn_Upload" runat="server" OnClientClick="DisabledAprBtn();" UseSubmitBehavior="false"
                        Text=" Upload " OnClick="btn_Upload_Click" />
                </td>
            </tr>
            <tr>
                <td>
                    <cc1:modalpopupextender id="ShowPopup" runat="server" backgroundcssclass="modalBackground"
                        behaviorid="ShowPopup" popupcontrolid="pnlprocess" targetcontrolid="hiddenField">
                    </cc1:modalpopupextender>
                    <asp:Panel ID="pnlprocess" runat="server" CssClass="overlay">
                        <img src="../Images/ajax_loader_large.gif" alt="Loading..." class="imge" width="50px"
                            height="30px" />
                        <%-- <img src="../Images/progress-indicator.gif" alt="Loading..." class="imge" />--%>
                    </asp:Panel>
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
