<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="NatureProceeding.aspx.cs" Inherits="AkshPatal.Master.Legal.NatureProceeding" %>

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


        //$('#txtNPName').keypress(function (e) {
        //    //var charCode = (e.which) ? e.which : event.keyCode
        //    //if (charCode.text == '')
        //    //    return false;

        //    if (e.keyCode == 38) {
        //        return false
        //    }
        //});

        //function isNumberKeyWithStar(evt) {
        //    var charCode = (evt.which) ? evt.which : event.keyCode
        //    if (charCode == 38)
        //        return false;
        //    return true;
        //}
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function checkSpecChar(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode == 38 || charCode == 60 || charCode == 62 || charCode == 92 || charCode == 47)
                return false;
            return true;
        }
    </script>
    <%--  <ACKT:ToolkitScriptManager runat="server" ID="tlscrptmgr">

    </ACKT:ToolkitScriptManager>--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
                <table width="400px" class="td_Subtitle">
                    <tr valign="top">
                        <td class="td_Subtitle" width="15%">
                            <asp:Label ID="lblNPCode" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td width="1%" class="td_Subtitle">
                            <asp:Label ID="Label2" runat="server" Text=":"></asp:Label>
                        </td>
                        <td valign="top" width="40%">
                            <asp:TextBox ID="txtNPCode" Enabled="false" MaxLength="3" CssClass="txtwidth" runat="server"
                                TabIndex="1" />
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblNPName" runat="server" Text="Name"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtNPName" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50" onkeypress="return checkSpecChar(event)"></asp:TextBox><span
                                style="color: Red">*</span>
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblNPDescription" runat="server" Text="Description"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtNPDescription" CssClass="txtwidth" runat="server" TextMode="MultiLine"
                                TabIndex="3" MaxLength="500"></asp:TextBox>
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblNPActive" runat="server" Text="Forcefully Disable" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text=":" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:CheckBox ID="cbNPActive" runat="server" TabIndex="6" Visible="False" AutoPostBack="True"
                                OnCheckedChanged="cbNPActive_CheckedChanged" />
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
                            <ACKT:MaskedEditExtender ID="maskEndDate" TargetControlID="txtDate" Mask="99/99/9999"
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
