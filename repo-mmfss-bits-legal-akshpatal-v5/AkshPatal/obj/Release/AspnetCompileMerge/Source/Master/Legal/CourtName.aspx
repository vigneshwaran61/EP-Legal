<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/AkshPatal.Master" AutoEventWireup="true"
    CodeBehind="CourtName.aspx.cs" Inherits="AkshPatal.Master.Legal.CourtName" %>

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
                <table width="100%">
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text=":"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtcode" Enabled="false" MaxLength="3" CssClass="txtwidth" runat="server"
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
                            <asp:TextBox ID="txtcnname" CssClass="txtwidth" runat="server" TabIndex="2" MaxLength="50" onkeypress="return checkSpecChar(event)"></asp:TextBox><span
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
                                AutoPostBack="true" AppendDataBoundItems="true" TabIndex="4" OnSelectedIndexChanged="ddlCaseDescription_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                            <span style="color: Red">*</span>
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblCourtType" runat="server" Text="Court Type"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <%--<asp:DropDownList ID="ddlCourtType" CssClass="DropWondStyleMast" runat="server" AppendDataBoundItems="true" AutoPostBack="true"
                                TabIndex="3" OnSelectedIndexChanged ="ddlCourtType_SelectedIndexChanged">--%>
                            <asp:DropDownList ID="ddlCourtType" CssClass="DropWondStyleMast" runat="server" AppendDataBoundItems="true"
                                TabIndex="3">
                                <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                            </asp:DropDownList>
                            <span style="color: Red">*</span>
                        </td>
                    </tr>

                    <%--<tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblCourtTypeLevel" runat="server" Text="Court Type Level" Visible="false"></asp:Label>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblCourtTypeLevelVal" runat="server" Text="" Visible="false"></asp:Label>
                        </td>
                    </tr>

                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblCityType" runat="server" Text="City Type"></asp:Label>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblCityTypeVal" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>--%>


                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblAddress" runat="server" Text="Address"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <table>
                                <tr valign="top">
                                    <td>
                                        <asp:Label ID="lblRoadName" runat="server" Text="Road Name"></asp:Label><br />
                                        <asp:TextBox ID="txtRoadName" CssClass="txtwidth" runat="server" TabIndex="4"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblLandMark" runat="server" Text="LandMark"></asp:Label><br />
                                        <asp:TextBox ID="txtlandmark" CssClass="txtwidth" runat="server" TabIndex="5"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPostOfficeName" runat="server" Text="PostOfficeName"></asp:Label><br />
                                        <asp:TextBox ID="txtPostName" CssClass="txtwidth" runat="server" TabIndex="6"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPinCode" runat="server" Text="Pincode"></asp:Label><br />
                                        <asp:TextBox ID="txtPinCode" CssClass="txtwidth" runat="server" TabIndex="7"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td colspan="2"></td>
                        <td>
                            <table>
                                <tr valign="top">
                                    <td>
                                        <asp:Label ID="lblState" runat="server" Text="State"></asp:Label><span style="color: Red">*</span>
                                        <br />
                                        <asp:DropDownList ID="ddlState" CssClass="DropWondStyleMast" AutoPostBack="true"
                                            runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"
                                            TabIndex="8">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDistrict" runat="server" Text="District"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlDistrict" CssClass="DropWondStyleMast" runat="server" AppendDataBoundItems="true"
                                            AutoPostBack="true" OnDataBound="ddlDistrict_DataBound" OnPreRender="ddlDistrict_PreRender"
                                            OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" TabIndex="9">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTaluka" runat="server" Text="Taluka"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlTaluka" runat="server" CssClass="DropWondStyleMast" AppendDataBoundItems="true"
                                            AutoPostBack="true" OnDataBound="ddlTaluka_DataBound" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"
                                            TabIndex="10">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblVillage" runat="server" Text="Village"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlVillage" runat="server" CssClass="DropWondStyleMast" AppendDataBoundItems="true"
                                            TabIndex="11">
                                            <asp:ListItem Value="0" Text="Please Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <%--<tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblJurisdictionBranch" runat="server" Text="Jurisdiction Branch"></asp:Label>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblJurisdictionDetails" runat="server" Text="Jurisdiction branch shown below are connected to State above."> </asp:Label>
                            <div>
                                <div style="height: 95px; overflow: hidden; overflow: auto; width: 337px; border-style: solid;
                                    border-color: Gray; border-width: 1px">
                                    <asp:CheckBox ID="chkSelectAll" Visible="False" AutoPostBack="true" runat="server"
                                        Text="Select All" OnCheckedChanged="chkSelectAll_CheckedChanged" TabIndex="12" />
                                    <asp:CheckBoxList ID="ddlJurisdiction" runat="server" OnSelectedIndexChanged="ddlJurisdiction_SelectedIndexChanged"
                                        TabIndex="13">
                                    </asp:CheckBoxList>
                                </div>
                                <asp:Label ID="lblJurisdictionMsg" runat="server" Text="Please link multiple OR single jurisdictions to the above Court Name."> </asp:Label>
                                <asp:CheckBoxList ID="ChkListJurisdictionFormData" runat="server" Visible="false"
                                    TabIndex="14">
                                </asp:CheckBoxList>
                            </div>
                        </td>
                    </tr>--%>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblActive" runat="server" Text="Forcefully Disable" Visible="False"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text=":" Visible="False"></asp:Label>
                        </td>
                        <td colspan="4">
                            <asp:CheckBox ID="chkdisable" runat="server" TabIndex="17" Visible="False" AutoPostBack="True"
                                OnCheckedChanged="chkdisable_CheckedChanged" />
                        </td>
                    </tr>
                    <tr valign="top" class="td_Subtitle">
                        <td>
                            <asp:Label ID="lblDate" runat="server" Text="Active Till Date"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text=":"></asp:Label>
                        </td>
                        <td colspan="4">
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



