<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="PeriodWiseReceiptReport.aspx.cs" Inherits="AkshPatal.UI.PeriodWiseReceiptReport" %>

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
            document.getElementById('ContentPlaceHolder2_imgbtnValid').disabled = true;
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
    <br />
    <asp:Panel ID="pnlSearch" runat="server" GroupingText="Search Criteria" CssClass="Label"
        Font-Bold="true">
        <br />
        <table cellpadding="5" style="font-weight: normal" cellpadding="1" cellspacing="1"
            class="Text" width="60%">
            <tr>
                <td style="width: 110px;">
                    From Notice Period
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymmFrom" CssClass="Label" Width="200px" runat="server"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlyyyymmFrom_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="width: 110px;">
                    To Notice Period
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlyyyymmTo" CssClass="Label" Width="200px" runat="server"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlyyyymmTo_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr runat="server" id="tr_contractTxt">
                <td style="width: 110px;">
                    Contract No
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtContractNo" CssClass="DropWondStyle" Width="200px" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr align="center">
                <td colspan="3">
                    <%--<asp:HiddenField ID="hdn_Onclick" runat="server" />--%>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnldownloadReport" runat="server" GroupingText="Download Report" Visible="false"
        CssClass="Label" Font-Bold="true">
        <table style="font-weight: normal" cellpadding="3" cellspacing="1" class="Text" width="60%">
            <tr>
                <td align="center">
                    <asp:Panel ID="validcontract" runat="server" Width="100%">
                        <table style="font-weight: normal;" cellpadding="3" cellspacing="1" class="Text"
                            width="60%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" CssClass="Label" Font-Bold="true" ForeColor="Blue"
                                        Text="Download Receipt Report"></asp:Label>
                                </td>
                                <td>
                                    <asp:ImageButton ID="imgbtnValid" runat="server" ImageUrl="~/Images/icon_download.png"
                                        ToolTip="Click to download" OnClick="imgbtnValid_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlProcessDtl" Visible="false" Width="100%" CssClass="Label" GroupingText="Receipt Report"
        runat="server">
        <asp:GridView ID="gvReport" Font-Names="verdana" AutoGenerateColumns="false" Font-Size="7pt"
            Width="100%" EmptyDataText="Records not found." runat="server">
            <HeaderStyle ForeColor="White" Font-Bold="True" BackColor="#787878 "></HeaderStyle>
            <Columns>
                <asp:BoundField DataField="YYYYMM" HeaderText="PERIOD" />
                <asp:BoundField DataField="REFERENCE_NUMBER" HeaderText="REFERENCE NO" />
                <asp:BoundField DataField="RCPT_COLL_AMT" HeaderText="RCPT_COLL_AMT" />
                <asp:BoundField DataField="CHQ_RTN_AMT" HeaderText="CHQ_RTN_AMT" />
                <asp:BoundField DataField="RCPT_CAN_AMT" HeaderText="RCPT_CAN_AMT" />
                <asp:BoundField DataField="TOT_AMT_RECEIVED" HeaderText="TOT_AMT_RECEIVED" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
    <ACKT:ModalPopupExtender ID="ShowPopup" runat="server" BackgroundCssClass="modalBackground"
        BehaviorID="ShowPopup" PopupControlID="pnlprocess" TargetControlID="hiddenField">
    </ACKT:ModalPopupExtender>
    <asp:Panel ID="pnlprocess" runat="server" CssClass="overlay">
        <img src="../Images/ajax_loader_large.gif" alt="Loading..." class="imge" width="50px"
            height="30px" />
        <%-- <img src="../Images/progress-indicator.gif" alt="Loading..." class="imge" />--%>
    </asp:Panel>
    <asp:HiddenField ID="hiddenField" runat="server" />
    <asp:UpdatePanel ID="updateData" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
