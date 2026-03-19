<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="Allegation.aspx.cs" Inherits="AkshPatal.Master.Legal.Allegation" %>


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
            <div>
                <table>
                    <tr valign="top">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="Label2" runat="server" Text=":"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:TextBox ID="txtcode" Enabled="false" MaxLength="3" CssClass="txtwidth" runat="server"
                                TabIndex="1"></asp:TextBox>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblName" runat="server" Text="Name"></asp:Label>
                        </td>
                        <td class="td_Subtitle">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:TextBox ID="txtName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50" onkeypress="return checkSpecChar(event)"></asp:TextBox><span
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
                                AppendDataBoundItems="true" TabIndex="4">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                            <span style="color: Red">*</span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblDetails" runat="server" Text="Detail"></asp:Label>
                        </td>
                        <td class="td_Subtitle">:
                        </td>
                        <td class="td_Subtitle">
                            <asp:TextBox ID="txtDetails" CssClass="txtwidth" runat="server" TextMode="MultiLine"
                                TabIndex="5" MaxLength="500" onkeypress="return specialchar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    <%-- <tr >
                <td colspan="2">
                    &nbsp;
                </td>
                <td colspan="4" class="td_Subtitle">
                    <asp:Label ID="lblDateMsg" runat="server"  
                        Text="The above Alligation will shown to the users for transaction between selected start & end date." 
                        Visible="False"></asp:Label>
                </td>
            </tr>--%>
                    <tr runat="server" id="tr2">
                        <td class="td_Subtitle">
                            <asp:Label ID="Label4" runat="server" Text="Is SubAllegation Mandatory"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="Label5" runat="server" Text=":"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:CheckBox ID="chkMandate" runat="server" Checked="true" />
                        </td>
                    </tr>
                    <tr runat="server" id="tr1" visible="false">
                        <td class="td_Subtitle">
                            <asp:Label ID="lblActive" runat="server" Text="Forcefully Disable" Visible="False"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:Label ID="Label1" runat="server" Text=":" Visible="False"></asp:Label>
                        </td>
                        <td class="td_Subtitle">
                            <asp:CheckBox ID="cbActive" runat="server" TabIndex="8" Visible="False" AutoPostBack="True"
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
                            <asp:TextBox ID="txtDate" CssClass="txtwidth" runat="server"></asp:TextBox><asp:ImageButton
                                ID="imgDate" runat="server" ImageUrl="~/Images/cal.gif" />
                            <ACKT:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgDate" TargetControlID="txtDate"
                                Format="dd/MM/yyyy" runat="server">
                            </ACKT:CalendarExtender>
                            <ACKT:MaskedEditExtender ID="maskDate" TargetControlID="txtDate" Mask="99/99/9999"
                                MaskType="Date" runat="server" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                CultureTimePlaceholder="" Enabled="True">
                            </ACKT:MaskedEditExtender>
                            <span style="color: Red">*</span>
                        </td>
                    </tr>
                </table>
            </div>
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


        function specialchar(e) {
            var charCode = (e.which) ? e.which : e.keyCode;
            if (charCode == "38") {
                return false;
            }
            return true;
        }

    </script>
</asp:Content>
