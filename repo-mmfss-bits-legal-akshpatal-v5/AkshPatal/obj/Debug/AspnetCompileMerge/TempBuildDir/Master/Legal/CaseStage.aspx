<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CaseStage.aspx.cs" Inherits="AkshPatal.Master.Legal.CaseStage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
  
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
           <ContentTemplate>
                  <div>
        <table>
            <tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                </td>
                <td class="td_Subtitle">
                    <asp:Label ID="Label2" runat="server" Text=":"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtCode" MaxLength="3" Enabled="false" CssClass="txtwidth" runat="server" 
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
                    <asp:TextBox ID="txtName" CssClass="txtwidth" runat="server" TabIndex="2" 
                        MaxLength="50"></asp:TextBox><span style="color:Red">*</span>
                </td>
            </tr>
            <tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblNatureProceeding" runat="server" Text=" Nature Procceding"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlNatureProceeding" CssClass="DropWondStyleMast" runat="server" 
                        AppendDataBoundItems="true" 
                        onselectedindexchanged="ddlNatureProceeding_SelectedIndexChanged" 
                        AutoPostBack="True" TabIndex="3">
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList><span style="color:Red">*</span>
                </td>
            </tr>
            <tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblCaseDescription" runat="server" Text="Case Description"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlCaseDescription" CssClass="DropWondStyleMast" 
                        runat="server" AppendDataBoundItems="true" TabIndex="4">                        
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList><span style="color:red">*</span>
                </td>
            </tr>
            <tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblJudg" runat="server" Text="JudgementCategory"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlJudge" CssClass="DropWondStyleMast" 
                        runat="server" AppendDataBoundItems="true" DataTextField="JugementName" 
                        DataValueField="JudgementID" TabIndex="5">
                        
                        <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr valign="top" class="td_Subtitle">
                <td>
                    <asp:Label ID="lblDetails" runat="server" Text="Details"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtDetails" CssClass="txtwidth" runat="server" 
                        TextMode="MultiLine" TabIndex="6" MaxLength="500"></asp:TextBox>
                </td>
            </tr>
           
           <%-- <tr class="td_Subtitle" runat="server" visible="false">
                <td colspan="2">
                </td>
                <td colspan="4">
                    <asp:Label ID="lblDateMsg" runat="server" 
                        Text="The above Case Stages will shown to the users for transaction between selected start & end date." 
                        Visible="False"></asp:Label>
                </td>
            </tr>--%>
            <tr class="td_Subtitle"  runat="server" visible="false" id="tr1">
                <td>
                    <asp:Label ID="lblActive" runat="server" Text="Forcefully Disable" 
                        Visible="False"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label1" runat="server" Text=":" 
                        Visible="False"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkdisable" runat="server" TabIndex="7" Visible="False" 
                        AutoPostBack="True" oncheckedchanged="chkdisable_CheckedChanged" />
                </td>
            </tr>
            <tr valign="top" class="td_Subtitle" >
                <td>
                    <asp:Label ID="lblDate"  runat="server" Text="Active Till Date"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label3"  runat="server" Text=":"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDate" CssClass="txtwidth"  runat="server" 
                        TabIndex="8"></asp:TextBox><asp:ImageButton  ID="imgDate" runat="server" ImageUrl="~/Images/cal.gif" />
                    <ACKT:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgDate" TargetControlID="txtDate" Format="dd/MM/yyyy" runat="server">
                    </ACKT:CalendarExtender>
                      <ACKT:MaskedEditExtender ID="maskEndDate" TargetControlID="txtDate" Mask="99/99/9999"
                        MaskType="Date" runat="server" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                        CultureTimePlaceholder="" Enabled="True">
                    </ACKT:MaskedEditExtender><span style="color:red">*</span>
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
</script>
</asp:Content>
