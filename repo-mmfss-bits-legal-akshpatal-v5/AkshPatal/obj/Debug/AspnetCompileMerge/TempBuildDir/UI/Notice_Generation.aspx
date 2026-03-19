<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/LegalEmpolyee.Master"
    AutoEventWireup="true" CodeBehind="Notice_Generation.aspx.cs" Inherits="AkshPatal.UI.Notice_Generation" %>
    <%@ Register TagPrefix="cc1" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1
        {
            font-family: Verdana;
            font-size: 8pt;
            font-weight: normal;
            width: 9px;
        }
        .style2
        {
            font-family: Verdana;
            font-size: 8pt;
            font-weight: normal;
            width: 80px;
        }
        .style3
        {
            font-family: Verdana;
            font-size: 8pt;
            font-weight: normal;
            width: 80px;
            height: 23px;
        }
        .style4
        {
            font-family: Verdana;
            font-size: 8pt;
            font-weight: normal;
            width: 9px;
            height: 23px;
        }
        .style5
        {
            font-family: Verdana;
            font-size: 8pt;
            font-weight: normal;
            height: 23px;
        }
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
    <asp:Panel ID="NoticeGeneration" Font-Bold="true" GroupingText="Notice Generation "
        runat="server" Width="60%" CssClass="Label">
        <table width="100%" border="0" style="font-weight: normal" cellpadding="0" cellspacing="0"
            class="Text">
            <tr>
                <td align="center">
                    <table width="100%" border="0" style="font-weight: normal" cellpadding="0" cellspacing="0"
                        class="Text">
                        <tr>
                            <th align="left" class="style3">
                                Notice Name
                            </th>
                            <th align="left" class="style4">
                                :
                            </th>
                            <th align="left" class="style5">
                                <asp:DropDownList ID="ddlnotice_name" runat="server" CssClass="Label" AutoPostBack="True"
                                    Width="200px" OnSelectedIndexChanged="ddlnotice_name_SelectedIndexChanged">
                                    <asp:ListItem Text="--Please Select--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Reminder Notice" Value="R"></asp:ListItem>
                                    <asp:ListItem Text="Demand Notice" Value="D"></asp:ListItem>
                                    <asp:ListItem Text="Recall Notice" Value="C"></asp:ListItem>
                                </asp:DropDownList>
                            </th>
                        </tr>
                        <tr>
                            <th align="left" class="style2">
                                Period
                            </th>
                            <th align="left" class="style1">
                                :
                            </th>
                            <th align="left" class="Label">
                                <asp:DropDownList ID="ddlPeriod" runat="server" Width="200px" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged"
                                    CssClass="Label">
                                </asp:DropDownList>
                            </th>
                        </tr>
                        <tr>
                            <th align="left" class="style2">
                                Select
                            </th>
                            <th align="left" class="style1">
                                :
                            </th>
                            <th align="left">
                                <asp:RadioButtonList ID="rdbApplicant" runat="server" CssClass="Label" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="Applicant/Guarantor" Value="G"></asp:ListItem>
                                    <asp:ListItem Text="Co-Applicant" Value="C"></asp:ListItem>
                                </asp:RadioButtonList>
                            </th>
                        </tr>
                        <tr>
                            <th align="left" class="style2">
                                Notice Date
                            </th>
                            <th align="left" class="style1">
                                :
                            </th>
                            <th align="left" class="Label">
                                <asp:TextBox runat="server" ID="txtnotice_date" MaxLength="10"></asp:TextBox>
                                <cc1:maskededitextender id="txtnotice_date_MaskedEditExtender" runat="server" mask="99/99/9999"
                                    masktype="Date" targetcontrolid="txtnotice_date" userdateformat="DayMonthYear">
                                </cc1:maskededitextender>
                                <cc1:calendarextender id="txtnotice_date_CalendarExtender" runat="server" popupbuttonid="imgCalendar"
                                    targetcontrolid="txtnotice_date" format="dd/MM/yyyy" enabled="True" todaysdateformat="dd/MM/yyyy">
                                </cc1:calendarextender>
                                <asp:ImageButton ID="imgCalendar" runat="server" ImageUrl="~/Images/cal.gif" />
                            </th>
                        </tr>
                        <tr>
                            <td colspan="3" align="left">
                                <asp:Button ID="btnSave" runat="server" Text="Generate" CssClass="Label" OnClick="btnSave_Click"
                                    OnClientClick="StartProgressBar();" />
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnSave" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <ACKT:ModalPopupExtender ID="ShowPopup" runat="server" BackgroundCssClass="modalBackground"
                        BehaviorID="ShowPopup" PopupControlID="pnlprocess" TargetControlID="hiddenField">
                    </ACKT:ModalPopupExtender>
                    <asp:Panel ID="pnlprocess" runat="server" CssClass="overlay">
                        <img src="../Images/progress-indicator.gif" alt="Loading..." class="imge" />
                    </asp:Panel>
                    <asp:HiddenField ID="hiddenField" runat="server" />
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
