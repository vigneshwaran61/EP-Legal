<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CaseDescription.aspx.cs" Inherits="AkshPatal.Master.Legal.CaseDescription" %>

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
            <table>
                <tr valign="top" class="td_Subtitle">
                    <td>

                        <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                    </td>
                    <td class="td_Subtitle">
                        <asp:Label ID="Label2" runat="server" Text=":"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCode" Enabled="false" MaxLength="3" CssClass="txtwidth" runat="server"
                            TabIndex="1"></asp:TextBox>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblName" runat="server" Text="Name"></asp:Label>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50"
                            onkeypress="return checkSpecChar(event)"></asp:TextBox><span
                            style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblNatureProceeding" runat="server" Text="Nature Procceding"></asp:Label>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server"
                            AppendDataBoundItems="true" TabIndex="3">
                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                        </asp:DropDownList>
                        <span style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle">
                    <td>
                        <asp:Label ID="lblDetails" runat="server" Text="Detail"></asp:Label>
                    </td>
                    <td>:
                    </td>
                    <td>
                        <asp:TextBox ID="txtDetails" runat="server" CssClass="txtwidth" TextMode="MultiLine"
                            TabIndex="4" MaxLength="500"></asp:TextBox>
                    </td>
                </tr>
                <%-- <tr valign="top" class="td_Subtitle" runat="server" visible="false">
                    <td colspan="2">
                        &nbsp;
                    </td>
                    <td colspan="4">
                        <asp:Label ID="lblDateMsg" runat="server" Text="The above Case Discription will shown to the users for transaction between selected start & end date."
                            Visible="False"></asp:Label>
                    </td>
                </tr>--%>
                <tr valign="top" class="td_Subtitle" runat="server" visible="false" id="tr1">
                    <td>
                        <asp:Label ID="lblAcive" runat="server" Text="Forcefully Disable" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text=":" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:CheckBox ID="cbActive" runat="server" TabIndex="7" Visible="False" AutoPostBack="True"
                            OnCheckedChanged="cbActive_CheckedChanged" />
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
                        <span style="color: Red">*</span></td>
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
