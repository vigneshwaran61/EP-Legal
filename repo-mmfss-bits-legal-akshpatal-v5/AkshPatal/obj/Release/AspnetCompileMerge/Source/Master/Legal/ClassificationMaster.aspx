<%@ Page Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"  CodeBehind="ClassificationMaster.aspx.cs"
     Inherits="AkshPatal.Master.Legal.ClassificationMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50"></asp:TextBox><span
                            style="color: Red">*</span>
                    </td>
                </tr>
                <tr valign="top" class="td_Subtitle"  runat="server" visible="false" id="tr1">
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
                        <ACKT:calendarextender id="CalendarExtender1" popupbuttonid="imgDate" targetcontrolid="txtDate"
                            format="dd/MM/yyyy" runat="server">
                    </ACKT:calendarextender>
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