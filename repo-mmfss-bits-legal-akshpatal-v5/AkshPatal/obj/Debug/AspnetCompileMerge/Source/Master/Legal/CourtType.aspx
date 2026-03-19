<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CourtType.aspx.cs" Inherits="AkshPatal.Master.Legal.CourtType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function checkSpecChar(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode == 38 || charCode == 60 || charCode == 62 || charCode == 92 || charCode == 47)
                return false;
            return true;
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="400px">
                <tr class="td_Subtitle">
                    <td class="td_Subtitle" align="left" valign="top">
                        <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                    </td>
                    <td class="td_Subtitle" align="left" valign="top">
                        <asp:Label ID="Label1" runat="server" Text=":"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtctCode" MaxLength="3" Enabled="false" CssClass="txtwidth" runat="server"
                            TabIndex="1"></asp:TextBox>
                    </td>
                </tr>
                <tr class="td_Subtitle" valign="top">
                    <td class="td_Subtitle" align="left" valign="top">Name
                    </td>
                    <td class="td_Subtitle" align="left" valign="top">:
                    </td>
                    <td>
                        <asp:TextBox ID="txtctName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50" onkeypress="return checkSpecChar(event)"></asp:TextBox><span
                            style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top">
                    <td class="td_Subtitle">
                        <asp:Label ID="lblNatureProceeding" runat="server" Text="Nature Proceeding"></asp:Label>
                    </td>
                    <td class="td_Subtitle">:
                    </td>
                    <td class="td_Subtitle">
                        <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNatureProceeding_SelectedIndexChanged"
                            AutoPostBack="True" TabIndex="3">
                            <asp:ListItem Value="0" Selected="True" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top">
                    <td class="td_Subtitle">
                        <asp:Label ID="lblCaseDescription" runat="server" Text="Case Description"></asp:Label>
                    </td>
                    <td class="td_Subtitle">:
                    </td>
                    <td class="td_Subtitle">
                        <asp:DropDownList ID="ddlCaseDescription" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="4" OnSelectedIndexChanged="ddlCaseDescription_SelectedIndexChanged" AutoPostBack="True">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <%--   <!-- Added Court type and City Level - By Payal -->
                <tr valign="top">
                    <td class="td_Subtitle">
                        <asp:Label ID="lblCourtType" runat="server" Text="Court Type"></asp:Label>
                    </td>
                    <td class="td_Subtitle">
                        :
                    </td>
                    <td class="td_Subtitle">
                        <asp:DropDownList ID="ddlCourtType" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="4" AutoPostBack="True" OnSelectedIndexChanged="ddlCourtType_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>

                <tr valign="top">
                    <td class="td_Subtitle">
                        <asp:Label ID="lblCityType" runat="server" Text="City Type"></asp:Label>
                    </td>
                    <td class="td_Subtitle">
                        :
                    </td>
                    <td class="td_Subtitle">
                        <asp:DropDownList ID="ddlCityType" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="4">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top">
                    <td class="td_Subtitle">
                        <asp:Label ID="lblCourtLevel" runat="server" Text="Court Level"></asp:Label>
                    </td>
                    <td class="td_Subtitle">
                        :
                    </td>
                    <td class="td_Subtitle">
                        <asp:DropDownList ID="ddlCourtLevel" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="4">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            <asp:ListItem Value="CTD" Text="District"></asp:ListItem>
                            <asp:ListItem Value="CTS" Text="State"></asp:ListItem>
                            <asp:ListItem Value="CTN" Text="National"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>

                <!--Close-->--%>
                <tr class="td_Subtitle">
                    <td class="td_Subtitle" align="left" valign="top">Detail
                    </td>
                    <td class="td_Subtitle" align="left" valign="top">:
                    </td>
                    <td colspan="4">
                        <asp:TextBox ID="txtctDetail" CssClass="txtwidth" TextMode="MultiLine" runat="server"
                            TabIndex="3" MaxLength="500"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="td_Subtitle" align="left" valign="top">
                        <asp:Label ID="lblDisable" CssClass="td_Subtitle" runat="server" Text="Forcefully Disable"
                            Visible="false"></asp:Label>
                    </td>
                    <td align="left" valign="top">
                        <asp:Label ID="lable1" CssClass="td_Subtitle" runat="server" Text=":" Visible="false"></asp:Label>
                    </td>
                    <td colspan="4" align="left" valign="top">
                        <asp:CheckBox ID="chkctDisable" runat="server" CssClass="Text" TabIndex="6" Visible="False"
                            AutoPostBack="True" OnCheckedChanged="chkctDisable_CheckedChanged" />
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblDate" runat="server" Text="Active Till Date"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text=":"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDate" CssClass="txtwidth" runat="server"></asp:TextBox>
                        <asp:ImageButton ID="imgDate" runat="server" ImageUrl="~/Images/cal.gif" />
                        <ACKT:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgDate" TargetControlID="txtDate"
                            Format="dd/MM/yyyy" runat="server">
                        </ACKT:CalendarExtender>
                        <ACKT:MaskedEditExtender ID="maskEndDate" TargetControlID="txtDate" Mask="99/99/9999"
                            MaskType="Date" runat="server" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                            CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                            CultureTimePlaceholder="" Enabled="True">
                        </ACKT:MaskedEditExtender>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        function preventBackspace(e) {
            var evt = e || window.event;
            if (evt) {
                var keyCode = evt.charCode || evt.keyCode;
                if (keyCode === 8) {
                    if (evt.preventDefault) {
                        evt.preventDefault();
                    } else {
                        evt.returnValue = false;
                    }
                }
            }
        }
    </script>
</asp:Content>
